using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace PirateParrot.App
{
    /// <summary>Чекбокс в стиле «Механикус»: рамка-квадрат и галочка в цвете темы вместо системного белого квадрата.</summary>
    public class CrtCheckBox : CheckBox
    {
        private const int Glyph = 13;
        private const int Gap = 6;

        public CrtCheckBox()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        }

        /// <summary>Ширина под текст с учётом собственной отрисовки, чтобы AutoSize не резал подпись троеточием.</summary>
        public override Size GetPreferredSize(Size proposedSize)
        {
            if (!CrtTheme.Enabled) return base.GetPreferredSize(proposedSize);
            Size ts = TextRenderer.MeasureText(Text ?? "", Font, new Size(int.MaxValue, int.MaxValue), TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix);
            return new Size(1 + Glyph + Gap + ts.Width + 3, Math.Max(ts.Height + 2, 18));
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            if (!CrtTheme.Enabled) { base.OnPaint(e); return; }
            var g = e.Graphics;
            Color bg = (BackColor.IsEmpty || BackColor == Color.Transparent) ? CrtTheme.Card : BackColor;
            Color fg = (ForeColor.IsEmpty || ForeColor == Color.Transparent) ? CrtTheme.Text : ForeColor;
            Color acc = CrtTheme.Accent;
            g.Clear(bg);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            int bs = Glyph;
            int top = (Height - bs) / 2;
            var box = new Rectangle(1, top, bs, bs);
            using (var pen = new Pen(UiDraw.Mix(bg, acc, 0.55f), 1f))
                g.DrawRectangle(pen, box);
            if (Checked)
            {
                using (var pen = new Pen(acc, 2f))
                {
                    pen.StartCap = LineCap.Round;
                    pen.EndCap = LineCap.Round;
                    g.DrawLine(pen, box.Left + 3, box.Top + 6, box.Left + 5, box.Top + 9);
                    g.DrawLine(pen, box.Left + 5, box.Top + 9, box.Left + 10, box.Top + 3);
                }
            }
            int tx = box.Right + Gap;
            var tr = new Rectangle(tx, 0, Math.Max(0, Width - tx), Height);
            var flags = TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix | TextFormatFlags.NoPadding | TextFormatFlags.EndEllipsis;
            CrtFx.Text(g, Text, Font, tr, fg, bg, flags);
        }
    }

    /// <summary>Радиокнопка в стиле «Механикус»: колечко и точка в цвете темы.</summary>
    public class CrtRadioButton : RadioButton
    {
        private const int Glyph = 13;
        private const int Gap = 6;

        public CrtRadioButton()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        }

        /// <summary>Ширина под текст с учётом собственной отрисовки, чтобы AutoSize не резал подпись троеточием.</summary>
        public override Size GetPreferredSize(Size proposedSize)
        {
            if (!CrtTheme.Enabled) return base.GetPreferredSize(proposedSize);
            Size ts = TextRenderer.MeasureText(Text ?? "", Font, new Size(int.MaxValue, int.MaxValue), TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix);
            return new Size(1 + Glyph + Gap + ts.Width + 3, Math.Max(ts.Height + 2, 18));
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            if (!CrtTheme.Enabled) { base.OnPaint(e); return; }
            var g = e.Graphics;
            Color bg = (BackColor.IsEmpty || BackColor == Color.Transparent) ? CrtTheme.Card : BackColor;
            Color fg = (ForeColor.IsEmpty || ForeColor == Color.Transparent) ? CrtTheme.Text : ForeColor;
            Color acc = CrtTheme.Accent;
            g.Clear(bg);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            int d = Glyph;
            int top = (Height - d) / 2;
            var circle = new Rectangle(1, top, d, d);
            using (var pen = new Pen(UiDraw.Mix(bg, acc, 0.55f), 1f))
                g.DrawEllipse(pen, circle);
            if (Checked)
            {
                var inner = new Rectangle(circle.X + 3, circle.Y + 3, d - 6, d - 6);
                using (var br = new SolidBrush(acc))
                    g.FillEllipse(br, inner);
            }
            int tx = circle.Right + Gap;
            var tr = new Rectangle(tx, 0, Math.Max(0, Width - tx), Height);
            var flags = TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix | TextFormatFlags.NoPadding | TextFormatFlags.EndEllipsis;
            CrtFx.Text(g, Text, Font, tr, fg, bg, flags);
        }
    }

    /// <summary>Текстовое поле в стиле темы: без системной рамки, рамка рисуется цветом темы.</summary>
    public class CrtTextBox : TextBox
    {
        private const int WM_PAINT = 0x000F;
        private const int EM_SETMARGINS = 0xD3;
        private const int EC_LEFTMARGIN = 0x1;
        private const int EC_RIGHTMARGIN = 0x2;

        [System.Runtime.InteropServices.DllImport("user32.dll", CharSet = System.Runtime.InteropServices.CharSet.Auto)]
        private static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, IntPtr lParam);

        public CrtTextBox()
        {
            BorderStyle = BorderStyle.None;
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            try { SendMessage(Handle, EM_SETMARGINS, (IntPtr)(EC_LEFTMARGIN | EC_RIGHTMARGIN), (IntPtr)((3 << 16) | 3)); } catch { }
        }

        protected override void WndProc(ref Message m)
        {
            base.WndProc(ref m);
            if (m.Msg == WM_PAINT && Width > 0 && Height > 0 && IsHandleCreated)
            {
                try
                {
                    Color bg = BackColor.IsEmpty ? SystemColors.Window : BackColor;
                    Color fg = ForeColor.IsEmpty ? SystemColors.ControlText : ForeColor;
                    Color bc = CrtTheme.Enabled ? CrtTheme.CardBorder : UiDraw.Mix(bg, fg, 0.35f);
                    using (var g = CreateGraphics())
                    using (var pen = new Pen(bc, 1f))
                        g.DrawRectangle(pen, 0, 0, Width - 1, Height - 1);
                }
                catch { }
            }
        }
    }

    /// <summary>Числовое поле в стиле темы: поле ввода + стрелки вверх/вниз цветом темы (замена NumericUpDown).</summary>
    public class CrtNumberBox : Control
    {
        private readonly TextBox edit;
        private int min, max = 100, inc = 1, val;

        public int Minimum { get { return min; } set { min = value; if (val < min) val = min; } }
        public int Maximum { get { return max; } set { max = value; if (val > max) val = max; } }
        public int Increment { get { return inc; } set { inc = Math.Max(1, value); } }

        public int Value
        {
            get { return val; }
            set
            {
                int v = Math.Max(min, Math.Min(max, value));
                SyncText(v);
                if (val == v) return;
                val = v;
                EventHandler h = ValueChanged;
                if (h != null) h(this, EventArgs.Empty);
            }
        }

        public event EventHandler ValueChanged;

        public CrtNumberBox()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            edit = new TextBox { BorderStyle = BorderStyle.None, TextAlign = HorizontalAlignment.Center, Text = "0" };
            edit.TextChanged += delegate
            {
                int v;
                if (int.TryParse(edit.Text.Trim(), out v) && v != val && v >= min && v <= max) Value = v;
            };
            edit.LostFocus += delegate { Commit(); };
            edit.KeyDown += delegate (object s, KeyEventArgs e)
            {
                if (e.KeyCode == Keys.Up) { Value = val + inc; e.Handled = true; }
                else if (e.KeyCode == Keys.Down) { Value = val - inc; e.Handled = true; }
                else if (e.KeyCode == Keys.Enter) { Commit(); e.SuppressKeyPress = true; }
            };
            Controls.Add(edit);
        }

        private void Commit()
        {
            int v;
            if (!int.TryParse(edit.Text.Trim(), out v)) v = val;
            Value = v;
            SyncText(val);
        }

        private void SyncText(int v)
        {
            string s = v.ToString();
            if (edit != null && edit.Text != s) edit.Text = s;
        }

        protected override void OnBackColorChanged(EventArgs e)
        {
            base.OnBackColorChanged(e);
            if (edit != null) edit.BackColor = BackColor;
        }

        protected override void OnForeColorChanged(EventArgs e)
        {
            base.OnForeColorChanged(e);
            if (edit != null) edit.ForeColor = ForeColor;
        }

        protected override void OnFontChanged(EventArgs e)
        {
            base.OnFontChanged(e);
            if (edit != null) edit.Font = Font;
            LayoutEdit();
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            LayoutEdit();
        }

        /// <summary>Поле ввода внутри рамки: с отступом от границ (рамка не съедается) и по центру по вертикали.</summary>
        private void LayoutEdit()
        {
            if (edit == null) return;
            int eh = edit.Height;
            if (eh <= 0) eh = 16;
            int y = Math.Max(2, (Height - eh) / 2);
            if (y + eh > Height - 1) y = Math.Max(1, Height - 1 - eh);
            edit.SetBounds(3, y, Math.Max(1, Width - 3 - 17), eh);
            edit.Invalidate();
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            if (e.X >= Width - 16)
            {
                Value = e.Y < Height / 2 ? val + inc : val - inc;
            }
            else if (edit != null) edit.Focus();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            Color bg = BackColor.IsEmpty ? SystemColors.Window : BackColor;
            Color fg = ForeColor.IsEmpty ? SystemColors.ControlText : ForeColor;
            Color border, arrow;
            if (CrtTheme.Enabled)
            {
                bg = CrtTheme.InputBg;
                border = CrtTheme.CardBorder;
                arrow = CrtTheme.Accent;
            }
            else
            {
                border = UiDraw.Mix(bg, fg, 0.35f);
                arrow = fg;
            }
            using (var br = new SolidBrush(bg))
                g.FillRectangle(br, ClientRectangle);
            using (var pen = new Pen(border, 1f))
                g.DrawRectangle(pen, 0, 0, Width - 1, Height - 1);
            int ax = Width - 9;
            int mid = Height / 2;
            using (var pen = new Pen(arrow, 1.4f))
            {
                g.DrawLine(pen, ax - 3, mid - 3, ax, mid - 6);
                g.DrawLine(pen, ax, mid - 6, ax + 3, mid - 3);
                g.DrawLine(pen, ax - 3, mid + 3, ax, mid + 6);
                g.DrawLine(pen, ax, mid + 6, ax + 3, mid + 3);
            }
        }
    }
}
