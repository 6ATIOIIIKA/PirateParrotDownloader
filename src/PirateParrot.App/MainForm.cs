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
        private TableLayoutPanel tableMode;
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
        private CrtStatusLamp statusLamp;
        private CrtOverlay crtOverlay;
        private int lastJitterPhase = -1;
        private int lampPhase;
        private CrtStatusState statusState = CrtStatusState.Ready;
        private System.Windows.Forms.Timer crtTimer;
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
            SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.AllPaintingInWmPaint, true);
            BuildUi();
            UpdateModePanels();
            CrtTheme.Load();
            ApplyTheme(Settings.LoadTheme());
            InitLogic();
            Shown += delegate { if (Settings.LoadProgramAutoupdate()) CheckProgramUpdate(); };
            Shown += delegate { if (CrtTheme.Enabled) { EnsureOverlay(); SyncOverlay(); } };
        }

        private void CheckProgramUpdate()
        {
            if (operationInProgress) return;
            var t = new System.Threading.Thread(delegate ()
            {
                AppUpdater.ReleaseInfo rel = null;
                try { rel = AppUpdater.CheckLatest(); } catch { }
                if (rel == null || !AppUpdater.IsNewer(rel.Version, AppInfo.Version)) return;
                try
                {
                    string notes = AppUpdater.GetChangelogBetween(AppInfo.Version, rel.Version, Loc.English);
                    if (!string.IsNullOrWhiteSpace(notes)) rel.Body = notes;
                }
                catch { }
                try { BeginInvoke((Action)delegate { PromptProgramUpdate(rel); }); } catch { }
            });
            t.IsBackground = true;
            t.Start();
        }

        private void PromptProgramUpdate(AppUpdater.ReleaseInfo rel)
        {
            if (IsDisposed || operationInProgress) return;
            string notes = (rel.Body ?? "").Trim();
            if (notes.Length > 1500) notes = notes.Substring(0, 1500) + "...";
            string msg =
                Loc.S("Доступна новая версия программы: v", "A new app version is available: v") + rel.Version + "\r\n" +
                Loc.S("Установлена версия: v", "Installed version: v") + AppInfo.Version + "\r\n\r\n" +
                (notes.Length > 0 ? Loc.S("Список изменений:", "Changelog:") + "\r\n" + notes + "\r\n\r\n" : "") +
                Loc.S("Действительно обновить программу с версии ", "Update the app from version ") + AppInfo.Version + Loc.S(" до ", " to ") + rel.Version + "?\r\n\r\n" +
                Loc.S("Будут скачаны только файлы программы (движки не затрагиваются), затем программа перезапустится.", "Only the app files will be downloaded (the engines are not touched), then the app will restart.");
            var res = MessageBox.Show(this, msg,
                Loc.S("Обновление программы", "App update"), MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (res != DialogResult.Yes) return;
            RunProgramUpdate(rel);
        }

        private void RunProgramUpdate(AppUpdater.ReleaseInfo rel)
        {
            if (!AppUpdater.CanWriteTo(AppPaths.AppDir))
            {
                WriteLog(Loc.S("Обновление невозможно: нет прав на запись в папку программы (", "Update not possible: no write permission to the app folder (") + AppPaths.AppDir + Loc.S("). Запусти программу от администратора.", "). Run the app as administrator."), "Red");
                SetStatus(Loc.S("Обновление невозможно: нет прав на запись", "Update not possible: no write permission"));
                return;
            }
            WriteLog(Loc.S("Скачивание обновления программы v", "Downloading app update v") + rel.Version + "...", "DarkGreen");
            SetStatus(Loc.S("Скачивание обновления v", "Downloading update v") + rel.Version + "...");
            var t = new System.Threading.Thread(delegate ()
            {
                string file = AppUpdater.Download(rel.DownloadUrl, delegate (int pct) { UpdateProgress(pct); });
                if (file == null)
                {
                    WriteLog(Loc.S("Не удалось скачать обновление.", "Failed to download the update."), "Red");
                    SetStatus(Loc.S("Ошибка обновления", "Update error"));
                    return;
                }
                try { File.WriteAllText(AppPaths.UpdatePendingFile, AppInfo.Version + "|" + rel.Version); } catch { }
                if (!AppUpdater.LaunchSilentUpdate(file, AppPaths.AppDir))
                {
                    try { File.Delete(AppPaths.UpdatePendingFile); } catch { }
                    WriteLog(Loc.S("Не удалось запустить установщик обновления (возможно, отклонён запрос прав администратора).", "Failed to start the update installer (the administrator permission prompt may have been declined)."), "Red");
                    SetStatus(Loc.S("Ошибка обновления", "Update error"));
                    return;
                }
                WriteLog(Loc.S("Обновление загружено. Идёт установка, программа перезапустится...", "Update downloaded. Installing, the app will restart..."), "DarkGreen");
                SetStatus(Loc.S("Установка обновления...", "Installing update..."));
                try { BeginInvoke((Action)delegate { Close(); }); } catch { }
            });
            t.IsBackground = true;
            t.Start();
        }

        private void InitLogic()
        {
            ReportLastUpdate();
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
            btnCancel.Click += delegate { if (operationInProgress) { cancelRequested = true; SetStatus(Loc.S("Отмена...", "Cancelling...")); WriteLog(Loc.S("Запрошена отмена...", "Cancel requested..."), "DarkGreen"); } };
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
                    MessageBox.Show(this, Loc.S("Дождись завершения операции или нажми «Отмена».", "Wait for the operation to finish or press «Cancel»."), Loc.S("Подожди", "Please wait"), MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            };
        }

        private void BuildUi()
        {
            groupMode = new RoundCard { Text = Loc.S("Режим", "Mode"), Location = new Point(12, 12), Size = new Size(960, 60), Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right };
            Controls.Add(groupMode);
            tableMode = new TableLayoutPanel { Location = new Point(10, 22), Size = new Size(940, 34), ColumnCount = 2, RowCount = 1, BackColor = Color.White, Margin = new Padding(0), Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right };
            tableMode.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
            tableMode.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            tableMode.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
            var flowMode = new FlowLayoutPanel { AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, Anchor = AnchorStyles.Left, FlowDirection = FlowDirection.LeftToRight, WrapContents = false, BackColor = Color.White, Margin = new Padding(0) };
            radioMode1 = MakeModeRadio(Loc.S("1. Скачать видео целиком", "1. Download full video"), true);
            radioMode2 = MakeModeRadio(Loc.S("2. Скачать и нарезать на части", "2. Download and split into parts"), false);
            radioMode3 = MakeModeRadio(Loc.S("3. Скачать только звук (MP3)", "3. Download audio only (MP3)"), false);
            radioMode4 = MakeModeRadio(Loc.S("4. Скачать фрагмент по таймкоду", "4. Download a fragment by timecode"), false);
            flowMode.Controls.Add(radioMode1);
            flowMode.Controls.Add(radioMode2);
            flowMode.Controls.Add(radioMode3);
            flowMode.Controls.Add(radioMode4);
            btnSettings = new RoundButton { Text = "⚙", Size = new Size(46, 30), Font = new Font("Segoe UI", 11f, FontStyle.Bold), Anchor = AnchorStyles.Right, Margin = new Padding(0) };
            tableMode.Controls.Add(flowMode, 0, 0);
            tableMode.Controls.Add(btnSettings, 1, 0);
            groupMode.Controls.Add(tableMode);
            groupMode.SizeChanged += delegate { LayoutModeTable(); };

            groupIO = new RoundCard { Text = Loc.S("Источник и папка сохранения", "Source and save folder"), Location = new Point(12, 82), Size = new Size(960, 100), Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right };
            Controls.Add(groupIO);

            // Единая сетка: подпись | поле | кнопка. Оба поля начинаются от одной вертикальной линии.
            var gridIO = new TableLayoutPanel { Location = new Point(11, 26), Size = new Size(934, 62), ColumnCount = 3, RowCount = 2, Margin = new Padding(0), Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right };
            gridIO.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 122f));
            gridIO.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
            gridIO.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 108f));
            gridIO.RowStyles.Add(new RowStyle(SizeType.Absolute, 30f));
            gridIO.RowStyles.Add(new RowStyle(SizeType.Absolute, 32f));
            groupIO.Controls.Add(gridIO);

            lblUrl = new CrtLabel { Tag = "hint140", Text = Loc.S("Ссылка:", "URL:"), Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft, Margin = new Padding(0) };
            lblFolder = new CrtLabel { Tag = "hint140", Text = Loc.S("Сохранять в:", "Save to:"), Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft, Margin = new Padding(0) };
            gridIO.Controls.Add(lblUrl, 0, 0);
            gridIO.Controls.Add(lblFolder, 0, 1);

            urlField = new InputField { Dock = DockStyle.Fill, Margin = new Padding(0, 3, 8, 3), Radius = 4 };
            urlBox = urlField.Box;
            btnPaste = new RoundButton { Text = Loc.S("📋 Вставить", "📋 Paste"), Size = new Size(74, 21), Radius = 5, Font = new Font("Segoe UI", 8.5f), TabStop = false };
            btnClearUrl = new RoundButton { Text = "✕", Size = new Size(24, 21), Radius = 5, Font = new Font("Segoe UI", 9f), TabStop = false, Visible = false };
            urlField.AddInnerButton(btnPaste);
            urlField.AddInnerButton(btnClearUrl);
            gridIO.Controls.Add(urlField, 1, 0);

            folderField = new InputField { Dock = DockStyle.Fill, Margin = new Padding(0, 4, 8, 4), Radius = 4 };
            folderBox = folderField.Box;
            gridIO.Controls.Add(folderField, 1, 1);

            btnOpenFolder = new RoundButton { Text = Loc.S("📂 Открыть", "📂 Open"), Dock = DockStyle.Fill, Margin = new Padding(0, 3, 0, 3), Font = new Font("Segoe UI", 8.5f) };
            btnBrowse = new RoundButton { Text = Loc.S("Обзор...", "Browse..."), Dock = DockStyle.Fill, Margin = new Padding(0, 4, 0, 4) };
            gridIO.Controls.Add(btnOpenFolder, 2, 0);
            gridIO.Controls.Add(btnBrowse, 2, 1);

            tips = new ToolTip();
            tips.SetToolTip(btnPaste, Loc.S("Вставить ссылку из буфера обмена", "Paste the link from the clipboard"));
            tips.SetToolTip(btnClearUrl, Loc.S("Очистить поле", "Clear the field"));
            tips.SetToolTip(btnOpenFolder, Loc.S("Открыть папку с последним скачанным файлом", "Open the folder with the last downloaded file"));

            groupParams = new RoundCard { Text = Loc.S("Параметры режима", "Mode parameters"), Location = new Point(12, 192), Size = new Size(960, 140), Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right };
            Controls.Add(groupParams);

            panelMode1 = new Panel { Dock = DockStyle.Fill, Visible = false };
            groupParams.Controls.Add(panelMode1);
            lblSeg = new CrtLabel { Text = Loc.S("Длина куска:", "Part length:"), Location = new Point(15, 30), Size = new Size(100, 20) };
            panelMode1.Controls.Add(lblSeg);
            segTime = NewTimeInput(120, 27);
            segTime.H.Text = "20";
            panelMode1.Controls.Add(segTime.Panel);
            lblSegHint = new CrtLabel { Tag = "hint140", Text = Loc.S("Введи часы, минуты и секунды. По умолчанию 00:20:00 (20 минут).", "Enter hours, minutes and seconds. Default is 00:20:00 (20 minutes)."), Location = new Point(15, 60), Size = new Size(900, 40) };
            panelMode1.Controls.Add(lblSegHint);

            panelMode2 = new Panel { Dock = DockStyle.Fill, Visible = true };
            groupParams.Controls.Add(panelMode2);
            lblMode2Hint = new CrtLabel { Tag = "hint140", Text = Loc.S("Скачивание видео целиком без дополнительных параметров.", "The full video is downloaded with no extra parameters."), Location = new Point(15, 30), Size = new Size(900, 40) };
            panelMode2.Controls.Add(lblMode2Hint);

            panelMode3 = new Panel { Dock = DockStyle.Fill, Visible = false };
            groupParams.Controls.Add(panelMode3);
            chkAudioCut = new CrtCheckBox { Text = Loc.S("Вырезать только фрагмент (по таймкоду)", "Cut only a fragment (by timecode)"), Location = new Point(15, 4), Size = new Size(280, 22) };
            panelMode3.Controls.Add(chkAudioCut);
            lblMode3Hint = new CrtLabel { Tag = "hint140", Text = Loc.S("Режим 3: скачивание только звука и конвертация в MP3.", "Mode 3: audio only, converted to MP3."), Location = new Point(15, 34), Size = new Size(900, 40) };
            panelMode3.Controls.Add(lblMode3Hint);
            panelAudioCut = new Panel { Location = new Point(15, 30), Size = new Size(930, 82), Visible = false };
            panelMode3.Controls.Add(panelAudioCut);
            lblAudioStart = new CrtLabel { Text = Loc.S("Начало:", "Start:"), Location = new Point(0, 3), Size = new Size(85, 20) };
            panelAudioCut.Controls.Add(lblAudioStart);
            audioStartTime = NewTimeInput(85, 0);
            panelAudioCut.Controls.Add(audioStartTime.Panel);
            lblAudioDur = new CrtLabel { Text = Loc.S("Длительность:", "Duration:"), Location = new Point(235, 3), Size = new Size(85, 20) };
            panelAudioCut.Controls.Add(lblAudioDur);
            audioDurTime = NewTimeInput(320, 0);
            panelAudioCut.Controls.Add(audioDurTime.Panel);
            lblAudioTotalDur = new CrtLabel { Text = Loc.S("Длительность видео:", "Video duration:"), Location = new Point(475, 3), Size = new Size(125, 20) };
            panelAudioCut.Controls.Add(lblAudioTotalDur);
            audioDurationLabel = new CrtLabel { Text = "--:--:--", Location = new Point(605, 3), Size = new Size(120, 20), Font = new Font("Segoe UI", 9f, FontStyle.Bold), ForeColor = Color.Gray };
            panelAudioCut.Controls.Add(audioDurationLabel);
            btnAudioGetDur = new RoundButton { Text = Loc.S("Узнать длительность", "Get duration"), Location = new Point(735, 0), Size = new Size(170, 25) };
            panelAudioCut.Controls.Add(btnAudioGetDur);
            lblAudioEndTimeTitle = new CrtLabel { Text = Loc.S("Конец фрагмента:", "Fragment end:"), Location = new Point(85, 28), Size = new Size(155, 20) };
            panelAudioCut.Controls.Add(lblAudioEndTimeTitle);
            audioEndTimeLabel = new CrtLabel { Text = Loc.S("До конца видео", "To end of video"), Location = new Point(245, 28), Size = new Size(140, 20), Font = new Font("Segoe UI", 9f, FontStyle.Bold), ForeColor = Color.DimGray };
            panelAudioCut.Controls.Add(audioEndTimeLabel);
            lblAudioCutHint = new CrtLabel { Tag = "hint140", Text = "", Location = new Point(0, 50), Size = new Size(930, 32) };
            panelAudioCut.Controls.Add(lblAudioCutHint);

            panelMode4 = new Panel { Dock = DockStyle.Fill, Visible = false };
            groupParams.Controls.Add(panelMode4);
            lblStart = new CrtLabel { Text = Loc.S("Начало:", "Start:"), Location = new Point(15, 9), Size = new Size(85, 20) };
            panelMode4.Controls.Add(lblStart);
            startTime = NewTimeInput(100, 6);
            panelMode4.Controls.Add(startTime.Panel);
            lblDur = new CrtLabel { Text = Loc.S("Длительность:", "Duration:"), Location = new Point(250, 9), Size = new Size(85, 20) };
            panelMode4.Controls.Add(lblDur);
            durTime = NewTimeInput(335, 6);
            panelMode4.Controls.Add(durTime.Panel);
            lblTotalDur = new CrtLabel { Text = Loc.S("Длительность видео:", "Video duration:"), Location = new Point(490, 9), Size = new Size(125, 20) };
            panelMode4.Controls.Add(lblTotalDur);
            durationLabel = new CrtLabel { Text = "--:--:--", Location = new Point(620, 9), Size = new Size(120, 20), Font = new Font("Segoe UI", 9f, FontStyle.Bold), ForeColor = Color.Gray };
            panelMode4.Controls.Add(durationLabel);
            btnGetDur = new RoundButton { Text = Loc.S("Узнать длительность", "Get duration"), Location = new Point(750, 5), Size = new Size(170, 27) };
            panelMode4.Controls.Add(btnGetDur);
            lblEndTimeTitle = new CrtLabel { Text = Loc.S("Конец фрагмента:", "Fragment end:"), Location = new Point(100, 36), Size = new Size(155, 20) };
            panelMode4.Controls.Add(lblEndTimeTitle);
            endTimeLabel = new CrtLabel { Text = Loc.S("До конца видео", "To end of video"), Location = new Point(260, 36), Size = new Size(140, 20), Font = new Font("Segoe UI", 9f, FontStyle.Bold), ForeColor = Color.DimGray };
            panelMode4.Controls.Add(endTimeLabel);
            lblMode4Hint = new CrtLabel { Tag = "hint140", Text = "", Location = new Point(15, 62), Size = new Size(930, 44) };
            panelMode4.Controls.Add(lblMode4Hint);

            progressBar = new RoundProgress { Location = new Point(12, 342), Size = new Size(960, 22), Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right, Minimum = 0, Maximum = 100 };
            Controls.Add(progressBar);

            statusLabel = new CrtLabel { Text = Loc.S("Готов к работе.", "Ready."), Location = new Point(12, 370), Size = new Size(960, 20), Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right, ForeColor = Color.DimGray };
            Controls.Add(statusLabel);

            statusLamp = new CrtStatusLamp { Text = Loc.S("Готов к работе.", "Ready."), Location = new Point(12, 368), Size = new Size(960, 22), Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right, Visible = false };
            Controls.Add(statusLamp);

            logBox = new CrtLogBox { Location = new Point(12, 404), Size = new Size(960, 204), Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right, Font = new Font("Consolas", 9f), ReadOnly = true, BackColor = Color.White, BorderStyle = BorderStyle.FixedSingle };
            Controls.Add(logBox);

            btnStart = new RoundButton { Text = Loc.S("Старт", "Start"), Location = new Point(12, 625), Size = new Size(200, 40), Anchor = AnchorStyles.Bottom | AnchorStyles.Left, Font = new Font("Segoe UI", 10f, FontStyle.Bold) };
            btnCancel = new RoundButton { Text = Loc.S("Отмена", "Cancel"), Location = new Point(230, 625), Size = new Size(150, 40), Anchor = AnchorStyles.Bottom | AnchorStyles.Left, Enabled = false };
            btnHelp = new RoundButton { Text = "?", Location = new Point(395, 625), Size = new Size(50, 40), Anchor = AnchorStyles.Bottom | AnchorStyles.Left, Font = new Font("Segoe UI", 12f, FontStyle.Bold) };
            btnDonate = new RoundButton { Text = Loc.S("☕ Поддержать", "☕ Support"), Location = new Point(452, 625), Size = new Size(150, 40), Anchor = AnchorStyles.Bottom | AnchorStyles.Left, Font = new Font("Segoe UI", 9.5f, FontStyle.Bold) };
            btnExit = new RoundButton { Text = Loc.S("Выход", "Exit"), Location = new Point(822, 625), Size = new Size(150, 40), Anchor = AnchorStyles.Bottom | AnchorStyles.Right };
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
                    if (MessageBox.Show(this, Loc.S("Идёт операция. Прервать и выйти?", "An operation is in progress. Abort and exit?"), Loc.S("Выход", "Exit"), MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
                    cancelRequested = true;
                    System.Threading.Thread.Sleep(500);
                }
                Close();
            };
            btnPaste.Click += delegate { try { if (Clipboard.ContainsText()) urlBox.Text = Clipboard.GetText().Trim(); } catch { } };
            btnClearUrl.Click += delegate { urlBox.Text = ""; urlBox.Focus(); };
            btnOpenFolder.Click += delegate { OpenLastFolder(); };
            btnBrowse.Click += delegate { using (var dlg = new FolderBrowserDialog()) { dlg.Description = Loc.S("Куда сохранять готовые файлы?", "Where to save the finished files?"); dlg.ShowNewFolderButton = true; if (dlg.ShowDialog(this) == DialogResult.OK) { folderBox.Text = dlg.SelectedPath; Settings.SaveSavePath(dlg.SelectedPath); } } };

            btnHelp.Click += delegate
            {
                string help = Loc.English ? @"HELP: THE 4 MODES

MODE 1 — Download the full video
One ready MP4 in the best quality, no parameters needed.
The [date-time] suffix is added to the file name automatically.

MODE 2 — Download and split into parts
Downloads the whole video and splits it into equal parts of the set length.
The part length is entered as HH:MM:SS, default 00:20:00.
Example: 00:05:00 → 5-minute parts; afterwards it offers to delete the source file.

MODE 3 — Download audio only (MP3)
Downloads only the audio and converts it to MP3.
The option «Cut only a fragment (by timecode)» cuts out just the needed piece of audio.

MODE 4 — Download a fragment by timecode
Downloads only the video segment (MP4) selected by timecodes.

TIMECODES (modes 3 and 4)
The input format is selected in settings (the ⚙ button next to the mode selector):
• «Start + Duration» — «Start» is the timecode of the fragment start, «Duration» is the length of the fragment from that start point (not the end time). The app calculates the end itself: Start + Duration.
• «From and To» — «From» and «To» are two timecodes: the start and the end of the fragment. The app calculates the duration itself: To − From.
00:00:00 in «End (To)» or «Duration» = until the end of the video.
The «Get duration» button shows the video length to make picking timecodes easier.
The hint under the timers is the same for both modes: mode 4 cuts video (MP4), mode 3 cuts audio (MP3).

SETTINGS (the ⚙ button next to the mode selector)
• Light or dark theme.
• Timecode input format: «Start + Duration» or «From and To».
• Interface language: Russian or English.

SAVE FOLDER
At the start, choose a folder for saving (the «Browse...» button). If no folder is chosen, the app reminds you with big text in the log window.

GENERAL
1. Paste the link (the «Paste» button).
2. Choose the folder («Browse...»).
3. Choose the mode and parameters.
4. Press «Start».
On interruptions the app tries YouTube clients one by one automatically.

Telegram: @Ruslan_6ATIOIIIKA" : @"СПРАВКА ПО 4 РЕЖИМАМ РАБОТЫ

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
• «Начало + Длительность» — «Начало» это таймкод стартовой точки отрезка, «Длительность» — длина отрезка от этой стартовой точки (не время окончания). Конец программа считает сама: Начало + Длительность.
• «От и До» — «От» и «До» это два таймкода: начало и конец отрезка. Длительность программа считает сама: До − От.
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
                using (var h = new HelpForm(Loc.S("Справка по режимам", "Help on the modes"), help)) h.ShowDialog(this);
            };
            btnDonate.Click += delegate { using (var d = new DonateForm()) d.ShowDialog(this); };
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            WindowChrome.Apply(this);
        }

        private RadioButton MakeModeRadio(string text, bool isChecked)
        {
            return new CrtRadioButton { Text = text, AutoSize = true, Checked = isChecked, Margin = new Padding(0, 0, 16, 0), Tag = "mode" };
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
            var l1 = new CrtLabel { Text = ":", Location = new Point(30, 2), Size = new Size(10, 20), TextAlign = ContentAlignment.MiddleCenter };
            var m = MakeTimeBox(); m.Location = new Point(40, 0);
            var l2 = new CrtLabel { Text = ":", Location = new Point(70, 2), Size = new Size(10, 20), TextAlign = ContentAlignment.MiddleCenter };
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
                valueLabel.Text = Loc.S("До конца видео", "To end of video");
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
            lblStart.Text = fromTo ? Loc.S("Начало (От):", "Start (From):") : Loc.S("Начало:", "Start:");
            lblDur.Text = fromTo ? Loc.S("Конец (До):", "End (To):") : Loc.S("Длительность:", "Duration:");
            lblEndTimeTitle.Text = fromTo ? Loc.S("Длительность фрагмента:", "Fragment duration:") : Loc.S("Конец фрагмента:", "Fragment end:");
            lblAudioStart.Text = fromTo ? Loc.S("Начало (От):", "Start (From):") : Loc.S("Начало:", "Start:");
            lblAudioDur.Text = fromTo ? Loc.S("Конец (До):", "End (To):") : Loc.S("Длительность:", "Duration:");
            lblAudioEndTimeTitle.Text = fromTo ? Loc.S("Длительность фрагмента:", "Fragment duration:") : Loc.S("Конец фрагмента:", "Fragment end:");
            UpdateTimerHints();
            UpdateEndTimeLabel(startTime, durTime, endTimeLabel);
            UpdateEndTimeLabel(audioStartTime, audioDurTime, audioEndTimeLabel);
        }

        private void UpdateTimerHints()
        {
            bool fromTo = timeMode == 2;
            string text = fromTo
                ? Loc.S("«Начало (От)» и «Конец (До)» — два таймкода: «От» — где отрезок начинается, «До» — где заканчивается. Длительность программа считает сама: До − От. Пример: От 00:10:00, До 00:12:00 → длительность фрагмента 00:02:00. Если Конец (До) 00:00:00 — до конца видео.", "«Start (From)» and «End (To)» are two timecodes: «From» is where the fragment starts, «To» is where it ends. The app calculates the duration itself: To − From. Example: From 00:10:00, To 00:12:00 → fragment duration 00:02:00. If End (To) is 00:00:00 — until the end of the video.")
                : Loc.S("«Начало» — таймкод стартовой точки отрезка. «Длительность» — длина отрезка от этой стартовой точки (не время окончания). Конец программа считает сама: Начало + Длительность. Пример: Начало 00:10:00, Длительность 00:02:00 → отрезок с 00:10:00 по 00:12:00. Если Длительность 00:00:00 — до конца видео.", "«Start» is the timecode of the fragment start. «Duration» is the length of the fragment from that start point (not the end time). The app calculates the end itself: Start + Duration. Example: Start 00:10:00, Duration 00:02:00 → the fragment from 00:10:00 to 00:12:00. If Duration is 00:00:00 — until the end of the video.");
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
                        MessageBox.Show(this, Loc.S("Время окончания должно быть больше времени начала", "The end time must be later than the start time"), Loc.S("Ошибка", "Error"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
            using (var sf = new SettingsForm(timeMode, dark, Settings.LoadCheckUpdates(), Settings.LoadProgramAutoupdate(), Loc.English, delegate (bool d) { ApplyTheme(d); }))
            {
                if (sf.ShowDialog(this) == DialogResult.OK)
                {
                    timeMode = sf.ResultTimeMode;
                    Settings.SaveTimeMode(timeMode);
                    Settings.SaveTheme(sf.ResultDark);
                    Settings.SaveCheckUpdates(sf.ResultCheckUpdates);
                    Settings.SaveProgramAutoupdate(sf.ResultAutoUpdate);
                    CrtTheme.Save();
                    ApplyTheme(sf.ResultDark);
                    ApplyTimeModeLabels();
                    if (sf.ResultEnglish != Loc.English)
                    {
                        Settings.SaveLanguage(sf.ResultEnglish);
                        Loc.English = sf.ResultEnglish;
                        MessageBox.Show(this, Loc.S("Язык изменён. Программа перезапустится.", "Language changed. The app will restart."), Loc.S("Язык", "Language"), MessageBoxButtons.OK, MessageBoxIcon.Information);
                        try { System.Diagnostics.Process.Start(Application.ExecutablePath); } catch { }
                        Close();
                        return;
                    }
                }
                else
                {
                    CrtTheme.Load();
                    ApplyTheme(originalDark);
                }
            }
        }

        private void ReportLastUpdate()
        {
            try
            {
                if (!File.Exists(AppPaths.UpdatePendingFile))
                {
                    if (File.Exists(AppPaths.UpdateResultFile)) File.Delete(AppPaths.UpdateResultFile);
                    return;
                }
                string pending = File.ReadAllText(AppPaths.UpdatePendingFile).Trim();
                File.Delete(AppPaths.UpdatePendingFile);
                string oldVer = "", newVer = "";
                var parts = pending.Split('|');
                if (parts.Length >= 2) { oldVer = parts[0]; newVer = parts[1]; }
                string result = null;
                if (File.Exists(AppPaths.UpdateResultFile))
                {
                    result = File.ReadAllText(AppPaths.UpdateResultFile).Trim();
                    File.Delete(AppPaths.UpdateResultFile);
                }
                bool ok;
                string reason = null;
                if (result != null)
                {
                    ok = result == "ok";
                    if (!ok) reason = result.StartsWith("fail|") ? result.Substring(5) : Loc.S("неизвестная ошибка", "unknown error");
                }
                else
                {
                    ok = AppInfo.Version == newVer;
                    if (!ok) reason = Loc.S("установщик обновления не завершил работу", "the update installer did not finish");
                }
                if (ok && AppInfo.Version != newVer)
                {
                    ok = false;
                    reason = Loc.S("после установки версия не изменилась", "the version did not change after installation");
                }
                string fromTo = Loc.S("Обновление с версии v", "Update from version v") + oldVer + Loc.S(" на версию v", " to v") + newVer;
                if (ok) { WriteLogBig(fromTo + Loc.S(" завершено успешно.", " completed successfully."), "Green"); ShowUpdateChangelog(oldVer, newVer); }
                else WriteLogBig(fromTo + Loc.S(" не удалось: ", " failed: ") + reason + ".", "Red");
            }
            catch { }
        }

        private void ShowUpdateChangelog(string oldVer, string newVer)
        {
            var t = new System.Threading.Thread(delegate ()
            {
                string notes = null;
                try { notes = AppUpdater.GetChangelogBetween(oldVer, newVer, Loc.English); } catch { }
                try
                {
                    BeginInvoke((Action)delegate
                    {
                        if (string.IsNullOrWhiteSpace(notes))
                        {
                            WriteLog(Loc.S("Список изменений получить не удалось.", "Could not fetch the changelog."));
                            return;
                        }
                        WriteLog(Loc.S("Список изменений с версии v", "Changelog from version v") + oldVer + Loc.S(" до v", " to v") + newVer + ":", "DarkGreen");
                        foreach (var line in notes.Split('\n'))
                        {
                            string l = line.TrimEnd('\r').TrimEnd();
                            if (l.Length > 0) WriteLog(l);
                        }
                    });
                }
                catch { }
            });
            t.IsBackground = true;
            t.Start();
        }

        private void LogFolderSelected(string dir)
        {
            WriteLogBig(Loc.S("ПАПКА СОХРАНЕНИЯ ВЫБРАНА: ", "SAVE FOLDER SELECTED: ") + dir, "Green");
            WriteLogBig(Loc.S("ВСЁ ГОТОВО — МОЖНО НАЧИНАТЬ РАБОТУ", "ALL SET — READY TO GO"), "Green");
        }

        private void ShowFolderWarning()
        {
            folderWarnStart = logBox.TextLength;
            WriteLogBig(Loc.S("!!! ПАПКА СОХРАНЕНИЯ МУЛЬТИМЕДИА НЕ ВЫБРАНА !!!", "!!! MEDIA SAVE FOLDER IS NOT SELECTED !!!"), "OrangeRed");
            WriteLogBig(Loc.S("НАЖМИ «ОБЗОР...» И ВЫБЕРИ ИЛИ СОЗДАЙ ПАПКУ ДЛЯ СОХРАНЕНИЯ ФАЙЛОВ.", "PRESS «BROWSE...» AND CHOOSE OR CREATE A FOLDER TO SAVE FILES."), "OrangeRed");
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
                MessageBox.Show(this, Loc.S("Папка сохранения не выбрана или не существует.", "The save folder is not selected or does not exist."), Loc.S("Открыть папку", "Open folder"), MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex) { WriteLog(Loc.S("Не удалось открыть папку: ", "Failed to open the folder: ") + ex.Message, "Red"); }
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
            if (CrtTheme.Enabled)
            {
                if (name == "Red" || name == "DarkRed" || name == "Crimson") return CrtTheme.Error;
                if (name == "Green" || name == "DarkGreen" || name == "LimeGreen") return CrtTheme.Success;
                if (name == "DarkYellow" || name == "Goldenrod" || name == "Orange" || name == "Gold") return CrtTheme.Warning;
                if (name == "Gray" || name == "DimGray") return CrtTheme.Muted;
                return CrtTheme.Text;
            }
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
            if (statusLabel.InvokeRequired) { statusLabel.BeginInvoke((Action)delegate { SetStatus(text); }); return; }
            statusLabel.Text = text;
            statusState = CrtFx.DetectState(text);
            if (statusLamp != null && !statusLamp.IsDisposed)
            {
                statusLamp.Text = text;
                statusLamp.State = statusState;
                statusLamp.Invalidate();
            }
        }

        // ---------- Длительность ----------

        private void FetchDuration(RoundButton btn)
        {
            if (string.IsNullOrWhiteSpace(urlBox.Text))
            {
                MessageBox.Show(this, Loc.S("Сначала вставь ссылку.", "Paste a link first."), Loc.S("Нет ссылки", "No link"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            btn.Enabled = false; btn.Text = Loc.S("Загрузка...", "Loading...");
            Application.DoEvents();
            SetStatus(Loc.S("Получаю длительность видео...", "Getting the video duration..."));
            double d = ytdlp.GetDuration(urlBox.Text.Trim());
            if (d > 0)
            {
                videoDuration = d;
                durationLabel.Text = FormatTime((int)d); durationLabel.ForeColor = Color.Green;
                audioDurationLabel.Text = FormatTime((int)d); audioDurationLabel.ForeColor = Color.Green;
                WriteLog(Loc.S("Длительность видео: ", "Video duration: ") + FormatTime((int)d), "Green");
                SetStatus(Loc.S("Длительность получена.", "Duration received."));
            }
            else
            {
                durationLabel.Text = Loc.S("не удалось", "failed"); durationLabel.ForeColor = Color.Red;
                audioDurationLabel.Text = Loc.S("не удалось", "failed"); audioDurationLabel.ForeColor = Color.Red;
                WriteLog(Loc.S("Не удалось получить длительность видео.", "Failed to get the video duration."), "DarkGreen");
                SetStatus(Loc.S("Не удалось получить длительность.", "Failed to get the duration."));
            }
            btn.Text = Loc.S("Узнать длительность", "Get duration"); btn.Enabled = true;
        }

        // ---------- Старт ----------

        private void DoStart()
        {
            try
            {
                if (operationInProgress) return;
                if (string.IsNullOrWhiteSpace(urlBox.Text)) { MessageBox.Show(this, Loc.S("Введи ссылку на видео.", "Enter a video link."), Loc.S("Ошибка", "Error"), MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
                if (string.IsNullOrWhiteSpace(folderBox.Text)) { MessageBox.Show(this, Loc.S("Выбери папку для сохранения.", "Choose a save folder."), Loc.S("Ошибка", "Error"), MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
                if (!Directory.Exists(folderBox.Text))
                {
                    try { Directory.CreateDirectory(folderBox.Text); }
                    catch (Exception ex) { MessageBox.Show(this, Loc.S("Не удалось создать папку:\n", "Failed to create the folder:\n") + ex.Message, Loc.S("Ошибка", "Error"), MessageBoxButtons.OK, MessageBoxIcon.Error); return; }
                }
                if (!File.Exists(AppPaths.YtDlp))
                {
                    MessageBox.Show(this, Loc.S("yt-dlp.exe не найден рядом с программой.\n\nПереустанови программу установщиком (в нём уже есть все компоненты).", "yt-dlp.exe was not found next to the app.\n\nReinstall the app using the installer (it already includes all components)."), Loc.S("Нет yt-dlp", "No yt-dlp"), MessageBoxButtons.OK, MessageBoxIcon.Error);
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
                        MessageBox.Show(this, Loc.S("Время окончания должно быть больше времени начала", "The end time must be later than the start time"), Loc.S("Ошибка", "Error"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                }
                var r = MessageBox.Show(this, Loc.S("Начинаем скачивание в:\n", "Starting the download to:\n") + folderBox.Text, Loc.S("Подтверждение", "Confirmation"), MessageBoxButtons.YesNo, MessageBoxIcon.Question);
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
                    WriteLog(Loc.S("ОШИБКА: ", "ERROR: ") + ex.Message, "Red");
                    SetStatus(Loc.S("Ошибка.", "Error."));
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
                WriteLog(Loc.S("КРИТИЧЕСКАЯ ОШИБКА КНОПКИ СТАРТ: ", "CRITICAL START-BUTTON ERROR: ") + ex.Message, "Red");
            }
        }

        // ---------- Режимы ----------

        private void DoModeWhole()
        {
            WriteLog(Loc.S("\n[РЕЖИМ 1] Скачивание видео целиком...", "\n[MODE 1] Downloading the full video..."), "Purple");
            SetStatus(Loc.S("Скачивание видео...", "Downloading video..."));
            var extra = new[] { "-f", "bestvideo[ext=mp4]+bestaudio[ext=m4a]/best[ext=mp4]", "--merge-output-format", "mp4" };
            if (!ytdlp.Download(urlBox.Text, saveDir, "%(title)s [" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + "].mp4", extra, "*.mp4"))
            {
                WriteLog(Loc.S("Скачивание не удалось.", "Download failed."), "Red");
                return;
            }
            lastOutputFile = NewestFile("*.mp4");
            UpdateProgress(100);
            WriteLog(Loc.S("\nУСПЕХ! Видео скачано в: ", "\nSUCCESS! Video saved to: ") + folderBox.Text, "Green");
            SetStatus(Loc.S("Готово.", "Done."));
        }

        private void DoModeSplit()
        {
            int segSec = TimeValue(segTime);
            if (segSec <= 0) { MessageBox.Show(this, Loc.S("Длина куска не может быть нулевой.", "Part length cannot be zero."), Loc.S("Ошибка", "Error"), MessageBoxButtons.OK, MessageBoxIcon.Error); return; }

            WriteLog(Loc.S("\n[РЕЖИМ 2] Длина куска: ", "\n[MODE 2] Part length: ") + FormatTime(segSec), "Purple");
            SetStatus(Loc.S("Скачивание видео...", "Downloading video..."));
            var videoPath = Path.Combine(saveDir, "video.mp4");
            if (!File.Exists(videoPath))
            {
                var extra = new[] { "-f", "bestvideo[ext=mp4]+bestaudio[ext=m4a]/best[ext=mp4]", "--merge-output-format", "mp4" };
                if (!ytdlp.Download(urlBox.Text, saveDir, "video.mp4", extra, "video.mp4")) { WriteLog(Loc.S("Скачивание не удалось.", "Download failed."), "Red"); return; }
            }
            else WriteLog(Loc.S("video.mp4 уже есть, пропускаю скачивание.", "video.mp4 already exists, skipping the download."), "DarkGray");

            if (cancelRequested) return;

            SetStatus(Loc.S("Нарезка видео на части...", "Splitting the video into parts..."));
            WriteLog(Loc.S("\n[РЕЖИМ 2] Нарезка на части...", "\n[MODE 2] Splitting into parts..."), "Purple");
            progressBar.Style = "Marquee"; progressBar.MarqueeAnimationSpeed = 30;

            var ffArgs = new[] { "-i", "video.mp4", "-c", "copy", "-f", "segment", "-segment_time", segSec.ToString(), "-reset_timestamps", "1", "-start_number", "1", "video [" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + "] %d.mp4" };
            RunFfmpeg(ffArgs);

            progressBar.Style = "Blocks"; UpdateProgress(100);

            if (MessageBox.Show(this, Loc.S("Удалить исходный video.mp4 для экономии места?", "Delete the source video.mp4 to save disk space?"), Loc.S("Готово", "Done"), MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try { File.Delete(videoPath); } catch { }
            }
            lastOutputFile = NewestFile("*.mp4");
            WriteLog(Loc.S("\nУСПЕХ! Части (video [дата] 1.mp4, 2.mp4...) в: ", "\nSUCCESS! Parts (video [date] 1.mp4, 2.mp4...) in: ") + folderBox.Text, "Green");
            SetStatus(Loc.S("Готово.", "Done."));
        }

        private void DoModeAudio()
        {
            WriteLog(Loc.S("\n[РЕЖИМ 3] Скачивание звука...", "\n[MODE 3] Downloading audio..."), "Purple");
            SetStatus(Loc.S("Скачивание звука...", "Downloading audio..."));

            if (chkAudioCut.Checked)
            {
                int sStart, sEnd, durSec;
                string startFmt, endFmt;
                if (!TryGetInterval(audioStartTime, audioDurTime, out sStart, out sEnd, out durSec, out startFmt, out endFmt)) return;

                double totalDuration = videoDuration;

                if (totalDuration <= 0) { WriteLog(Loc.S("ВНИМАНИЕ: длительность видео неизвестна — проверка границ пропущена.", "WARNING: video duration is unknown — bounds check skipped."), "DarkGreen"); }
                else
                {
                    if (sStart >= totalDuration) { MessageBox.Show(this, Loc.S("Начало (", "Start (") + startFmt + Loc.S(") за пределами видео (длительность: ", ") is outside the video (duration: ") + FormatTime((int)totalDuration) + ").", Loc.S("Ошибка диапазона", "Range error"), MessageBoxButtons.OK, MessageBoxIcon.Error); return; }
                    if (endFmt != "inf" && sEnd > totalDuration)
                    {
                        var rr = MessageBox.Show(this, Loc.S("Конец фрагмента (", "Fragment end (") + endFmt + Loc.S(") выходит за пределы видео (длительность: ", ") is beyond the end of the video (duration: ") + FormatTime((int)totalDuration) + Loc.S(").\n\nОбрезать до ", ").\n\nTrim to ") + FormatTime((int)totalDuration) + "?", Loc.S("Выход за пределы", "Out of range"), MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                        if (rr == DialogResult.Yes) { endFmt = FormatTime((int)totalDuration); sEnd = (int)totalDuration; }
                        else return;
                    }
                }

                if (sEnd > 0) durSec = sEnd - sStart;
                WriteLog(Loc.S("Вырезаю аудио с ", "Cutting audio from ") + startFmt + Loc.S(" по ", " to ") + endFmt, "Purple");
                SetStatus(Loc.S("Скачивание аудио целиком...", "Downloading the full audio..."));
                var fullExtra = new[] { "-f", "bestaudio" };
                if (!ytdlp.Download(urlBox.Text, saveDir, "%(title)s_full.%(ext)s", fullExtra, "*_full.*")) { WriteLog(Loc.S("Скачивание не удалось.", "Download failed."), "Red"); return; }
                if (cancelRequested) return;

                string fullFile = null;
                try { fullFile = Directory.GetFiles(saveDir, "*_full.*").FirstOrDefault(f => !f.EndsWith(".part") && !f.EndsWith(".tmp")); } catch { }
                if (fullFile == null) { WriteLog(Loc.S("Не найден скачанный аудиофайл.", "Downloaded audio file not found."), "Red"); return; }

                var baseName = Path.GetFileNameWithoutExtension(fullFile);
                if (baseName.EndsWith("_full")) baseName = baseName.Substring(0, baseName.Length - 5);
                var fragFile = Path.Combine(saveDir, baseName + "_fragment [" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + "].mp3");

                SetStatus(Loc.S("Нарезка аудиофрагмента...", "Cutting the audio fragment..."));
                var cutArgs = new List<string> { "-y", "-ss", startFmt, "-i", fullFile };
                if (durSec > 0) { cutArgs.Add("-t"); cutArgs.Add(FormatTime(durSec)); }
                cutArgs.AddRange(new[] { "-vn", "-c:a", "libmp3lame", "-q:a", "2", fragFile });
                RunFfmpeg(cutArgs.ToArray());

                try { File.Delete(fullFile); } catch { }

                if (!File.Exists(fragFile)) { WriteLog(Loc.S("Не удалось вырезать фрагмент.", "Failed to cut the fragment."), "Red"); return; }
                lastOutputFile = fragFile;
                UpdateProgress(100);
                WriteLog(Loc.S("\nУСПЕХ! MP3 в: ", "\nSUCCESS! MP3 saved to: ") + folderBox.Text, "Green");
                SetStatus(Loc.S("Готово.", "Done."));
                return;
            }
            else
            {
                var extra = new[] { "-f", "bestaudio", "-x", "--audio-format", "mp3" };
                var template = "%(title)s [" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + "].%(ext)s";
                if (!ytdlp.Download(urlBox.Text, saveDir, template, extra, "*.mp3")) { WriteLog(Loc.S("Скачивание не удалось.", "Download failed."), "Red"); return; }
                lastOutputFile = NewestFile("*.mp3");
                UpdateProgress(100);
                WriteLog(Loc.S("\nУСПЕХ! MP3 в: ", "\nSUCCESS! MP3 saved to: ") + folderBox.Text, "Green");
                SetStatus(Loc.S("Готово.", "Done."));
            }
        }

        private void DoModeFragment()
        {
            int sStart, sEnd;
            int durSec;
            string startFmt, endFmt;
            if (!TryGetInterval(startTime, durTime, out sStart, out sEnd, out durSec, out startFmt, out endFmt)) return;

            double totalDuration = videoDuration;
            if (totalDuration <= 0) { WriteLog(Loc.S("ВНИМАНИЕ: длительность видео неизвестна — проверка границ пропущена.", "WARNING: video duration is unknown — bounds check skipped."), "DarkGreen"); }
            else
            {
                if (sStart >= totalDuration) { MessageBox.Show(this, Loc.S("Начало (", "Start (") + startFmt + Loc.S(") за пределами видео (длительность: ", ") is outside the video (duration: ") + FormatTime((int)totalDuration) + ").", Loc.S("Ошибка диапазона", "Range error"), MessageBoxButtons.OK, MessageBoxIcon.Error); return; }
                if (endFmt != "inf" && sEnd > totalDuration)
                {
                    var rr = MessageBox.Show(this, Loc.S("Конец фрагмента (", "Fragment end (") + endFmt + Loc.S(") выходит за пределы видео (длительность: ", ") is beyond the end of the video (duration: ") + FormatTime((int)totalDuration) + Loc.S(").\n\nОбрезать до ", ").\n\nTrim to ") + FormatTime((int)totalDuration) + "?", Loc.S("Выход за пределы", "Out of range"), MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                    if (rr == DialogResult.Yes) { endFmt = FormatTime((int)totalDuration); sEnd = (int)totalDuration; }
                    else return;
                }
            }

            if (sEnd > 0) durSec = sEnd - sStart;
            WriteLog(Loc.S("\n[РЕЖИМ 4] Скачивание фрагмента с ", "\n[MODE 4] Downloading fragment from ") + startFmt + Loc.S(" по ", " to ") + endFmt, "Purple");
            SetStatus(Loc.S("Скачивание видео целиком...", "Downloading the full video..."));
            var fullExtra = new[] { "-f", "bestvideo[ext=mp4]+bestaudio[ext=m4a]/best[ext=mp4]", "--merge-output-format", "mp4" };
            if (!ytdlp.Download(urlBox.Text, saveDir, "%(title)s_full.%(ext)s", fullExtra, "*_full.*")) { WriteLog(Loc.S("Скачивание не удалось.", "Download failed."), "Red"); return; }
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
            if (fullFile == null) { WriteLog(Loc.S("Не найден скачанный видеофайл.", "Downloaded video file not found."), "Red"); return; }

            var baseName = Path.GetFileNameWithoutExtension(fullFile);
            if (baseName.EndsWith("_full")) baseName = baseName.Substring(0, baseName.Length - 5);
            var fragFile = Path.Combine(saveDir, baseName + "_fragment [" + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + "].mp4");

            SetStatus(Loc.S("Нарезка фрагмента...", "Cutting the fragment..."));
            var cutArgs = new List<string> { "-y", "-ss", startFmt, "-i", fullFile };
            if (durSec > 0) { cutArgs.Add("-t"); cutArgs.Add(FormatTime(durSec)); }
            cutArgs.AddRange(new[] { "-c:v", "libx264", "-preset", "veryfast", "-crf", "18", "-c:a", "aac", "-b:a", "192k", "-movflags", "+faststart", fragFile });
            RunFfmpeg(cutArgs.ToArray());

            try { File.Delete(fullFile); } catch { }

            if (!File.Exists(fragFile)) { WriteLog(Loc.S("Не удалось вырезать фрагмент.", "Failed to cut the fragment."), "Red"); return; }
            lastOutputFile = fragFile;
            UpdateProgress(100);
            WriteLog(Loc.S("\nУСПЕХ! Фрагмент скачан в: ", "\nSUCCESS! Fragment saved to: ") + folderBox.Text, "Green");
            SetStatus(Loc.S("Готово.", "Done."));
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

        /// <summary>Строка «Режим»: в стиле блоков 2 правая кнопка отодвигается от срезанного угла карточки.</summary>
        private void LayoutModeTable()
        {
            if (groupMode == null || tableMode == null) return;
            int rightGap = (CrtTheme.Enabled && CrtTheme.AltCards) ? 46 : 10;
            tableMode.SetBounds(10, 22, Math.Max(120, groupMode.Width - 10 - rightGap), 34);
        }

        private void ApplyTheme(bool isDark)
        {
            dark = isDark;
            bool crt = CrtTheme.Enabled;
            Color bg, cardCol, border, text, muted, inputBg, logBg, btnFill, btnBorder, btnHover, btnPressed, accent, accentHover, accentPressed, accentText;
            Color donateFill, donateBorder, donateText, donateHover, donatePressed;

            if (crt)
            {
                CrtTheme.Rebuild();
                bg = CrtTheme.Bg; cardCol = CrtTheme.Card; border = CrtTheme.CardBorder; text = CrtTheme.Text; muted = CrtTheme.Muted;
                inputBg = CrtTheme.InputBg; logBg = CrtTheme.LogBg;
                btnFill = UiDraw.Mix(CrtTheme.Card, CrtTheme.Accent, 0.06f);
                btnBorder = CrtTheme.CardBorder;
                btnHover = UiDraw.Mix(CrtTheme.Card, CrtTheme.Accent, 0.18f);
                btnPressed = UiDraw.Darken(CrtTheme.Card, 0.25f);
                accent = CrtTheme.Accent; accentHover = CrtTheme.AccentHover;
                accentPressed = CrtTheme.AccentPressed; accentText = CrtTheme.AccentText;
                donateFill = UiDraw.Mix(CrtTheme.Card, CrtTheme.Warning, 0.22f);
                donateBorder = UiDraw.Mix(CrtTheme.Card, CrtTheme.Warning, 0.55f);
                donateText = CrtTheme.Warning;
                donateHover = UiDraw.Mix(CrtTheme.Card, CrtTheme.Warning, 0.34f);
                donatePressed = UiDraw.Mix(CrtTheme.Card, CrtTheme.Warning, 0.12f);
            }
            else if (isDark)
            {
                bg = C("#0F1419"); cardCol = C("#1A2129"); border = C("#2A343D"); text = C("#E6EDF3"); muted = C("#8B98A5");
                inputBg = C("#222B34"); logBg = C("#12181E");
                btnFill = C("#232C35"); btnBorder = C("#33404B"); btnHover = C("#2C3742"); btnPressed = C("#1B232B");
                accent = C("#12B27E"); accentHover = C("#3ED39F"); accentPressed = C("#0C8A61"); accentText = C("#FFFFFF");
                donateFill = C("#E3AD2A"); donateBorder = C("#E3AD2A"); donateText = C("#2A1E00");
                donateHover = C("#EDBE48"); donatePressed = C("#CE9A1E");
            }
            else
            {
                bg = C("#F4F6F8"); cardCol = C("#FFFFFF"); border = C("#E4E8EC"); text = C("#1F2A33"); muted = C("#6B7885");
                inputBg = C("#F7F9FA"); logBg = C("#FFFFFF");
                btnFill = C("#EDF1F4"); btnBorder = C("#D9E0E6"); btnHover = C("#E2E9EE"); btnPressed = C("#D3DDE4");
                accent = C("#0FA86A"); accentHover = C("#22C786"); accentPressed = C("#0A8A57"); accentText = C("#FFFFFF");
                donateFill = C("#E3AD2A"); donateBorder = C("#E3AD2A"); donateText = C("#2A1E00");
                donateHover = C("#EDBE48"); donatePressed = C("#CE9A1E");
            }

            ThemePalette.Dark = isDark;
            ThemePalette.Bg = bg;
            ThemePalette.Card = cardCol;
            ThemePalette.CardBorder = border;
            ThemePalette.Text = text;
            ThemePalette.Muted = muted;
            ThemePalette.InputBack = inputBg;
            ThemePalette.LogBg = logBg;
            ThemePalette.Accent = accent;
            ThemePalette.AccentHover = accentHover;

            _styleCard = cardCol; _styleBorder = border; _styleMuted = muted;
            _styleInputBg = inputBg; _styleLogBg = logBg; _styleText = text;
            _styleBtnFill = btnFill; _styleBtnBorder = btnBorder;
            _styleBtnHover = btnHover; _styleBtnPressed = btnPressed;
            _styleAccent = accent; _styleAccentHover = accentHover;

            BackColor = bg;
            WindowChrome.Apply(this);
            if (logBox != null && !logBox.IsDisposed)
            {
                logBox.BorderStyle = crt ? BorderStyle.None : BorderStyle.FixedSingle;
                logBox.Invalidate();
            }
            StyleNode(this, bg);
            LayoutModeTable();

            btnStart.FillColor = accent;
            btnStart.BorderColor = accent;
            btnStart.TextColor = accentText;
            btnStart.HoverFill = accentHover;
            btnStart.PressedFill = accentPressed;
            btnStart.BackColor = bg;
            btnStart.Invalidate();

            btnHelp.FillColor = btnFill;
            btnHelp.BorderColor = btnBorder;
            btnHelp.TextColor = muted;
            btnHelp.HoverFill = btnHover;
            btnHelp.PressedFill = btnPressed;
            btnHelp.BackColor = bg;
            btnHelp.Invalidate();

            btnDonate.FillColor = donateFill;
            btnDonate.BorderColor = donateBorder;
            btnDonate.TextColor = donateText;
            btnDonate.HoverFill = donateHover;
            btnDonate.PressedFill = donatePressed;
            btnDonate.BackColor = bg;
            btnDonate.Invalidate();

            ApplyFontsTo(this, crt);
            // подписи «Ссылка:» и «Сохранять в:» — один кегль: моно-шрифт подгоняется под ширину текста, иначе короткая подпись крупнее длинной
            if (lblUrl != null && lblFolder != null && !lblUrl.IsDisposed && !lblFolder.IsDisposed && lblUrl.Font != null)
                lblFolder.Font = lblUrl.Font;
            if (logBox != null && !logBox.IsDisposed) logBox.Font = crt ? CrtTheme.LogFont(9f) : new Font("Consolas", 9f);

            if (statusLamp != null && !statusLamp.IsDisposed)
            {
                statusLamp.BackColor = bg;
                statusLamp.State = statusState;
                statusLamp.Visible = crt;
                statusLamp.Invalidate();
            }
            if (statusLabel != null && !statusLabel.IsDisposed) statusLabel.Visible = !crt;

            if (crt) { EnsureOverlay(); SyncOverlay(); } else HideOverlay();

            UpdateCrtTimer();
            Invalidate(true);
        }

        private void EnsureOverlay()
        {
            if (!CrtTheme.Enabled || !IsHandleCreated) return;
            if (crtOverlay == null || crtOverlay.IsDisposed)
            {
                crtOverlay = new CrtOverlay { Owner = this };
                crtOverlay.Show(this);
                LocationChanged += delegate { SyncOverlay(); };
                Resize += delegate { SyncOverlay(); };
                // модальные окна (настройки, справка) не снимают CRT-оверлей: яркость главного окна не прыгает
                Application.LeaveThreadModal += delegate { if (CrtTheme.Enabled) { EnsureOverlay(); SyncOverlay(); } };
                FormClosed += delegate { try { if (crtOverlay != null && !crtOverlay.IsDisposed) crtOverlay.Close(); } catch { } };
            }
            if (!crtOverlay.Visible) crtOverlay.Show(this);
        }

        private void HideOverlay()
        {
            if (crtOverlay != null && !crtOverlay.IsDisposed && crtOverlay.Visible) crtOverlay.Hide();
        }

        private void SyncOverlay()
        {
            if (!CrtTheme.Enabled) return;
            if (crtOverlay == null || crtOverlay.IsDisposed || !crtOverlay.Visible) return;
            if (WindowState == FormWindowState.Minimized || !Visible) return;
            crtOverlay.Sync(RectangleToScreen(ClientRectangle));
        }

        private void InvalidateCards()
        {
            foreach (Control c in Controls)
            {
                if (c is RoundCard rc && rc.Visible)
                    rc.Invalidate(new Rectangle(8, 0, Math.Min(Math.Max(1, rc.Width - 8), 460), 20));
            }
        }

        private void UpdateCrtTimer()
        {
            if (crtTimer == null)
            {
                crtTimer = new System.Windows.Forms.Timer();
                crtTimer.Interval = 80;
                crtTimer.Tick += delegate
                {
                    if (!CrtTheme.Enabled || WindowState == FormWindowState.Minimized || !Visible) return;
                    SyncOverlay();
                    if ((lampPhase++ & 1) == 0 && statusLamp != null && statusLamp.Visible) statusLamp.Invalidate();
                    if (CrtTheme.Jitter > 0)
                    {
                        int jp = Environment.TickCount / Math.Max(120, CrtTheme.JitterMs);
                        if (jp != lastJitterPhase) { lastJitterPhase = jp; InvalidateCards(); }
                    }
                };
            }
            crtTimer.Interval = CrtTheme.SweepTravelMs <= 400 ? 40 : (CrtTheme.SweepTravelMs <= 1500 ? 60 : 80);
            if (CrtTheme.Enabled) crtTimer.Start(); else crtTimer.Stop();
        }

        private void ApplyFontsTo(Control root, bool crt)
        {
            CrtTheme.ApplyFonts(root, crt);
        }

        private Color _styleCard, _styleBorder, _styleMuted, _styleInputBg, _styleLogBg, _styleText;
        private Color _styleBtnFill, _styleBtnBorder, _styleBtnHover, _styleBtnPressed, _styleAccent, _styleAccentHover;

        private void StyleNode(Control c, Color vbg)
        {
            foreach (Control child in c.Controls)
            {
                if (child is RoundCard rc)
                {
                    rc.CardColor = _styleCard; rc.BorderColor = _styleBorder; rc.TitleColor = CrtTheme.Enabled ? _styleAccent : _styleMuted; rc.BackColor = _styleCard;
                    rc.Invalidate();
                    StyleNode(rc, _styleCard);
                }
                else if (child is CrtStatusLamp sl)
                {
                    sl.BackColor = vbg; sl.Invalidate();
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
