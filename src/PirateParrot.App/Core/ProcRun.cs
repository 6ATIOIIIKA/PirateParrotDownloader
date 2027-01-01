using System;
using System.Diagnostics;
using System.Text;
using System.Threading;
using System.Windows.Forms;

namespace PirateParrot.App
{
    /// <summary>Запуск внешнего процесса с построчным чтением вывода, детектом зависания и отменой.</summary>
    public class ProcRun
    {
        private readonly Process proc;
        private DateTime lastActivity = DateTime.Now;

        public ProcRun(string fileName, string arguments)
        {
            proc = new Process();
            proc.StartInfo = new ProcessStartInfo
            {
                FileName = fileName,
                Arguments = arguments,
                UseShellExecute = false,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                CreateNoWindow = true,
                StandardOutputEncoding = Encoding.UTF8,
                StandardErrorEncoding = Encoding.UTF8
            };
        }

        public int Run(Action<string> onLine, Func<bool> cancel, int stallSec = 0, Action<string> onStatus = null, string statusText = "")
        {
            proc.OutputDataReceived += delegate (object s, DataReceivedEventArgs e)
            {
                if (e.Data == null) return;
                lastActivity = DateTime.Now;
                if (onLine != null) onLine(e.Data);
            };
            proc.ErrorDataReceived += delegate (object s, DataReceivedEventArgs e)
            {
                if (e.Data == null) return;
                lastActivity = DateTime.Now;
                if (onLine != null) onLine(e.Data);
            };

            proc.Start();
            try { proc.PriorityClass = ProcessPriorityClass.BelowNormal; } catch { }
            proc.BeginOutputReadLine();
            proc.BeginErrorReadLine();

            var start = DateTime.Now;
            while (!proc.HasExited)
            {
                if (cancel != null && cancel())
                {
                    try { proc.Kill(); } catch { }
                    return -2;
                }
                if (stallSec > 0 && (DateTime.Now - lastActivity).TotalSeconds > stallSec)
                {
                    try { proc.Kill(); } catch { }
                    return -3;
                }
                if (onStatus != null && !string.IsNullOrEmpty(statusText))
                    onStatus(statusText + " — " + (int)(DateTime.Now - start).TotalSeconds + Loc.S(" с", " s"));
                Application.DoEvents();
                Thread.Sleep(50);
            }
            proc.WaitForExit();
            try { return proc.ExitCode; } catch { return -1; }
        }

        public void Kill() { try { if (!proc.HasExited) proc.Kill(); } catch { } }
        public void Dispose() { try { proc.Dispose(); } catch { } }
    }
}
