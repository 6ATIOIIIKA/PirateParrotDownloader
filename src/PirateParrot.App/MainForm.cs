using System;
using System.Drawing;
using System.Windows.Forms;

namespace PirateParrot.App
{
    public class MainForm : Form
    {
        private RoundCard groupMode, groupIO, groupParams;
        private RadioButton rb1, rb2, rb3, rb4;
        private TextBox urlBox, folderBox;
        private RoundButton btnPaste, btnBrowse, btnHelp, btnTheme, btnDonate, btnStart, btnCancel, btnExit;
        private Label lblUrl, lblFolder, lblHint, statusLabel;
        private RichTextBox logBox;
        private RoundProgress progressBar;
        private bool dark;

        public MainForm()
        {
            Text = "PirateParrotDownloader   v0.0.31";
            Size = new Size(1000, 720);
            MinimumSize = new Size(820, 600);
            StartPosition = FormStartPosition.CenterScreen;
            Font = new Font("Segoe UI", 9f);
            BackColor = Color.FromArgb(245, 245, 245);
            Padding = new Padding(12);
            BuildUi();
            UpdateModePanels();
            ApplyTheme(false);
        }

        private void BuildUi()
        {
            groupMode = new RoundCard { Text = "Режим", Location = new Point(12, 12), Size = new Size(960, 60), Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right };
            Controls.Add(groupMode);

            rb1 = MakeRadio("1. Скачать видео целиком", 15); rb1.Checked = true;
            rb2 = MakeRadio("2. Скачать и нарезать на части", 255);
            rb3 = MakeRadio("3. Скачать только звук (MP3)", 485);
            rb4 = MakeRadio("4. Скачать фрагмент по таймкоду", 715);
            groupMode.Controls.AddRange(new Control[] { rb1, rb2, rb3, rb4 });

            groupIO = new RoundCard { Text = "Ссылка и папка", Location = new Point(12, 82), Size = new Size(960, 100), Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right };
            Controls.Add(groupIO);

            lblUrl = new Label { Text = "Ссылка:", Location = new Point(15, 27), Size = new Size(60, 20) };
            groupIO.Controls.Add(lblUrl);
            urlBox = new TextBox { Location = new Point(80, 24), Size = new Size(760, 25), Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right, Font = new Font("Segoe UI", 9f) };
            groupIO.Controls.Add(urlBox);
            btnPaste = new RoundButton { Text = "Вставить", Location = new Point(850, 23), Size = new Size(95, 27), Anchor = AnchorStyles.Top | AnchorStyles.Right };
            groupIO.Controls.Add(btnPaste);

            lblFolder = new Label { Text = "Папка:", Location = new Point(15, 63), Size = new Size(60, 20) };
            groupIO.Controls.Add(lblFolder);
            folderBox = new TextBox { Location = new Point(80, 60), Size = new Size(760, 25), Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right, Font = new Font("Segoe UI", 9f) };
            groupIO.Controls.Add(folderBox);
            btnBrowse = new RoundButton { Text = "Обзор...", Location = new Point(850, 59), Size = new Size(95, 27), Anchor = AnchorStyles.Top | AnchorStyles.Right };
            groupIO.Controls.Add(btnBrowse);

            groupParams = new RoundCard { Text = "Параметры режима", Location = new Point(12, 192), Size = new Size(960, 140), Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right };
            Controls.Add(groupParams);
            lblHint = new Label { Location = new Point(15, 30), Size = new Size(920, 90), ForeColor = Color.DimGray };
            groupParams.Controls.Add(lblHint);

            logBox = new RichTextBox { Location = new Point(12, 342), Size = new Size(960, 190), Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right, ReadOnly = true, BorderStyle = BorderStyle.FixedSingle, BackColor = Color.White };
            Controls.Add(logBox);

            progressBar = new RoundProgress { Location = new Point(12, 540), Size = new Size(960, 18), Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right, Maximum = 100, Value = 0 };
            Controls.Add(progressBar);

            statusLabel = new Label { Text = "Готов к работе.", Location = new Point(12, 566), Size = new Size(500, 18), Anchor = AnchorStyles.Bottom | AnchorStyles.Left, ForeColor = Color.DimGray };
            Controls.Add(statusLabel);

            btnHelp = new RoundButton { Text = "?", Location = new Point(12, 590), Size = new Size(34, 34), Anchor = AnchorStyles.Bottom | AnchorStyles.Left };
            btnTheme = new RoundButton { Text = "Тёмная тема", Location = new Point(52, 590), Size = new Size(120, 34), Anchor = AnchorStyles.Bottom | AnchorStyles.Left };
            btnDonate = new RoundButton { Text = "☕ Поддержать", Location = new Point(178, 590), Size = new Size(150, 34), Anchor = AnchorStyles.Bottom | AnchorStyles.Left };
            btnExit = new RoundButton { Text = "Выход", Location = new Point(12, 590), Size = new Size(0, 0) };
            btnStart = new RoundButton { Text = "Старт", Location = new Point(708, 590), Size = new Size(120, 34), Anchor = AnchorStyles.Bottom | AnchorStyles.Right };
            btnCancel = new RoundButton { Text = "Отмена", Location = new Point(834, 590), Size = new Size(120, 34), Anchor = AnchorStyles.Bottom | AnchorStyles.Right, Enabled = false };
            Controls.AddRange(new Control[] { btnHelp, btnTheme, btnDonate, btnStart, btnCancel });

            btnTheme.Click += delegate { ApplyTheme(!dark); };
            btnExit.Click += delegate { Close(); };
            rb1.CheckedChanged += delegate { UpdateModePanels(); };
            rb2.CheckedChanged += delegate { UpdateModePanels(); };
            rb3.CheckedChanged += delegate { UpdateModePanels(); };
            rb4.CheckedChanged += delegate { UpdateModePanels(); };
            btnPaste.Click += delegate { try { if (Clipboard.ContainsText()) urlBox.Text = Clipboard.GetText(); } catch { } };
        }

        private RadioButton MakeRadio(string text, int x)
        {
            return new RadioButton { Text = text, Location = new Point(x, 25), Size = new Size(235, 22) };
        }

        private void UpdateModePanels()
        {
            int m = rb1.Checked ? 1 : rb2.Checked ? 2 : rb3.Checked ? 3 : 4;
            switch (m)
            {
                case 1: lblHint.Text = "Скачивание видео целиком (MP4, лучшее качество), без дополнительных параметров."; break;
                case 2: lblHint.Text = "Скачать целиком и нарезать на равные части. Длина куска по умолчанию 00:20:00."; break;
                case 3: lblHint.Text = "Скачать только звук и конвертировать в MP3. Опция — вырезать фрагмент по таймкоду."; break;
                case 4: lblHint.Text = "Скачать фрагмент видео по таймкоду: Начало и Длительность."; break;
            }
        }

        private void ApplyTheme(bool isDark)
        {
            dark = isDark;
            ThemePalette.Dark = isDark;
            Color bg = isDark ? Color.FromArgb(30, 33, 36) : Color.FromArgb(245, 245, 245);
            Color card = isDark ? Color.FromArgb(40, 44, 48) : Color.White;
            Color border = isDark ? Color.FromArgb(60, 66, 72) : Color.FromArgb(228, 232, 236);
            Color text = isDark ? Color.FromArgb(230, 236, 240) : Color.FromArgb(31, 42, 51);
            Color muted = isDark ? Color.FromArgb(150, 160, 168) : Color.FromArgb(107, 120, 133);
            Color inputBack = isDark ? Color.FromArgb(56, 60, 65) : Color.White;
            Color inputBorder = isDark ? Color.FromArgb(70, 76, 82) : Color.FromArgb(180, 188, 195);
            Color logbg = isDark ? Color.FromArgb(36, 40, 44) : Color.White;

            ThemePalette.Bg = bg; ThemePalette.Card = card; ThemePalette.CardBorder = border;
            ThemePalette.Text = text; ThemePalette.Muted = muted; ThemePalette.InputBack = inputBack;
            ThemePalette.InputBorder = inputBorder; ThemePalette.LogBg = logbg;

            BackColor = bg;
            foreach (var cardCtl in new Control[] { groupMode, groupIO, groupParams })
            {
                ((RoundCard)cardCtl).CardColor = card;
                ((RoundCard)cardCtl).BorderColor = border;
                ((RoundCard)cardCtl).TitleColor = muted;
            }
            foreach (var rb in new[] { rb1, rb2, rb3, rb4 }) rb.ForeColor = text;
            lblUrl.ForeColor = text; lblFolder.ForeColor = text; statusLabel.ForeColor = muted;
            lblHint.ForeColor = muted;
            urlBox.BackColor = inputBack; urlBox.ForeColor = text;
            folderBox.BackColor = inputBack; folderBox.ForeColor = text;
            logBox.BackColor = logbg; logBox.ForeColor = text;

            foreach (var b in new[] { btnPaste, btnBrowse, btnHelp, btnTheme, btnDonate, btnCancel })
            {
                b.FillColor = isDark ? Color.FromArgb(52, 57, 62) : Color.FromArgb(242, 245, 247);
                b.BorderColor = isDark ? Color.FromArgb(72, 78, 84) : Color.FromArgb(210, 218, 224);
                b.TextColor = text;
                b.HoverFill = isDark ? Color.FromArgb(62, 68, 74) : Color.FromArgb(233, 239, 242);
            }
            btnStart.FillColor = Color.FromArgb(16, 178, 126);
            btnStart.BorderColor = Color.FromArgb(16, 178, 126);
            btnStart.TextColor = Color.White;
            btnStart.HoverFill = Color.FromArgb(20, 199, 140);
            btnStart.PressedFill = Color.FromArgb(13, 156, 110);

            btnTheme.Text = isDark ? "Светлая тема" : "Тёмная тема";
            Invalidate(true);
        }
    }
}
