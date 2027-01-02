using System;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace PirateParrot.App
{
    /// <summary>Оформление системной шапки окна (иконка, название, версия) и рамки окна под текущую тему через DWM.</summary>
    public static class WindowChrome
    {
        [DllImport("dwmapi.dll", PreserveSig = true)]
        private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attr, ref int value, int size);

        [DllImport("uxtheme.dll", CharSet = CharSet.Unicode)]
        private static extern int SetWindowTheme(IntPtr hwnd, string appName, string idList);

        /// <summary>Полосы прокрутки под тему: тёмный системный вариант для тёмной темы и «Механикус», обычный для светлой.</summary>
        public static void ThemeScrollbars(Control c, bool dark)
        {
            if (c == null || !c.IsHandleCreated) return;
            try
            {
                SetWindowTheme(c.Handle, dark ? "DarkMode_Explorer" : "Explorer", null);
                c.Invalidate();
            }
            catch { }
        }

        private static int ColorRef(Color c) { return c.R | (c.G << 8) | (c.B << 16); }

        /// <summary>Применяет тёмную/светлую шапку и (на Windows 11) цвет шапки, текста и рамки окна в цвет темы.</summary>
        public static void Apply(Form f)
        {
            if (f == null || f.IsDisposed || !f.IsHandleCreated) return;
            try
            {
                IntPtr h = f.Handle;
                bool crt = CrtTheme.Enabled;
                bool dark = crt || ThemePalette.Dark;
                int v = dark ? 1 : 0;
                if (DwmSetWindowAttribute(h, 20, ref v, sizeof(int)) != 0)      // DWMWA_USE_IMMERSIVE_DARK_MODE
                    DwmSetWindowAttribute(h, 19, ref v, sizeof(int));
                if (crt)
                {
                    int cap = ColorRef(CrtTheme.Bg);
                    DwmSetWindowAttribute(h, 35, ref cap, sizeof(int));          // DWMWA_CAPTION_COLOR
                    int txt = ColorRef(CrtTheme.Text);
                    DwmSetWindowAttribute(h, 36, ref txt, sizeof(int));          // DWMWA_TEXT_COLOR
                    int brd = ColorRef(UiDraw.Mix(CrtTheme.CardBorder, CrtTheme.Accent, 0.5f));
                    DwmSetWindowAttribute(h, 34, ref brd, sizeof(int));          // DWMWA_BORDER_COLOR
                }
                else
                {
                    int reset = unchecked((int)0xFFFFFFFF);                      // DWMWA_COLOR_DEFAULT
                    DwmSetWindowAttribute(h, 35, ref reset, sizeof(int));
                    DwmSetWindowAttribute(h, 36, ref reset, sizeof(int));
                    DwmSetWindowAttribute(h, 34, ref reset, sizeof(int));
                }
            }
            catch { }
        }
    }
}
