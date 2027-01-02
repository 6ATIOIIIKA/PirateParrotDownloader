using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using PirateParrot.App;

public static class UiDraw {
    public static GraphicsPath RoundRect(Rectangle r, int radius) {
        int d = Math.Max(1, Math.Min(radius * 2, Math.Min(r.Width, r.Height)));
        var path = new GraphicsPath();
        path.AddArc(r.X, r.Y, d, d, 180, 90);
        path.AddArc(r.Right - d, r.Y, d, d, 270, 90);
        path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
        path.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
        path.CloseFigure();
        return path;
    }
    public static Color Mix(Color a, Color b, float t) {
        return Color.FromArgb(a.A, (int)(a.R + (b.R - a.R) * t), (int)(a.G + (b.G - a.G) * t), (int)(a.B + (b.B - a.B) * t));
    }
    public static GraphicsPath CutRect(Rectangle r, int cut) {
        int c = Math.Max(0, Math.Min(cut, Math.Min(r.Width, r.Height) / 2));
        var path = new GraphicsPath();
        path.AddPolygon(new[] {
            new Point(r.Left, r.Top), new Point(r.Right, r.Top),
            new Point(r.Right, r.Bottom - c), new Point(r.Right - c, r.Bottom),
            new Point(r.Left, r.Bottom)
        });
        path.CloseFigure();
        return path;
    }
    public static Color Lighten(Color c, float t) { return Mix(c, Color.White, t); }
    public static Color Darken(Color c, float t) { return Mix(c, Color.Black, t); }
}

public static class ThemePalette {
    public static bool Dark = false;
    public static Color Bg = Color.FromArgb(244, 246, 248);
    public static Color Card = Color.White;
    public static Color CardBorder = Color.FromArgb(228, 232, 236);
    public static Color Text = Color.FromArgb(31, 42, 51);
    public static Color Muted = Color.FromArgb(107, 120, 133);
    public static Color InputBack = Color.FromArgb(247, 249, 250);
    public static Color InputBorder = Color.FromArgb(215, 222, 228);
    public static Color LogBg = Color.White;
    public static Color Accent = Color.FromArgb(15, 168, 106);
    public static Color AccentHover = Color.FromArgb(34, 199, 134);
}

public class RoundButton : Button {
    public int Radius = 8;
    public Color FillColor = Color.Empty;
    public Color BorderColor = Color.Empty;
    public Color TextColor = Color.Empty;
    public Color HoverFill = Color.Empty;
    public Color PressedFill = Color.Empty;
    private bool hover, pressed;
    public RoundButton() {
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.SupportsTransparentBackColor, true);
        FlatStyle = FlatStyle.Flat;
        FlatAppearance.BorderSize = 0;
        Cursor = Cursors.Hand;
        Font = new Font("Segoe UI", 9.5f, FontStyle.Regular);
    }
    protected override void OnMouseEnter(EventArgs e) { hover = true; Invalidate(); base.OnMouseEnter(e); }
    protected override void OnMouseLeave(EventArgs e) { hover = false; pressed = false; Invalidate(); base.OnMouseLeave(e); }
    protected override void OnMouseDown(MouseEventArgs e) { pressed = true; Invalidate(); base.OnMouseDown(e); }
    protected override void OnMouseUp(MouseEventArgs e) { pressed = false; Invalidate(); base.OnMouseUp(e); }
    protected override void OnPaint(PaintEventArgs e) {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        bool crt = CrtTheme.Enabled;
        Color bg = (BackColor == Color.Transparent || BackColor == Color.Empty) ? ThemePalette.Bg : BackColor;
        g.Clear(bg);
        Color fill = (FillColor != Color.Empty) ? FillColor : ThemePalette.Card;
        Color border = (BorderColor != Color.Empty) ? BorderColor : ThemePalette.CardBorder;
        Color txt = (TextColor != Color.Empty) ? TextColor : ThemePalette.Text;
        if (pressed) fill = (PressedFill != Color.Empty) ? PressedFill : UiDraw.Darken(fill, 0.12f);
        else if (hover) fill = (HoverFill != Color.Empty) ? HoverFill : UiDraw.Lighten(fill, 0.10f);
        if (!Enabled) { fill = UiDraw.Mix(fill, bg, 0.55f); border = UiDraw.Mix(border, bg, 0.55f); txt = UiDraw.Mix(txt, bg, 0.5f); }
        var r = new Rectangle(0, 0, Width - 1, Height - 1);
        bool alt = crt && CrtTheme.AltCards;
        using (var path = alt ? UiDraw.CutRect(r, 8) : UiDraw.RoundRect(r, crt ? 2 : Radius)) {
            using (var b = new SolidBrush(fill)) g.FillPath(b, path);
            if (crt && Enabled && (hover || pressed) && border.A > 0) {
                Color gc = pressed ? CrtTheme.AccentPressed : CrtTheme.Accent;
                using (var pg = new Pen(Color.FromArgb(pressed ? 40 : 90, gc), 3f)) g.DrawPath(pg, path);
            }
            if (border.A > 0) { using (var p = new Pen(border, 1f)) g.DrawPath(p, path); }
        }
        if (crt) {
            CrtFx.Text(g, Text, Font, ClientRectangle, txt, fill, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
            CrtFx.PaintOverlay(g, this, ClientRectangle, false);
        } else {
            TextRenderer.DrawText(g, Text, Font, ClientRectangle, txt, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
        }
    }
}

public class RoundCard : GroupBox {
    public int Radius = 12;
    private Bitmap titleCache;
    private string titleKey;
    public Color CardColor = Color.Empty;
    public Color BorderColor = Color.Empty;
    public Color TitleColor = Color.Empty;
    public override Rectangle DisplayRectangle { get { return new Rectangle(6, 22, Math.Max(1, Width - 12), Math.Max(1, Height - 28)); } }
    public RoundCard() {
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer, true);
    }
    protected override void Dispose(bool disposing) {
        try { if (titleCache != null) { titleCache.Dispose(); titleCache = null; } } catch { }
        base.Dispose(disposing);
    }
    private int rgnW = -1, rgnH = -1;
    private bool rgnOn;

    /// <summary>В стиле блоков 2 окно карточки обрезается по срезу угла, чтобы подложки не вылезали.</summary>
    private void SyncRegion() {
        bool need = CrtTheme.Enabled && CrtTheme.AltCards;
        if (!need) {
            if (rgnOn) { Region = null; rgnOn = false; rgnW = rgnH = -1; }
            return;
        }
        if (rgnOn && rgnW == Width && rgnH == Height) return;
        if (Width < 8 || Height < 8) return;
        rgnOn = true; rgnW = Width; rgnH = Height;
        try {
            const int cut = 22;
            int rx = Width - 1, ry = Height - 1;
            using (var gp = new GraphicsPath()) {
                gp.AddPolygon(new[] {
                    new Point(0, 0), new Point(rx, 0), new Point(rx, Math.Max(0, ry - cut)),
                    new Point(Math.Max(0, rx - cut), ry), new Point(0, ry)
                });
                var old = Region;
                Region = new Region(gp);
                if (old != null) old.Dispose();
            }
        } catch { }
    }
    protected override void OnPaint(PaintEventArgs e) {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        bool crt = CrtTheme.Enabled;
        SyncRegion();
        g.Clear(ThemePalette.Bg);
        var r = new Rectangle(0, 0, Width - 1, Height - 1);
        Color cc = (CardColor != Color.Empty) ? CardColor : ThemePalette.Card;
        Color bc = (BorderColor != Color.Empty) ? BorderColor : ThemePalette.CardBorder;
        Color titleBg = cc;
        if (crt && CrtTheme.AltCards) {
            g.SmoothingMode = SmoothingMode.None;
            const int cut = 22;
            int rx = Width - 1, ry = Height - 1;
            var pts = new[] {
                new Point(0, 0), new Point(rx, 0), new Point(rx, Math.Max(0, ry - cut)),
                new Point(Math.Max(0, rx - cut), ry), new Point(0, ry)
            };
            using (var b = new SolidBrush(cc)) g.FillPolygon(b, pts);
            using (var pen = new Pen(Color.FromArgb(110, 0, 0, 0), 6f)) g.DrawPolygon(pen, pts);
            using (var p = new Pen(bc, 1f)) g.DrawPolygon(p, pts);
            using (var pen = new Pen(CrtTheme.Accent, 3f)) {
                g.DrawLine(pen, 1, 1, 26, 1);
                g.DrawLine(pen, 1, 1, 1, 26);
            }
            using (var b = new SolidBrush(Color.FromArgb(153, 255, 255, 255))) g.FillRectangle(b, Width - 41, 0, 40, 2);
            using (var pen = new Pen(CrtTheme.AccentPressed, 1f)) g.DrawLine(pen, 2, 21, Width - 3, 21);
        } else {
            using (var path = UiDraw.RoundRect(r, crt ? 3 : Radius)) {
                using (var b = new SolidBrush(cc)) g.FillPath(b, path);
                if (crt) {
                    using (var inner = UiDraw.RoundRect(new Rectangle(2, 2, Math.Max(1, Width - 5), Math.Max(1, Height - 5)), 2))
                    using (var ip = new Pen(Color.FromArgb(46, CrtTheme.Glow), 1f)) g.DrawPath(ip, inner);
                }
                using (var p = new Pen(bc, 1f)) g.DrawPath(p, path);
            }
        }
        if (!string.IsNullOrEmpty(Text)) {
            if (crt) {
                Color tc = (TitleColor != Color.Empty) ? TitleColor : CrtTheme.Accent;
                string t = Text.ToUpperInvariant();
                string key = t + "|" + tc.ToArgb() + "|" + titleBg.ToArgb() + "|" + CrtTheme.Bloom + "|" + CrtTheme.TitleFace;
                if (titleCache == null || titleKey != key) {
                    if (titleCache != null) titleCache.Dispose();
                    titleKey = key;
                    using (var f = CrtTheme.TitleFont(9.5f, FontStyle.Bold)) {
                        int tw = 0;
                        foreach (char ch in t)
                            tw += TextRenderer.MeasureText(ch.ToString(), f, new Size(int.MaxValue, int.MaxValue), TextFormatFlags.NoPadding).Width + 2;
                        int th = Math.Max(f.Height + 4, 18);
                        var bmp = new Bitmap(Math.Max(1, tw + 8), Math.Max(1, th + 4), System.Drawing.Imaging.PixelFormat.Format32bppPArgb);
                        using (var tg = Graphics.FromImage(bmp)) {
                            tg.Clear(titleBg);
                            CrtFx.SpacedText(tg, t, f, 2, 2, tc, cc, 2);
                        }
                        titleCache = bmp;
                    }
                }
                int jx = CrtFx.JitterOffset((GetHashCode() & 0x7fffffff) % 10000);
                if (titleCache != null) g.DrawImageUnscaled(titleCache, (CrtTheme.AltCards ? 8 : 14) + jx, 2);
            } else {
                Color tc = (TitleColor != Color.Empty) ? TitleColor : ThemePalette.Muted;
                using (var f = new Font("Segoe UI", 9.5f, FontStyle.Bold)) {
                    TextRenderer.DrawText(g, Text, f, new Point(16, 3), tc, TextFormatFlags.Left);
                }
            }
        }
    }
}

public class InputField : Panel {
    public readonly TextBox Box;
    public Color FillColor = Color.Empty;
    public Color BorderColor = Color.Empty;
    public int Radius = 6;
    private readonly System.Collections.Generic.List<Control> inner = new System.Collections.Generic.List<Control>();
    public InputField() {
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor, true);
        Box = new TextBox { BorderStyle = BorderStyle.None, Font = new Font("Segoe UI", 9f), BackColor = ThemePalette.InputBack, ForeColor = ThemePalette.Text };
        Controls.Add(Box);
        Box.GotFocus += delegate { Invalidate(); };
        Box.LostFocus += delegate { Invalidate(); };
    }
    public void AddInnerButton(Control c) { inner.Add(c); Controls.Add(c); LayoutInner(); }
    public void LayoutInner() {
        int right = Width - 4;
        for (int i = inner.Count - 1; i >= 0; i--) {
            var b = inner[i];
            if (!b.Visible) continue;
            b.Location = new Point(right - b.Width, (Height - b.Height) / 2);
            right -= b.Width + 2;
        }
        int left = 8;
        Box.Location = new Point(left, (Height - Box.Height) / 2);
        Box.Width = Math.Max(10, right - left - 2);
    }
    protected override void OnLayout(LayoutEventArgs e) { base.OnLayout(e); LayoutInner(); }
    protected override void OnPaint(PaintEventArgs e) {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        bool crt = CrtTheme.Enabled;
        Color bg = (BackColor == Color.Transparent || BackColor == Color.Empty) ? ThemePalette.Card : BackColor;
        g.Clear(bg);
        Color fill = (FillColor != Color.Empty) ? FillColor : ThemePalette.InputBack;
        Color bc = (BorderColor != Color.Empty) ? BorderColor : ThemePalette.InputBorder;
        if (Box.Focused) bc = crt ? CrtTheme.Accent : ThemePalette.Accent;
        var r = new Rectangle(0, 0, Width - 1, Height - 1);
        bool alt = crt && CrtTheme.AltCards;
        using (var path = alt ? UiDraw.CutRect(r, 8) : UiDraw.RoundRect(r, crt ? 2 : Radius)) {
            using (var b = new SolidBrush(fill)) g.FillPath(b, path);
            if (crt && Box.Focused) {
                using (var pg = new Pen(Color.FromArgb(80, CrtTheme.Accent), 3f)) g.DrawPath(pg, path);
            }
            using (var p = new Pen(bc, 1f)) g.DrawPath(p, path);
        }
    }
}

public class RoundProgress : Control {
    private int _min = 0, _max = 100, _value = 0;
    private string _style = "Blocks";
    private int _offset = 0;
    private Timer _timer;
    public int Minimum { get { return _min; } set { _min = value; Invalidate(); } }
    public int Maximum { get { return _max; } set { _max = value; Invalidate(); } }
    public int Value { get { return _value; } set { _value = Math.Max(_min, Math.Min(_max, value)); Invalidate(); } }
    public string Style { get { return _style; } set { _style = (value == null ? "Blocks" : value); UpdateTimer(); Invalidate(); } }
    public int MarqueeAnimationSpeed { get; set; }
    public Color TrackColor = Color.Empty;
    public Color FillStart = Color.Empty;
    public Color FillEnd = Color.Empty;
    public RoundProgress() {
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.SupportsTransparentBackColor | ControlStyles.ResizeRedraw, true);
        MarqueeAnimationSpeed = 30;
        _timer = new Timer();
        _timer.Interval = 40;
        _timer.Tick += delegate { _offset = (_offset + 10) % (Width + 160); Invalidate(); };
    }
    private void UpdateTimer() { if (_timer == null) return; if (_style == "Marquee") _timer.Start(); else _timer.Stop(); }
    protected override void OnPaint(PaintEventArgs e) {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        bool crt = CrtTheme.Enabled;
        Color bg = (BackColor == Color.Transparent || BackColor == Color.Empty) ? ThemePalette.Bg : BackColor;
        g.Clear(bg);
        int rad = crt ? 2 : Math.Min(Height / 2, 12);
        var full = new Rectangle(0, 0, Width - 1, Height - 1);
        Color tc = (TrackColor != Color.Empty) ? TrackColor : ThemePalette.InputBack;
        Color fs = (FillStart != Color.Empty) ? FillStart : ThemePalette.Accent;
        Color fe = (FillEnd != Color.Empty) ? FillEnd : ThemePalette.Accent;
        using (var track = UiDraw.RoundRect(full, rad)) {
            using (var b = new SolidBrush(tc)) g.FillPath(b, track);
            g.SetClip(track);
            if (_style == "Marquee") {
                int seg = Math.Max(80, Width / 3);
                int x = _offset - seg;
                if (crt) {
                    using (var glow = new SolidBrush(Color.FromArgb(70, fs))) g.FillRectangle(glow, new Rectangle(x - 3, 0, seg + 6, Height));
                    using (var b2 = new SolidBrush(Color.FromArgb(230, fs))) g.FillRectangle(b2, new Rectangle(x, 1, seg, Height - 2));
                } else {
                    using (var b2 = new SolidBrush(Color.FromArgb(230, fs))) g.FillRectangle(b2, new Rectangle(x, 0, seg, Height));
                }
            } else {
                double pct = (double)(_value - _min) / Math.Max(1, (_max - _min));
                int w = (int)(Width * pct);
                if (w > 3) {
                    if (crt) {
                        int segW = 8, gap = 2;
                        using (var b0 = new SolidBrush(Color.FromArgb(56, fs))) g.FillRectangle(b0, new Rectangle(0, 0, w - 1, Height - 1));
                        for (int sx = 0; sx < w - 1; sx += segW + gap) {
                            int ww = Math.Min(segW, w - 1 - sx);
                            if (ww < 1) break;
                            using (var b2 = new SolidBrush(fs)) g.FillRectangle(b2, new Rectangle(sx, 2, ww, Math.Max(1, Height - 4)));
                        }
                    } else {
                        using (var lg = new LinearGradientBrush(new Rectangle(0, 0, Math.Max(w, 2), Height), fs, fe, 0f)) g.FillRectangle(lg, new Rectangle(0, 0, w - 1, Height - 1));
                    }
                }
            }
            g.ResetClip();
        }
        if (crt) {
            using (var p = new Pen(Color.FromArgb(130, CrtTheme.CardBorder), 1f)) g.DrawRectangle(p, 0, 0, Width - 1, Height - 1);
            CrtFx.PaintOverlay(g, this, ClientRectangle, false);
        }
    }
}
