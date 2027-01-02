using System;
using System.IO;

namespace PirateParrot.App
{
    public static class AppPaths
    {
        public static string AppDir { get { return AppContext.BaseDirectory; } }
        public static string YtDlp { get { return Path.Combine(AppDir, "yt-dlp.exe"); } }
        public static string SavePathFile { get { return Path.Combine(AppDir, "save_path.txt"); } }
        public static string ThemeFile { get { return Path.Combine(AppDir, "PirateParrotDownloader.theme"); } }
        public static string CrtFile { get { return Path.Combine(AppDir, "crt_theme.txt"); } }
        public static string TimeModeFile { get { return Path.Combine(AppDir, "time_mode.txt"); } }
        public static string UpdateCheckFile { get { return Path.Combine(AppDir, "check_updates.txt"); } }
        public static string ProgramUpdateFile { get { return Path.Combine(AppDir, "program_autoupdate.txt"); } }
        public static string LanguageFile { get { return Path.Combine(AppDir, "lang.txt"); } }
        public static string UpdatePendingFile { get { return Path.Combine(AppDir, "update_pending.txt"); } }
        public static string UpdateResultFile { get { return Path.Combine(AppDir, "update_result.txt"); } }
    }
}
