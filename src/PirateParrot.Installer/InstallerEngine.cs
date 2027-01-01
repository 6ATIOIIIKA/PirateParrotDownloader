using System;
using System.Diagnostics;
using System.IO;
using System.IO.Compression;
using System.Reflection;

namespace PirateParrot.Installer
{
    /// <summary>Реальная установка: распаковка вшитых файлов, ярлыки, запись в систему, права на папку.</summary>
    public static class InstallerEngine
    {
        public const string AppExeName = "PirateParrotDownloader.exe";
        private const string UninstallKey = @"HKCU\Software\Microsoft\Windows\CurrentVersion\Uninstall\PirateParrotDownloader";
        public static string Version
        {
            get
            {
                try
                {
                    var v = System.Reflection.Assembly.GetExecutingAssembly().GetName().Version;
                    if (v != null) return v.Major + "." + v.Minor + "." + Math.Max(v.Build, 0);
                }
                catch { }
                return "0.0.0";
            }
        }

        public static void InstallTo(string target, Action<int, string> report, bool createDesktop = true, bool createStartMenu = true)
        {
            if (string.IsNullOrWhiteSpace(target)) throw new ArgumentException("Пустая папка установки");
            target = Path.GetFullPath(target);
            Directory.CreateDirectory(target);

            report?.Invoke(2, "Распаковка файлов…");
            ExtractPayload(target, report);

            string exe = Path.Combine(target, AppExeName);
            report?.Invoke(82, "Создание ярлыков…");
            if (createDesktop) CreateShortcutDesktop(exe, target);
            if (createStartMenu) CreateShortcutStartMenu(exe, target);

            report?.Invoke(90, "Запись в систему…");
            WriteUninstallRegistry(target, exe);

            report?.Invoke(95, "Права на папку…");
            GrantFolderAccess(target);

            report?.Invoke(100, "Готово");
        }

        private static void ExtractPayload(string target, Action<int, string> report)
        {
            var asm = Assembly.GetExecutingAssembly();
            using (var s = asm.GetManifestResourceStream("payload.zip"))
            {
                if (s == null) return;
                using (var zip = new ZipArchive(s, ZipArchiveMode.Read))
                {
                    int total = zip.Entries.Count;
                    int i = 0;
                    foreach (var e in zip.Entries)
                    {
                        i++;
                        if (string.IsNullOrEmpty(e.Name)) continue;
                        string dest = Path.Combine(target, e.FullName.Replace('/', Path.DirectorySeparatorChar));
                        Directory.CreateDirectory(Path.GetDirectoryName(dest));
                        for (int attempt = 0; ; attempt++)
                        {
                            try { e.ExtractToFile(dest, true); break; }
                            catch (IOException) when (attempt < 12)
                            {
                                // файл может быть ещё занят закрывающимся приложением — ждём и пробуем ещё раз
                                System.Threading.Thread.Sleep(500);
                            }
                        }
                        int pct = 5 + (int)(75.0 * i / Math.Max(1, total));
                        report?.Invoke(pct, "Распаковка: " + e.Name);
                    }
                }
            }
        }

        private static void CreateShortcutDesktop(string exePath, string workDir)
        {
            try
            {
                string lnk = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), "PirateParrotDownloader.lnk");
                CreateLnk(lnk, exePath, workDir);
            }
            catch { }
        }

        private static void CreateShortcutStartMenu(string exePath, string workDir)
        {
            try
            {
                string dir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), @"Microsoft\Windows\Start Menu\Programs\PirateParrotDownloader");
                Directory.CreateDirectory(dir);
                CreateLnk(Path.Combine(dir, "PirateParrotDownloader.lnk"), exePath, workDir);
            }
            catch { }
        }

        private static void CreateLnk(string lnk, string targetPath, string workDir)
        {
            try
            {
                Type t = Type.GetTypeFromProgID("WScript.Shell");
                if (t == null) return;
                dynamic shell = Activator.CreateInstance(t);
                dynamic sc = shell.CreateShortcut(lnk);
                sc.TargetPath = targetPath;
                sc.WorkingDirectory = workDir;
                sc.IconLocation = targetPath + ",0";
                sc.Description = "PirateParrotDownloader";
                sc.Save();
            }
            catch { }
        }

        private static void WriteUninstallRegistry(string target, string exePath)
        {
            const string sub = @"Software\Microsoft\Windows\CurrentVersion\Uninstall\PirateParrotDownloader";
            Microsoft.Win32.RegistryKey root = null;
            try { root = Microsoft.Win32.Registry.LocalMachine.CreateSubKey(sub); } catch { }
            if (root == null)
            {
                try { root = Microsoft.Win32.Registry.CurrentUser.CreateSubKey(sub); } catch { }
            }
            if (root == null) return;
            using (root)
            {
                root.SetValue("DisplayName", "PirateParrotDownloader", Microsoft.Win32.RegistryValueKind.String);
                root.SetValue("DisplayVersion", Version, Microsoft.Win32.RegistryValueKind.String);
                root.SetValue("Publisher", "6ATIOIIIKA", Microsoft.Win32.RegistryValueKind.String);
                root.SetValue("InstallLocation", target, Microsoft.Win32.RegistryValueKind.String);
                root.SetValue("DisplayIcon", exePath, Microsoft.Win32.RegistryValueKind.String);
                root.SetValue("UninstallString", "\"" + Path.Combine(target, "Uninstall.exe") + "\"", Microsoft.Win32.RegistryValueKind.String);
                root.SetValue("NoModify", 1, Microsoft.Win32.RegistryValueKind.DWord);
                root.SetValue("NoRepair", 1, Microsoft.Win32.RegistryValueKind.DWord);
            }
        }

        private static void GrantFolderAccess(string target)
        {
            try
            {
                string user = Environment.UserDomainName + "\\" + Environment.UserName;
                var psi = new ProcessStartInfo
                {
                    FileName = "icacls.exe",
                    Arguments = "\"" + target + "\" /grant \"" + user + ":(OI)(CI)M\" /T /Q",
                    CreateNoWindow = true,
                    UseShellExecute = false
                };
                var p = Process.Start(psi);
                if (p != null) p.WaitForExit(8000);
            }
            catch { }
        }
    }
}
