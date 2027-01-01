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
            Loc.English = Settings.LoadLanguage();

            try { Environment.SetEnvironmentVariable("DENO_DIR", System.IO.Path.Combine(AppPaths.AppDir, "deno_cache")); } catch { }
            DependencyManager.CleanupTemp();

            MainForm main = null;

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

                    // главное окно собираем под уже показанным сплэшем
                    main = new MainForm();

                    splash.Status = Loc.S("Готово", "Ready");
                    splash.Percent = 100;
                    Application.DoEvents();
                    Thread.Sleep(150);
                    splash.Close();
                }
            }
            catch { }

            if (main == null) main = new MainForm();

            Application.Run(main);
        }
    }
}
