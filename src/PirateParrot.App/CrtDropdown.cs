using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace PirateParrot.App
{
    /// <summary>Выпадающий список в стиле темы: и закрытая часть, и раскрытый список рисуются самим контролом
    /// (без системного ComboBox) — поэтому нет белого мигания при наведении и рывков прокрутки окна настроек.</summary>
    public class CrtDropdown : Control
    {
        private readonly List<object> items = new List<object>();
        private int selectedIndex = -1;
        private CrtDropList drop;

        public event EventHandler SelectedIndexChanged;

        public CrtDropdown()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            Size = new Size(200, 24);
            Cursor = Cursors.Hand;
            TabStop = false;
        }

        public List<object> Items { get { return items; } }

        public int SelectedIndex
        {
            get { return selectedIndex; }
            set
            {
                int v = items.Count == 0 ? -1 : Math.Max(-1, Math.Min(items.Count - 1, value));
                if (v == selectedIndex) return;
                selectedIndex = v;
                Invalidate();
                EventHandler h = SelectedIndexChanged;
                if (h != null) h(this, EventArgs.Empty);
            }
        }

        public object SelectedItem { get { return selectedIndex >= 0 && selectedIndex < items.Count ? items[selectedIndex] : null; } }

        public string SelectedText
        {
            get
            {
                object it = SelectedItem;
                return it == null ? "" : Convert.ToString(it);
            }
        }

        internal int RowHeight { get { return Math.Max(18, Font.Height + 6); } }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            Color bg, fg, border, arrow;
            if (CrtTheme.Enabled)
            {
                bg = CrtTheme.InputBg; fg = CrtTheme.Text; border = CrtTheme.CardBorder; arrow = CrtTheme.Accent;
            }
            else
            {
                bg = (BackColor.IsEmpty || BackColor == Color.Transparent) ? SystemColors.Window : BackColor;
                fg = (ForeColor.IsEmpty || ForeColor == Color.Transparent) ? SystemColors.WindowText : ForeColor;
                border = UiDraw.Mix(bg, fg, 0.35f);
                arrow = fg;
            }
            using (var br = new SolidBrush(bg))
                g.FillRectangle(br, ClientRectangle);
            using (var pen = new Pen(border, 1f))
                g.DrawRectangle(pen, 0, 0, Width - 1, Height - 1);
            var tr = new Rectangle(6, 0, Math.Max(0, Width - 26), Height);
            TextRenderer.DrawText(g, SelectedText, Font, tr, fg, bg, TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix | TextFormatFlags.EndEllipsis);
            using (var pen = new Pen(arrow, 1.6f))
            {
                int ax = Width - 16;
                int ay = Height / 2 - 2;
                g.DrawLine(pen, ax, ay, ax + 4, ay + 4);
                g.DrawLine(pen, ax + 8, ay, ax + 4, ay + 4);
            }
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            if (e.Button == MouseButtons.Left) ToggleDrop();
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);
            if (e.KeyCode == Keys.Down) { SelectedIndex = selectedIndex + 1; e.Handled = true; }
            else if (e.KeyCode == Keys.Up) { SelectedIndex = selectedIndex - 1; e.Handled = true; }
            else if (e.KeyCode == Keys.Space || e.KeyCode == Keys.Enter) { ToggleDrop(); e.Handled = true; }
        }

        private void ToggleDrop()
        {
            if (drop != null && !drop.IsDisposed && drop.Visible) { drop.Close(); return; }
            if (items.Count == 0) return;
            try
            {
                Form owner = FindForm();
                int rowH = RowHeight;
                Rectangle wa = Screen.FromControl(this).WorkingArea;
                int h = Math.Min(items.Count * rowH + 2, Math.Max(40, Math.Min(380, wa.Height - 8)));
                Point below = PointToScreen(new Point(0, Height));
                int y = below.Y;
                if (y + h > wa.Bottom)
                {
                    Point top = PointToScreen(new Point(0, 0));
                    y = Math.Max(wa.Top, top.Y - h - 2);
                }
                drop = new CrtDropList(this, rowH);
                drop.StartPosition = FormStartPosition.Manual;
                drop.Bounds = new Rectangle(below.X, y, Width, h);
                drop.Show(owner);
                drop.Activate();
            }
            catch { }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                try { if (drop != null && !drop.IsDisposed) drop.Close(); } catch { }
                drop = null;
            }
            base.Dispose(disposing);
        }
    }

    /// <summary>Раскрытый список для CrtDropdown: своё окно, свои цвета, без системной полосы прокрутки и рамки.</summary>
    internal sealed class CrtDropList : Form
    {
        private readonly CrtDropdown owner;
        private readonly int rowH;
        private int hover = -1;

        public CrtDropList(CrtDropdown owner, int rowH)
        {
            this.owner = owner;
            this.rowH = rowH;
            FormBorderStyle = FormBorderStyle.None;
            ShowInTaskbar = false;
            ControlBox = false;
            MinimizeBox = false;
            MaximizeBox = false;
            KeyPreview = true;
            Text = "";
            DoubleBuffered = true;
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer, true);
            Font = owner.Font;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            bool crt = CrtTheme.Enabled;
            Color bg = crt ? CrtTheme.InputBg : SystemColors.Window;
            Color fg = crt ? CrtTheme.Text : SystemColors.WindowText;
            Color border = crt ? CrtTheme.CardBorder : SystemColors.ControlDark;
            using (var br = new SolidBrush(bg))
                g.FillRectangle(br, ClientRectangle);
            int n = owner.Items.Count;
            for (int i = 0; i < n; i++)
            {
                int y = 1 + i * rowH;
                if (y + rowH > Height - 1) break;
                bool isHover = i == hover;
                bool isSel = i == owner.SelectedIndex;
                Color rowBg = bg;
                if (isHover || isSel)
                {
                    rowBg = crt ? UiDraw.Mix(CrtTheme.InputBg, CrtTheme.Accent, isHover ? 0.22f : 0.12f) : SystemColors.Highlight;
                    using (var br = new SolidBrush(rowBg))
                        g.FillRectangle(br, 1, y, Width - 2, rowH);
                }
                Color rowFg = (!crt && isHover) ? SystemColors.HighlightText : fg;
                var tr = new Rectangle(6, y, Math.Max(0, Width - 12), rowH);
                TextRenderer.DrawText(g, Convert.ToString(owner.Items[i]), Font, tr, rowFg, rowBg, TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix | TextFormatFlags.EndEllipsis);
            }
            using (var pen = new Pen(border, 1f))
                g.DrawRectangle(pen, 0, 0, Width - 1, Height - 1);
        }

        private int IndexAt(int y)
        {
            if (y < 1) return -1;
            int idx = (y - 1) / rowH;
            return (idx >= 0 && idx < owner.Items.Count) ? idx : -1;
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            int idx = IndexAt(e.Y);
            if (idx != hover) { hover = idx; Invalidate(); }
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            if (hover != -1) { hover = -1; Invalidate(); }
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            int idx = IndexAt(e.Y);
            Close();
            if (idx >= 0) owner.SelectedIndex = idx;
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);
            if (e.KeyCode == Keys.Escape) { Close(); e.Handled = true; }
        }

        protected override void OnDeactivate(EventArgs e)
        {
            base.OnDeactivate(e);
            Close();
        }
    }
}
