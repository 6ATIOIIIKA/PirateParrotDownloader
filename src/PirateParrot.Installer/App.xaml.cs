using System;
using System.Windows;

namespace PirateParrot.Installer
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            bool silent = false;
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
                }
            }

            if (silent)
            {
                if (string.IsNullOrEmpty(target)) target = @"C:\Program Files (x86)\PirateParrotDownloader";
                try { InstallerEngine.InstallTo(target, null); } catch { }
                Shutdown(0);
                return;
            }

            var w = new MainWindow();
            w.Show();
        }
    }
}
