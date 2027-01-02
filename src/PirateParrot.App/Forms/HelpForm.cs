using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace PirateParrot.App
{
    public class HelpForm : Form
    {
        private class HelpBlock
        {
            public string Title;
            public string Body;
        }

        public HelpForm(string heading, string body)
        {
            bool crt = CrtTheme.Enabled;
            bool dark = ThemePalette.Dark;

            Color bg, card, border, text, muted, btnFill, btnBorder, btnHover, btnPressed;
            if (crt)
            {
                CrtTheme.Rebuild();
                bg = CrtTheme.Bg; card = CrtTheme.Card; border = CrtTheme.CardBorder; text = CrtTheme.Text; muted = CrtTheme.Muted;
                btnFill = UiDraw.Mix(CrtTheme.Card, CrtTheme.Accent, 0.06f);
                btnBorder = border;
                btnHover = UiDraw.Mix(CrtTheme.Card, CrtTheme.Accent, 0.18f);
                btnPressed = UiDraw.Darken(CrtTheme.Card, 0.25f);
            }
            else
            {
                bg = C(dark ? "#0F1419" : "#F4F6F8");
                card = C(dark ? "#1A2129" : "#FFFFFF");
                border = C(dark ? "#2A343D" : "#E4E8EC");
                text = C(dark ? "#E6EDF3" : "#1F2A33");
                muted = C(dark ? "#8B98A5" : "#6B7885");
                btnFill = C(dark ? "#232C35" : "#EDF1F4");
                btnBorder = C(dark ? "#33404B" : "#D9E0E6");
                btnHover = C(dark ? "#2C3742" : "#E2E9EE");
                btnPressed = C(dark ? "#1B232B" : "#D3DDE4");
            }

            Text = Loc.S("Справка", "Help");
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            ClientSize = new Size(600, 664);
            BackColor = bg;
            Font = new Font("Segoe UI", 10f);

            Color titleCol = crt ? CrtTheme.Accent : muted;

            var lblTitle = new CrtLabel { Text = heading, Location = new Point(16, 10), Size = new Size(568, 32), Font = new Font("Segoe UI", 15f, FontStyle.Bold), BackColor = bg, ForeColor = text };
            Controls.Add(lblTitle);

            var scrollPanel = new Panel { Location = new Point(12, 46), Size = new Size(576, 556), AutoScroll = true, BackColor = bg };
            Controls.Add(scrollPanel);

            var textFont = new Font("Segoe UI", 10.5f);
            int y = 0;
            foreach (var b in SplitBlocks(body))
            {
                Size measured = TextRenderer.MeasureText(b.Body, textFont, new Size(506, 0), TextFormatFlags.WordBreak | TextFormatFlags.NoPrefix);
                int textH = Math.Max(20, measured.Height + 6);
                int cardH = 30 + textH + 12;
                var cd = new RoundCard
                {
                    Text = b.Title,
                    Location = new Point(0, y),
                    Size = new Size(544, cardH),
                    BackColor = card,
                    CardColor = card,
                    BorderColor = border,
                    TitleColor = titleCol
                };
                var lbl = new CrtLabel { Text = b.Body, Location = new Point(16, 30), Size = new Size(508, textH), BackColor = card, ForeColor = text, Font = textFont };
                cd.Controls.Add(lbl);
                scrollPanel.Controls.Add(cd);
                y += cardH + 10;
            }

            var btnClose = new RoundButton { Text = Loc.S("Закрыть", "Close"), Location = new Point(240, 614), Size = new Size(120, 38), FillColor = btnFill, BorderColor = btnBorder, TextColor = text, HoverFill = btnHover, PressedFill = btnPressed, BackColor = bg };
            btnClose.Click += delegate { Close(); };
            Controls.Add(btnClose);

            CancelButton = btnClose;

            if (crt) CrtTheme.ApplyFonts(this, true, false);   // шрифт темы, без пользовательских шкал размера
            Invalidate(true);
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            WindowChrome.Apply(this);
        }

        /// <summary>Текст справки режется на блоки по пустой строке: первая строка абзаца — заголовок блока, остальное — его текст.</summary>
        private static List<HelpBlock> SplitBlocks(string body)
        {
            var list = new List<HelpBlock>();
            if (string.IsNullOrEmpty(body)) return list;
            string norm = body.Replace("\r\n", "\n").Replace('\r', '\n');
            foreach (var para in norm.Split(new[] { "\n\n" }, StringSplitOptions.RemoveEmptyEntries))
            {
                var lines = para.Split('\n');
                string title = lines[0].Trim();
                string rest = lines.Length > 1 ? string.Join("\n", lines, 1, lines.Length - 1).Trim() : "";
                if (title.Length == 0 || rest.Length == 0) continue;
                list.Add(new HelpBlock { Title = title, Body = rest });
            }
            return list;
        }

        private static Color C(string hex) { return ColorTranslator.FromHtml(hex); }
    }
}
