using System;
using System.Diagnostics;
using System.IO;
using System.Windows;

namespace PirateParrot.Installer
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            bool silent = false, waitApp = false, restart = false;
            string target = null;
            if (e.Args != null)
            {
                for (int i = 0; i < e.Args.Length; i++)
                {
                    if (string.Equals(e.Args[i], "/S", StringComparison.OrdinalIgnoreCase))
                    {
                        silent = true;
                        if (i + 1 < e.Args.Length) target = e.Args[i + 1];
                    }
                    else if (string.Equals(e.Args[i], "/W", StringComparison.OrdinalIgnoreCase)) waitApp = true;
                    else if (string.Equals(e.Args[i], "/R", StringComparison.OrdinalIgnoreCase)) restart = true;
                }
            }

            if (silent)
            {
                if (string.IsNullOrEmpty(target)) target = @"C:\Program Files (x86)\PirateParrotDownloader";
                if (waitApp) WaitForAppExit(30000);
                try { InstallerEngine.InstallTo(target, null); } catch { }
                if (restart)
                {
                    try
                    {
                        Process.Start(new ProcessStartInfo(Path.Combine(target, InstallerEngine.AppExeName)) { WorkingDirectory = target });
                    }
                    catch { }
                }
                Shutdown(0);
                return;
            }

            var w = new MainWindow();
            w.Show();
        }

        private static void WaitForAppExit(int timeoutMs)
        {
            try
            {
                var sw = Stopwatch.StartNew();
                while (sw.ElapsedMilliseconds < timeoutMs)
                {
                    var procs = Process.GetProcessesByName("PirateParrotDownloader");
                    bool any = procs.Length > 0;
                    foreach (var p in procs) { try { p.Dispose(); } catch { } }
                    if (!any) return;
                    System.Threading.Thread.Sleep(250);
                }
            }
            catch { }
        }
    }
}
