using System;
using System.Drawing;
using System.IO;
using System.Reflection;

namespace PirateParrot.App
{
    /// <summary>Доступ к встроенным ресурсам (картинки/иконки), вшитым в exe.</summary>
    public static class Res
    {
        private static Stream Get(string name)
        {
            try { return Assembly.GetExecutingAssembly().GetManifestResourceStream("PirateParrot.App.Assets." + name); }
            catch { return null; }
        }

        public static Image Image(string name)
        {
            try
            {
                using (var s = Get(name))
                {
                    if (s == null) return null;
                    using (var tmp = System.Drawing.Image.FromStream(s))
                        return new Bitmap(tmp);
                }
            }
            catch { return null; }
        }

        public static Icon Icon(string name)
        {
            try
            {
                using (var s = Get(name))
                {
                    if (s == null) return null;
                    return new Icon(s);
                }
            }
            catch { return null; }
        }
    }
}
