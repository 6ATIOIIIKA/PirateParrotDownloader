using System;
using System.IO;
using System.Net.Http;
using System.Windows.Forms;

namespace PirateParrot.App
{
    /// <summary>Проверка и подготовка зависимостей при старте. В финальной сборке бинарники уже вшиты установщиком; здесь — докачка yt-dlp, если его нет.</summary>
    public class DependencyManager
    {
        public Action<string> OnStatus;

        private const string YtDlpUrl = "https://github.com/yt-dlp/yt-dlp/releases/latest/download/yt-dlp.exe";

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
                        SetStatus(onProgress, "Проверка обновлений...", 10);
                        var r = new ProcRun(AppPaths.YtDlp, "-U");
                        try { r.Run(line => { }, () => false, 60); } finally { r.Dispose(); }
                    }
                    else SetStatus(onProgress, "yt-dlp готов", 20);
                    onProgress(45);
                }
                else
                {
                    SetStatus(onProgress, "Скачивание yt-dlp...", 10);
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

            // ffmpeg (в финале вшит установщиком; здесь — из папки программы или PATH)
            SetStatus(onProgress, "Проверка ffmpeg...", 60);
            try
            {
                var local = Path.Combine(AppPaths.AppDir, "ffmpeg.exe");
                if (!File.Exists(local)) { /* ffmpeg из PATH или будет вшит установщиком */ }
            }
            catch { }
            onProgress(75);

            // deno
            SetStatus(onProgress, "Проверка deno...", 82);
            onProgress(92);

            onProgress(100);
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
                using (var resp = http.GetAsync(url, HttpCompletionOption.ResponseHeadersRead).GetAwaiter().GetResult())
                {
                    resp.EnsureSuccessStatusCode();
                    long total = resp.Content.Headers.ContentLength ?? -1;
                    using (var stream = resp.Content.ReadAsStreamAsync().GetAwaiter().GetResult())
                    using (var fs = File.Create(dest))
                    {
                        var buf = new byte[81920];
                        long read = 0;
                        int n;
                        while ((n = stream.Read(buf, 0, buf.Length)) > 0)
                        {
                            fs.Write(buf, 0, n);
                            read += n;
                            if (total > 0)
                            {
                                int pct = from + (int)((long)(to - from) * read / total);
                                if (onProgress != null) onProgress(pct);
                            }
                            Application.DoEvents();
                        }
                    }
                }
            }
        }
    }
}
