using System;
using System.Reflection;

namespace PirateParrot.App
{
    public static class AppInfo
    {
        public static string Version
        {
            get
            {
                try
                {
                    var v = Assembly.GetExecutingAssembly().GetName().Version;
                    if (v != null) return v.Major + "." + v.Minor + "." + Math.Max(v.Build, 0);
                }
                catch { }
                return "0.0.0";
            }
        }
    }
}
