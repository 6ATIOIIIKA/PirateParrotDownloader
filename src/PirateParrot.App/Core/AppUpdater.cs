using System;
using System.Collections.Generic;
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
        private const string AssetName = "PirateParrotDownloader-Setup-light.exe";

        public class ReleaseInfo
        {
            public string Version;
            public string DownloadUrl;
            public string Body;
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
                    string body = null;
                    if (root.TryGetProperty("body", out var b)) body = b.GetString();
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
                    return new ReleaseInfo { Version = tag.TrimStart('v', 'V'), DownloadUrl = url, Body = body };
                }
            }
            catch { return null; }
        }

        // Последние релизы (новые первыми). Нужно для списка изменений за несколько версий.
        public static List<ReleaseInfo> GetReleases(int count)
        {
            var list = new List<ReleaseInfo>();
            try
            {
                string json = GetText("https://api.github.com/repos/" + Owner + "/" + Repo + "/releases?per_page=" + count);
                if (string.IsNullOrEmpty(json)) return list;
                using (var doc = JsonDocument.Parse(json))
                {
                    foreach (var r in doc.RootElement.EnumerateArray())
                    {
                        string tag = null, body = null;
                        if (r.TryGetProperty("tag_name", out var t)) tag = t.GetString();
                        if (r.TryGetProperty("body", out var b)) body = b.GetString();
                        if (string.IsNullOrEmpty(tag)) continue;
                        list.Add(new ReleaseInfo { Version = tag.TrimStart('v', 'V'), Body = body });
                    }
                }
            }
            catch { }
            return list;
        }

        // Список изменений за все версии в диапазоне (oldVer; newVer] — от старой к новой, включая промежуточные.
        public static string GetChangelogBetween(string oldVer, string newVer, bool english)
        {
            var rels = GetReleases(30);
            rels.Reverse();
            var sb = new StringBuilder();
            foreach (var r in rels)
            {
                if (!IsNewer(r.Version, oldVer)) continue;
                if (IsNewer(r.Version, newVer)) continue;
                string text = PickLanguage(r.Body, english);
                if (string.IsNullOrWhiteSpace(text)) continue;
                if (sb.Length > 0) sb.Append("\n");
                sb.Append("v").Append(r.Version).Append(":\n").Append(text).Append("\n");
            }
            return sb.ToString().Trim();
        }

        // В описании релиза идут два блока: **Русский** ... **English** ... — берём нужный по языку интерфейса.
        private static string PickLanguage(string body, bool english)
        {
            if (string.IsNullOrEmpty(body)) return "";
            const string ruMark = "**Русский**";
            const string enMark = "**English**";
            int iRu = body.IndexOf(ruMark, StringComparison.Ordinal);
            int iEn = body.IndexOf(enMark, StringComparison.Ordinal);
            if (iRu < 0 && iEn < 0) return body.Trim();
            string ru = null, en = null;
            if (iRu >= 0)
            {
                int start = iRu + ruMark.Length;
                int end = (iEn > iRu) ? iEn : body.Length;
                ru = body.Substring(start, end - start).Trim();
            }
            if (iEn >= 0)
            {
                int start = iEn + enMark.Length;
                int end = (iRu > iEn) ? iRu : body.Length;
                en = body.Substring(start, end - start).Trim();
            }
            if (english) return en ?? ru ?? body.Trim();
            return ru ?? en ?? body.Trim();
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
            string dest = Path.Combine(Path.GetTempPath(), "PirateParrotDownloader-Setup-light.exe");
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

        // Запуск установщика в тихом режиме: /S <папка> — установка без окна, /W — дождаться выхода приложения и только потом
        // заменять файлы (запущенный exe перезаписать нельзя), /R — перезапустить программу после установки.
        public static bool LaunchSilentUpdate(string installerPath, string targetDir)
        {
            try
            {
                // AppContext.BaseDirectory всегда заканчивается '\', а внутри кавычек хвостовой '\' экранирует
                // закрывающую кавычку — установщик получал один склеенный аргумент вида: C:\dir\App" /W /R
                // (путь с мусором, /W и /R проглочены). Поэтому '\' срезаем и кавычим путь аккуратно.
                string dir = (targetDir ?? "").Trim().TrimEnd('\\');
                if (dir.Length == 2 && dir[1] == ':') dir += "\\"; // корень диска вида D:\
                string quoted = "\"" + (dir.EndsWith("\\") ? dir + "\\" : dir) + "\"";
                var psi = new ProcessStartInfo(installerPath, "/S " + quoted + " /W /R");
                psi.UseShellExecute = true;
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
