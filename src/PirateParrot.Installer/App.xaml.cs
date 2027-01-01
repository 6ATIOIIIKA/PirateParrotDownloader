using System;
using System.Collections.Generic;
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

            var args = NormalizeArgs(e.Args);
            bool silent = false, waitApp = false, restart = false;
            string target = null;
            for (int i = 0; i < args.Count; i++)
            {
                if (string.Equals(args[i], "/S", StringComparison.OrdinalIgnoreCase))
                {
                    silent = true;
                    if (i + 1 < args.Count) target = args[i + 1].Trim('"');
                }
                else if (string.Equals(args[i], "/W", StringComparison.OrdinalIgnoreCase)) waitApp = true;
                else if (string.Equals(args[i], "/R", StringComparison.OrdinalIgnoreCase)) restart = true;
            }

            if (silent)
            {
                if (string.IsNullOrEmpty(target)) target = @"C:\Program Files (x86)\PirateParrotDownloader";
                target = target.TrimEnd('\\');
                if (target.Length == 2 && target[1] == ':') target += "\\";
                if (waitApp) WaitForAppExit(60000);

                bool ok = false;
                string err = null;
                try { InstallerEngine.InstallTo(target, null); ok = true; }
                catch (Exception ex) { err = ex.Message; }

                // Результат установки: его прочитает программа при следующем старте и напишет в лог (зелёным/красным).
                try
                {
                    Directory.CreateDirectory(target);
                    string msg = ok ? "ok" : "fail|" + (err ?? "unknown error").Replace("\r", " ").Replace("\n", " ").Replace("|", "/");
                    File.WriteAllText(Path.Combine(target, "update_result.txt"), msg);
                }
                catch { }

                if (restart)
                {
                    string exe = Path.Combine(target, InstallerEngine.AppExeName);
                    if (File.Exists(exe))
                    {
                        try { ShellExecuteAsUser(exe, target); } catch { }
                    }
                }
                Shutdown(0);
                return;
            }

            var w = new MainWindow();
            w.Show();
        }

        // Совместимость со старым апдейтером (до 0.0.77): путь приходил с хвостовым '\' внутри кавычек,
        // кавычка экранировалась и "/W /R" склеивались с путём в один аргумент вида: C:\dir\App" /W /R.
        // Разбираем такой хвост обратно на путь и флаги.
        private static List<string> NormalizeArgs(string[] raw)
        {
            var list = new List<string>();
            if (raw == null) return list;
            foreach (var a in raw)
            {
                int q = a.IndexOf('"');
                bool legacy = q > 0 &&
                    (a.IndexOf("/W", q, StringComparison.OrdinalIgnoreCase) >= 0 ||
                     a.IndexOf("/R", q, StringComparison.OrdinalIgnoreCase) >= 0);
                if (legacy)
                {
                    list.Add(a.Substring(0, q).TrimEnd('\\'));
                    string tail = a.Substring(q + 1);
                    foreach (var tk in tail.Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries)) list.Add(tk);
                }
                else list.Add(a);
            }
            return list;
        }

        private static void ShellExecuteAsUser(string exePath, string workDir)
        {
            // Установщик запущен с правами администратора; через оболочку программа стартует с обычными правами пользователя.
            try
            {
                Type t = Type.GetTypeFromProgID("Shell.Application");
                if (t != null)
                {
                    dynamic shell = Activator.CreateInstance(t);
                    shell.ShellExecute(exePath, "", workDir, "open", 1);
                    return;
                }
            }
            catch { }
            Process.Start(new ProcessStartInfo(exePath) { WorkingDirectory = workDir });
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
