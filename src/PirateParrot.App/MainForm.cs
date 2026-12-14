using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace PirateParrot.App
{
    public class MainForm : Form
    {
        private RoundCard groupMode, groupIO, groupParams;
        private RadioButton radioMode1, radioMode2, radioMode3, radioMode4;
        private TextBox urlBox, folderBox;
        private RoundButton btnPaste, btnBrowse, btnStart, btnCancel, btnTheme, btnHelp, btnDonate, btnExit;
        private RoundButton btnGetDur, btnAudioGetDur;
        private Label lblUrl, lblFolder, lblSeg, lblSegHint, lblMode2Hint, lblMode3Hint, lblMode4Hint;
        private Label lblStart, lblDur, lblTotalDur, lblEndTimeTitle, durationLabel, endTimeLabel;
        private Label lblAudioStart, lblAudioDur, lblAudioTotalDur, lblAudioEndTimeTitle, audioDurationLabel, audioEndTimeLabel;
        private Label statusLabel;
        private CheckBox chkAudioCut;
        private Panel panelMode1, panelMode2, panelMode3, panelMode4, panelAudioCut;
        private RichTextBox logBox;
        private RoundProgress progressBar;
        private TimeBox segTime, startTime, durTime, audioStartTime, audioDurTime;
        private bool dark;

        // Логика
        private string saveDir;
        private bool cancelRequested;
        private bool operationInProgress;
        private double videoDuration;
        private YtDlpHelper ytdlp;

        public MainForm()
        {
            Text = "PirateParrotDownloader   v0.0.31";
            var _ic = Res.Icon("parrot_head.ico");
            if (_ic != null) Icon = _ic;
            Size = new Size(1000, 720);
            MinimumSize = new Size(820, 600);
            StartPosition = FormStartPosition.CenterScreen;
            Font = new Font("Segoe UI", 9f);
            BackColor = Color.FromArgb(245, 245, 245);
            Padding = new Padding(12);
            BuildUi();
            UpdateModePanels();
            ApplyTheme(Settings.LoadTheme());
            InitLogic();
        }

        private void InitLogic()
        {
            ytdlp = new YtDlpHelper(AppPaths.YtDlp, t => WriteLog(t), SetStatus, UpdateProgress, () => cancelRequested);
            var savedPath = Settings.LoadSavePath();
            if (savedPath != null) folderBox.Text = savedPath;

            btnStart.Click += delegate { DoStart(); };
            btnCancel.Click += delegate { if (operationInProgress) { cancelRequested = true; SetStatus("Отмена..."); WriteLog("Запрошена отмена...", "DarkGreen"); } };
            btnGetDur.Click += delegate { FetchDuration(btnGetDur); };
            btnAudioGetDur.Click += delegate { FetchDuration(btnAudioGetDur); };

            urlBox.TextChanged += delegate
            {
                videoDuration = 0;
                durationLabel.Text = "--:--:--"; durationLabel.ForeColor = Color.Gray;
                audioDurationLabel.Text = "--:--:--"; audioDurationLabel.ForeColor = Color.Gray;
            };

            FormClosing += delegate (object s, FormClosingEventArgs e)
            {
                if (operationInProgress && !cancelRequested)
                {
                    e.Cancel = true;
                    MessageBox.Show(this, "Дождись завершения операции или нажми «Отмена».", "Подожди", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            };
        }

        private void BuildUi()
        {
            groupMode = new RoundCard { Text = "Режим", Location = new Point(12, 12), Size = new Size(960, 60), Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right };
            Controls.Add(groupMode);
            radioMode1 = MakeRadio("1. Скачать видео целиком", 15, true);
            radioMode2 = MakeRadio("2. Скачать и нарезать на части", 255, false);
            radioMode3 = MakeRadio("3. Скачать только звук (MP3)", 485, false);
            radioMode4 = MakeRadio("4. Скачать фрагмент по таймкоду", 715, false);
            groupMode.Controls.AddRange(new Control[] { radioMode1, radioMode2, radioMode3, radioMode4 });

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

            panelMode1 = new Panel { Dock = DockStyle.Fill, Visible = false };
            groupParams.Controls.Add(panelMode1);
            lblSeg = new Label { Text = "Длина куска:", Location = new Point(15, 30), Size = new Size(100, 20) };
            panelMode1.Controls.Add(lblSeg);
            segTime = NewTimeInput(120, 27);
            segTime.H.Text = "20";
            panelMode1.Controls.Add(segTime.Panel);
            lblSegHint = new Label { Text = "Введи часы, минуты и секунды. По умолчанию 00:20:00 (20 минут).", Location = new Point(15, 60), Size = new Size(900, 40) };
            panelMode1.Controls.Add(lblSegHint);

            panelMode2 = new Panel { Dock = DockStyle.Fill, Visible = true };
            groupParams.Controls.Add(panelMode2);
            lblMode2Hint = new Label { Text = "Скачивание видео целиком без дополнительных параметров.", Location = new Point(15, 30), Size = new Size(900, 40) };
            panelMode2.Controls.Add(lblMode2Hint);

            panelMode3 = new Panel { Dock = DockStyle.Fill, Visible = false };
            groupParams.Controls.Add(panelMode3);
            chkAudioCut = new CheckBox { Text = "Вырезать только фрагмент (по таймкоду)", Location = new Point(15, 25), Size = new Size(280, 22) };
            panelMode3.Controls.Add(chkAudioCut);
            lblMode3Hint = new Label { Text = "Режим 3: скачивание только звука и конвертация в MP3.", Location = new Point(15, 55), Size = new Size(900, 40) };
            panelMode3.Controls.Add(lblMode3Hint);
            panelAudioCut = new Panel { Location = new Point(15, 55), Size = new Size(930, 80), Visible = false };
            panelMode3.Controls.Add(panelAudioCut);
            lblAudioStart = new Label { Text = "Начало:", Location = new Point(0, 3), Size = new Size(50, 20) };
            panelAudioCut.Controls.Add(lblAudioStart);
            audioStartTime = NewTimeInput(55, 0);
            panelAudioCut.Controls.Add(audioStartTime.Panel);
            lblAudioDur = new Label { Text = "Длительность:", Location = new Point(215, 3), Size = new Size(85, 20) };
            panelAudioCut.Controls.Add(lblAudioDur);
            audioDurTime = NewTimeInput(305, 0);
            panelAudioCut.Controls.Add(audioDurTime.Panel);
            lblAudioTotalDur = new Label { Text = "Длительность видео:", Location = new Point(465, 3), Size = new Size(130, 20) };
            panelAudioCut.Controls.Add(lblAudioTotalDur);
            audioDurationLabel = new Label { Text = "--:--:--", Location = new Point(595, 3), Size = new Size(130, 20), Font = new Font("Segoe UI", 9f, FontStyle.Bold), ForeColor = Color.Gray };
            panelAudioCut.Controls.Add(audioDurationLabel);
            btnAudioGetDur = new RoundButton { Text = "Узнать длительность", Location = new Point(735, 0), Size = new Size(170, 25) };
            panelAudioCut.Controls.Add(btnAudioGetDur);
            lblAudioEndTimeTitle = new Label { Text = "Конец фрагмента:", Location = new Point(55, 35), Size = new Size(105, 20) };
            panelAudioCut.Controls.Add(lblAudioEndTimeTitle);
            audioEndTimeLabel = new Label { Text = "До конца видео", Location = new Point(165, 35), Size = new Size(130, 20), Font = new Font("Segoe UI", 9f, FontStyle.Bold), ForeColor = Color.DimGray };
            panelAudioCut.Controls.Add(audioEndTimeLabel);

            panelMode4 = new Panel { Dock = DockStyle.Fill, Visible = false };
            groupParams.Controls.Add(panelMode4);
            lblStart = new Label { Text = "Начало:", Location = new Point(15, 30), Size = new Size(50, 20) };
            panelMode4.Controls.Add(lblStart);
            startTime = NewTimeInput(70, 27);
            panelMode4.Controls.Add(startTime.Panel);
            lblDur = new Label { Text = "Длительность:", Location = new Point(230, 30), Size = new Size(85, 20) };
            panelMode4.Controls.Add(lblDur);
            durTime = NewTimeInput(320, 27);
            panelMode4.Controls.Add(durTime.Panel);
            lblTotalDur = new Label { Text = "Длительность видео:", Location = new Point(480, 30), Size = new Size(130, 20) };
            panelMode4.Controls.Add(lblTotalDur);
            durationLabel = new Label { Text = "--:--:--", Location = new Point(610, 30), Size = new Size(130, 20), Font = new Font("Segoe UI", 9f, FontStyle.Bold), ForeColor = Color.Gray };
            panelMode4.Controls.Add(durationLabel);
            btnGetDur = new RoundButton { Text = "Узнать длительность", Location = new Point(750, 26), Size = new Size(170, 27) };
            panelMode4.Controls.Add(btnGetDur);
            lblEndTimeTitle = new Label { Text = "Конец фрагмента:", Location = new Point(70, 60), Size = new Size(105, 20) };
            panelMode4.Controls.Add(lblEndTimeTitle);
            endTimeLabel = new Label { Text = "До конца видео", Location = new Point(180, 60), Size = new Size(130, 20), Font = new Font("Segoe UI", 9f, FontStyle.Bold), ForeColor = Color.DimGray };
            panelMode4.Controls.Add(endTimeLabel);
            lblMode4Hint = new Label { Text = "Начало — с какой секунды. Длительность — сколько качать ОТ начала.", Location = new Point(15, 90), Size = new Size(930, 40) };
            panelMode4.Controls.Add(lblMode4Hint);

            progressBar = new RoundProgress { Location = new Point(12, 342), Size = new Size(960, 22), Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right, Minimum = 0, Maximum = 100 };
            Controls.Add(progressBar);

            statusLabel = new Label { Text = "Готов к работе.", Location = new Point(12, 370), Size = new Size(960, 20), Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right, ForeColor = Color.DimGray };
            Controls.Add(statusLabel);

            logBox = new RichTextBox { Location = new Point(12, 404), Size = new Size(960, 204), Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right, Font = new Font("Consolas", 9f), ReadOnly = true, BackColor = Color.White, BorderStyle = BorderStyle.FixedSingle };
            Controls.Add(logBox);

            btnStart = new RoundButton { Text = "Старт", Location = new Point(12, 625), Size = new Size(200, 40), Anchor = AnchorStyles.Bottom | AnchorStyles.Left, Font = new Font("Segoe UI", 10f, FontStyle.Bold) };
            btnCancel = new RoundButton { Text = "Отмена", Location = new Point(230, 625), Size = new Size(150, 40), Anchor = AnchorStyles.Bottom | AnchorStyles.Left, Enabled = false };
            btnTheme = new RoundButton { Text = "Тёмная тема", Location = new Point(395, 625), Size = new Size(200, 40), Anchor = AnchorStyles.Bottom | AnchorStyles.Left };
            btnHelp = new RoundButton { Text = "?", Location = new Point(605, 625), Size = new Size(50, 40), Anchor = AnchorStyles.Bottom | AnchorStyles.Left, Font = new Font("Segoe UI", 12f, FontStyle.Bold) };
            btnDonate = new RoundButton { Text = "☕ Поддержать", Location = new Point(662, 625), Size = new Size(150, 40), Anchor = AnchorStyles.Bottom | AnchorStyles.Left, Font = new Font("Segoe UI", 9.5f, FontStyle.Bold) };
            btnExit = new RoundButton { Text = "Выход", Location = new Point(822, 625), Size = new Size(150, 40), Anchor = AnchorStyles.Bottom | AnchorStyles.Right };
            Controls.AddRange(new Control[] { btnStart, btnCancel, btnTheme, btnHelp, btnDonate, btnExit });

            radioMode1.CheckedChanged += delegate { UpdateModePanels(); };
            radioMode2.CheckedChanged += delegate { UpdateModePanels(); };
            radioMode3.CheckedChanged += delegate { UpdateModePanels(); };
            radioMode4.CheckedChanged += delegate { UpdateModePanels(); };

            startTime.H.TextChanged += delegate { UpdateEndTimeLabel(startTime, durTime, endTimeLabel); };
            startTime.M.TextChanged += delegate { UpdateEndTimeLabel(startTime, durTime, endTimeLabel); };
            startTime.S.TextChanged += delegate { UpdateEndTimeLabel(startTime, durTime, endTimeLabel); };
            durTime.H.TextChanged += delegate { UpdateEndTimeLabel(startTime, durTime, endTimeLabel); };
            durTime.M.TextChanged += delegate { UpdateEndTimeLabel(startTime, durTime, endTimeLabel); };
            durTime.S.TextChanged += delegate { UpdateEndTimeLabel(startTime, durTime, endTimeLabel); };
            audioStartTime.H.TextChanged += delegate { UpdateEndTimeLabel(audioStartTime, audioDurTime, audioEndTimeLabel); };
            audioStartTime.M.TextChanged += delegate { UpdateEndTimeLabel(audioStartTime, audioDurTime, audioEndTimeLabel); };
            audioStartTime.S.TextChanged += delegate { UpdateEndTimeLabel(audioStartTime, audioDurTime, audioEndTimeLabel); };
            audioDurTime.H.TextChanged += delegate { UpdateEndTimeLabel(audioStartTime, audioDurTime, audioEndTimeLabel); };
            audioDurTime.M.TextChanged += delegate { UpdateEndTimeLabel(audioStartTime, audioDurTime, audioEndTimeLabel); };
            audioDurTime.S.TextChanged += delegate { UpdateEndTimeLabel(audioStartTime, audioDurTime, audioEndTimeLabel); };

            chkAudioCut.CheckedChanged += delegate { panelAudioCut.Visible = chkAudioCut.Checked; lblMode3Hint.Visible = !chkAudioCut.Checked; };

            btnTheme.Click += delegate { dark = !dark; ApplyTheme(dark); Settings.SaveTheme(dark); };
            btnExit.Click += delegate
            {
                if (operationInProgress && !cancelRequested)
                {
                    if (MessageBox.Show(this, "Идёт операция. Прервать и выйти?", "Выход", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
                    cancelRequested = true;
                    System.Threading.Thread.Sleep(500);
                }
                Close();
            };
            btnPaste.Click += delegate { try { if (Clipboard.ContainsText()) urlBox.Text = Clipboard.GetText().Trim(); } catch { } };
            btnBrowse.Click += delegate { using (var dlg = new FolderBrowserDialog()) { dlg.Description = "Куда сохранять готовые файлы?"; dlg.ShowNewFolderButton = true; if (dlg.ShowDialog(this) == DialogResult.OK) { folderBox.Text = dlg.SelectedPath; Settings.SaveSavePath(dlg.SelectedPath); } } };

            btnHelp.Click += delegate
            {
                string help = @"СПРАВКА ПО 4 РЕЖИМАМ РАБОТЫ

РЕЖИМ 1 — Скачать видео целиком
Один готовый MP4 в лучшем качестве, без параметров.
Суффикс [дата-время] добавляется в имя автоматически.
Пример: вставил ссылку, нажал «Старт», получил видеофайл.
(Этот режим не режет видео.)

РЕЖИМ 2 — Скачать и нарезать на части
Качает целиком и делит на равные куски по заданной длине.
Задаёшь длину куска (ЧЧ:ММ:СС), по умолчанию 00:20:00.
Пример: 00:05:00 → куски по 5 минут; потом предложит удалить исходник.

РЕЖИМ 3 — Скачать только звук (MP3)
Качает только аудио и конвертирует в MP3.
Опция «Вырезать только фрагмент»: задай Начало и Длительность.
Пример: Начало 00:01:00, Длительность 00:00:30 → MP3 на 30 секунд с 1-й минуты.

РЕЖИМ 4 — Скачать фрагмент по таймкоду
Качает только выбранный отрезок видео (MP4).
Параметры: «Начало» и «Длительность» (сколько качать ОТ начала).
Пример: Начало 00:10:00, Длительность 00:02:00 → отрезок 10:00–12:00.

ОБЩЕЕ
1. Вставь ссылку (кнопка «Вставить»).
2. Выбери папку («Обзор…»).
3. Выбери режим и параметры.
4. Нажми «Старт».
При обрывах программа сама перебирает клиенты YouTube.
«Узнать длительность» показывает длину видео.

Автор: 6ATIOIIIKA";
                using (var h = new HelpForm("Справка по режимам", help)) h.ShowDialog(this);
            };
            btnDonate.Click += delegate { using (var d = new DonateForm()) d.ShowDialog(this); };
        }

        private RadioButton MakeRadio(string text, int x, bool isChecked)
        {
            return new RadioButton { Text = text, Location = new Point(x, 25), Size = new Size(235, 22), Checked = isChecked };
        }

        private class TimeBox
        {
            public Panel Panel;
            public TextBox H, M, S;
        }

        private TimeBox NewTimeInput(int x, int y)
        {
            var panel = new Panel { Location = new Point(x, y), Size = new Size(140, 25) };
            var h = MakeTimeBox(); h.Location = new Point(0, 0);
            var l1 = new Label { Text = ":", Location = new Point(30, 2), Size = new Size(10, 20), TextAlign = ContentAlignment.MiddleCenter };
            var m = MakeTimeBox(); m.Location = new Point(40, 0);
            var l2 = new Label { Text = ":", Location = new Point(70, 2), Size = new Size(10, 20), TextAlign = ContentAlignment.MiddleCenter };
            var s = MakeTimeBox(); s.Location = new Point(80, 0);
            panel.Controls.Add(h);
            panel.Controls.Add(l1);
            panel.Controls.Add(m);
            panel.Controls.Add(l2);
            panel.Controls.Add(s);
            return new TimeBox { Panel = panel, H = h, M = m, S = s };
        }

        private TextBox MakeTimeBox()
        {
            var tb = new TextBox { Size = new Size(30, 25), Text = "00", TextAlign = HorizontalAlignment.Center, MaxLength = 2 };
            tb.KeyPress += delegate (object s, KeyPressEventArgs e) { if (!char.IsDigit(e.KeyChar) && e.KeyChar != (char)8) e.Handled = true; };
            tb.Enter += delegate { tb.SelectAll(); };
            tb.Leave += delegate { int v; tb.Text = int.TryParse(tb.Text, out v) ? v.ToString("D2") : "00"; };
            return tb;
        }

        private static int TimeValue(TimeBox t)
        {
            int h, m, s;
            if (!int.TryParse(t.H.Text, out h)) h = 0;
            if (!int.TryParse(t.M.Text, out m)) m = 0;
            if (!int.TryParse(t.S.Text, out s)) s = 0;
            return h * 3600 + m * 60 + s;
        }

        private static string FormatTime(int total)
        {
            int h = total / 3600;
            int m = (total % 3600) / 60;
            int s = total % 60;
            return string.Format("{0:D2}:{1:D2}:{2:D2}", h, m, s);
        }

        private void UpdateEndTimeLabel(TimeBox start, TimeBox dur, Label endLabel)
        {
            int s = TimeValue(start);
            int d = TimeValue(dur);
            if (d <= 0)
            {
                endLabel.Text = "До конца видео";
                endLabel.ForeColor = Color.DimGray;
            }
            else
            {
                endLabel.Text = FormatTime(s + d);
                endLabel.ForeColor = Color.Green;
            }
        }

        private void UpdateModePanels()
        {
            panelMode1.Visible = radioMode2.Checked;
            panelMode2.Visible = radioMode1.Checked;
            panelMode3.Visible = radioMode3.Checked;
            panelMode4.Visible = radioMode4.Checked;
        }

        // ---------- Логирование / прогресс / статус ----------

        private Color LogColor(string name)
        {
            if (ThemePalette.Dark)
            {
                if (name == "Black") return Color.LightGray;
                if (name == "DarkGreen") return Color.MediumSeaGreen;
                if (name == "DarkYellow") return Color.Goldenrod;
            }
            return Color.FromName(name);
        }

        private void WriteLog(string text) { WriteLog(text, "DarkGray"); }

        private void WriteLog(string text, string colorName)
        {
            if (text == null) text = "";
            text = Regex.Replace(text, "\x1B\\[[0-9;?]*[A-Za-z]", "");
            text = Regex.Replace(text, "\\[[0-9;]+[mK]", "");
            if (logBox == null || logBox.IsDisposed) return;
            if (logBox.InvokeRequired)
            {
                logBox.BeginInvoke((Action)delegate { AppendLog(text, colorName); });
            }
            else AppendLog(text, colorName);
        }

        private void AppendLog(string text, string colorName)
        {
            if (logBox.IsDisposed) return;
            logBox.SelectionStart = logBox.TextLength;
            logBox.SelectionLength = 0;
            logBox.SelectionColor = LogColor(colorName);
            logBox.AppendText(text + "\r\n");
            logBox.ScrollToCaret();
        }

        private void UpdateProgress(int val)
        {
            if (progressBar == null || progressBar.IsDisposed) return;
            val = Math.Max(0, Math.Min(100, val));
            if (progressBar.InvokeRequired) progressBar.BeginInvoke((Action)delegate { progressBar.Value = val; });
            else progressBar.Value = val;
        }

        private void SetStatus(string text)
        {
            if (statusLabel == null || statusLabel.IsDisposed) return;
            if (statusLabel.InvokeRequired) statusLabel.BeginInvoke((Action)delegate { statusLabel.Text = text; });
            else statusLabel.Text = text;
        }

        // ---------- Длительность ----------

        private void FetchDuration(RoundButton btn)
        {
            if (string.IsNullOrWhiteSpace(urlBox.Text))
            {
                MessageBox.Show(this, "Сначала вставь ссылку.", "Нет ссылки", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            btn.Enabled = false; btn.Text = "Загрузка...";
            Application.DoEvents();
            SetStatus("Получаю длительность видео...");
            double d = ytdlp.GetDuration(urlBox.Text.Trim());
            if (d > 0)
            {
                videoDuration = d;
                durationLabel.Text = FormatTime((int)d); durationLabel.ForeColor = Color.Green;
                audioDurationLabel.Text = FormatTime((int)d); audioDurationLabel.ForeColor = Color.Green;
                WriteLog("Длительность видео: " + FormatTime((int)d), "Green");
                SetStatus("Длительность получена.");
            }
            else
            {
                durationLabel.Text = "не удалось"; durationLabel.ForeColor = Color.Red;
                audioDurationLabel.Text = "не удалось"; audioDurationLabel.ForeColor = Color.Red;
                WriteLog("Не удалось получить длительность видео.", "DarkGreen");
                SetStatus("Не удалось получить длительность.");
            }
            btn.Text = "Узнать длительность"; btn.Enabled = true;
        }

        // ---------- Старт ----------

        private void DoStart()
        {
            try
            {
                if (operationInProgress) return;
                if (string.IsNullOrWhiteSpace(urlBox.Text)) { MessageBox.Show(this, "Введи ссылку на видео.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
                if (string.IsNullOrWhiteSpace(folderBox.Text)) { MessageBox.Show(this, "Выбери папку для сохранения.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
                if (!Directory.Exists(folderBox.Text))
                {
                    try { Directory.CreateDirectory(folderBox.Text); }
                    catch (Exception ex) { MessageBox.Show(this, "Не удалось создать папку:\n" + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error); return; }
                }
                if (!File.Exists(AppPaths.YtDlp))
                {
                    MessageBox.Show(this, "yt-dlp.exe не найден рядом с программой.\n\nПереустанови программу установщиком (в нём уже есть все компоненты).", "Нет yt-dlp", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                var r = MessageBox.Show(this, "Начинаем скачивание в:\n" + folderBox.Text, "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (r != DialogResult.Yes) return;

                operationInProgress = true; cancelRequested = false;
                btnStart.Enabled = false; btnCancel.Enabled = true; btnExit.Enabled = false;
                btnGetDur.Enabled = false; btnAudioGetDur.Enabled = false;
                progressBar.Style = "Blocks"; progressBar.Value = 0;

                try
                {
                    saveDir = Path.GetFullPath(folderBox.Text);
                    Environment.CurrentDirectory = saveDir;
                    Settings.SaveSavePath(saveDir);
                    if (radioMode1.Checked) DoModeWhole();
                    else if (radioMode2.Checked) DoModeSplit();
                    else if (radioMode3.Checked) DoModeAudio();
                    else DoModeFragment();
                }
                catch (Exception ex)
                {
                    WriteLog("ОШИБКА: " + ex.Message, "Red");
                    SetStatus("Ошибка.");
                }
                finally
                {
                    operationInProgress = false; cancelRequested = false;
                    progressBar.Style = "Blocks";
                    btnStart.Enabled = true; btnCancel.Enabled = false; btnExit.Enabled = true;
                    btnGetDur.Enabled = true; btnAudioGetDur.Enabled = true;
                }
            }
            catch (Exception ex)
            {
                WriteLog("КРИТИЧЕСКАЯ ОШИБКА КНОПКИ СТАРТ: " + ex.Message, "Red");
            }
        }

        // ---------- Режимы ----------

        private void DoModeWhole()
        {
            WriteLog("\n[РЕЖИМ 1] Скачивание видео целиком...", "Purple");
            SetStatus("Скачивание видео...");
            var extra = new[] { "-f", "bestvideo[ext=mp4]+bestaudio[ext=m4a]/best[ext=mp4]", "--merge-output-format", "mp4" };
            if (!ytdlp.Download(urlBox.Text, saveDir, "%(title)s [" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + "].mp4", extra, "*.mp4"))
            {
                WriteLog("Скачивание не удалось.", "Red");
                return;
            }
            UpdateProgress(100);
            WriteLog("\nУСПЕХ! Видео скачано в: " + folderBox.Text, "Green");
            SetStatus("Готово.");
        }

        private void DoModeSplit()
        {
            int segSec = TimeValue(segTime);
            if (segSec <= 0) { MessageBox.Show(this, "Длина куска не может быть нулевой.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error); return; }

            WriteLog("\n[РЕЖИМ 2] Длина куска: " + FormatTime(segSec), "Purple");
            SetStatus("Скачивание видео...");
            var videoPath = Path.Combine(saveDir, "video.mp4");
            if (!File.Exists(videoPath))
            {
                var extra = new[] { "-f", "bestvideo[ext=mp4]+bestaudio[ext=m4a]/best[ext=mp4]", "--merge-output-format", "mp4" };
                if (!ytdlp.Download(urlBox.Text, saveDir, "video.mp4", extra, "video.mp4")) { WriteLog("Скачивание не удалось.", "Red"); return; }
            }
            else WriteLog("video.mp4 уже есть, пропускаю скачивание.", "DarkGray");

            if (cancelRequested) return;

            SetStatus("Нарезка видео на части...");
            WriteLog("\n[РЕЖИМ 2] Нарезка на части...", "Purple");
            progressBar.Style = "Marquee"; progressBar.MarqueeAnimationSpeed = 30;

            var ffArgs = new[] { "-i", "video.mp4", "-c", "copy", "-f", "segment", "-segment_time", segSec.ToString(), "-reset_timestamps", "1", "-start_number", "1", "video [" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + "] %d.mp4" };
            RunFfmpeg(ffArgs);

            progressBar.Style = "Blocks"; UpdateProgress(100);

            if (MessageBox.Show(this, "Удалить исходный video.mp4 для экономии места?", "Готово", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try { File.Delete(videoPath); } catch { }
            }
            WriteLog("\nУСПЕХ! Части (video [дата] 1.mp4, 2.mp4...) в: " + folderBox.Text, "Green");
            SetStatus("Готово.");
        }

        private void DoModeAudio()
        {
            WriteLog("\n[РЕЖИМ 3] Скачивание звука...", "Purple");
            SetStatus("Скачивание звука...");

            if (chkAudioCut.Checked)
            {
                int sStart = TimeValue(audioStartTime);
                int durSec = TimeValue(audioDurTime);
                string endFmt = "inf";
                int sEnd = -1;
                if (durSec > 0) { sEnd = sStart + durSec; endFmt = FormatTime(sEnd); }

                double totalDuration = videoDuration;
                if (totalDuration <= 0) { SetStatus("Получаю длительность видео..."); WriteLog("Получаю длительность видео...", "Purple"); totalDuration = ytdlp.GetDuration(urlBox.Text); videoDuration = totalDuration; }
                string startFmt = FormatTime(sStart);

                if (totalDuration <= 0) { WriteLog("ВНИМАНИЕ: длительность видео неизвестна — проверка границ пропущена.", "DarkGreen"); }
                else
                {
                    if (sStart >= totalDuration) { MessageBox.Show(this, "Начало (" + startFmt + ") за пределами видео (длительность: " + FormatTime((int)totalDuration) + ").", "Ошибка диапазона", MessageBoxButtons.OK, MessageBoxIcon.Error); return; }
                    if (endFmt != "inf" && sEnd > totalDuration)
                    {
                        var rr = MessageBox.Show(this, "Конец фрагмента (" + endFmt + ") выходит за пределы видео (длительность: " + FormatTime((int)totalDuration) + ").\n\nОбрезать до " + FormatTime((int)totalDuration) + "?", "Выход за пределы", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                        if (rr == DialogResult.Yes) { endFmt = FormatTime((int)totalDuration); sEnd = (int)totalDuration; }
                        else return;
                    }
                }

                WriteLog("Вырезаю аудио с " + startFmt + " по " + endFmt, "Purple");
                SetStatus("Скачивание аудио целиком...");
                var fullExtra = new[] { "-f", "bestaudio" };
                if (!ytdlp.Download(urlBox.Text, saveDir, "%(title)s_full.%(ext)s", fullExtra, "*_full.*")) { WriteLog("Скачивание не удалось.", "Red"); return; }
                if (cancelRequested) return;

                string fullFile = null;
                try { fullFile = Directory.GetFiles(saveDir, "*_full.*").FirstOrDefault(f => !f.EndsWith(".part") && !f.EndsWith(".tmp")); } catch { }
                if (fullFile == null) { WriteLog("Не найден скачанный аудиофайл.", "Red"); return; }

                var baseName = Path.GetFileNameWithoutExtension(fullFile);
                if (baseName.EndsWith("_full")) baseName = baseName.Substring(0, baseName.Length - 5);
                var fragFile = Path.Combine(saveDir, baseName + "_fragment [" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + "].mp3");

                SetStatus("Нарезка аудиофрагмента...");
                var cutArgs = new List<string> { "-y", "-ss", startFmt, "-i", fullFile };
                if (durSec > 0) { cutArgs.Add("-t"); cutArgs.Add(FormatTime(durSec)); }
                cutArgs.AddRange(new[] { "-vn", "-c:a", "libmp3lame", "-q:a", "2", fragFile });
                RunFfmpeg(cutArgs.ToArray());

                try { File.Delete(fullFile); } catch { }

                if (!File.Exists(fragFile)) { WriteLog("Не удалось вырезать фрагмент.", "Red"); return; }
                UpdateProgress(100);
                WriteLog("\nУСПЕХ! MP3 в: " + folderBox.Text, "Green");
                SetStatus("Готово.");
                return;
            }
            else
            {
                var extra = new[] { "-f", "bestaudio", "-x", "--audio-format", "mp3" };
                var template = "%(title)s [" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + "].%(ext)s";
                if (!ytdlp.Download(urlBox.Text, saveDir, template, extra, "*.mp3")) { WriteLog("Скачивание не удалось.", "Red"); return; }
                UpdateProgress(100);
                WriteLog("\nУСПЕХ! MP3 в: " + folderBox.Text, "Green");
                SetStatus("Готово.");
            }
        }

        private void DoModeFragment()
        {
            int sStart = TimeValue(startTime);
            int durSec = TimeValue(durTime);
            string endFmt = "inf";
            int sEnd = -1;
            if (durSec > 0) { sEnd = sStart + durSec; endFmt = FormatTime(sEnd); }

            double totalDuration = videoDuration;
            if (totalDuration <= 0) { SetStatus("Получаю длительность видео..."); WriteLog("Получаю длительность видео...", "Purple"); totalDuration = ytdlp.GetDuration(urlBox.Text); videoDuration = totalDuration; }
            string startFmt = FormatTime(sStart);

            if (totalDuration <= 0) { WriteLog("ВНИМАНИЕ: длительность видео неизвестна — проверка границ пропущена.", "DarkGreen"); }
            else
            {
                if (sStart >= totalDuration) { MessageBox.Show(this, "Начало (" + startFmt + ") за пределами видео (длительность: " + FormatTime((int)totalDuration) + ").", "Ошибка диапазона", MessageBoxButtons.OK, MessageBoxIcon.Error); return; }
                if (endFmt != "inf" && sEnd > totalDuration)
                {
                    var rr = MessageBox.Show(this, "Конец фрагмента (" + endFmt + ") выходит за пределы видео (длительность: " + FormatTime((int)totalDuration) + ").\n\nОбрезать до " + FormatTime((int)totalDuration) + "?", "Выход за пределы", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                    if (rr == DialogResult.Yes) { endFmt = FormatTime((int)totalDuration); sEnd = (int)totalDuration; }
                    else return;
                }
            }

            WriteLog("\n[РЕЖИМ 4] Скачивание фрагмента с " + startFmt + " по " + endFmt, "Purple");
            SetStatus("Скачивание фрагмента...");
            var extra = new[] { "--download-sections", "*" + startFmt + "-" + endFmt, "-f", "bestvideo[protocol^=m3u8]+bestaudio[protocol^=m3u8]/bestvideo+bestaudio/best", "--merge-output-format", "mp4" };
            if (!ytdlp.Download(urlBox.Text, saveDir, "%(title)s [" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + "]_fragment.mp4", extra, "*_fragment.mp4")) { WriteLog("Скачивание не удалось.", "Red"); return; }
            UpdateProgress(100);
            WriteLog("\nУСПЕХ! Фрагмент скачан в: " + folderBox.Text, "Green");
            SetStatus("Готово.");
        }

        private static string ResolveFfmpeg()
        {
            try
            {
                var local = Path.Combine(AppPaths.AppDir, "ffmpeg.exe");
                if (File.Exists(local)) return local;
            }
            catch { }
            return "ffmpeg";
        }

        private int RunFfmpeg(string[] args)
        {
            var runner = new ProcRun(ResolveFfmpeg(), YtDlpHelper.JoinArgs(args));
            try { return runner.Run(line => WriteLog(line), () => cancelRequested); }
            finally { runner.Dispose(); }
        }

        // ---------- Тема ----------

        private static Color C(string hex) { return ColorTranslator.FromHtml(hex); }

        private void ApplyTheme(bool isDark)
        {
            dark = isDark;
            string pBg, pCard, pBorder, pText, pMuted, pInputBg, pLogBg, pBtnFill, pBtnBorder, pBtnHover, pBtnPressed, pAccent, pAccentHover, pAccentPressed, pAccentText;
            if (isDark)
            {
                pBg = "#0F1419"; pCard = "#1A2129"; pBorder = "#2A343D"; pText = "#E6EDF3"; pMuted = "#8B98A5";
                pInputBg = "#222B34"; pLogBg = "#12181E";
                pBtnFill = "#232C35"; pBtnBorder = "#33404B"; pBtnHover = "#2C3742"; pBtnPressed = "#1B232B";
                pAccent = "#12B27E"; pAccentHover = "#3ED39F"; pAccentPressed = "#0C8A61"; pAccentText = "#FFFFFF";
            }
            else
            {
                pBg = "#F4F6F8"; pCard = "#FFFFFF"; pBorder = "#E4E8EC"; pText = "#1F2A33"; pMuted = "#6B7885";
                pInputBg = "#F7F9FA"; pLogBg = "#FFFFFF";
                pBtnFill = "#EDF1F4"; pBtnBorder = "#D9E0E6"; pBtnHover = "#E2E9EE"; pBtnPressed = "#D3DDE4";
                pAccent = "#0FA86A"; pAccentHover = "#22C786"; pAccentPressed = "#0A8A57"; pAccentText = "#FFFFFF";
            }

            ThemePalette.Dark = isDark;
            ThemePalette.Bg = C(pBg);
            ThemePalette.Card = C(pCard);
            ThemePalette.CardBorder = C(pBorder);
            ThemePalette.Text = C(pText);
            ThemePalette.Muted = C(pMuted);
            ThemePalette.InputBack = C(pInputBg);
            ThemePalette.LogBg = C(pLogBg);
            ThemePalette.Accent = C(pAccent);
            ThemePalette.AccentHover = C(pAccentHover);

            Color accent = C(pAccent), accentHover = C(pAccentHover), accentPressed = C(pAccentPressed), accentText = C(pAccentText);
            Color cardCol = C(pCard);

            _styleCard = cardCol; _styleBorder = C(pBorder); _styleMuted = C(pMuted);
            _styleInputBg = C(pInputBg); _styleLogBg = C(pLogBg); _styleText = C(pText);
            _styleBtnFill = C(pBtnFill); _styleBtnBorder = C(pBtnBorder);
            _styleBtnHover = C(pBtnHover); _styleBtnPressed = C(pBtnPressed);
            _styleAccent = accent; _styleAccentHover = accentHover;

            BackColor = C(pBg);
            StyleNode(this, C(pBg));

            btnStart.FillColor = accent;
            btnStart.BorderColor = accent;
            btnStart.TextColor = accentText;
            btnStart.HoverFill = accentHover;
            btnStart.PressedFill = accentPressed;
            btnStart.BackColor = C(pBg);
            btnStart.Invalidate();

            btnHelp.FillColor = C(pBtnFill);
            btnHelp.BorderColor = C(pBtnBorder);
            btnHelp.TextColor = C(pMuted);
            btnHelp.HoverFill = C(pBtnHover);
            btnHelp.PressedFill = C(pBtnPressed);
            btnHelp.BackColor = C(pBg);
            btnHelp.Invalidate();

            btnDonate.FillColor = C("#E3AD2A");
            btnDonate.BorderColor = C("#E3AD2A");
            btnDonate.TextColor = C("#2A1E00");
            btnDonate.HoverFill = C("#EDBE48");
            btnDonate.PressedFill = C("#CE9A1E");
            btnDonate.BackColor = C(pBg);
            btnDonate.Invalidate();

            btnTheme.Text = isDark ? "Светлая тема" : "Тёмная тема";
            Invalidate(true);
        }

        private Color _styleCard, _styleBorder, _styleMuted, _styleInputBg, _styleLogBg, _styleText;
        private Color _styleBtnFill, _styleBtnBorder, _styleBtnHover, _styleBtnPressed, _styleAccent, _styleAccentHover;

        private void StyleNode(Control c, Color vbg)
        {
            foreach (Control child in c.Controls)
            {
                if (child is RoundCard rc)
                {
                    rc.CardColor = _styleCard; rc.BorderColor = _styleBorder; rc.TitleColor = _styleMuted; rc.BackColor = _styleCard;
                    rc.Invalidate();
                    StyleNode(rc, _styleCard);
                }
                else if (child is RoundProgress rp)
                {
                    rp.BackColor = vbg; rp.TrackColor = _styleInputBg; rp.FillStart = _styleAccent; rp.FillEnd = _styleAccentHover; rp.Invalidate();
                }
                else if (child is RoundButton rb)
                {
                    rb.BackColor = vbg; rb.FillColor = _styleBtnFill; rb.BorderColor = _styleBtnBorder; rb.TextColor = _styleText; rb.HoverFill = _styleBtnHover; rb.PressedFill = _styleBtnPressed; rb.Invalidate();
                }
                else if (child is Panel p) { p.BackColor = vbg; StyleNode(p, vbg); }
                else if (child is RichTextBox rtb) { rtb.BackColor = _styleLogBg; rtb.ForeColor = _styleText; }
                else if (child is TextBox tb) { tb.BackColor = _styleInputBg; tb.ForeColor = _styleText; tb.BorderStyle = BorderStyle.FixedSingle; }
                else if (child is Label lb) { lb.BackColor = vbg; lb.ForeColor = _styleText; }
                else if (child is RadioButton || child is CheckBox) { child.BackColor = vbg; child.ForeColor = _styleText; }
                else if (child is Button bt) { bt.BackColor = vbg; bt.ForeColor = _styleText; }
            }
        }
    }
}
