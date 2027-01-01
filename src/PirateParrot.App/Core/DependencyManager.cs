using System;
using System.IO;
using System.IO.Compression;
using System.Net.Http;
using System.Windows.Forms;

namespace PirateParrot.App
{
    /// <summary>Проверка и подготовка зависимостей при старте: при полной установке бинарники уже на месте, при лёгкой — недостающие движки докачиваются.</summary>
    public class DependencyManager
    {
        public Action<string> OnStatus;

        private const string YtDlpUrl = "https://github.com/yt-dlp/yt-dlp/releases/latest/download/yt-dlp.exe";
        private const string DenoUrl = "https://github.com/denoland/deno/releases/latest/download/deno-x86_64-pc-windows-msvc.zip";
        private const string FfmpegFallbackUrl = "https://github.com/BtbN/FFmpeg-Builds/releases/download/latest/ffmpeg-master-latest-win64-gpl.zip";

        public void EnsureAll(Action<int> onProgress)
        {
            onProgress(5);

            // yt-dlp: проверка обновлений при старте — только если включена галочка в настройках.
            // Запуск yt-dlp.exe (PyInstaller onefile) распаковывает ~30 МБ в %TEMP% и может вызывать лаги системы.
            try
            {
                if (File.Exists(AppPaths.YtDlp))
                {
                    if (Settings.LoadCheckUpdates())
                    {
                        SetStatus(onProgress, Loc.S("Проверка обновлений...", "Checking for updates..."), 10);
                        var r = new ProcRun(AppPaths.YtDlp, "-U");
                        try { r.Run(line => { }, () => false, 60); } finally { r.Dispose(); }
                    }
                    else SetStatus(onProgress, Loc.S("yt-dlp готов", "yt-dlp ready"), 20);
                    onProgress(45);
                }
                else
                {
                    SetStatus(onProgress, Loc.S("Скачивание yt-dlp...", "Downloading yt-dlp..."), 10);
                    try
                    {
                        DownloadFile(YtDlpUrl, AppPaths.YtDlp, onProgress, 15, 45);
                    }
                    catch
                    {
                        try { if (File.Exists(AppPaths.YtDlp)) File.Delete(AppPaths.YtDlp); } catch { }
                        throw;
                    }
                    onProgress(45);
                }
            }
            catch (Exception ex)
            {
                if (OnStatus != null) OnStatus("yt-dlp: " + ex.Message);
            }

            // ffmpeg: если нет в папке программы — качаем архив и достаём из него ffmpeg.exe
            try
            {
                string ff = Path.Combine(AppPaths.AppDir, "ffmpeg.exe");
                if (!File.Exists(ff))
                {
                    SetStatus(onProgress, Loc.S("Скачивание ffmpeg...", "Downloading ffmpeg..."), 46);
                    string zip = Path.Combine(Path.GetTempPath(), "ppd_ffmpeg.zip");
                    Exception last = null;
                    bool ok = false;
                    string[] urls = new string[] { ResolveFfmpegEssentialsUrl(), FfmpegFallbackUrl };
                    foreach (var url in urls)
                    {
                        if (string.IsNullOrEmpty(url)) continue;
                        try
                        {
                            DownloadFile(url, zip, onProgress, 46, 72);
                            ok = true;
                            break;
                        }
                        catch (Exception ex) { last = ex; try { if (File.Exists(zip)) File.Delete(zip); } catch { } }
                    }
                    if (!ok) throw (last ?? new Exception(Loc.S("скачать не удалось", "download failed")));
                    try { ExtractSingleEntry(zip, "ffmpeg.exe", ff); }
                    finally { try { File.Delete(zip); } catch { } }
                }
            }
            catch (Exception ex)
            {
                if (OnStatus != null) OnStatus("ffmpeg: " + ex.Message);
            }

            // deno
            try
            {
                string dn = Path.Combine(AppPaths.AppDir, "deno.exe");
                if (!File.Exists(dn))
                {
                    SetStatus(onProgress, Loc.S("Скачивание deno...", "Downloading deno..."), 74);
                    string zip = Path.Combine(Path.GetTempPath(), "ppd_deno.zip");
                    try
                    {
                        DownloadFile(DenoUrl, zip, onProgress, 74, 95);
                        ExtractSingleEntry(zip, "deno.exe", dn);
                    }
                    finally { try { File.Delete(zip); } catch { } }
                }
            }
            catch (Exception ex)
            {
                if (OnStatus != null) OnStatus("deno: " + ex.Message);
            }

            onProgress(100);
        }

        // Ссылка на свежий essentials-архив ffmpeg у GyanD (имя файла содержит версию, поэтому берём через API релиза).
        private static string ResolveFfmpegEssentialsUrl()
        {
            try
            {
                using (var http = new HttpClient())
                {
                    http.Timeout = TimeSpan.FromSeconds(10);
                    try { http.DefaultRequestHeaders.UserAgent.ParseAdd("PirateParrotDownloader/" + AppInfo.Version); } catch { }
                    try { http.DefaultRequestHeaders.Accept.ParseAdd("application/vnd.github+json"); } catch { }
                    string json = http.GetStringAsync("https://api.github.com/repos/GyanD/codexffmpeg/releases/latest").GetAwaiter().GetResult();
                    using (var doc = System.Text.Json.JsonDocument.Parse(json))
                    {
                        System.Text.Json.JsonElement assets;
                        if (doc.RootElement.TryGetProperty("assets", out assets))
                        {
                            foreach (var a in assets.EnumerateArray())
                            {
                                string name = null, url = null;
                                System.Text.Json.JsonElement el;
                                if (a.TryGetProperty("name", out el)) name = el.GetString();
                                if (name == null || !name.EndsWith("essentials_build.zip", StringComparison.OrdinalIgnoreCase)) continue;
                                if (a.TryGetProperty("browser_download_url", out el)) url = el.GetString();
                                if (!string.IsNullOrEmpty(url)) return url;
                            }
                        }
                    }
                }
            }
            catch { }
            return null;
        }

        // Уборка временных файлов, которые могли остаться от докачки движков или обновления.
        public static void CleanupTemp()
        {
            try
            {
                string tmp = Path.GetTempPath();
                foreach (var name in new[] { "ppd_ffmpeg.zip", "ppd_deno.zip", "PirateParrotDownloader-Setup-light.exe" })
                {
                    try
                    {
                        string p = Path.Combine(tmp, name);
                        if (File.Exists(p)) File.Delete(p);
                    }
                    catch { }
                }
            }
            catch { }
        }

        private static void ExtractSingleEntry(string zipPath, string entryName, string dest)
        {
            using (var zip = ZipFile.OpenRead(zipPath))
            {
                foreach (var e in zip.Entries)
                {
                    if (string.Equals(e.Name, entryName, StringComparison.OrdinalIgnoreCase))
                    {
                        e.ExtractToFile(dest, true);
                        return;
                    }
                }
            }
            throw new Exception(Loc.S("в архиве нет ", "the archive has no ") + entryName);
        }

        private void SetStatus(Action<int> onProgress, string text, int pct)
        {
            if (OnStatus != null) OnStatus(text);
            if (onProgress != null) onProgress(pct);
            Application.DoEvents();
        }

        private void DownloadFile(string url, string dest, Action<int> onProgress, int from, int to)
        {
            using (var http = new HttpClient())
            {
                http.Timeout = TimeSpan.FromSeconds(30);
                try { http.DefaultRequestHeaders.UserAgent.ParseAdd("PirateParrotDownloader/" + AppInfo.Version); } catch { }
                using (var resp = http.GetAsync(url, HttpCompletionOption.ResponseHeadersRead).GetAwaiter().GetResult())
                {
                    resp.EnsureSuccessStatusCode();
                    long total = resp.Content.Headers.ContentLength ?? -1;
                    using (var stream = resp.Content.ReadAsStreamAsync().GetAwaiter().GetResult())
                    using (var fs = File.Create(dest))
                    {
                        var buf = new byte[1 << 20];
                        long read = 0;
                        int n;
                        int lastPct = -1;
                        long lastTick = -1000;
                        var sw = System.Diagnostics.Stopwatch.StartNew();
                        while ((n = stream.Read(buf, 0, buf.Length)) > 0)
                        {
                            fs.Write(buf, 0, n);
                            read += n;
                            if (total > 0 && onProgress != null)
                            {
                                int pct = from + (int)((long)(to - from) * read / total);
                                long now = sw.ElapsedMilliseconds;
                                if (pct != lastPct && now - lastTick >= 100)
                                {
                                    lastPct = pct;
                                    lastTick = now;
                                    onProgress(pct);
                                    Application.DoEvents(); // перерисовка сплэша не чаще ~10 раз в секунду
                                }
                            }
                        }
                    }
                }
            }
        }
    }
}
