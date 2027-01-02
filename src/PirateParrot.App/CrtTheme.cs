using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Text;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;

namespace PirateParrot.App
{
    public enum CrtStatusState { Ready, Downloading, Processing, Merging, Done, Paused, Error }

    /// <summary>CRT («кинескоп») тема: пресеты фосфорных схем, производные оттенки, персист настроек.</summary>
    public static class CrtTheme
    {
        public static bool Enabled;
        public static int Scheme;                                   // 0..7 — пресеты, 8 — свой цвет
        public static Color Custom = Color.FromArgb(0x3B, 0xFF, 0x74);
        public static int SweepMs = 8974;
        public static int SweepTravelMs = 6048;
        public static int Bloom = 10;
        public static int SweepOpacity = 5;
        public static int SweepGlow = 10;
        public static int Jitter = 20;
        public static int JitterMs = 1800;
        public static int Flicker = 30;
        public static bool SweepTravelOn = true;                    // галка «Проход полосы»
        public static bool SweepCycleOn = true;                     // галка «Цикл полосы»
        public static bool SweepOpOn = true;                        // галка «Полоса: прозрачность»
        public static bool SweepGlowOn = true;                      // галка «Полоса: свечение»
        public static bool BloomOn = true;                          // галка «Свечение текста»
        public static bool JitterOn = true;                         // галка «Подергивание надписей»
        public static bool JitterPeriodOn = true;                   // галка «Период подёргивания»
        public static bool FlickerOn = true;                        // галка «Мерцание окна»
        public static bool Scanlines = true;                        // галка «Скан-линии и виньетка» (без неё окно ярче и сочнее)
        public static bool StatusAnim = true;
        public static bool Manual;
        public static bool AltCards;
        public static bool VividColors;
        public static int Brightness = 54;                          // 0..100, 50 — базовый уровень яркости
        public static int Contrast = 52;                            // 0..100, 50 — базовый уровень контраста
        public static bool TextCustom;                              // галка «Размеры и шрифты текста»
        public static int SizeTitle = 100;                          // % размера заголовков
        public static int SizeText = 100;                           // % размера основного текста
        public static int SizeHint = 100;                           // % размера подсказок
        public static int SizeLog = 100;                            // % размера текста терминала
        public static int SizeMode = 100;                           // % размера пунктов режима (100 = базовый кегль)
        public static string FontTitle = "";                        // семейство заголовков ("" — моно темы)
        public static string FontHint = "";                         // семейство подсказок
        public static string FontLog = "";                          // семейство терминала
        public static string FontMode = "";                         // семейство пунктов режима
        public static Color OvAccent = Color.Empty, OvBg = Color.Empty, OvText = Color.Empty, OvBorder = Color.Empty;

        public static readonly Color[] Presets =
        {
            Color.FromArgb(0x00, 0xFF, 0x41),   // Phosphor Green (P1)
            Color.FromArgb(0xFF, 0xB0, 0x00),   // Amber (P3)
            Color.FromArgb(0x00, 0xE5, 0xFF),   // Cyan
            Color.FromArgb(0xEA, 0xF6, 0xFF),   // Ice / White
            Color.FromArgb(0xFF, 0x00, 0xC8),   // Magenta
            Color.FromArgb(0x2F, 0x7B, 0xFF),   // Blue
            Color.FromArgb(0xFF, 0x2A, 0x2A),   // Red
            Color.FromArgb(0xC8, 0xC8, 0xC8),   // Mono Gray
            Color.FromArgb(0xFF, 0x2A, 0x2A)    // Reference red terminal
        };

        /// <summary>Ненасыщенный (прежний) набор тех же схем.</summary>
        public static readonly Color[] PresetsSoft =
        {
            Color.FromArgb(0x3B, 0xFF, 0x74),   // Phosphor Green
            Color.FromArgb(0xFF, 0xB0, 0x1F),   // Amber
            Color.FromArgb(0x2E, 0xE8, 0xFF),   // Cyan
            Color.FromArgb(0xD6, 0xEE, 0xFF),   // Ice / White
            Color.FromArgb(0xFF, 0x4F, 0xD8),   // Magenta
            Color.FromArgb(0x4F, 0x8B, 0xFF),   // Blue
            Color.FromArgb(0xFF, 0x45, 0x45),   // Red
            Color.FromArgb(0xC8, 0xC8, 0xC8),   // Mono Gray
            Color.FromArgb(0xFF, 0x2A, 0x2A)    // Reference red terminal
        };

        /// <summary>Схема-референс «Красный терминал»: точные цвета внешнего оформления-образца.</summary>
        public const int RefScheme = 8;

        public static Color Bg, Card, CardBorder, Text, Muted, InputBg, LogBg,
            Accent, AccentHover, AccentPressed, AccentText, Glow, Error, Warning, Success, Line;

        public static Color BaseColor
        {
            get
            {
                Color[] arr = VividColors ? Presets : PresetsSoft;
                if (Scheme >= 0 && Scheme < arr.Length) return arr[Scheme];
                return Custom.IsEmpty ? arr[0] : Custom;
            }
        }

        public static void Rebuild()
        {
            Color p = BaseColor;
            Bg = UiDraw.Mix(p, Color.Black, 0.93f);
            Card = UiDraw.Mix(p, Color.Black, 0.87f);
            InputBg = UiDraw.Mix(p, Color.Black, 0.82f);
            LogBg = UiDraw.Mix(p, Color.Black, 0.955f);
            CardBorder = UiDraw.Mix(p, Color.Black, 0.60f);
            Text = UiDraw.Mix(p, Color.White, 0.30f);
            Muted = UiDraw.Mix(p, Color.Black, 0.18f);
            Accent = p;
            AccentHover = UiDraw.Lighten(p, 0.30f);
            AccentPressed = UiDraw.Darken(p, 0.30f);
            AccentText = UiDraw.Mix(p, Color.Black, 0.94f);
            Glow = p;
            Line = UiDraw.Mix(p, Color.Black, 0.45f);
            Error = Color.FromArgb(0xFF, 0x55, 0x55);
            Warning = Color.FromArgb(0xFF, 0xC2, 0x4D);
            Success = Color.FromArgb(0x5A, 0xFF, 0x9B);

            if (Scheme == RefScheme)
            {
                Bg = Color.FromArgb(0x05, 0x05, 0x05);
                Card = Color.FromArgb(0x0D, 0x0B, 0x0B);
                InputBg = Color.FromArgb(0x12, 0x0E, 0x0E);
                LogBg = Color.FromArgb(0x08, 0x04, 0x04);
                CardBorder = Color.FromArgb(0x3A, 0x0A, 0x0A);
                Text = Color.FromArgb(0xD6, 0xD6, 0xD6);
                Muted = Color.FromArgb(0x88, 0x88, 0x88);
                Accent = Color.FromArgb(0xFF, 0x2A, 0x2A);
                AccentHover = Color.FromArgb(0xFF, 0x55, 0x55);
                AccentPressed = Color.FromArgb(0x7A, 0x0D, 0x0D);
                AccentText = Color.White;
                Glow = Color.FromArgb(0x00, 0xE5, 0xFF);
                Line = Color.FromArgb(0x7A, 0x0D, 0x0D);
                Error = Color.FromArgb(0xFF, 0x2A, 0x2A);
                Warning = Color.FromArgb(0xFF, 0xB0, 0x00);
                Success = Color.FromArgb(0x00, 0xE5, 0xFF);
            }

            if (Manual)
            {
                if (!OvAccent.IsEmpty)
                {
                    Accent = OvAccent;
                    AccentHover = UiDraw.Lighten(OvAccent, 0.30f);
                    AccentPressed = UiDraw.Darken(OvAccent, 0.30f);
                    Glow = OvAccent;
                    AccentText = UiDraw.Mix(OvAccent, Color.Black, 0.94f);
                }
                if (!OvBg.IsEmpty)
                {
                    Bg = OvBg;
                    Card = UiDraw.Lighten(OvBg, 0.06f);
                    InputBg = UiDraw.Lighten(OvBg, 0.04f);
                    LogBg = UiDraw.Darken(OvBg, 0.40f);
                }
                if (!OvText.IsEmpty)
                {
                    Text = OvText;
                    Muted = UiDraw.Mix(OvText, Bg, 0.45f);
                }
                if (!OvBorder.IsEmpty)
                {
                    CardBorder = OvBorder;
                    Line = OvBorder;
                }
            }

            ApplyTone();
        }

        private static byte Clamp8(double v)
        {
            return (byte)(v < 0 ? 0 : (v > 255 ? 255 : (int)Math.Round(v)));
        }

        /// <summary>Яркость и контраст: сдвиг и растяжение оттенков относительно середины шкалы.</summary>
        private static Color Tone(Color c)
        {
            float b = (Brightness - 50) / 50f;
            float k = 1f + (Contrast - 50) / 50f * 0.7f;
            double add = b * 70.0;
            return Color.FromArgb(c.A,
                Clamp8((c.R - 128) * k + 128 + add),
                Clamp8((c.G - 128) * k + 128 + add),
                Clamp8((c.B - 128) * k + 128 + add));
        }

        private static void ApplyTone()
        {
            Bg = Tone(Bg); Card = Tone(Card); CardBorder = Tone(CardBorder);
            Text = Tone(Text); Muted = Tone(Muted); InputBg = Tone(InputBg); LogBg = Tone(LogBg);
            Accent = Tone(Accent); AccentHover = Tone(AccentHover); AccentPressed = Tone(AccentPressed);
            AccentText = Tone(AccentText); Glow = Tone(Glow);
            Error = Tone(Error); Warning = Tone(Warning); Success = Tone(Success); Line = Tone(Line);
        }

        // ---------- шрифты ----------

        private static PrivateFontCollection embeddedFonts;
        private static string[] embeddedFamilyNames;

        /// <summary>Подгружает шрифты, вшитые в сборку (готические и т.п.), из манифест-ресурсов.</summary>
        private static void EnsureEmbeddedFonts()
        {
            if (embeddedFonts != null) return;
            embeddedFonts = new PrivateFontCollection();
            try
            {
                var asm = typeof(CrtTheme).Assembly;
                foreach (var n in asm.GetManifestResourceNames())
                {
                    if (!n.EndsWith(".ttf", StringComparison.OrdinalIgnoreCase)) continue;
                    try
                    {
                        using (var st = asm.GetManifestResourceStream(n))
                        {
                            if (st == null) continue;
                            byte[] buf = new byte[st.Length];
                            int off = 0, r;
                            while (off < buf.Length && (r = st.Read(buf, off, buf.Length - off)) > 0) off += r;
                            if (off == 0) continue;
                            IntPtr p = Marshal.AllocCoTaskMem(off);
                            Marshal.Copy(buf, 0, p, off);
                            embeddedFonts.AddMemoryFont(p, off);
                            Marshal.FreeCoTaskMem(p);
                        }
                    }
                    catch { }
                }
            }
            catch { }
            try
            {
                var names = new List<string>();
                foreach (var fam in embeddedFonts.Families) names.Add(fam.Name);
                embeddedFamilyNames = names.ToArray();
            }
            catch { embeddedFamilyNames = new string[0]; }
        }

        /// <summary>Семейства шрифтов, вшитых в программу.</summary>
        public static string[] EmbeddedFamilies
        {
            get { EnsureEmbeddedFonts(); return embeddedFamilyNames ?? new string[0]; }
        }

        private static FontFamily ResolveFamily(string family)
        {
            if (string.IsNullOrEmpty(family)) return null;
            EnsureEmbeddedFonts();
            try
            {
                foreach (var fam in embeddedFonts.Families)
                    if (string.Equals(fam.Name, family, StringComparison.OrdinalIgnoreCase)) return fam;
            }
            catch { }
            return null;
        }

        /// <summary>Шрифт по имени семейства: сначала ищет вшитые шрифты, потом системные.</summary>
        private static Font MakeFont(string family, float size, FontStyle style)
        {
            try
            {
                var ff = ResolveFamily(family);
                if (ff != null)
                {
                    FontStyle st = style;
                    if (!ff.IsStyleAvailable(st)) st = FontStyle.Regular;
                    return new Font(ff, size, st);
                }
                return new Font(family, size, style);
            }
            catch
            {
                try { return new Font(MonoFamily, size, style); }
                catch { return new Font(FontFamily.GenericMonospace, size, style); }
            }
        }

        private static string monoFamily;

        public static string MonoFamily
        {
            get { if (monoFamily == null) monoFamily = PickMono(); return monoFamily; }
        }

        private static string PickMono()
        {
            string[] prefer = { "IBM Plex Mono", "JetBrains Mono", "Consolas", "Courier New" };
            try
            {
                var installed = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                foreach (var fam in FontFamily.Families) installed.Add(fam.Name);
                foreach (var n in prefer) if (installed.Contains(n)) return n;
            }
            catch { }
            return FontFamily.GenericMonospace.Name;
        }

        public static Font UiFont(float size, FontStyle style)
        {
            try { return new Font(MonoFamily, size, style); }
            catch { return new Font(FontFamily.GenericMonospace, size, style); }
        }

        /// <summary>Тип надписи: от него зависят размер и семейство шрифта.</summary>
        public enum TextKind { Body, Title, Hint, Log, Mode }

        private static TextKind KindOf(Control c, Font baseF)
        {
            if (c is CrtLogBox) return TextKind.Log;
            if (baseF != null && baseF.Size >= 12f) return TextKind.Title;
            if (baseF != null && baseF.Size <= 8.6f) return TextKind.Hint;
            return TextKind.Body;
        }

        /// <summary>Процент размера текста для типа надписи (100 — как задумано).</summary>
        public static float SizePercent(TextKind k)
        {
            if (!TextCustom) return 100f;
            switch (k)
            {
                case TextKind.Title: return SizeTitle;
                case TextKind.Hint: return SizeHint;
                case TextKind.Log: return SizeLog;
                case TextKind.Mode: return SizeMode;
                default: return SizeText;
            }
        }

        /// <summary>Выбранное семейство для типа надписи (пусто — моно по умолчанию).</summary>
        public static string FamilyFor(TextKind k)
        {
            if (!TextCustom) return "";
            switch (k)
            {
                case TextKind.Title: return FontTitle ?? "";
                case TextKind.Hint: return FontHint ?? "";
                case TextKind.Log: return FontLog ?? "";
                case TextKind.Mode: return FontMode ?? "";
                default: return "";
            }
        }

        /// <summary>Процент с учётом метки контрола: "mode" — пункты режима (100 = базовый кегль; прежние 110% убраны, чтобы 4-й пункт не залезал под кнопку настроек), "hint140" — подсказки блоков (100 = 140% базового кегля). Шкала подсказок режим не трогает.</summary>
        private static float EffectivePercent(Control c, TextKind k)
        {
            if (!TextCustom) return 100f;
            string tag = c != null ? c.Tag as string : null;
            if (tag == "mode") return SizeMode;
            if (tag == "hint140") return SizeHint * 1.4f;
            return SizePercent(k);
        }

        private static string FamilyForControl(Control c, TextKind k)
        {
            if (!TextCustom) return "";
            string tag = c != null ? c.Tag as string : null;
            if (tag == "mode") return FontMode ?? "";
            if (tag == "hint140") return FontHint ?? "";
            return FamilyFor(k);
        }

        /// <summary>Шрифт заголовков карточек (с учётом выбранного семейства и размера).</summary>
        public static Font TitleFont(float baseSize, FontStyle style)
        {
            string fam = FamilyFor(TextKind.Title);
            if (string.IsNullOrEmpty(fam)) fam = MonoFamily;
            float sz = Math.Max(5f, baseSize * (SizePercent(TextKind.Title) / 100f));
            try { return MakeFont(fam, sz, style); }
            catch { return UiFont(sz, style); }
        }

        /// <summary>Шрифт терминала (лог).</summary>
        public static Font LogFont(float baseSize)
        {
            string fam = FamilyFor(TextKind.Log);
            if (string.IsNullOrEmpty(fam)) fam = MonoFamily;
            float sz = Math.Max(5f, baseSize * (SizePercent(TextKind.Log) / 100f));
            try { return MakeFont(fam, sz, FontStyle.Regular); }
            catch { return UiFont(sz, FontStyle.Regular); }
        }

        /// <summary>Ключ кеша заголовков: семейство и размер влияют на картинку.</summary>
        public static string TitleFace
        {
            get
            {
                string fam = FamilyFor(TextKind.Title);
                if (string.IsNullOrEmpty(fam)) fam = MonoFamily;
                return fam + "|" + SizePercent(TextKind.Title);
            }
        }

        private static readonly Dictionary<Control, Font> baseFonts = new Dictionary<Control, Font>();

        /// <summary>Рекурсивно переключает шрифт ветки контролов в CRT (моно, кегль подогнан под прежнюю ширину текста) или обратно в Segoe UI.</summary>
        public static void ApplyFonts(Control root, bool crt)
        {
            ApplyFonts(root, crt, true);
        }

        public static void ApplyFonts(Control root, bool crt, bool useCustomText, float overridePercent = 0f)
        {
            if (root == null) return;
            CacheBaseFonts(root);
            ApplyFontsCore(root, crt, useCustomText, overridePercent);
        }

        /// <summary>Сначала запоминаем исходные шрифты всей ветки: иначе контрол без своего шрифта (наследующий) получает базой уже подогнанный шрифт родителя и кегль накручивается каскадом.</summary>
        private static void CacheBaseFonts(Control root)
        {
            if (root == null || root is CrtLogBox) return;
            try
            {
                Font baseF;
                if (!baseFonts.TryGetValue(root, out baseF) || baseF == null) baseFonts[root] = root.Font;
            }
            catch { }
            foreach (Control ch in root.Controls) CacheBaseFonts(ch);
        }

        private static void ApplyFontsCore(Control root, bool crt, bool useCustomText, float overridePercent)
        {
            if (root == null) return;
            if (root is CrtLogBox) return;   // терминал настраивается отдельно (LogFont)
            try
            {
                Font baseF;
                if (!baseFonts.TryGetValue(root, out baseF) || baseF == null)
                {
                    baseF = root.Font;
                    baseFonts[root] = baseF;
                }
                Font target;
                if (crt)
                {
                    var kind = KindOf(root, baseF);
                    float pct = useCustomText ? EffectivePercent(root, kind) : (overridePercent > 0f ? overridePercent : 100f);
                    string fam = useCustomText ? FamilyForControl(root, kind) : "";
                    target = AdaptFont(baseF, root.Text, fam, pct);
                }
                else
                {
                    string fam = "Segoe UI";
                    target = string.Equals(baseF.FontFamily.Name, fam, StringComparison.OrdinalIgnoreCase)
                        ? baseF
                        : new Font(fam, baseF.Size, baseF.Style);
                }
                if (target != null && root.Font != null)
                {
                    bool same = string.Equals(root.Font.FontFamily.Name, target.FontFamily.Name, StringComparison.OrdinalIgnoreCase)
                        && Math.Abs(root.Font.Size - target.Size) < 0.05f
                        && root.Font.Style == target.Style;
                    if (!same) root.Font = target;
                }
            }
            catch { }
            foreach (Control ch in root.Controls) ApplyFontsCore(ch, crt, useCustomText, overridePercent);
        }

        /// <summary>Моно-шрифт того же текста: если он шире исходного — кегль уменьшается пропорционально, чтобы вёрстка не разъезжалась.</summary>
        public static Font AdaptFont(Font original, string text)
        {
            return AdaptFont(original, text, "", 100f);
        }

        public static Font AdaptFont(Font original, string text, string family, float percent)
        {
            if (original == null) return null;
            try
            {
                string fam = string.IsNullOrEmpty(family) ? MonoFamily : family;
                bool sameFam = string.Equals(original.FontFamily.Name, fam, StringComparison.OrdinalIgnoreCase);
                bool sameSize = Math.Abs(percent - 100f) < 0.5f;
                if (sameFam && sameSize) return original;
                var mono = MakeFont(fam, original.Size, original.Style);
                if (!sameFam && !string.IsNullOrEmpty(text) && text.Length > 1)
                {
                    Size s1 = TextRenderer.MeasureText(text, original, new Size(int.MaxValue, int.MaxValue), TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix);
                    Size s2 = TextRenderer.MeasureText(text, mono, new Size(int.MaxValue, int.MaxValue), TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix);
                    if (s1.Width > 0 && s2.Width > s1.Width)
                    {
                        float sz = Math.Max(6.0f, original.Size * ((float)s1.Width / s2.Width));
                        mono.Dispose();
                        mono = MakeFont(fam, sz, original.Style);
                    }
                }
                if (!sameSize)
                {
                    float sz = Math.Max(5.0f, mono.Size * (percent / 100f));
                    FontStyle st = mono.Style;
                    string f2 = mono.FontFamily.Name;
                    mono.Dispose();
                    mono = MakeFont(f2, sz, st);
                }
                return mono;
            }
            catch { return original; }
        }

        // ---------- персист ----------

        public static Color ParseColor(string s, Color fallback)
        {
            if (string.IsNullOrWhiteSpace(s)) return fallback;
            s = s.Trim();
            if (!s.StartsWith("#")) s = "#" + s;
            try { return ColorTranslator.FromHtml(s); } catch { return fallback; }
        }

        public static void Load()
        {
            try
            {
                if (!File.Exists(AppPaths.CrtFile)) { Rebuild(); return; }
                foreach (var raw in File.ReadAllLines(AppPaths.CrtFile))
                {
                    var line = raw.Trim();
                    if (line.Length == 0 || line.StartsWith("#")) continue;
                    int eq = line.IndexOf('=');
                    if (eq <= 0) continue;
                    string k = line.Substring(0, eq).Trim().ToLowerInvariant();
                    string v = line.Substring(eq + 1).Trim();
                    int iv;
                    switch (k)
                    {
                        case "enabled": Enabled = v == "1"; break;
                        case "scheme": if (int.TryParse(v, out iv)) Scheme = Math.Max(0, Math.Min(Presets.Length, iv)); break;
                        case "color": Custom = ParseColor(v, Custom); break;
                        case "sweep": if (int.TryParse(v, out iv)) SweepMs = Math.Max(500, Math.Min(20000, iv)); break;
                        case "sweep.travel": if (int.TryParse(v, out iv)) SweepTravelMs = Math.Max(150, Math.Min(15000, iv)); break;
                        case "bloom": if (int.TryParse(v, out iv)) Bloom = Math.Max(0, Math.Min(100, iv)); break;
                        case "sweep.op": if (int.TryParse(v, out iv)) SweepOpacity = Math.Max(0, Math.Min(100, iv)); break;
                        case "sweep.glow": if (int.TryParse(v, out iv)) SweepGlow = Math.Max(0, Math.Min(100, iv)); break;
                        case "jitter": if (int.TryParse(v, out iv)) Jitter = Math.Max(0, Math.Min(100, iv)); break;
                        case "flicker": if (int.TryParse(v, out iv)) Flicker = Math.Max(0, Math.Min(100, iv)); break;
                        case "jitter.ms": if (int.TryParse(v, out iv)) JitterMs = Math.Max(1000, Math.Min(5000, iv)); break;
                        case "sweep.travel.on": SweepTravelOn = v == "1"; break;
                        case "sweep.cycle.on": SweepCycleOn = v == "1"; break;
                        case "sweep.op.on": SweepOpOn = v == "1"; break;
                        case "sweep.glow.on": SweepGlowOn = v == "1"; break;
                        case "bloom.on": BloomOn = v == "1"; break;
                        case "jitter.on": JitterOn = v == "1"; break;
                        case "jitter.period.on": JitterPeriodOn = v == "1"; break;
                        case "flicker.on": FlickerOn = v == "1"; break;
                        case "scanlines": Scanlines = v == "1"; break;
                        case "brightness": if (int.TryParse(v, out iv)) Brightness = Math.Max(0, Math.Min(100, iv)); break;
                        case "contrast": if (int.TryParse(v, out iv)) Contrast = Math.Max(0, Math.Min(100, iv)); break;
                        case "text.custom": TextCustom = v == "1"; break;
                        case "size.title": if (int.TryParse(v, out iv)) SizeTitle = Math.Max(60, Math.Min(200, iv)); break;
                        case "size.text": if (int.TryParse(v, out iv)) SizeText = Math.Max(60, Math.Min(200, iv)); break;
                        case "size.hint": if (int.TryParse(v, out iv)) SizeHint = Math.Max(60, Math.Min(200, iv)); break;
                        case "size.log": if (int.TryParse(v, out iv)) SizeLog = Math.Max(60, Math.Min(200, iv)); break;
                        case "font.title": FontTitle = v; break;
                        case "font.hint": FontHint = v; break;
                        case "font.log": FontLog = v; break;
                        case "size.mode": if (int.TryParse(v, out iv)) SizeMode = Math.Max(60, Math.Min(200, iv)); break;
                        case "font.mode": FontMode = v; break;
                        case "anim": StatusAnim = v == "1"; break;
                        case "manual": Manual = v == "1"; break;
                        case "cards.alt": AltCards = v == "1"; break;
                        case "palette.vivid": VividColors = v == "1"; break;
                        case "ov.accent": OvAccent = ParseColor(v, Color.Empty); break;
                        case "ov.bg": OvBg = ParseColor(v, Color.Empty); break;
                        case "ov.text": OvText = ParseColor(v, Color.Empty); break;
                        case "ov.border": OvBorder = ParseColor(v, Color.Empty); break;
                    }
                }
            }
            catch { }
            Rebuild();
        }

        public static void Save()
        {
            try
            {
                var sb = new StringBuilder();
                sb.AppendLine("enabled=" + (Enabled ? "1" : "0"));
                sb.AppendLine("scheme=" + Scheme);
                sb.AppendLine("color=" + ColorTranslator.ToHtml(Custom));
                sb.AppendLine("sweep=" + SweepMs);
                sb.AppendLine("bloom=" + Bloom);
                sb.AppendLine("sweep.op=" + SweepOpacity);
                sb.AppendLine("sweep.glow=" + SweepGlow);
                sb.AppendLine("jitter=" + Jitter);
                sb.AppendLine("jitter.ms=" + JitterMs);
                sb.AppendLine("sweep.travel.on=" + (SweepTravelOn ? "1" : "0"));
                sb.AppendLine("sweep.cycle.on=" + (SweepCycleOn ? "1" : "0"));
                sb.AppendLine("sweep.op.on=" + (SweepOpOn ? "1" : "0"));
                sb.AppendLine("sweep.glow.on=" + (SweepGlowOn ? "1" : "0"));
                sb.AppendLine("bloom.on=" + (BloomOn ? "1" : "0"));
                sb.AppendLine("jitter.on=" + (JitterOn ? "1" : "0"));
                sb.AppendLine("jitter.period.on=" + (JitterPeriodOn ? "1" : "0"));
                sb.AppendLine("flicker.on=" + (FlickerOn ? "1" : "0"));
                sb.AppendLine("scanlines=" + (Scanlines ? "1" : "0"));
                sb.AppendLine("flicker=" + Flicker);
                sb.AppendLine("brightness=" + Brightness);
                sb.AppendLine("contrast=" + Contrast);
                sb.AppendLine("text.custom=" + (TextCustom ? "1" : "0"));
                sb.AppendLine("size.title=" + SizeTitle);
                sb.AppendLine("size.text=" + SizeText);
                sb.AppendLine("size.hint=" + SizeHint);
                sb.AppendLine("size.log=" + SizeLog);
                sb.AppendLine("font.title=" + (FontTitle ?? ""));
                sb.AppendLine("font.hint=" + (FontHint ?? ""));
                sb.AppendLine("font.log=" + (FontLog ?? ""));
                sb.AppendLine("size.mode=" + SizeMode);
                sb.AppendLine("font.mode=" + (FontMode ?? ""));
                sb.AppendLine("anim=" + (StatusAnim ? "1" : "0"));
                sb.AppendLine("manual=" + (Manual ? "1" : "0"));
                sb.AppendLine("cards.alt=" + (AltCards ? "1" : "0"));
                sb.AppendLine("palette.vivid=" + (VividColors ? "1" : "0"));
                sb.AppendLine("sweep.travel=" + SweepTravelMs);
                sb.AppendLine("ov.accent=" + (OvAccent.IsEmpty ? "" : ColorTranslator.ToHtml(OvAccent)));
                sb.AppendLine("ov.bg=" + (OvBg.IsEmpty ? "" : ColorTranslator.ToHtml(OvBg)));
                sb.AppendLine("ov.text=" + (OvText.IsEmpty ? "" : ColorTranslator.ToHtml(OvText)));
                sb.AppendLine("ov.border=" + (OvBorder.IsEmpty ? "" : ColorTranslator.ToHtml(OvBorder)));
                File.WriteAllText(AppPaths.CrtFile, sb.ToString());
            }
            catch { }
        }

        /// <summary>Сброс всех настроек CRT-темы к общему дефолту (выбранная тема не меняется).</summary>
        public static void ResetDefaults()
        {
            bool wasEnabled = Enabled;
            Scheme = 0;
            Custom = Color.FromArgb(0x3B, 0xFF, 0x74);
            SweepMs = 8974;
            SweepTravelMs = 6048;
            Bloom = 10;
            SweepOpacity = 5;
            SweepGlow = 10;
            Jitter = 20;
            JitterMs = 1800;
            Flicker = 30;
            Brightness = 54;
            Contrast = 52;
            SweepTravelOn = true;
            SweepCycleOn = true;
            SweepOpOn = true;
            SweepGlowOn = true;
            BloomOn = true;
            JitterOn = true;
            JitterPeriodOn = true;
            FlickerOn = true;
            Scanlines = true;
            TextCustom = false;
            SizeTitle = 100;
            SizeText = 100;
            SizeHint = 100;
            SizeLog = 100;
            FontTitle = "";
            FontHint = "";
            FontLog = "";
            SizeMode = 100;
            FontMode = "";
            StatusAnim = true;
            Manual = false;
            AltCards = false;
            VividColors = false;
            OvAccent = Color.Empty;
            OvBg = Color.Empty;
            OvText = Color.Empty;
            OvBorder = Color.Empty;
            Enabled = wasEnabled;
            Rebuild();
        }
    }

    /// <summary>Отрисовка CRT-эффектов: скан-линии, бегущая полоса развёртки, виньетка, фосфорное свечение текста.</summary>
    public static class CrtFx
    {
        /// <summary>Плотность скан-линий: падает с ростом яркости.</summary>
        public static int ScanAlpha
        {
            get
            {
                if (!CrtTheme.Scanlines) return 0;
                float b = (CrtTheme.Brightness - 50) / 50f;
                return (int)Math.Max(0, Math.Min(80, Math.Round(28.0 * (1.0 - b * 0.9))));
            }
        }

        /// <summary>Плотность виньетки по краям: падает с ростом яркости, слегка зависит от контраста.</summary>
        public static int VignetteAlpha
        {
            get
            {
                if (!CrtTheme.Scanlines) return 0;
                float b = (CrtTheme.Brightness - 50) / 50f;
                float k = 1f + (CrtTheme.Contrast - 50) / 50f * 0.7f;
                double v = 92.0 * (1.0 - b * 0.9) * (0.8 + 0.2 * k);
                return (int)Math.Max(0, Math.Min(220, Math.Round(v)));
            }
        }

        /// <summary>Общее мерцание трубки: множитель прозрачности оверлея (0..255).</summary>
        public static byte FlickerAlpha()
        {
            if (!CrtTheme.FlickerOn) return 255;
            int fv = CrtTheme.Flicker;
            if (fv <= 0) return 255;
            double t = Environment.TickCount / 1000.0;
            double amp = 0.12 * fv / 100.0;
            double f = 1.0 - amp * (0.55 + 0.45 * Math.Sin(t * 17.0)) - amp * 0.30 * Math.Sin(t * 43.0);
            int v = (int)(255.0 * f);
            return (byte)Math.Max(170, Math.Min(255, v));
        }

        /// <summary>Горизонтальное «подергивание» надписей: случайное смещение в пикселях, меняется ~9 раз в секунду.</summary>
        public static int JitterOffset(int seed)
        {
            if (!CrtTheme.JitterOn || !CrtTheme.JitterPeriodOn) return 0;
            int j = CrtTheme.Jitter;
            if (j <= 0) return 0;
            int amp = j >= 55 ? 2 : 1;
            int phase = Environment.TickCount / Math.Max(120, CrtTheme.JitterMs);
            unchecked
            {
                uint h = (uint)(phase * 374761393 + seed * 668265263);
                h = (h ^ (h >> 13)) * 1274126177u;
                h ^= h >> 16;
                return (int)(h % (uint)(2 * amp + 1)) - amp;
            }
        }

        /// <summary>Кадр прозрачного оверлея: бегущая полоса, скан-линии, виньетка.</summary>
        private static Bitmap overlayStatic;
        private static int staticKey = int.MinValue;

        /// <summary>Ключ статичного слоя оверлея (размер + плотность скан-линий и виньетки): меняется при смене настроек.</summary>
        public static int StaticLayerKey(int w, int h)
        {
            return (w * 7919) ^ (h * 104729) ^ (ScanAlpha << 9) ^ (VignetteAlpha << 18);
        }

        private static void EnsureStatic(int w, int h)
        {
            int key = StaticLayerKey(w, h);
            if (overlayStatic != null && overlayStatic.Width == w && overlayStatic.Height == h && staticKey == key) return;
            staticKey = key;
            try
            {
                if (overlayStatic != null) overlayStatic.Dispose();
                var bmp = new Bitmap(w, h, PixelFormat.Format32bppPArgb);
                using (var sg = Graphics.FromImage(bmp))
                {
                    sg.SmoothingMode = SmoothingMode.None;
                    sg.Clear(Color.FromArgb(0, 0, 0, 0));
                    using (var pen = new Pen(Color.FromArgb(ScanAlpha, 0, 0, 0), 1f))
                    {
                        for (int y = 0; y < h; y += 3)
                            sg.DrawLine(pen, 0f, y + 0.5f, w, y + 0.5f);
                    }
                    DrawVignette(sg, new Rectangle(0, 0, w, h));
                }
                overlayStatic = bmp;
            }
            catch { }
        }

        /// <summary>Залить кадр статичным слоем (скан-линии + виньетка).</summary>
        public static void DrawOverlayStatic(Graphics g, int w, int h)
        {
            if (g == null || w <= 0 || h <= 0) return;
            EnsureStatic(w, h);
            try
            {
                g.SmoothingMode = SmoothingMode.None;
                g.Clear(Color.FromArgb(0, 0, 0, 0));
                if (overlayStatic != null) g.DrawImageUnscaled(overlayStatic, 0, 0);
            }
            catch { }
        }

        public static int OverlayBandHeight(int h)
        {
            int glow = Math.Max(0, Math.Min(100, CrtTheme.SweepGlow));
            return Math.Max(60, h / 6 + (int)(h * 0.10 * glow / 100.0));
        }

        /// <summary>Кадр: стереть след прошлой полосы куском статичного слоя и нарисовать полосу заново.</summary>
        public static void DrawOverlayFrame(Graphics g, int w, int h, int prevTop, out int bandTop)
        {
            int band = OverlayBandHeight(h);
            int travel = Math.Max(100, CrtTheme.SweepTravelMs);
            int cycle = Math.Max(200, CrtTheme.SweepMs);
            EnsureStatic(w, h);
            long now = Environment.TickCount64;
            double phase;
            if (cycle <= travel) phase = (now % travel) / (double)travel;
            else phase = (now % cycle) / (double)travel;
            bool on = phase < 1.0;
            float y = on ? (float)(phase * (h + band) - band) : 0f;
            bandTop = on ? (int)Math.Floor(y) : int.MinValue;
            try
            {
                if (prevTop != int.MinValue && overlayStatic != null)
                {
                    int t0 = Math.Max(0, prevTop - 2), t1 = Math.Min(h, prevTop + band + 8);
                    if (t1 > t0)
                    {
                        var old = g.CompositingMode;
                        g.CompositingMode = CompositingMode.SourceCopy;
                        g.DrawImage(overlayStatic, new Rectangle(0, t0, w, t1 - t0), 0, t0, w, t1 - t0, GraphicsUnit.Pixel);
                        g.CompositingMode = old;
                    }
                }
            }
            catch { }
            if (on) DrawSweepAt(g, w, h, band, y);
        }

        /// <summary>Бегущая полоса развёртки сверху вниз (в координатах окна).</summary>
        public static void DrawSweepImage(Graphics g, int w, int h)
        {
            int band = OverlayBandHeight(h);
            int ms = Math.Max(500, CrtTheme.SweepMs);
            double phase = (Environment.TickCount % ms) / (double)ms;
            DrawSweepAt(g, w, h, band, (float)(phase * (h + band) - band));
        }

        public static void DrawSweepAt(Graphics g, int w, int h, int band, float y)
        {
            if (!CrtTheme.SweepTravelOn || !CrtTheme.SweepCycleOn) return;
            try
            {
                int glow = CrtTheme.SweepGlowOn ? Math.Max(0, Math.Min(100, CrtTheme.SweepGlow)) : 0;
                int op = CrtTheme.SweepOpOn ? Math.Max(0, Math.Min(100, CrtTheme.SweepOpacity)) : 0;
                int bandA = (int)(110.0 * op / 100.0);
                int lineA = (int)(150.0 * glow / 100.0);
                if (bandA <= 0 && lineA <= 0) return;
                if (bandA > 0)
                {
                    var br = new RectangleF(0, y, w, band);
                    using (var lg = new LinearGradientBrush(br, Color.FromArgb(0, CrtTheme.Accent), Color.FromArgb(0, CrtTheme.Accent), LinearGradientMode.Vertical))
                    {
                        var blend = new ColorBlend(3);
                        blend.Colors = new[] { Color.FromArgb(0, CrtTheme.Accent), Color.FromArgb(bandA, CrtTheme.Accent), Color.FromArgb(0, CrtTheme.Accent) };
                        blend.Positions = new[] { 0f, 0.5f, 1f };
                        lg.InterpolationColors = blend;
                        g.FillRectangle(lg, br);
                    }
                }
                float ly = y + band / 2f;
                if (lineA > 0 && ly > -2f && ly < h + 2f)
                {
                    using (var lp = new Pen(Color.FromArgb(lineA, CrtTheme.Accent), 1f))
                        g.DrawLine(lp, 0f, ly, w, ly);
                }
            }
            catch { }
        }

        private static float SweepFormY(int formHeight)
        {
            int ms = Math.Max(500, CrtTheme.SweepMs);
            double phase = (Environment.TickCount % ms) / (double)ms;
            int band = Math.Max(70, formHeight / 6);
            return (float)(phase * (formHeight + band) - band);
        }

        public static void PaintOverlay(Graphics g, Control c, Rectangle rect, bool vignette)
        {
            if (!CrtTheme.Enabled || c == null) return;
            DrawSweep(g, c, rect);
            try
            {
                using (var pen = new Pen(Color.FromArgb(ScanAlpha, 0, 0, 0), 1f))
                {
                    for (int y = 0; y < rect.Height; y += 3)
                        g.DrawLine(pen, rect.Left, rect.Top + y + 0.5f, rect.Right, rect.Top + y + 0.5f);
                }
            }
            catch { }
            if (vignette) DrawVignette(g, rect);
        }

        public static void DrawSweep(Graphics g, Control c, Rectangle rect)
        {
            if (!CrtTheme.SweepTravelOn || !CrtTheme.SweepCycleOn || !CrtTheme.SweepOpOn) return;
            try
            {
                var form = c.FindForm();
                if (form == null) return;
                int fh = form.ClientSize.Height;
                if (fh <= 0) return;
                int band = Math.Max(70, fh / 6);
                float yForm = SweepFormY(fh);
                Point p = form.PointToClient(c.PointToScreen(Point.Empty));
                float y = yForm - p.Y;
                if (y > rect.Bottom + 4 || y + band < rect.Top - 4) return;
                var br = new RectangleF(rect.Left, y, Math.Max(1, rect.Width), band);
                using (var lg = new LinearGradientBrush(br, Color.FromArgb(0, CrtTheme.Accent), Color.FromArgb(0, CrtTheme.Accent), LinearGradientMode.Vertical))
                {
                    var blend = new ColorBlend(3);
                    blend.Colors = new[] { Color.FromArgb(0, CrtTheme.Accent), Color.FromArgb(26, CrtTheme.Accent), Color.FromArgb(0, CrtTheme.Accent) };
                    blend.Positions = new[] { 0f, 0.5f, 1f };
                    lg.InterpolationColors = blend;
                    g.FillRectangle(lg, br);
                }
            }
            catch { }
        }

        public static void DrawVignette(Graphics g, Rectangle r)
        {
            if (r.Width <= 16 || r.Height <= 16) return;
            int va = VignetteAlpha;
            if (va <= 0) return;
            try
            {
                using (var path = new GraphicsPath())
                {
                    path.AddRectangle(new RectangleF(r.Left, r.Top, r.Width, r.Height));
                    using (var pgb = new PathGradientBrush(path))
                    {
                        pgb.CenterPoint = new PointF(r.Left + r.Width / 2f, r.Top + r.Height / 2f);
                        pgb.CenterColor = Color.FromArgb(0, 0, 0, 0);
                        pgb.SurroundColors = new[] { Color.FromArgb(va, 0, 0, 0) };
                        pgb.FocusScales = new PointF(0.52f, 0.52f);
                        g.FillRectangle(pgb, r);
                    }
                }
            }
            catch { }
        }

        /// <summary>Радиус свечения текста в пикселях (0 — свечение выключено).</summary>
        public static int BloomRadius
        {
            get
            {
                if (!CrtTheme.Enabled || !CrtTheme.BloomOn || CrtTheme.Bloom <= 0) return 0;
                float t = Math.Max(0f, Math.Min(1f, CrtTheme.Bloom / 100f));
                return 1 + (int)Math.Floor(t * 3f);
            }
        }

        /// <summary>Текст с фосфорным свечением: кольца смещённых копий, яркость плавно растёт по шкале и гаснет в 0.</summary>
        public static void Text(Graphics g, string text, Font font, Rectangle rect, Color fg, Color bg, TextFormatFlags flags)
        {
            if (string.IsNullOrEmpty(text)) return;
            int maxD = BloomRadius;
            if (maxD > 0 && rect.Width > 0 && rect.Height > 0)
            {
                try
                {
                    float t = Math.Max(0f, Math.Min(1f, CrtTheme.Bloom / 100f));
                    bool wrap = (flags & TextFormatFlags.WordBreak) != 0;
                    for (int d = maxD; d >= 1; d--)
                    {
                        float fall = 1f - (d - 1) / (float)maxD;
                        float k = 0.28f * t + 0.62f * t * fall;
                        if (k > 0.92f) k = 0.92f;
                        if (k < 0.02f) continue;
                        Color gc = UiDraw.Mix(bg, fg, k);
                        int gw = wrap ? 0 : d * 2;
                        TextRenderer.DrawText(g, text, font, new Rectangle(rect.X - d, rect.Y, rect.Width + gw, rect.Height), gc, flags);
                        TextRenderer.DrawText(g, text, font, new Rectangle(rect.X + d, rect.Y, rect.Width + gw, rect.Height), gc, flags);
                        TextRenderer.DrawText(g, text, font, new Rectangle(rect.X, rect.Y - d, rect.Width, rect.Height), gc, flags);
                        TextRenderer.DrawText(g, text, font, new Rectangle(rect.X, rect.Y + d, rect.Width, rect.Height), gc, flags);
                        if (d <= 2 && t > 0.35f)
                        {
                            TextRenderer.DrawText(g, text, font, new Rectangle(rect.X - d, rect.Y - d, rect.Width + gw, rect.Height), gc, flags);
                            TextRenderer.DrawText(g, text, font, new Rectangle(rect.X + d, rect.Y - d, rect.Width + gw, rect.Height), gc, flags);
                            TextRenderer.DrawText(g, text, font, new Rectangle(rect.X - d, rect.Y + d, rect.Width + gw, rect.Height), gc, flags);
                            TextRenderer.DrawText(g, text, font, new Rectangle(rect.X + d, rect.Y + d, rect.Width + gw, rect.Height), gc, flags);
                        }
                    }
                }
                catch { }
            }
            TextRenderer.DrawText(g, text, font, rect, fg, flags);
        }

        /// <summary>Текст с разрядкой (letter-spacing) — для заголовков CRT.</summary>
        public static void SpacedText(Graphics g, string text, Font font, int x, int y, Color fg, Color bg, int spacing)
        {
            if (string.IsNullOrEmpty(text)) return;
            int cx = x;
            foreach (char ch in text)
            {
                string s = ch.ToString();
                Size sz = TextRenderer.MeasureText(g, s, font, new Size(int.MaxValue, int.MaxValue), TextFormatFlags.NoPadding);
                Text(g, s, font, new Rectangle(cx, y, sz.Width + 2, sz.Height + 2), fg, bg, TextFormatFlags.NoPadding);
                cx += sz.Width + spacing;
            }
        }

        /// <summary>Bloom для нативно отрисованных поверхностей (лог): снимок уже нарисованного и его размытые копии.</summary>
        public static void SnapshotBloom(Graphics g, Control c)
        {
            if (!CrtTheme.BloomOn) return;
            int w = c.Width, h = c.Height;
            if (w <= 0 || h <= 0 || w > 4000 || h > 3000) return;
            ImageAttributes att = null;
            try
            {
                using (var snap = new Bitmap(w, h, g))
                {
                    float tb = Math.Max(0f, Math.Min(1f, CrtTheme.Bloom / 100f));
                    att = new ImageAttributes();
                    var cm = new ColorMatrix();
                    cm.Matrix33 = 0f;
                    cm.Matrix43 = -0.03f;
                    int maxD = 1 + (int)Math.Floor(tb * 2f);
                    for (int d = maxD; d >= 1; d--)
                    {
                        float fall = 1f - (d - 1) / (float)maxD;
                        float k = 0.22f * tb + 0.55f * tb * fall;
                        if (k > 0.85f) k = 0.85f;
                        if (k < 0.02f) continue;
                        cm.Matrix03 = k;
                        cm.Matrix13 = k;
                        cm.Matrix23 = k;
                        att.SetColorMatrix(cm);
                        g.DrawImage(snap, new Rectangle(d, 0, w, h), 0, 0, w, h, GraphicsUnit.Pixel, att);
                        g.DrawImage(snap, new Rectangle(-d, 0, w, h), 0, 0, w, h, GraphicsUnit.Pixel, att);
                        g.DrawImage(snap, new Rectangle(0, d, w, h), 0, 0, w, h, GraphicsUnit.Pixel, att);
                        g.DrawImage(snap, new Rectangle(0, -d, w, h), 0, 0, w, h, GraphicsUnit.Pixel, att);
                    }
                }
            }
            catch { }
            finally { if (att != null) att.Dispose(); }
        }

        public static CrtStatusState DetectState(string text)
        {
            if (string.IsNullOrEmpty(text)) return CrtStatusState.Ready;
            string t = text.ToLowerInvariant();
            if (t.Contains("ошибка") || t.Contains("error") || t.Contains("не удалось") || t.Contains("failed") || t.Contains("нет ссылки") || t.Contains("no link")) return CrtStatusState.Error;
            if (t.Contains("отмен") || t.Contains("cancell") || t.Contains("пауза") || t.Contains("paus")) return CrtStatusState.Paused;
            if (t.Contains("склеива") || t.Contains("объедин") || t.Contains("merg") || t.Contains("concat")) return CrtStatusState.Merging;
            if (t.Contains("скачив") || t.Contains("загрузк") || t.Contains("download") || t.Contains("loading")) return CrtStatusState.Downloading;
            if (t.Contains("резк") || t.Contains("нарез") || t.Contains("вырез") || t.Contains("processing") || t.Contains("convert") || t.Contains("конверт") || t.Contains("cut")) return CrtStatusState.Processing;
            if (t.Contains("готов к работе") || t.Contains("ready")) return CrtStatusState.Ready;
            if (t.Contains("готово") || t.Contains("done") || t.Contains("успех") || t.Contains("success")) return CrtStatusState.Done;
            if (t.Contains("устан") || t.Contains("install") || t.Contains("обновл") || t.Contains("update")) return CrtStatusState.Processing;
            return CrtStatusState.Processing;
        }
    }

    /// <summary>Label с фосфорным свечением в CRT-режиме.</summary>
    public class CrtLabel : Label
    {
        public CrtLabel()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            if (!CrtTheme.Enabled) { base.OnPaint(e); return; }
            var g = e.Graphics;
            Color bg = (BackColor == Color.Transparent || BackColor.IsEmpty) ? ThemePalette.Bg : BackColor;
            Color fg = ForeColor.IsEmpty ? CrtTheme.Text : ForeColor;
            g.Clear(bg);
            // однострочный — если текст без переводов строк и при данной ширине реально влезает в одну строку
            // (высота контрола тут не показатель: подписи-«hint140» крупнее и стоят в строках 30+ px)
            bool single;
            if (Text.IndexOf('\n') >= 0) single = false;
            else
            {
                Size need = TextRenderer.MeasureText(Text, Font, new Size(Math.Max(1, Width - 1), int.MaxValue), TextFormatFlags.WordBreak | TextFormatFlags.NoPrefix);
                single = need.Height <= Font.Height + 4 || Height < Font.Height * 2;
            }
            var flags = single
                ? (TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix | TextFormatFlags.EndEllipsis)
                : (TextFormatFlags.Left | TextFormatFlags.Top | TextFormatFlags.WordBreak | TextFormatFlags.NoPrefix);
            CrtFx.Text(g, Text, Font, ClientRectangle, fg, bg, flags);
        }
    }

    /// <summary>RichTextBox с наложенными скан-линиями, виньеткой, бегущей полосой и bloom поверх текста.</summary>
    public class CrtLogBox : RichTextBox
    {
        private const int WM_PAINT = 0x000F;

        protected override void WndProc(ref Message m)
        {
            base.WndProc(ref m);
            if (m.Msg == WM_PAINT && CrtTheme.Enabled && Width > 0 && Height > 0)
            {
                try
                {
                    using (var g = CreateGraphics())
                    {
                        g.ResetClip();
                        if (CrtTheme.Bloom > 0) CrtFx.SnapshotBloom(g, this);
                        try
                        {
                            Color bc = UiDraw.Mix(CrtTheme.CardBorder, CrtTheme.Accent, 0.5f);
                            using (var pen = new Pen(bc, 1f))
                                g.DrawRectangle(pen, 0, 0, Width - 1, Height - 1);
                        }
                        catch { }
                    }
                }
                catch { }
            }
        }
    }

    /// <summary>Мигающий статус-индикатор: светящийся ромб + текст.</summary>
    public class CrtStatusLamp : Control
    {
        private static Font lampFont;
        private static string lampFontFamily;
        public CrtStatusState State = CrtStatusState.Ready;

        public CrtStatusLamp()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor, true);
            Height = 22;
        }

        private static double Wave(double periodMs, double lo, double hi)
        {
            double t = (Environment.TickCount % (long)periodMs) / periodMs;
            double s = 0.5 - 0.5 * Math.Cos(t * 2 * Math.PI);
            return lo + (hi - lo) * s;
        }

        private static double Blink(double periodMs)
        {
            return ((Environment.TickCount % (long)periodMs) / periodMs) < 0.5 ? 1.0 : 0.12;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            Color bg = (BackColor == Color.Transparent || BackColor.IsEmpty) ? ThemePalette.Bg : BackColor;
            g.Clear(bg);
            if (!CrtTheme.Enabled) return;

            double a;
            Color col;
            switch (State)
            {
                case CrtStatusState.Error: col = CrtTheme.Error; a = CrtTheme.StatusAnim ? Blink(700) : 1.0; break;
                case CrtStatusState.Paused: col = CrtTheme.Warning; a = CrtTheme.StatusAnim ? Wave(2600, 0.2, 0.8) : 0.7; break;
                case CrtStatusState.Done: col = CrtTheme.Success; a = CrtTheme.StatusAnim ? Wave(1800, 0.5, 1.0) : 0.9; break;
                case CrtStatusState.Ready: col = CrtTheme.Accent; a = CrtTheme.StatusAnim ? Wave(1800, 0.45, 1.0) : 0.85; break;
                case CrtStatusState.Merging: col = CrtTheme.Accent; a = CrtTheme.StatusAnim ? Wave(420, 0.4, 1.0) : 0.9; break;
                default: col = CrtTheme.Accent; a = CrtTheme.StatusAnim ? Wave(620, 0.45, 1.0) : 0.9; break;
            }

            int cy = Height / 2;
            float size = 9f;
            float cx = 6f;
            PointF[] Diamond(float s, float ox, float oy)
            {
                float half = s / 2f;
                return new[]
                {
                    new PointF(cx + half + ox, cy - half + oy),
                    new PointF(cx + s + ox, cy + oy),
                    new PointF(cx + half + ox, cy + half + oy),
                    new PointF(cx + ox, cy + oy)
                };
            }

            try
            {
                using (var glow = new SolidBrush(Color.FromArgb(70, col))) g.FillPolygon(glow, Diamond(size * 1.9f, -(size * 0.45f), 0));
                using (var core = new SolidBrush(col)) g.FillPolygon(core, Diamond(size, 0, 0));
            }
            catch { }

            if (lampFont == null || lampFontFamily != CrtTheme.MonoFamily)
            {
                lampFontFamily = CrtTheme.MonoFamily;
                lampFont = CrtTheme.UiFont(9.5f, FontStyle.Bold);
            }
            int jx = CrtFx.JitterOffset(777);
            var r = new Rectangle((int)(cx + size + 8) + jx, 0, Math.Max(1, Width - (int)(cx + size + 8)), Height);
            Color tcol = CrtTheme.StatusAnim ? UiDraw.Mix(bg, col, (float)(0.28 + 0.72 * a)) : col;
            CrtFx.Text(g, Text, lampFont, r, tcol, bg, TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix | TextFormatFlags.EndEllipsis);
        }
    }

    /// <summary>Прозрачный оверлей поверх окна: скан-линии, бегущая полоса, виньетка, мерцание. Клики и клавиатура проходят насквозь.</summary>
    public class CrtOverlay : Form
    {
        private const int WS_EX_LAYERED = 0x00080000;
        private const int WS_EX_TRANSPARENT = 0x00000020;
        private const int WS_EX_NOACTIVATE = 0x08000000;
        private const int WS_EX_TOOLWINDOW = 0x00000080;
        private const int ULW_ALPHA = 0x02;

        [StructLayout(LayoutKind.Sequential)]
        private struct POINT { public int x, y; public POINT(int x, int y) { this.x = x; this.y = y; } }
        [StructLayout(LayoutKind.Sequential)]
        private struct SIZE { public int cx, cy; public SIZE(int cx, int cy) { this.cx = cx; this.cy = cy; } }
        [StructLayout(LayoutKind.Sequential, Pack = 1)]
        private struct BLENDFUNCTION { public byte BlendOp, BlendFlags, SourceConstantAlpha, AlphaFormat; }

        [DllImport("user32.dll", SetLastError = true)]
        private static extern bool UpdateLayeredWindow(IntPtr hwnd, IntPtr hdcDst, ref POINT pptDst, ref SIZE psize, IntPtr hdcSrc, ref POINT pptSrc, int crKey, ref BLENDFUNCTION pblend, int dwFlags);
        [DllImport("user32.dll")] private static extern IntPtr GetDC(IntPtr hWnd);
        [DllImport("user32.dll")] private static extern int ReleaseDC(IntPtr hWnd, IntPtr hDC);
        [DllImport("gdi32.dll")] private static extern IntPtr CreateCompatibleDC(IntPtr hDC);
        [DllImport("gdi32.dll")] private static extern bool DeleteDC(IntPtr hdc);
        [DllImport("gdi32.dll")] private static extern IntPtr SelectObject(IntPtr hDC, IntPtr hObject);
        [DllImport("gdi32.dll")] private static extern bool DeleteObject(IntPtr hObject);
        [DllImport("gdi32.dll")] private static extern IntPtr CreateDIBSection(IntPtr hdc, ref BITMAPINFOHEADER bmi, uint usage, out IntPtr bits, IntPtr hSection, uint offset);
        [DllImport("kernel32.dll", EntryPoint = "RtlMoveMemory")] private static extern void CopyMemory(IntPtr dest, IntPtr src, UIntPtr count);

        [StructLayout(LayoutKind.Sequential)]
        private struct BITMAPINFOHEADER
        {
            public int biSize, biWidth, biHeight;
            public short biPlanes, biBitCount;
            public int biCompression, biSizeImage, biXPelsPerMeter, biYPelsPerMeter, biClrUsed, biClrImportant;
        }

        private Bitmap frame;
        private IntPtr memDc = IntPtr.Zero;
        private IntPtr dib = IntPtr.Zero;
        private IntPtr dibBits = IntPtr.Zero;
        private IntPtr oldObj = IntPtr.Zero;
        private int lastBandTop = int.MinValue;
        private int lastStaticKey = int.MinValue;

        public CrtOverlay()
        {
            FormBorderStyle = FormBorderStyle.None;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.Manual;
            ControlBox = false;
            MinimizeBox = false;
            MaximizeBox = false;
            Text = "";
            BackColor = Color.Black;
        }

        protected override bool ShowWithoutActivation { get { return true; } }

        protected override CreateParams CreateParams
        {
            get
            {
                var cp = base.CreateParams;
                cp.ExStyle |= WS_EX_LAYERED | WS_EX_TRANSPARENT | WS_EX_NOACTIVATE | WS_EX_TOOLWINDOW;
                return cp;
            }
        }

        /// <summary>Перерисовать оверлей поверх прямоугольника (экранные координаты).</summary>
        public void Sync(Rectangle screenRect)
        {
            if (IsDisposed || !IsHandleCreated) return;
            if (screenRect.Width <= 0 || screenRect.Height <= 0) return;
            try
            {
                if (Bounds != screenRect) Bounds = screenRect;
                int w = screenRect.Width, h = screenRect.Height;
                if (frame == null || frame.Width != w || frame.Height != h) AllocFrame(w, h);
                if (frame == null || memDc == IntPtr.Zero) return;

                // скан-линии/виньетка сменились — перерисовать статичный слой во всём кадре (иначе новый кадр не виден)
                int staticKey = CrtFx.StaticLayerKey(w, h);
                if (staticKey != lastStaticKey)
                {
                    lastStaticKey = staticKey;
                    using (var sg = Graphics.FromImage(frame))
                        CrtFx.DrawOverlayStatic(sg, w, h);
                    lastBandTop = int.MinValue;
                }

                int bandTop;
                using (var g = Graphics.FromImage(frame))
                    CrtFx.DrawOverlayFrame(g, w, h, lastBandTop, out bandTop);
                lastBandTop = bandTop;

                CopyToDib(w, h);
                Present(screenRect, CrtFx.FlickerAlpha());
            }
            catch { }
        }

        private void AllocFrame(int w, int h)
        {
            ReleaseFrame();
            frame = new Bitmap(w, h, PixelFormat.Format32bppPArgb);
            memDc = CreateCompatibleDC(IntPtr.Zero);
            var bmi = new BITMAPINFOHEADER();
            bmi.biSize = 40;
            bmi.biWidth = w;
            bmi.biHeight = -h;
            bmi.biPlanes = 1;
            bmi.biBitCount = 32;
            bmi.biCompression = 0;
            dib = CreateDIBSection(memDc, ref bmi, 0, out dibBits, IntPtr.Zero, 0);
            oldObj = SelectObject(memDc, dib);
            lastBandTop = int.MinValue;
            using (var g = Graphics.FromImage(frame))
                CrtFx.DrawOverlayStatic(g, w, h);
        }

        private void CopyToDib(int w, int h)
        {
            if (dibBits == IntPtr.Zero || frame == null) return;
            var data = frame.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.ReadOnly, PixelFormat.Format32bppPArgb);
            try
            {
                int rowBytes = w * 4;
                if (data.Stride == rowBytes)
                    CopyMemory(dibBits, data.Scan0, (UIntPtr)(uint)(rowBytes * h));
                else
                {
                    for (int y = 0; y < h; y++)
                        CopyMemory(IntPtr.Add(dibBits, y * rowBytes), IntPtr.Add(data.Scan0, y * data.Stride), (UIntPtr)(uint)rowBytes);
                }
            }
            finally { frame.UnlockBits(data); }
        }

        private void Present(Rectangle screenRect, byte alpha)
        {
            IntPtr screenDc = GetDC(IntPtr.Zero);
            try
            {
                var ptDst = new POINT(screenRect.X, screenRect.Y);
                var sz = new SIZE(screenRect.Width, screenRect.Height);
                var ptSrc = new POINT(0, 0);
                var blend = new BLENDFUNCTION { BlendOp = 0, BlendFlags = 0, SourceConstantAlpha = alpha, AlphaFormat = 1 };
                UpdateLayeredWindow(Handle, screenDc, ref ptDst, ref sz, memDc, ref ptSrc, 0, ref blend, ULW_ALPHA);
            }
            finally { ReleaseDC(IntPtr.Zero, screenDc); }
        }

        private void ReleaseFrame()
        {
            try
            {
                if (memDc != IntPtr.Zero)
                {
                    if (dib != IntPtr.Zero) { SelectObject(memDc, oldObj); DeleteObject(dib); }
                    DeleteDC(memDc);
                }
            }
            catch { }
            memDc = IntPtr.Zero; dib = IntPtr.Zero; oldObj = IntPtr.Zero; dibBits = IntPtr.Zero;
            if (frame != null) { frame.Dispose(); frame = null; }
        }

        protected override void Dispose(bool disposing)
        {
            ReleaseFrame();
            base.Dispose(disposing);
        }
    }

    /// <summary>Ползунок CRT-темы: тонкая дорожка, заполнение, засечки и ромб-бегунок (замена системного TrackBar).</summary>
    public class CrtSlider : Control
    {
        private int min = 0, max = 100, val = 0;
        private bool drag;
        public int Step = 5;
        public Color TrackColor = Color.Empty;
        public Color FillColor = Color.Empty;
        public Color ThumbColor = Color.Empty;
        public event EventHandler ValueChanged;

        public CrtSlider()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw | ControlStyles.Selectable, true);
            Height = 22;
            Cursor = Cursors.Hand;
        }

        public int Minimum { get { return min; } set { min = value; if (val < min) val = min; Invalidate(); } }
        public int Maximum { get { return max; } set { max = value; if (val > max) val = max; Invalidate(); } }

        public int Value
        {
            get { return val; }
            set
            {
                int v = Math.Max(min, Math.Min(max, value));
                if (v == val) return;
                val = v;
                Invalidate();
                if (ValueChanged != null) ValueChanged(this, EventArgs.Empty);
            }
        }

        private int ThumbX()
        {
            int pad = 8;
            int span = Math.Max(1, Width - pad * 2);
            double t = max > min ? (double)(val - min) / (max - min) : 0;
            return pad + (int)Math.Round(span * t);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.None;
            Color bg = BackColor;
            Color track = TrackColor.IsEmpty ? UiDraw.Mix(bg, ForeColor, 0.30f) : TrackColor;
            Color fill = FillColor.IsEmpty ? ForeColor : FillColor;
            Color thumb = ThumbColor.IsEmpty ? fill : ThumbColor;
            int cy = Height / 2;
            int pad = 8;
            int tx = ThumbX();
            using (var pen = new Pen(track, 2f)) g.DrawLine(pen, pad, cy, Width - pad, cy);
            using (var pen = new Pen(fill, 2f)) g.DrawLine(pen, pad, cy, tx, cy);
            using (var pen = new Pen(track, 1f))
            {
                for (int i = 0; i <= 4; i++)
                {
                    int x = pad + (Width - pad * 2) * i / 4;
                    g.DrawLine(pen, x, cy + 6, x, cy + 9);
                }
            }
            g.SmoothingMode = SmoothingMode.AntiAlias;
            var pts = new[] { new PointF(tx, cy - 7), new PointF(tx + 5, cy), new PointF(tx, cy + 7), new PointF(tx - 5, cy) };
            using (var b = new SolidBrush(thumb)) g.FillPolygon(b, pts);
            using (var b = new SolidBrush(bg)) g.FillPolygon(b, new[] { new PointF(tx, cy - 3), new PointF(tx + 2, cy), new PointF(tx, cy + 3), new PointF(tx - 2, cy) });
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left) { drag = true; Capture = true; SetFromX(e.X); }
            Focus();
            base.OnMouseDown(e);
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            if (drag) SetFromX(e.X);
            base.OnMouseMove(e);
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            drag = false;
            Capture = false;
            base.OnMouseUp(e);
        }

        protected override void OnMouseWheel(MouseEventArgs e)
        {
            Value = val + (e.Delta > 0 ? Step : -Step);
            base.OnMouseWheel(e);
        }

        protected override bool IsInputKey(Keys keyData) { return true; }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Left) { Value = val - Step; e.Handled = true; }
            else if (e.KeyCode == Keys.Right) { Value = val + Step; e.Handled = true; }
            base.OnKeyDown(e);
        }

        private void SetFromX(int x)
        {
            int pad = 8;
            int span = Math.Max(1, Width - pad * 2);
            double t = Math.Max(0.0, Math.Min(1.0, (double)(x - pad) / span));
            Value = min + (int)Math.Round(t * (max - min));
        }
    }
}
