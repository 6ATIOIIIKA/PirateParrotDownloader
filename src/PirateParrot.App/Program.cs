using System;
using System.Threading;
using System.Windows.Forms;

namespace PirateParrot.App
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            try { Environment.SetEnvironmentVariable("DENO_DIR", System.IO.Path.Combine(AppPaths.AppDir, "deno_cache")); } catch { }

            var main = new MainForm();

            try
            {
                using (var splash = new SplashForm())
                {
                    var dep = new DependencyManager();
                    dep.OnStatus = delegate (string s) { splash.Status = s; Application.DoEvents(); };

                    splash.Show();
                    Application.DoEvents();
                    splash.Percent = 3;
                    Application.DoEvents();

                    dep.EnsureAll(delegate (int p) { splash.Percent = p; Application.DoEvents(); });

                    splash.Status = "Готово";
                    splash.Percent = 100;
                    Application.DoEvents();
                    Thread.Sleep(250);
                    splash.Close();
                }
            }
            catch { }

            Application.Run(main);
        }
    }
}
