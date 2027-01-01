using System;
using System.Drawing;
using System.Windows.Forms;

namespace PirateParrot.App
{
    public class HelpForm : Form
    {
        public HelpForm(string heading, string body)
        {
            bool dark = ThemePalette.Dark;
            string bg = dark ? "#0F1419" : "#F4F6F8";
            string text = dark ? "#E6EDF3" : "#1F2A33";
            string btnFill = dark ? "#232C35" : "#EDF1F4";
            string btnBorder = dark ? "#33404B" : "#D9E0E6";
            string btnHover = dark ? "#2C3742" : "#E2E9EE";
            string btnPressed = dark ? "#1B232B" : "#D3DDE4";

            Text = Loc.S("Справка", "Help");
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            ClientSize = new Size(600, 660);
            BackColor = C(bg);
            Font = new Font("Segoe UI", 9f);

            var lblTitle = new Label { Text = heading, Location = new Point(20, 16), Size = new Size(560, 28), Font = new Font("Segoe UI", 13f, FontStyle.Bold), ForeColor = C(text), BackColor = C(bg) };
            Controls.Add(lblTitle);

            var bodyPanel = new Panel { Location = new Point(20, 52), Size = new Size(560, 556), AutoScroll = true, BackColor = C(bg) };
            Controls.Add(bodyPanel);
            var lblBody = new Label { Text = body, Location = new Point(0, 0), AutoSize = true, MaximumSize = new Size(525, 0), Font = new Font("Segoe UI", 9f), ForeColor = C(text), BackColor = C(bg) };
            bodyPanel.Controls.Add(lblBody);

            var btnClose = new RoundButton { Text = Loc.S("Закрыть", "Close"), Location = new Point(240, 612), Size = new Size(120, 38), FillColor = C(btnFill), BorderColor = C(btnBorder), TextColor = C(text), HoverFill = C(btnHover), PressedFill = C(btnPressed), BackColor = C(bg) };
            btnClose.Click += delegate { Close(); };
            Controls.Add(btnClose);

            CancelButton = btnClose;
        }

        private static Color C(string hex) { return ColorTranslator.FromHtml(hex); }
    }
}
