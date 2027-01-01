using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Diagnostics;
using System.Windows.Forms;

namespace PirateParrot.App
{
    public class DonateForm : Form
    {
        public const string DonateUrl = "https://pay.cloudtips.ru/p/a03c8496";
        private RoundButton btnCopy;
        private Timer copyTimer;

        public DonateForm()
        {
            bool dark = ThemePalette.Dark;
            string bg = dark ? "#0F1419" : "#F4F6F8";
            string text = dark ? "#E6EDF3" : "#1F2A33";
            string muted = dark ? "#8B98A5" : "#6B7885";
            string btnFill = dark ? "#232C35" : "#EDF1F4";
            string btnBorder = dark ? "#33404B" : "#D9E0E6";
            string btnHover = dark ? "#2C3742" : "#E2E9EE";
            string btnPressed = dark ? "#1B232B" : "#D3DDE4";
            string gold = "#E3AD2A", goldHover = "#EDBE48", goldPressed = "#CE9A1E", goldText = "#2A1E00";

            Text = Loc.S("Поддержать разработку", "Support development");
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            ClientSize = new Size(504, 466);
            BackColor = C(bg);
            Font = new Font("Segoe UI", 9f);

            var lblTitle = new Label { Text = Loc.S("Поддержать PirateParrotDownloader", "Support PirateParrotDownloader"), Location = new Point(20, 16), Size = new Size(464, 28), Font = new Font("Segoe UI", 13f, FontStyle.Bold), ForeColor = C(text), BackColor = C(bg) };
            Controls.Add(lblTitle);

            var lblDesc = new Label { Text = Loc.S("Программа полностью бесплатна. Если она экономит вам время, вы можете угостить разработчика кофе с печеньками через СБП или картой:", "The app is completely free. If it saves you time, you can treat the developer to coffee and cookies via SBP or a card:"), Location = new Point(20, 48), Size = new Size(464, 58), AutoSize = false, Font = new Font("Segoe UI", 9.5f), ForeColor = C(muted), BackColor = C(bg) };
            Controls.Add(lblDesc);

            var qrCard = new Panel { Location = new Point(147, 112), Size = new Size(210, 210), BackColor = Color.White };
            var gp = new GraphicsPath();
            int rr = 16;
            gp.AddArc(0, 0, rr, rr, 180, 90);
            gp.AddArc(210 - rr, 0, rr, rr, 270, 90);
            gp.AddArc(210 - rr, 210 - rr, rr, rr, 0, 90);
            gp.AddArc(0, 210 - rr, rr, rr, 90, 90);
            gp.CloseFigure();
            qrCard.Region = new Region(gp);
            Controls.Add(qrCard);

            var qrPic = new PictureBox { Location = new Point(10, 10), Size = new Size(190, 190), SizeMode = PictureBoxSizeMode.Zoom, BackColor = Color.White };
            qrPic.Image = Res.Image("qrCode.png");
            qrCard.Controls.Add(qrPic);

            var lblCap = new Label { Text = Loc.S("Наведите камеру телефона для быстрой оплаты по СБП.", "Point your phone camera at the code to pay quickly via SBP."), Location = new Point(20, 328), Size = new Size(464, 18), TextAlign = ContentAlignment.MiddleCenter, Font = new Font("Segoe UI", 8.5f), ForeColor = C(muted), BackColor = C(bg) };
            Controls.Add(lblCap);

            var btnOpen = new RoundButton { Text = Loc.S("Открыть страницу доната в браузере", "Open the donation page in the browser"), Location = new Point(20, 356), Size = new Size(320, 38), Font = new Font("Segoe UI", 9.5f, FontStyle.Bold), FillColor = C(gold), BorderColor = C(gold), TextColor = C(goldText), HoverFill = C(goldHover), PressedFill = C(goldPressed), BackColor = C(bg) };
            btnOpen.Click += delegate { try { Process.Start(new ProcessStartInfo { FileName = DonateUrl, UseShellExecute = true }); } catch { } };
            Controls.Add(btnOpen);

            btnCopy = new RoundButton { Text = Loc.S("Скопировать ссылку", "Copy the link"), Location = new Point(348, 356), Size = new Size(136, 38), FillColor = C(btnFill), BorderColor = C(btnBorder), TextColor = C(text), HoverFill = C(btnHover), PressedFill = C(btnPressed), BackColor = C(bg) };
            btnCopy.Click += delegate
            {
                try { Clipboard.SetText(DonateUrl); } catch { }
                btnCopy.Text = Loc.S("Скопировано ✓", "Copied ✓");
                btnCopy.Enabled = false;
                if (copyTimer != null) { try { copyTimer.Stop(); } catch { } }
                copyTimer = new Timer { Interval = 2000 };
                copyTimer.Tick += delegate { copyTimer.Stop(); btnCopy.Text = Loc.S("Скопировать ссылку", "Copy the link"); btnCopy.Enabled = true; };
                copyTimer.Start();
            };
            Controls.Add(btnCopy);

            var btnClose = new RoundButton { Text = Loc.S("Закрыть", "Close"), Location = new Point(192, 404), Size = new Size(120, 38), FillColor = C(btnFill), BorderColor = C(btnBorder), TextColor = C(text), HoverFill = C(btnHover), PressedFill = C(btnPressed), BackColor = C(bg) };
            btnClose.Click += delegate { Close(); };
            Controls.Add(btnClose);

            CancelButton = btnClose;
        }

        private static Color C(string hex) { return ColorTranslator.FromHtml(hex); }
    }
}
