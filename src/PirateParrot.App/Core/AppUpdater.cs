using System;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Net;
using System.Text;
using System.Text.Json;

#pragma warning disable SYSLIB0014 // HttpWebRequest: нужен простой таймаут/прогресс без HttpClient-обвязки

namespace PirateParrot.App
{
    public static class AppUpdater
    {
        private const string Owner = "6ATIOIIIKA";
        private const string Repo = "PirateParrotDownloader";
        private const string AssetName = "PirateParrotDownloader.exe";
        private const string ProcessName = "PirateParrotDownloader";

        public class ReleaseInfo
        {
            public string Version;
            public string DownloadUrl;
        }

        public static ReleaseInfo CheckLatest()
        {
            try
            {
                string json = GetText("https://api.github.com/repos/" + Owner + "/" + Repo + "/releases/latest");
                if (string.IsNullOrEmpty(json)) return null;
                using (var doc = JsonDocument.Parse(json))
                {
                    var root = doc.RootElement;
                    string tag = null;
                    if (root.TryGetProperty("tag_name", out var t)) tag = t.GetString();
                    if (string.IsNullOrEmpty(tag)) return null;
                    string url = null;
                    if (root.TryGetProperty("assets", out var assets))
                    {
                        foreach (var a in assets.EnumerateArray())
                        {
                            string name = null, u = null;
                            if (a.TryGetProperty("name", out var n)) name = n.GetString();
                            if (name == null || !string.Equals(name, AssetName, StringComparison.OrdinalIgnoreCase)) continue;
                            if (a.TryGetProperty("browser_download_url", out var ub)) u = ub.GetString();
                            url = u;
                            break;
                        }
                    }
                    if (url == null) return null; // в релизе нет отдельного exe для самообновления
                    return new ReleaseInfo { Version = tag.TrimStart('v', 'V'), DownloadUrl = url };
                }
            }
            catch { return null; }
        }

        public static bool IsNewer(string latest, string current)
        {
            var a = Parse(latest);
            var b = Parse(current);
            if (a == null || b == null) return false;
            for (int i = 0; i < 4; i++)
            {
                if (a[i] != b[i]) return a[i] > b[i];
            }
            return false;
        }

        private static int[] Parse(string v)
        {
            if (string.IsNullOrEmpty(v)) return null;
            var parts = v.Trim().TrimStart('v', 'V').Split('.');
            var r = new int[4];
            for (int i = 0; i < parts.Length && i < 4; i++)
            {
                int n;
                if (!int.TryParse(parts[i], NumberStyles.Integer, CultureInfo.InvariantCulture, out n)) return null;
                r[i] = n;
            }
            return r;
        }

        // Скачивает exe новой версии во временную папку. Возвращает путь к файлу или null.
        public static string Download(string url, Action<int> onProgress)
        {
            string dest = Path.Combine(Path.GetTempPath(), "PirateParrotDownloader_update.exe");
            try
            {
                var req = (HttpWebRequest)WebRequest.Create(url);
                req.UserAgent = "PirateParrotDownloader/" + AppInfo.Version;
                req.AllowAutoRedirect = true;
                req.Timeout = 30000;
                req.ReadWriteTimeout = 60000;
                using (var resp = (HttpWebResponse)req.GetResponse())
                using (var s = resp.GetResponseStream())
                using (var fs = new FileStream(dest, FileMode.Create, FileAccess.Write))
                {
                    long total = resp.ContentLength;
                    long got = 0;
                    int last = -1;
                    var buf = new byte[65536];
                    int n;
                    while ((n = s.Read(buf, 0, buf.Length)) > 0)
                    {
                        fs.Write(buf, 0, n);
                        got += n;
                        if (total > 0 && onProgress != null)
                        {
                            int pct = (int)(got * 100 / total);
                            if (pct != last) { last = pct; onProgress(pct); }
                        }
                    }
                    if (total > 0 && got != total)
                    {
                        try { File.Delete(dest); } catch { }
                        return null;
                    }
                }
                // минимальная проверка: это исполняемый файл Windows (MZ)
                using (var fs = File.OpenRead(dest))
                {
                    if (fs.Length < 100000) return null;
                    if (fs.ReadByte() != 'M' || fs.ReadByte() != 'Z') return null;
                }
                return dest;
            }
            catch
            {
                try { if (File.Exists(dest)) File.Delete(dest); } catch { }
                return null;
            }
        }

        public static bool CanWriteTo(string dir)
        {
            try
            {
                string probe = Path.Combine(dir, ".ppd_write_test");
                File.WriteAllText(probe, "1");
                File.Delete(probe);
                return true;
            }
            catch { return false; }
        }

        // Отложенная замена exe: скрипт ждёт завершения процесса, копирует новый файл на место старого и запускает программу.
        // Скрипт передаётся в PowerShell как base64 (UTF-16), поэтому пути с кириллицей не ломаются.
        public static bool ScheduleReplaceAndRestart(string newExe, string targetExe)
        {
            try
            {
                string script =
                    "try { while (Get-Process -Name '" + ProcessName + "' -ErrorAction SilentlyContinue) { Start-Sleep -Milliseconds 300 } } catch {} ; " +
                    "try { Copy-Item -LiteralPath '" + newExe.Replace("'", "''") + "' -Destination '" + targetExe.Replace("'", "''") + "' -Force } catch {} ; " +
                    "Start-Process -FilePath '" + targetExe.Replace("'", "''") + "' ; " +
                    "try { Remove-Item -LiteralPath '" + newExe.Replace("'", "''") + "' -Force } catch {}";
                string b64 = Convert.ToBase64String(Encoding.Unicode.GetBytes(script));
                var psi = new ProcessStartInfo("powershell.exe", "-NoProfile -WindowStyle Hidden -ExecutionPolicy Bypass -EncodedCommand " + b64);
                psi.CreateNoWindow = true;
                psi.UseShellExecute = false;
                psi.WindowStyle = ProcessWindowStyle.Hidden;
                Process.Start(psi);
                return true;
            }
            catch { return false; }
        }

        private static string GetText(string url)
        {
            var req = (HttpWebRequest)WebRequest.Create(url);
            req.UserAgent = "PirateParrotDownloader/" + AppInfo.Version;
            req.Accept = "application/vnd.github+json";
            req.Timeout = 10000;
            using (var resp = (HttpWebResponse)req.GetResponse())
            using (var r = new StreamReader(resp.GetResponseStream(), Encoding.UTF8))
                return r.ReadToEnd();
        }
    }
}
