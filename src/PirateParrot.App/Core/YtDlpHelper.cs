using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

namespace PirateParrot.App
{
    /// <summary>Работа с yt-dlp: скачивание с перебором клиентов и получение длительности.</summary>
    public class YtDlpHelper
    {
        private readonly string ytdlp;
        private readonly Action<string> log;
        private readonly Action<string> status;
        private readonly Action<int> progress;
        private readonly Func<bool> cancel;

        public YtDlpHelper(string ytdlp, Action<string> log, Action<string> status, Action<int> progress, Func<bool> cancel)
        {
            this.ytdlp = ytdlp;
            this.log = log;
            this.status = status;
            this.progress = progress;
            this.cancel = cancel;
        }

        public static string JoinArgs(IEnumerable<string> list)
        {
            return string.Join(" ", list.Select(a => (a != null && a.IndexOf(' ') >= 0) ? "\"" + a + "\"" : a));
        }

        public double GetDuration(string url)
        {
            try
            {
                var psi = new ProcessStartInfo
                {
                    FileName = ytdlp,
                    Arguments = "--no-warnings --no-cache-dir --no-check-certificates --print \"%(duration)s\" -- \"" + url + "\"",
                    UseShellExecute = false,
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    CreateNoWindow = true,
                    StandardOutputEncoding = Encoding.UTF8,
                    StandardErrorEncoding = Encoding.UTF8
                };
                using (var p = new Process())
                {
                    p.StartInfo = psi;
                    p.Start();
                    try { p.PriorityClass = ProcessPriorityClass.BelowNormal; } catch { }
                    var output = p.StandardOutput.ReadToEnd();
                    p.WaitForExit();
                    output = (output ?? "").Trim();
                    double d;
                    if (double.TryParse(output, NumberStyles.Any, CultureInfo.InvariantCulture, out d)) return d;
                }
            }
            catch { }
            return 0;
        }

        public bool Download(string url, string saveDir, string outputTemplate, string[] extraArgs, string targetPattern, int maxCycles = 3)
        {
            var clients = new[] { "default" };
            for (int cycle = 1; cycle <= maxCycles; cycle++)
            {
                if (cancel != null && cancel()) return false;
                log(Loc.S("--- Цикл попыток ", "--- Attempt cycle ") + cycle + Loc.S(" из ", " of ") + maxCycles + " ---");

                foreach (var client in clients)
                {
                    if (cancel != null && cancel()) return false;
                    log(Loc.S("  Попытка с клиентом '", "  Trying client '") + client + "'...");

                    var argsList = new List<string>();
                    if (client != "default") { argsList.Add("--extractor-args"); argsList.Add("youtube:player_client=" + client); }
                    argsList.AddRange(new[]
                    {
                        "--no-cache-dir",
                        "--downloader", "m3u8:ffmpeg",
                        "--js-runtimes", "deno",
                        "--force-ipv4",
                        "--socket-timeout", "10",
                        "--no-check-certificates",
                        "--trim-filenames", "150",
                        "--retries", "5",
                        "--fragment-retries", "5",
                        "--extractor-retries", "5",
                        "--retry-sleep", "1",
                        "--continue"
                    });
                    if (extraArgs != null) argsList.AddRange(extraArgs);
                    argsList.Add("--newline");
                    argsList.Add("-o");
                    argsList.Add(Path.Combine(saveDir, outputTemplate));
                    argsList.Add(url);

                    var startTime = DateTime.Now;
                    int code;
                    var runner = new ProcRun(ytdlp, JoinArgs(argsList));
                    try
                    {
                        code = runner.Run(line =>
                        {
                            var m = Regex.Match(line, @"^\[download\]\s+([\d.]+)%");
                            if (m.Success)
                            {
                                double pct;
                                if (double.TryParse(m.Groups[1].Value, NumberStyles.Any, CultureInfo.InvariantCulture, out pct))
                                    progress((int)pct);
                            }
                            log(line);
                        }, cancel, 45, status, Loc.S("Клиент '", "Client '") + client + Loc.S("' (цикл ", "' (cycle ") + cycle + ")");
                    }
                    finally { runner.Dispose(); }

                    var files = new List<string>();
                    try
                    {
                        if (Directory.Exists(saveDir))
                        {
                            foreach (var f in Directory.GetFiles(saveDir, targetPattern))
                            {
                                var name = Path.GetFileName(f);
                                var fi = new FileInfo(f);
                                if (name.EndsWith(".part")) continue;
                                if (Regex.IsMatch(name, @"\.f\d+\.")) continue;
                                if (fi.Length <= 100000) continue;
                                if (fi.LastWriteTime < startTime) continue;
                                files.Add(f);
                            }
                        }
                    }
                    catch { }

                    if (files.Count > 0 && code == 0)
                    {
                        log(Loc.S("  -> УСПЕХ! yt-dlp код 0, файл создан (", "  -> SUCCESS! yt-dlp exit code 0, file created (") + Math.Round(new FileInfo(files[0]).Length / 1048576.0, 2) + Loc.S(" МБ).", " MB)."));
                        return true;
                    }

                    bool anyBig = false;
                    try
                    {
                        if (Directory.Exists(saveDir))
                            anyBig = Directory.GetFiles(saveDir, targetPattern).Any(f => new FileInfo(f).Length > 100000 && !f.EndsWith(".part"));
                    }
                    catch { }

                    if (files.Count == 0 && code == 0 && anyBig) { log(Loc.S("  -> Файл уже существует на диске (код 0).", "  -> File already exists on disk (code 0).")); return true; }
                    if (files.Count > 0 || anyBig) { log(Loc.S("  -> ВНИМАНИЕ: yt-dlp код ", "  -> WARNING: yt-dlp code ") + code + Loc.S(", но файл на диске есть.", ", but the file exists on disk.")); return true; }
                    log(Loc.S("  -> Клиент '", "  -> Client '") + client + Loc.S("' не сработал (код ", "' failed (code ") + code + Loc.S("), файла нет.", "), no file."));
                }
                log(Loc.S("  Ни один клиент не сработал в цикле ", "  No client succeeded in cycle ") + cycle + ".");
            }
            return false;
        }
    }
}
