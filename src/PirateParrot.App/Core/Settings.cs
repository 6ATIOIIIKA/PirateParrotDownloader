using System.IO;

namespace PirateParrot.App
{
    public static class Settings
    {
        public static string LoadSavePath()
        {
            try
            {
                if (File.Exists(AppPaths.SavePathFile))
                {
                    var p = File.ReadAllText(AppPaths.SavePathFile).Trim();
                    if (!string.IsNullOrWhiteSpace(p) && Directory.Exists(p)) return p;
                }
            }
            catch { }
            return null;
        }

        public static void SaveSavePath(string path)
        {
            try
            {
                if (!string.IsNullOrWhiteSpace(path)) File.WriteAllText(AppPaths.SavePathFile, path.Trim());
            }
            catch { }
        }

        public static bool LoadLanguage()
        {
            try
            {
                if (File.Exists(AppPaths.LanguageFile)) return File.ReadAllText(AppPaths.LanguageFile).Trim() == "en";
            }
            catch { }
            return false; // по умолчанию — русский
        }

        public static void SaveLanguage(bool english)
        {
            try { File.WriteAllText(AppPaths.LanguageFile, english ? "en" : "ru"); } catch { }
        }

        public static bool LoadTheme()
        {
            try
            {
                if (File.Exists(AppPaths.ThemeFile)) return File.ReadAllText(AppPaths.ThemeFile).Trim() == "1";
            }
            catch { }
            return true; // тема по умолчанию — тёмная
        }

        public static void SaveTheme(bool dark)
        {
            try { File.WriteAllText(AppPaths.ThemeFile, dark ? "1" : "0"); } catch { }
        }

        public static int LoadTimeMode()
        {
            try
            {
                if (File.Exists(AppPaths.TimeModeFile))
                {
                    var t = File.ReadAllText(AppPaths.TimeModeFile).Trim();
                    if (t == "2") return 2;
                }
            }
            catch { }
            return 1;
        }

        public static void SaveTimeMode(int mode)
        {
            try { File.WriteAllText(AppPaths.TimeModeFile, mode == 2 ? "2" : "1"); } catch { }
        }

        public static bool LoadCheckUpdates()
        {
            try
            {
                if (File.Exists(AppPaths.UpdateCheckFile)) return File.ReadAllText(AppPaths.UpdateCheckFile).Trim() != "0";
            }
            catch { }
            return true; // по умолчанию — проверять обновления при запуске
        }

        public static void SaveCheckUpdates(bool on)
        {
            try { File.WriteAllText(AppPaths.UpdateCheckFile, on ? "1" : "0"); } catch { }
        }

        public static bool LoadProgramAutoupdate()
        {
            try
            {
                if (File.Exists(AppPaths.ProgramUpdateFile)) return File.ReadAllText(AppPaths.ProgramUpdateFile).Trim() != "0";
            }
            catch { }
            return true; // по умолчанию — проверять обновления программы при запуске
        }

        public static void SaveProgramAutoupdate(bool on)
        {
            try { File.WriteAllText(AppPaths.ProgramUpdateFile, on ? "1" : "0"); } catch { }
        }
    }
}
