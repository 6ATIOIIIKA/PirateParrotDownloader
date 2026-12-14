using System;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;

namespace PirateParrot.Uninstaller
{
    internal static class Program
    {
        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        private static extern int MessageBoxW(IntPtr hWnd, string text, string caption, uint type);

        private const string UninstallKey = @"Software\Microsoft\Windows\CurrentVersion\Uninstall\PirateParrotDownloader";

        [STAThread]
        private static void Main(string[] args)
        {
            string folder = AppContext.BaseDirectory.TrimEnd(Path.DirectorySeparatorChar);
            bool silent = args != null && Array.Exists(args, a => string.Equals(a, "/S", StringComparison.OrdinalIgnoreCase));

            if (!silent)
            {
                string msg = "Удалить PirateParrotDownloader и ВСЕ его файлы?\n\nПапка:\n" + folder +
                             "\n\nБудут удалены программа, yt-dlp, ffmpeg, deno и все файлы программы.\nПапка установки будет удалена полностью.";
                int r = MessageBoxW(IntPtr.Zero, msg, "Удаление PirateParrotDownloader", 0x4u | 0x30u | 0x00040000u);
                if (r != 6) return;
            }

            // Ярлык на рабочем столе
            try
            {
                var lnk = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), "PirateParrotDownloader.lnk");
                if (File.Exists(lnk)) File.Delete(lnk);
            }
            catch { }

            // Ярлык в меню «Пуск»
            try
            {
                var startDir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                    @"Microsoft\Windows\Start Menu\Programs\PirateParrotDownloader");
                if (Directory.Exists(startDir)) Directory.Delete(startDir, true);
            }
            catch { }

            // Запись в «Установка и удаление программ» (HKLM и HKCU)
            foreach (var hive in new[] { "HKLM", "HKCU" })
            {
                try
                {
                    var psi = new ProcessStartInfo
                    {
                        FileName = "reg.exe",
                        Arguments = "delete \"" + hive + "\\" + UninstallKey + "\" /f",
                        CreateNoWindow = true,
                        UseShellExecute = false
                    };
                    var p = Process.Start(psi);
                    if (p != null) p.WaitForExit(5000);
                }
                catch { }
            }

            // Полное удаление папки: ждём выхода процесса и стираем папку + этот bat
            try
            {
                string bat = Path.Combine(Path.GetTempPath(), "pp_uninstall_" + Guid.NewGuid().ToString("N") + ".bat");
                var sb = new StringBuilder();
                sb.AppendLine("@echo off");
                sb.AppendLine("ping -n 3 127.0.0.1 >nul");
                sb.AppendLine("rmdir /s /q \"" + folder + "\"");
                sb.AppendLine("del \"%~f0\"");
                File.WriteAllText(bat, sb.ToString());

                var psi = new ProcessStartInfo
                {
                    FileName = "cmd.exe",
                    Arguments = "/c \"" + bat + "\"",
                    WindowStyle = ProcessWindowStyle.Hidden,
                    CreateNoWindow = true,
                    UseShellExecute = false
                };
                Process.Start(psi);
            }
            catch { }
        }
    }
}
