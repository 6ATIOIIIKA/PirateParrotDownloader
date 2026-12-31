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
        private InputField urlField, folderField;
        private RoundButton btnPaste, btnClearUrl, btnOpenFolder, btnBrowse, btnStart, btnCancel, btnSettings, btnHelp, btnDonate, btnExit;
        private ToolTip tips;
        private string lastOutputFile;
        private int folderWarnStart = -1, folderWarnLen;
        private bool folderOkLogged;
        private RoundButton btnGetDur, btnAudioGetDur;
        private Label lblUrl, lblFolder, lblSeg, lblSegHint, lblMode2Hint, lblMode3Hint, lblMode4Hint, lblAudioCutHint;
        private Label lblStart, lblDur, lblTotalDur, lblEndTimeTitle, durationLabel, endTimeLabel;
        private Label lblAudioStart, lblAudioDur, lblAudioTotalDur, lblAudioEndTimeTitle, audioDurationLabel, audioEndTimeLabel;
        private Label statusLabel;
        private CheckBox chkAudioCut;
        private Panel panelMode1, panelMode2, panelMode3, panelMode4, panelAudioCut;
        private RichTextBox logBox;
        private RoundProgress progressBar;
        private TimeBox segTime, startTime, durTime, audioStartTime, audioDurTime;
        private bool dark;
        private int timeMode = 1;

        // Логика
        private string saveDir;
        private bool cancelRequested;
        private bool operationInProgress;
        private double videoDuration;
        private YtDlpHelper ytdlp;

        public MainForm()
        {
            Text = "PirateParrotDownloader   v" + AppInfo.Version;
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
            AppUpdater.CleanupOldExe();
            Shown += delegate { if (Settings.LoadProgramAutoupdate()) CheckProgramUpdate(); };
        }

        private void CheckProgramUpdate()
        {
            if (operationInProgress) return;
            var t = new System.Threading.Thread(delegate ()
            {
                AppUpdater.ReleaseInfo rel = null;
                try { rel = AppUpdater.CheckLatest(); } catch { }
                if (rel == null || !AppUpdater.IsNewer(rel.Version, AppInfo.Version)) return;
                try { BeginInvoke((Action)delegate { PromptProgramUpdate(rel); }); } catch { }
            });
            t.IsBackground = true;
            t.Start();
        }

        private void PromptProgramUpdate(AppUpdater.ReleaseInfo rel)
        {
            if (IsDisposed || operationInProgress) return;
            var res = MessageBox.Show(this,
                "Доступна новая версия программы: v" + rel.Version + "\r\n" +
                "Установлена версия: v" + AppInfo.Version + "\r\n\r\n" +
                "Действительно обновить программу с версии " + AppInfo.Version + " до " + rel.Version + "?\r\n\r\n" +
                "Будут скачаны только файлы программы (движки не затрагиваются), затем программа перезапустится.",
                "Обновление программы", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (res != DialogResult.Yes) return;
            RunProgramUpdate(rel);
        }

        private void RunProgramUpdate(AppUpdater.ReleaseInfo rel)
        {
            if (!AppUpdater.CanWriteTo(AppPaths.AppDir))
            {
                WriteLog("Обновление невозможно: нет прав на запись в папку программы (" + AppPaths.AppDir + "). Запусти программу от администратора.", "Red");
                SetStatus("Обновление невозможно: нет прав на запись");
                return;
            }
            WriteLog("Скачивание обновления программы v" + rel.Version + "...", "DarkGreen");
            SetStatus("Скачивание обновления v" + rel.Version + "...");
            var t = new System.Threading.Thread(delegate ()
            {
                string file = AppUpdater.Download(rel.DownloadUrl, delegate (int pct) { UpdateProgress(pct); });
                if (file == null)
                {
                    WriteLog("Не удалось скачать обновление.", "Red");
                    SetStatus("Ошибка обновления");
                    return;
                }
                string target = Path.Combine(AppPaths.AppDir, "PirateParrotDownloader.exe");
                if (!AppUpdater.TrySelfReplace(file, target))
                {
                    try { File.Delete(file); } catch { }
                    WriteLog("Не удалось заменить файл программы (возможно, заблокировано антивирусом).", "Red");
                    SetStatus("Ошибка обновления");
                    return;
                }
                try { File.Delete(file); } catch { }
                try { System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(target) { WorkingDirectory = AppPaths.AppDir, UseShellExecute = true }); } catch { }
                WriteLog("Обновление установлено. Перезапуск программы...", "DarkGreen");
                SetStatus("Перезапуск для обновления...");
                try { BeginInvoke((Action)delegate { Close(); }); } catch { }
            });
            t.IsBackground = true;
            t.Start();
        }

        private void InitLogic()
        {
            ytdlp = new YtDlpHelper(AppPaths.YtDlp, t => WriteLog(t), SetStatus, UpdateProgress, () => cancelRequested);
            var savedPath = Settings.LoadSavePath();
            if (savedPath != null) folderBox.Text = savedPath;
            timeMode = Settings.LoadTimeMode();
            ApplyTimeModeLabels();

            if (string.IsNullOrWhiteSpace(folderBox.Text))
            {
                ShowFolderWarning();
            }
            else
            {
                folderOkLogged = true;
                LogFolderSelected(folderBox.Text.Trim());
            }
            folderBox.TextChanged += delegate { UpdateFolderStatus(); };

            btnStart.Click += delegate { DoStart(); };
            btnCancel.Click += delegate { if (operationInProgress) { cancelRequested = true; SetStatus("Отмена..."); WriteLog("Запрошена отмена...", "DarkGreen"); } };
            btnGetDur.Click += delegate { FetchDuration(btnGetDur); };
            btnAudioGetDur.Click += delegate { FetchDuration(btnAudioGetDur); };

            urlBox.TextChanged += delegate
            {
                videoDuration = 0;
                durationLabel.Text = "--:--:--"; durationLabel.ForeColor = Color.Gray;
                audioDurationLabel.Text = "--:--:--"; audioDurationLabel.ForeColor = Color.Gray;
                bool has = urlBox.Text.Length > 0;
                if (btnClearUrl.Visible != has) { btnClearUrl.Visible = has; urlField.LayoutInner(); }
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
            var tableMode = new TableLayoutPanel { Location = new Point(10, 22), Size = new Size(940, 34), ColumnCount = 2, RowCount = 1, BackColor = Color.White, Margin = new Padding(0), Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right };
            tableMode.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
            tableMode.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            tableMode.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
            var flowMode = new FlowLayoutPanel { AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, Anchor = AnchorStyles.Left, FlowDirection = FlowDirection.LeftToRight, WrapContents = false, BackColor = Color.White, Margin = new Padding(0) };
            radioMode1 = MakeModeRadio("1. Скачать видео целиком", true);
            radioMode2 = MakeModeRadio("2. Скачать и нарезать на части", false);
            radioMode3 = MakeModeRadio("3. Скачать только звук (MP3)", false);
            radioMode4 = MakeModeRadio("4. Скачать фрагмент по таймкоду", false);
            flowMode.Controls.Add(radioMode1);
            flowMode.Controls.Add(radioMode2);
            flowMode.Controls.Add(radioMode3);
            flowMode.Controls.Add(radioMode4);
            btnSettings = new RoundButton { Text = "⚙", Size = new Size(46, 30), Font = new Font("Segoe UI", 11f, FontStyle.Bold), Anchor = AnchorStyles.Right, Margin = new Padding(0) };
            tableMode.Controls.Add(flowMode, 0, 0);
            tableMode.Controls.Add(btnSettings, 1, 0);
            groupMode.Controls.Add(tableMode);

            groupIO = new RoundCard { Text = "Источник и папка сохранения", Location = new Point(12, 82), Size = new Size(960, 100), Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right };
            Controls.Add(groupIO);

            // Единая сетка: подпись | поле | кнопка. Оба поля начинаются от одной вертикальной линии.
            var gridIO = new TableLayoutPanel { Location = new Point(11, 26), Size = new Size(934, 62), ColumnCount = 3, RowCount = 2, Margin = new Padding(0), Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right };
            gridIO.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 105f));
            gridIO.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
            gridIO.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 108f));
            gridIO.RowStyles.Add(new RowStyle(SizeType.Absolute, 30f));
            gridIO.RowStyles.Add(new RowStyle(SizeType.Absolute, 32f));
            groupIO.Controls.Add(gridIO);

            lblUrl = new Label { Text = "Ссылка:", Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft, Margin = new Padding(0) };
            lblFolder = new Label { Text = "Сохранять в:", Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft, Margin = new Padding(0) };
            gridIO.Controls.Add(lblUrl, 0, 0);
            gridIO.Controls.Add(lblFolder, 0, 1);

            urlField = new InputField { Dock = DockStyle.Fill, Margin = new Padding(0, 2, 8, 4), Radius = 4 };
            urlBox = urlField.Box;
            btnPaste = new RoundButton { Text = "📋 Вставить", Size = new Size(74, 21), Radius = 5, Font = new Font("Segoe UI", 8.5f), TabStop = false };
            btnClearUrl = new RoundButton { Text = "✕", Size = new Size(24, 21), Radius = 5, Font = new Font("Segoe UI", 9f), TabStop = false, Visible = false };
            urlField.AddInnerButton(btnPaste);
            urlField.AddInnerButton(btnClearUrl);
            gridIO.Controls.Add(urlField, 1, 0);

            folderField = new InputField { Dock = DockStyle.Fill, Margin = new Padding(0, 6, 8, 2), Radius = 4 };
            folderBox = folderField.Box;
            gridIO.Controls.Add(folderField, 1, 1);

            btnOpenFolder = new RoundButton { Text = "📂 Открыть", Dock = DockStyle.Fill, Margin = new Padding(0, 2, 0, 4), Font = new Font("Segoe UI", 8.5f) };
            btnBrowse = new RoundButton { Text = "Обзор...", Dock = DockStyle.Fill, Margin = new Padding(0, 6, 0, 2) };
            gridIO.Controls.Add(btnOpenFolder, 2, 0);
            gridIO.Controls.Add(btnBrowse, 2, 1);

            tips = new ToolTip();
            tips.SetToolTip(btnPaste, "Вставить ссылку из буфера обмена");
            tips.SetToolTip(btnClearUrl, "Очистить поле");
            tips.SetToolTip(btnOpenFolder, "Открыть папку с последним скачанным файлом");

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
            chkAudioCut = new CheckBox { Text = "Вырезать только фрагмент (по таймкоду)", Location = new Point(15, 4), Size = new Size(280, 22) };
            panelMode3.Controls.Add(chkAudioCut);
            lblMode3Hint = new Label { Text = "Режим 3: скачивание только звука и конвертация в MP3.", Location = new Point(15, 34), Size = new Size(900, 40) };
            panelMode3.Controls.Add(lblMode3Hint);
            panelAudioCut = new Panel { Location = new Point(15, 30), Size = new Size(930, 82), Visible = false };
            panelMode3.Controls.Add(panelAudioCut);
            lblAudioStart = new Label { Text = "Начало:", Location = new Point(0, 3), Size = new Size(85, 20) };
            panelAudioCut.Controls.Add(lblAudioStart);
            audioStartTime = NewTimeInput(85, 0);
            panelAudioCut.Controls.Add(audioStartTime.Panel);
            lblAudioDur = new Label { Text = "Длительность:", Location = new Point(235, 3), Size = new Size(85, 20) };
            panelAudioCut.Controls.Add(lblAudioDur);
            audioDurTime = NewTimeInput(320, 0);
            panelAudioCut.Controls.Add(audioDurTime.Panel);
            lblAudioTotalDur = new Label { Text = "Длительность видео:", Location = new Point(475, 3), Size = new Size(125, 20) };
            panelAudioCut.Controls.Add(lblAudioTotalDur);
            audioDurationLabel = new Label { Text = "--:--:--", Location = new Point(605, 3), Size = new Size(120, 20), Font = new Font("Segoe UI", 9f, FontStyle.Bold), ForeColor = Color.Gray };
            panelAudioCut.Controls.Add(audioDurationLabel);
            btnAudioGetDur = new RoundButton { Text = "Узнать длительность", Location = new Point(735, 0), Size = new Size(170, 25) };
            panelAudioCut.Controls.Add(btnAudioGetDur);
            lblAudioEndTimeTitle = new Label { Text = "Конец фрагмента:", Location = new Point(85, 28), Size = new Size(155, 20) };
            panelAudioCut.Controls.Add(lblAudioEndTimeTitle);
            audioEndTimeLabel = new Label { Text = "До конца видео", Location = new Point(245, 28), Size = new Size(140, 20), Font = new Font("Segoe UI", 9f, FontStyle.Bold), ForeColor = Color.DimGray };
            panelAudioCut.Controls.Add(audioEndTimeLabel);
            lblAudioCutHint = new Label { Text = "", Location = new Point(0, 50), Size = new Size(930, 32) };
            panelAudioCut.Controls.Add(lblAudioCutHint);

            panelMode4 = new Panel { Dock = DockStyle.Fill, Visible = false };
            groupParams.Controls.Add(panelMode4);
            lblStart = new Label { Text = "Начало:", Location = new Point(15, 9), Size = new Size(85, 20) };
            panelMode4.Controls.Add(lblStart);
            startTime = NewTimeInput(100, 6);
            panelMode4.Controls.Add(startTime.Panel);
            lblDur = new Label { Text = "Длительность:", Location = new Point(250, 9), Size = new Size(85, 20) };
            panelMode4.Controls.Add(lblDur);
            durTime = NewTimeInput(335, 6);
            panelMode4.Controls.Add(durTime.Panel);
            lblTotalDur = new Label { Text = "Длительность видео:", Location = new Point(490, 9), Size = new Size(125, 20) };
            panelMode4.Controls.Add(lblTotalDur);
            durationLabel = new Label { Text = "--:--:--", Location = new Point(620, 9), Size = new Size(120, 20), Font = new Font("Segoe UI", 9f, FontStyle.Bold), ForeColor = Color.Gray };
            panelMode4.Controls.Add(durationLabel);
            btnGetDur = new RoundButton { Text = "Узнать длительность", Location = new Point(750, 5), Size = new Size(170, 27) };
            panelMode4.Controls.Add(btnGetDur);
            lblEndTimeTitle = new Label { Text = "Конец фрагмента:", Location = new Point(100, 36), Size = new Size(155, 20) };
            panelMode4.Controls.Add(lblEndTimeTitle);
            endTimeLabel = new Label { Text = "До конца видео", Location = new Point(260, 36), Size = new Size(140, 20), Font = new Font("Segoe UI", 9f, FontStyle.Bold), ForeColor = Color.DimGray };
            panelMode4.Controls.Add(endTimeLabel);
            lblMode4Hint = new Label { Text = "", Location = new Point(15, 62), Size = new Size(930, 44) };
            panelMode4.Controls.Add(lblMode4Hint);

            progressBar = new RoundProgress { Location = new Point(12, 342), Size = new Size(960, 22), Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right, Minimum = 0, Maximum = 100 };
            Controls.Add(progressBar);

            statusLabel = new Label { Text = "Готов к работе.", Location = new Point(12, 370), Size = new Size(960, 20), Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right, ForeColor = Color.DimGray };
            Controls.Add(statusLabel);

            logBox = new RichTextBox { Location = new Point(12, 404), Size = new Size(960, 204), Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right, Font = new Font("Consolas", 9f), ReadOnly = true, BackColor = Color.White, BorderStyle = BorderStyle.FixedSingle };
            Controls.Add(logBox);

            btnStart = new RoundButton { Text = "Старт", Location = new Point(12, 625), Size = new Size(200, 40), Anchor = AnchorStyles.Bottom | AnchorStyles.Left, Font = new Font("Segoe UI", 10f, FontStyle.Bold) };
            btnCancel = new RoundButton { Text = "Отмена", Location = new Point(230, 625), Size = new Size(150, 40), Anchor = AnchorStyles.Bottom | AnchorStyles.Left, Enabled = false };
            btnHelp = new RoundButton { Text = "?", Location = new Point(395, 625), Size = new Size(50, 40), Anchor = AnchorStyles.Bottom | AnchorStyles.Left, Font = new Font("Segoe UI", 12f, FontStyle.Bold) };
            btnDonate = new RoundButton { Text = "☕ Поддержать", Location = new Point(452, 625), Size = new Size(150, 40), Anchor = AnchorStyles.Bottom | AnchorStyles.Left, Font = new Font("Segoe UI", 9.5f, FontStyle.Bold) };
            btnExit = new RoundButton { Text = "Выход", Location = new Point(822, 625), Size = new Size(150, 40), Anchor = AnchorStyles.Bottom | AnchorStyles.Right };
            Controls.AddRange(new Control[] { btnStart, btnCancel, btnHelp, btnDonate, btnExit });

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

            btnSettings.Click += delegate { OpenSettings(); };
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
            btnClearUrl.Click += delegate { urlBox.Text = ""; urlBox.Focus(); };
            btnOpenFolder.Click += delegate { OpenLastFolder(); };
            btnBrowse.Click += delegate { using (var dlg = new FolderBrowserDialog()) { dlg.Description = "Куда сохранять готовые файлы?"; dlg.ShowNewFolderButton = true; if (dlg.ShowDialog(this) == DialogResult.OK) { folderBox.Text = dlg.SelectedPath; Settings.SaveSavePath(dlg.SelectedPath); } } };

            btnHelp.Click += delegate
            {
                string help = @"СПРАВКА ПО 4 РЕЖИМАМ РАБОТЫ

РЕЖИМ 1 — Скачать видео целиком
Один готовый MP4 в лучшем качестве, без параметров.
Суффикс [дата-время] добавляется в имя автоматически.

РЕЖИМ 2 — Скачать и нарезать на части
Скачивает целиком и делит на равные куски по заданной длине.
Длина куска задаётся в формате ЧЧ:ММ:СС, по умолчанию 00:20:00.
Пример: 00:05:00 → куски по 5 минут; потом предложит удалить исходник.

РЕЖИМ 3 — Скачать только звук (MP3)
Скачивает только аудио и конвертирует в MP3.
Опция «Вырезать только фрагмент (по таймкоду)» вырезает только нужный кусок звука.

РЕЖИМ 4 — Скачать фрагмент по таймкоду
Скачивает только выбранный по таймкодам отрезок видео (MP4).

ТАЙМКОДЫ (режимы 3 и 4)
Формат ввода выбирается в настройках (кнопка ⚙ справа от выбора режима):
• «Начало + Длительность» — задаёшь начало и длительность, конец считается автоматически.
• «От и До» — задаёшь начало и конец, длительность считается автоматически.
00:00:00 в «Конец (До)» или «Длительность» = до конца видео.
Кнопка «Узнать длительность» показывает длину видео для удобного выбора таймкодов.
Подсказка под таймерами одна и та же для обоих режимов: в режиме 4 вырезается видео (MP4), в режиме 3 — звук (MP3).

НАСТРОЙКИ (кнопка ⚙ справа от выбора режима)
• Светлая или тёмная тема.
• Формат ввода таймкодов: «Начало + Длительность» или «От и До».

ПАПКА СОХРАНЕНИЯ
В самом начале выбери папку для сохранения (кнопка «Обзор…»). Если папка не выбрана — программа напомнит об этом крупным текстом в окне логов.

ОБЩЕЕ
1. Вставь ссылку (кнопка «Вставить»).
2. Выбери папку («Обзор…»).
3. Выбери режим и параметры.
4. Нажми «Старт».
При обрывах программа сама перебирает клиенты YouTube.

Телеграм: @Ruslan_6ATIOIIIKA";
                using (var h = new HelpForm("Справка по режимам", help)) h.ShowDialog(this);
            };
            btnDonate.Click += delegate { using (var d = new DonateForm()) d.ShowDialog(this); };
        }

        private RadioButton MakeModeRadio(string text, bool isChecked)
        {
            return new RadioButton { Text = text, AutoSize = true, Checked = isChecked, Margin = new Padding(0, 0, 16, 0) };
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

        private void UpdateEndTimeLabel(TimeBox start, TimeBox second, Label valueLabel)
        {
            int s = TimeValue(start);
            int v = TimeValue(second);
            if (v <= 0)
            {
                valueLabel.Text = "До конца видео";
                valueLabel.ForeColor = Color.DimGray;
            }
            else if (timeMode == 2)
            {
                int dur = v - s;
                if (dur <= 0) { valueLabel.Text = "00:00:00"; valueLabel.ForeColor = Color.Red; }
                else { valueLabel.Text = FormatTime(dur); valueLabel.ForeColor = Color.Green; }
            }
            else
            {
                valueLabel.Text = FormatTime(s + v);
                valueLabel.ForeColor = Color.Green;
            }
        }

        private void ApplyTimeModeLabels()
        {
            bool fromTo = timeMode == 2;
            lblStart.Text = fromTo ? "Начало (От):" : "Начало:";
            lblDur.Text = fromTo ? "Конец (До):" : "Длительность:";
            lblEndTimeTitle.Text = fromTo ? "Длительность фрагмента:" : "Конец фрагмента:";
            lblAudioStart.Text = fromTo ? "Начало (От):" : "Начало:";
            lblAudioDur.Text = fromTo ? "Конец (До):" : "Длительность:";
            lblAudioEndTimeTitle.Text = fromTo ? "Длительность фрагмента:" : "Конец фрагмента:";
            UpdateTimerHints();
            UpdateEndTimeLabel(startTime, durTime, endTimeLabel);
            UpdateEndTimeLabel(audioStartTime, audioDurTime, audioEndTimeLabel);
        }

        private void UpdateTimerHints()
        {
            bool fromTo = timeMode == 2;
            string text = fromTo
                ? "«Начало (От)» — с какой секунды начинается фрагмент, «Конец (До)» — по какую секунду. Пример: От 00:10:00, До 00:12:00 → длительность фрагмента 00:02:00. Если Конец 00:00:00 — до конца видео."
                : "«Начало» — с какой секунды начинается фрагмент, «Длительность» — сколько секунд от этого момента отрезать. Пример: Начало 00:10:00, Длительность 00:02:00 → отрезок 00:10:00–00:12:00. Если Длительность 00:00:00 — до конца видео.";
            if (lblMode4Hint != null) lblMode4Hint.Text = text;
            if (lblAudioCutHint != null) lblAudioCutHint.Text = text;
        }

        private bool TryGetInterval(TimeBox startBox, TimeBox secondBox, out int sStart, out int sEnd, out int durSec, out string startFmt, out string endFmt)
        {
            sStart = TimeValue(startBox);
            int v = TimeValue(secondBox);
            startFmt = FormatTime(sStart);
            sEnd = -1;
            durSec = 0;
            endFmt = "inf";

            if (timeMode == 2)
            {
                if (v > 0)
                {
                    if (v <= sStart)
                    {
                        MessageBox.Show(this, "Время окончания должно быть больше времени начала", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return false;
                    }
                    sEnd = v;
                    durSec = v - sStart;
                    endFmt = FormatTime(sEnd);
                }
            }
            else
            {
                if (v > 0)
                {
                    durSec = v;
                    sEnd = sStart + v;
                    endFmt = FormatTime(sEnd);
                }
            }
            return true;
        }

        private void OpenSettings()
        {
            bool originalDark = dark;
            using (var sf = new SettingsForm(timeMode, dark, Settings.LoadCheckUpdates(), Settings.LoadProgramAutoupdate(), delegate (bool d) { ApplyTheme(d); }))
            {
                if (sf.ShowDialog(this) == DialogResult.OK)
                {
                    timeMode = sf.ResultTimeMode;
                    Settings.SaveTimeMode(timeMode);
                    Settings.SaveTheme(sf.ResultDark);
                    Settings.SaveCheckUpdates(sf.ResultCheckUpdates);
                    Settings.SaveProgramAutoupdate(sf.ResultAutoUpdate);
                    ApplyTheme(sf.ResultDark);
                    ApplyTimeModeLabels();
                }
                else
                {
                    ApplyTheme(originalDark);
                }
            }
        }

        private void LogFolderSelected(string dir)
        {
            WriteLogBig("ПАПКА СОХРАНЕНИЯ ВЫБРАНА: " + dir, "Green");
            WriteLogBig("ВСЁ ГОТОВО — МОЖНО НАЧИНАТЬ РАБОТУ", "Green");
        }

        private void ShowFolderWarning()
        {
            folderWarnStart = logBox.TextLength;
            WriteLogBig("!!! ПАПКА СОХРАНЕНИЯ МУЛЬТИМЕДИА НЕ ВЫБРАНА !!!", "OrangeRed");
            WriteLogBig("НАЖМИ «ОБЗОР...» И ВЫБЕРИ ИЛИ СОЗДАЙ ПАПКУ ДЛЯ СОХРАНЕНИЯ ФАЙЛОВ.", "OrangeRed");
            folderWarnLen = logBox.TextLength - folderWarnStart;
        }

        private void UpdateFolderStatus()
        {
            string dir = (folderBox.Text ?? "").Trim();
            if (dir.Length > 0)
            {
                if (folderWarnStart >= 0)
                {
                    int start = Math.Min(folderWarnStart, logBox.TextLength);
                    int len = Math.Min(folderWarnLen, logBox.TextLength - start);
                    if (len > 0)
                    {
                        bool ro = logBox.ReadOnly;
                        logBox.ReadOnly = false;
                        logBox.Select(start, len);
                        logBox.SelectedText = "";
                        logBox.ReadOnly = ro;
                    }
                    folderWarnStart = -1; folderWarnLen = 0;
                }
                if (!folderOkLogged)
                {
                    folderOkLogged = true;
                    LogFolderSelected(dir);
                }
            }
            else
            {
                folderOkLogged = false;
                if (folderWarnStart < 0) ShowFolderWarning();
            }
        }

        private void OpenLastFolder()
        {
            try
            {
                if (!string.IsNullOrEmpty(lastOutputFile) && File.Exists(lastOutputFile))
                {
                    System.Diagnostics.Process.Start("explorer.exe", "/select,\"" + lastOutputFile + "\"");
                    return;
                }
                var dir = (folderBox.Text ?? "").Trim();
                if (dir.Length > 0 && Directory.Exists(dir))
                {
                    System.Diagnostics.Process.Start("explorer.exe", "\"" + dir + "\"");
                    return;
                }
                MessageBox.Show(this, "Папка сохранения не выбрана или не существует.", "Открыть папку", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex) { WriteLog("Не удалось открыть папку: " + ex.Message, "Red"); }
        }

        private string NewestFile(string pattern)
        {
            try
            {
                if (Directory.Exists(saveDir))
                    return Directory.GetFiles(saveDir, pattern).Where(f => !f.EndsWith(".part")).OrderByDescending(f => File.GetLastWriteTime(f)).FirstOrDefault();
            }
            catch { }
            return null;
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
            logBox.SelectionFont = logBox.Font;
            logBox.SelectionColor = LogColor(colorName);
            logBox.AppendText(text + "\r\n");
            logBox.ScrollToCaret();
        }

        private void WriteLogBig(string text, string colorName)
        {
            if (logBox == null || logBox.IsDisposed) return;
            if (text == null) text = "";
            if (logBox.InvokeRequired)
            {
                logBox.BeginInvoke((Action)delegate { AppendLogBig(text, colorName); });
            }
            else AppendLogBig(text, colorName);
        }

        private void AppendLogBig(string text, string colorName)
        {
            if (logBox.IsDisposed) return;
            var bigFont = new Font(logBox.Font.FontFamily, 13f, FontStyle.Bold);
            logBox.SelectionStart = logBox.TextLength;
            logBox.SelectionLength = 0;
            logBox.SelectionFont = bigFont;
            logBox.SelectionColor = LogColor(colorName);
            logBox.AppendText(text + "\r\n");
            logBox.SelectionStart = logBox.TextLength;
            logBox.SelectionLength = 0;
            logBox.SelectionFont = logBox.Font;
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
                if (timeMode == 2 && (radioMode4.Checked || (radioMode3.Checked && chkAudioCut.Checked)))
                {
                    TimeBox sb = radioMode4.Checked ? startTime : audioStartTime;
                    TimeBox eb = radioMode4.Checked ? durTime : audioDurTime;
                    int st = TimeValue(sb);
                    int en = TimeValue(eb);
                    if (en > 0 && en <= st)
                    {
                        MessageBox.Show(this, "Время окончания должно быть больше времени начала", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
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
            lastOutputFile = NewestFile("*.mp4");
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
            lastOutputFile = NewestFile("*.mp4");
            WriteLog("\nУСПЕХ! Части (video [дата] 1.mp4, 2.mp4...) в: " + folderBox.Text, "Green");
            SetStatus("Готово.");
        }

        private void DoModeAudio()
        {
            WriteLog("\n[РЕЖИМ 3] Скачивание звука...", "Purple");
            SetStatus("Скачивание звука...");

            if (chkAudioCut.Checked)
            {
                int sStart, sEnd, durSec;
                string startFmt, endFmt;
                if (!TryGetInterval(audioStartTime, audioDurTime, out sStart, out sEnd, out durSec, out startFmt, out endFmt)) return;

                double totalDuration = videoDuration;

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

                if (sEnd > 0) durSec = sEnd - sStart;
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
                lastOutputFile = fragFile;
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
                lastOutputFile = NewestFile("*.mp3");
                UpdateProgress(100);
                WriteLog("\nУСПЕХ! MP3 в: " + folderBox.Text, "Green");
                SetStatus("Готово.");
            }
        }

        private void DoModeFragment()
        {
            int sStart, sEnd;
            int durSec;
            string startFmt, endFmt;
            if (!TryGetInterval(startTime, durTime, out sStart, out sEnd, out durSec, out startFmt, out endFmt)) return;

            double totalDuration = videoDuration;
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

            if (sEnd > 0) durSec = sEnd - sStart;
            WriteLog("\n[РЕЖИМ 4] Скачивание фрагмента с " + startFmt + " по " + endFmt, "Purple");
            SetStatus("Скачивание видео целиком...");
            var fullExtra = new[] { "-f", "bestvideo[ext=mp4]+bestaudio[ext=m4a]/best[ext=mp4]", "--merge-output-format", "mp4" };
            if (!ytdlp.Download(urlBox.Text, saveDir, "%(title)s_full.%(ext)s", fullExtra, "*_full.*")) { WriteLog("Скачивание не удалось.", "Red"); return; }
            if (cancelRequested) return;

            string fullFile = null;
            try
            {
                fullFile = Directory.GetFiles(saveDir, "*_full.*")
                    .Where(f => !f.EndsWith(".part") && !f.EndsWith(".tmp"))
                    .OrderByDescending(File.GetLastWriteTime)
                    .FirstOrDefault();
            }
            catch { }
            if (fullFile == null) { WriteLog("Не найден скачанный видеофайл.", "Red"); return; }

            var baseName = Path.GetFileNameWithoutExtension(fullFile);
            if (baseName.EndsWith("_full")) baseName = baseName.Substring(0, baseName.Length - 5);
            var fragFile = Path.Combine(saveDir, baseName + "_fragment [" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + "].mp4");

            SetStatus("Нарезка фрагмента...");
            var cutArgs = new List<string> { "-y", "-ss", startFmt, "-i", fullFile };
            if (durSec > 0) { cutArgs.Add("-t"); cutArgs.Add(FormatTime(durSec)); }
            cutArgs.AddRange(new[] { "-c:v", "libx264", "-preset", "veryfast", "-crf", "18", "-c:a", "aac", "-b:a", "192k", "-movflags", "+faststart", fragFile });
            RunFfmpeg(cutArgs.ToArray());

            try { File.Delete(fullFile); } catch { }

            if (!File.Exists(fragFile)) { WriteLog("Не удалось вырезать фрагмент.", "Red"); return; }
            lastOutputFile = fragFile;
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
                else if (child is InputField inf)
                {
                    inf.BackColor = vbg;
                    inf.FillColor = _styleInputBg; inf.BorderColor = _styleBorder;
                    inf.Box.BackColor = _styleInputBg; inf.Box.ForeColor = _styleText;
                    foreach (Control ic in inf.Controls)
                    {
                        if (ic is RoundButton irb)
                        {
                            irb.BackColor = _styleInputBg; irb.FillColor = _styleBtnFill; irb.BorderColor = _styleBtnBorder; irb.TextColor = _styleText; irb.HoverFill = _styleBtnHover; irb.PressedFill = _styleBtnPressed; irb.Invalidate();
                        }
                    }
                    inf.Invalidate();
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
