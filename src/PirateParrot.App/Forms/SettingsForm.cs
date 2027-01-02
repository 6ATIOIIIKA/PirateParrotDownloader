using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace PirateParrot.App
{
    public class SettingsForm : Form
    {
        public int ResultTimeMode = 1;
        public bool ResultDark;
        public bool ResultCheckUpdates;
        public bool ResultAutoUpdate;
        public bool ResultEnglish;
        public bool Saved;

        private const int CrtCardHeight = 648;

        private readonly Action<bool> previewTheme;
        private RadioButton rbLight, rbDark, rbCrt, rbMode1, rbMode2, rbRu, rbEn;
        private CheckBox cbCheckUpdates, cbAutoUpdate;
        private RoundCard cardLook, cardTime, cardUpdates, cardLang, cardCrt;
        private RoundButton btnSave, btnCancel, btnCrtToggle, btnCrtSave, btnCrtLoad, btnCrtReset;
        private RoundButton btnPalAccent, btnPalBg, btnPalText, btnPalBorder;
        private Label lblTitle, hint1, hint2, hintUpdate, hintAuto;

        private Panel scrollPanel, bottomPanel;
        private CheckBox cbAnim, cbManual, cbAlt, cbVivid, cbText;
        private CrtDropdown cbScheme;
        private CrtLabel lblSizeTitle, lblSizeText, lblSizeHint, lblSizeLog, lblSizeMode, lblFontTitle, lblFontHint, lblFontLog, lblFontMode;
        private CrtSlider slSizeTitle, slSizeText, slSizeHint, slSizeLog, slSizeMode;
        private CrtNumberBox numSizeTitle, numSizeText, numSizeHint, numSizeLog, numSizeMode;
        private CrtDropdown cbFontTitle, cbFontHint, cbFontLog, cbFontMode;
        private CrtSlider slSweep, slSweepCycle, slBloom, slSweepOp, slSweepGlow, slJitter, slJitterMs, slFlicker, slBrightness, slContrast;
        private Label lblScheme, lblSweepVal, lblSweepCycleVal, lblBloomVal;
        private Label lblSweepOpVal, lblSweepGlowVal;
        private Label lblJitterVal, lblJitterMsVal, lblFlickerVal;
        private CheckBox cbSweepTravelOn, cbSweepCycleOn, cbSweepOpOn, cbSweepGlowOn, cbBloomOn, cbJitterOn, cbJitterMsOn, cbFlickerOn, cbScan;
        private Label lblBrightness, lblBrightnessVal, lblContrast, lblContrastVal;
        private Label lblOvAccent, lblOvBg, lblOvText, lblOvBorder;
        private RoundButton btnColor;
        private TextBox txtHex, txtOvAccent, txtOvBg, txtOvText, txtOvBorder;
        private bool initCrt = true;

        private bool crtOpen;
        private int crtAnimH, crtTargetH;
        private int crtCardH = CrtCardHeight;
        private System.Windows.Forms.Timer crtAnim;

        public SettingsForm(int timeMode, bool isDark, bool checkUpdates, bool autoUpdate, bool english, Action<bool> previewTheme)
        {
            this.previewTheme = previewTheme;
            ResultTimeMode = timeMode;
            ResultDark = isDark;
            ResultCheckUpdates = checkUpdates;
            ResultAutoUpdate = autoUpdate;
            ResultEnglish = english;

            Text = Loc.S("Настройки", "Settings");
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            ClientSize = new Size(640, 800);
            Font = new Font("Segoe UI", 9f);
            try { var ic = Res.Icon("parrot_head.ico"); if (ic != null) Icon = ic; } catch { }

            scrollPanel = new CrtScrollPanel { Dock = DockStyle.Fill, AutoScroll = true };
            scrollPanel.HandleCreated += delegate { scrollThemeApplied = false; ApplyScrollbars(CrtTheme.Enabled || ResultDark); };
            bottomPanel = new Panel { Dock = DockStyle.Bottom, Height = 52 };
            Controls.Add(scrollPanel);
            Controls.Add(bottomPanel);

            lblTitle = new CrtLabel { Text = Loc.S("Настройки", "Settings"), Location = new Point(18, 14), Size = new Size(300, 26), Font = new Font("Segoe UI", 14f, FontStyle.Bold) };
            scrollPanel.Controls.Add(lblTitle);

            cardLook = new RoundCard { Text = Loc.S("Оформление", "Appearance"), Location = new Point(14, 50), Size = new Size(572, 106) };
            scrollPanel.Controls.Add(cardLook);
            rbLight = new CrtRadioButton { Text = Loc.S("Светлая тема", "Light theme"), AutoSize = true, Location = new Point(18, 32), Checked = !CrtTheme.Enabled && !isDark };
            rbDark = new CrtRadioButton { Text = Loc.S("Тёмная тема", "Dark theme"), AutoSize = true, Location = new Point(140, 32), Checked = !CrtTheme.Enabled && isDark };
            rbCrt = new CrtRadioButton { Text = Loc.S("Механикус", "Mechanicus"), AutoSize = true, Location = new Point(262, 32), Checked = CrtTheme.Enabled };
            btnCrtToggle = new RoundButton { Text = Loc.S("Настройки темы", "Theme settings"), Location = new Point(18, 64), Size = new Size(240, 30), Visible = CrtTheme.Enabled };
            cardLook.Controls.Add(rbLight);
            cardLook.Controls.Add(rbDark);
            cardLook.Controls.Add(rbCrt);
            cardLook.Controls.Add(btnCrtToggle);

            cardUpdates = new RoundCard { Text = Loc.S("Обновления", "Updates"), Location = new Point(14, 160), Size = new Size(572, 158) };
            scrollPanel.Controls.Add(cardUpdates);
            cbCheckUpdates = new CrtCheckBox { Text = Loc.S("Проверять обновления пакетов при запуске", "Check for package updates at startup"), AutoSize = true, Location = new Point(18, 32), Checked = checkUpdates };
            hintUpdate = new CrtLabel { Text = Loc.S("При включённой галочке при запуске проверяется и обновляется yt-dlp. Снимите, если обновления не нужны или замедляют запуск.", "When checked, yt-dlp is checked and updated at startup. Uncheck if you do not need updates or they slow down the startup."), Location = new Point(40, 56), Size = new Size(520, 30), Font = new Font("Segoe UI", 8.5f) };
            cbAutoUpdate = new CrtCheckBox { Text = Loc.S("Автообновление программы при запуске", "Auto-update the app at startup"), AutoSize = true, Location = new Point(18, 94), Checked = autoUpdate };
            hintAuto = new CrtLabel { Text = Loc.S("Проверяет новые версии программы на GitHub и предлагает обновиться (всегда с вопросом «да/нет»). Скачиваются только файлы программы — движки не перекачиваются.", "Checks GitHub for new app versions and offers to update (always asks yes/no first). Only the app files are downloaded — the engines are not re-downloaded."), Location = new Point(40, 118), Size = new Size(520, 32), Font = new Font("Segoe UI", 8.5f) };
            cardUpdates.Controls.AddRange(new Control[] { cbCheckUpdates, hintUpdate, cbAutoUpdate, hintAuto });

            cardTime = new RoundCard { Text = Loc.S("Формат ввода временных рамок (режимы 3 и 4)", "Time range input format (modes 3 and 4)"), Location = new Point(14, 328), Size = new Size(572, 190) };
            scrollPanel.Controls.Add(cardTime);
            rbMode1 = new CrtRadioButton { Text = Loc.S("Начало + Длительность", "Start + Duration"), AutoSize = true, Location = new Point(18, 32), Checked = timeMode != 2 };
            rbMode2 = new CrtRadioButton { Text = Loc.S("От и До", "From and To"), AutoSize = true, Location = new Point(18, 100), Checked = timeMode == 2 };
            hint1 = new CrtLabel { Text = Loc.S("«Начало» — таймкод стартовой точки отрезка, «Длительность» — длина отрезка от этой точки (не время окончания). Конец считается автоматически: Начало + Длительность. По умолчанию.", "«Start» is the timecode of the fragment start, «Duration» is the length of the fragment from that point (not the end time). The end is computed automatically: Start + Duration (default)."), Location = new Point(40, 56), Size = new Size(520, 42), Font = new Font("Segoe UI", 8.5f) };
            hint2 = new CrtLabel { Text = Loc.S("«От» и «До» — два таймкода: начало и конец отрезка. Длительность считается автоматически: До − От.", "«From» and «To» are two timecodes: the start and the end of the fragment. The duration is calculated automatically: To − From."), Location = new Point(40, 124), Size = new Size(520, 44), Font = new Font("Segoe UI", 8.5f) };
            cardTime.Controls.AddRange(new Control[] { rbMode1, hint1, rbMode2, hint2 });

            cardLang = new RoundCard { Text = "Язык / Language", Location = new Point(14, 526), Size = new Size(572, 82) };
            scrollPanel.Controls.Add(cardLang);
            rbRu = new CrtRadioButton { Text = "Русский", AutoSize = true, Location = new Point(18, 32), Checked = !english };
            rbEn = new CrtRadioButton { Text = "English", AutoSize = true, Location = new Point(150, 32), Checked = english };
            cardLang.Controls.Add(rbRu);
            cardLang.Controls.Add(rbEn);

            // ---- CRT ----
            cardCrt = new RoundCard { Text = Loc.S("Механикус — настройки", "Mechanicus — settings"), Location = new Point(14, 160), Size = new Size(572, CrtCardHeight), Visible = false };
            scrollPanel.Controls.Add(cardCrt);

            cbVivid = new CrtCheckBox { Text = Loc.S("Насыщенные цвета схем", "Vivid scheme colors"), AutoSize = true, Location = new Point(18, 30), Checked = CrtTheme.VividColors };

            lblScheme = new CrtLabel { Text = Loc.S("Схема:", "Scheme:"), Location = new Point(18, 62), Size = new Size(70, 20) };
            cbScheme = new CrtDropdown { Location = new Point(92, 58), Size = new Size(190, 24) };
            cbScheme.Items.AddRange(Loc.English
                ? new object[] { "Phosphor Green", "Amber", "Cyan", "Ice / White", "Magenta", "Blue", "Red", "Mono Gray", "Red Terminal", "Custom" }
                : new object[] { "Зелёный фосфор", "Янтарь", "Циан", "Лёд / белый", "Пурпур", "Синий", "Красный", "Серый моно", "Красный терминал", "Свой цвет" });
            cbScheme.SelectedIndex = Math.Max(0, Math.Min(cbScheme.Items.Count - 1, CrtTheme.Scheme));

            btnColor = new RoundButton { Text = Loc.S("Цвет...", "Color..."), Location = new Point(290, 57), Size = new Size(90, 26) };
            txtHex = new CrtTextBox { Location = new Point(388, 58), Size = new Size(96, 24), Text = ColorTranslator.ToHtml(CrtTheme.BaseColor) };

            cbSweepTravelOn = new CrtCheckBox { Text = Loc.S("Проход полосы, мс:", "Sweep travel, ms:"), Location = new Point(18, 96), Size = new Size(196, 22), Checked = CrtTheme.SweepTravelOn };
            slSweep = new CrtSlider { Location = new Point(218, 97), Size = new Size(208, 22), Minimum = 150, Maximum = 15000, Step = 50, Value = Math.Max(150, Math.Min(15000, CrtTheme.SweepTravelMs)) };
            lblSweepVal = new CrtLabel { Text = SweepValText(CrtTheme.SweepTravelMs), Location = new Point(440, 98), Size = new Size(100, 20) };

            cbSweepCycleOn = new CrtCheckBox { Text = Loc.S("Цикл полосы, мс:", "Sweep cycle, ms:"), Location = new Point(18, 128), Size = new Size(196, 22), Checked = CrtTheme.SweepCycleOn };
            slSweepCycle = new CrtSlider { Location = new Point(218, 129), Size = new Size(208, 22), Minimum = 500, Maximum = 20000, Step = 100, Value = Math.Max(500, Math.Min(20000, CrtTheme.SweepMs)) };
            lblSweepCycleVal = new CrtLabel { Text = SweepValText(CrtTheme.SweepMs), Location = new Point(440, 130), Size = new Size(100, 20) };

            cbSweepOpOn = new CrtCheckBox { Text = Loc.S("Полоса: прозрачность", "Sweep opacity"), Location = new Point(18, 160), Size = new Size(196, 22), Checked = CrtTheme.SweepOpOn };
            slSweepOp = new CrtSlider { Location = new Point(218, 161), Size = new Size(208, 22), Minimum = 0, Maximum = 100, Step = 5, Value = Math.Max(0, Math.Min(100, CrtTheme.SweepOpacity)) };
            lblSweepOpVal = new CrtLabel { Text = CrtTheme.SweepOpacity + "%", Location = new Point(440, 162), Size = new Size(100, 20) };

            cbSweepGlowOn = new CrtCheckBox { Text = Loc.S("Полоса: свечение", "Sweep glow"), Location = new Point(18, 192), Size = new Size(196, 22), Checked = CrtTheme.SweepGlowOn };
            slSweepGlow = new CrtSlider { Location = new Point(218, 193), Size = new Size(208, 22), Minimum = 0, Maximum = 100, Step = 5, Value = Math.Max(0, Math.Min(100, CrtTheme.SweepGlow)) };
            lblSweepGlowVal = new CrtLabel { Text = CrtTheme.SweepGlow + "%", Location = new Point(440, 194), Size = new Size(100, 20) };

            cbBloomOn = new CrtCheckBox { Text = Loc.S("Свечение текста", "Text bloom"), Location = new Point(18, 224), Size = new Size(196, 22), Checked = CrtTheme.BloomOn };
            slBloom = new CrtSlider { Location = new Point(218, 225), Size = new Size(208, 22), Minimum = 0, Maximum = 100, Step = 5, Value = Math.Max(0, Math.Min(100, CrtTheme.Bloom)) };
            lblBloomVal = new CrtLabel { Text = CrtTheme.Bloom + "%", Location = new Point(440, 226), Size = new Size(100, 20) };

            cbJitterOn = new CrtCheckBox { Text = Loc.S("Подергивание надписей", "Text jitter"), Location = new Point(18, 256), Size = new Size(196, 22), Checked = CrtTheme.JitterOn };
            slJitter = new CrtSlider { Location = new Point(218, 257), Size = new Size(208, 22), Minimum = 0, Maximum = 100, Step = 5, Value = Math.Max(0, Math.Min(100, CrtTheme.Jitter)) };
            lblJitterVal = new CrtLabel { Text = CrtTheme.Jitter + "%", Location = new Point(440, 258), Size = new Size(100, 20) };

            cbJitterMsOn = new CrtCheckBox { Text = Loc.S("Период подёргивания, мс:", "Jitter period, ms:"), Location = new Point(18, 288), Size = new Size(196, 22), Checked = CrtTheme.JitterPeriodOn };
            slJitterMs = new CrtSlider { Location = new Point(218, 289), Size = new Size(208, 22), Minimum = 1000, Maximum = 5000, Step = 50, Value = Math.Max(1000, Math.Min(5000, CrtTheme.JitterMs)) };
            lblJitterMsVal = new CrtLabel { Text = CrtTheme.JitterMs + Loc.S(" мс", " ms"), Location = new Point(440, 290), Size = new Size(100, 20) };

            cbFlickerOn = new CrtCheckBox { Text = Loc.S("Мерцание окна", "Window flicker"), Location = new Point(18, 320), Size = new Size(196, 22), Checked = CrtTheme.FlickerOn };
            slFlicker = new CrtSlider { Location = new Point(218, 321), Size = new Size(208, 22), Minimum = 0, Maximum = 100, Step = 5, Value = Math.Max(0, Math.Min(100, CrtTheme.Flicker)) };
            lblFlickerVal = new CrtLabel { Text = CrtTheme.Flicker + "%", Location = new Point(440, 322), Size = new Size(100, 20) };

            lblBrightness = new CrtLabel { Text = Loc.S("Яркость", "Brightness"), Location = new Point(18, 354), Size = new Size(180, 20) };
            slBrightness = new CrtSlider { Location = new Point(218, 353), Size = new Size(208, 22), Minimum = 0, Maximum = 100, Step = 5, Value = Math.Max(0, Math.Min(100, CrtTheme.Brightness)) };
            lblBrightnessVal = new CrtLabel { Text = CrtTheme.Brightness + "%", Location = new Point(440, 354), Size = new Size(100, 20) };

            lblContrast = new CrtLabel { Text = Loc.S("Контраст", "Contrast"), Location = new Point(18, 386), Size = new Size(180, 20) };
            slContrast = new CrtSlider { Location = new Point(218, 385), Size = new Size(208, 22), Minimum = 0, Maximum = 100, Step = 5, Value = Math.Max(0, Math.Min(100, CrtTheme.Contrast)) };
            lblContrastVal = new CrtLabel { Text = CrtTheme.Contrast + "%", Location = new Point(440, 386), Size = new Size(100, 20) };

            cbAnim = new CrtCheckBox { Text = Loc.S("Анимация статуса", "Status animation"), AutoSize = true, Location = new Point(18, 420), Checked = CrtTheme.StatusAnim };
            cbManual = new CrtCheckBox { Text = Loc.S("Ручная подстройка оттенков", "Manual shade tuning"), AutoSize = true, Location = new Point(18, 444), Checked = CrtTheme.Manual };
            cbAlt = new CrtCheckBox { Text = Loc.S("Альтернативный стиль", "Alternative style"), AutoSize = true, Location = new Point(18, 468), Checked = CrtTheme.AltCards };
            cbText = new CrtCheckBox { Text = Loc.S("Размеры и шрифты текста", "Text sizes and fonts"), AutoSize = true, Location = new Point(18, 492), Checked = CrtTheme.TextCustom };
            cbScan = new CrtCheckBox { Text = Loc.S("Скан-линии и виньетка", "Scanlines and vignette"), AutoSize = true, Location = new Point(200, 420), Checked = CrtTheme.Scanlines };

            lblSizeTitle = new CrtLabel { Text = Loc.S("Заголовки", "Headings"), Location = new Point(18, 526), Size = new Size(150, 20) };
            slSizeTitle = new CrtSlider { Location = new Point(180, 523), Size = new Size(180, 22), Minimum = 60, Maximum = 200, Step = 5, Value = PctClamp(CrtTheme.SizeTitle) };
            numSizeTitle = new CrtNumberBox { Location = new Point(372, 523), Size = new Size(62, 22), Minimum = 60, Maximum = 200, Increment = 5, Value = PctClamp(CrtTheme.SizeTitle) };

            lblSizeText = new CrtLabel { Text = Loc.S("Основной текст", "Body text"), Location = new Point(18, 558), Size = new Size(150, 20) };
            slSizeText = new CrtSlider { Location = new Point(180, 555), Size = new Size(180, 22), Minimum = 60, Maximum = 200, Step = 5, Value = PctClamp(CrtTheme.SizeText) };
            numSizeText = new CrtNumberBox { Location = new Point(372, 555), Size = new Size(62, 22), Minimum = 60, Maximum = 200, Increment = 5, Value = PctClamp(CrtTheme.SizeText) };

            lblSizeHint = new CrtLabel { Text = Loc.S("Подсказки", "Hints"), Location = new Point(18, 590), Size = new Size(150, 20) };
            slSizeHint = new CrtSlider { Location = new Point(180, 587), Size = new Size(180, 22), Minimum = 60, Maximum = 200, Step = 5, Value = PctClamp(CrtTheme.SizeHint) };
            numSizeHint = new CrtNumberBox { Location = new Point(372, 587), Size = new Size(62, 22), Minimum = 60, Maximum = 200, Increment = 5, Value = PctClamp(CrtTheme.SizeHint) };

            lblSizeLog = new CrtLabel { Text = Loc.S("Терминал", "Terminal"), Location = new Point(18, 622), Size = new Size(150, 20) };
            slSizeLog = new CrtSlider { Location = new Point(180, 619), Size = new Size(180, 22), Minimum = 60, Maximum = 200, Step = 5, Value = PctClamp(CrtTheme.SizeLog) };
            numSizeLog = new CrtNumberBox { Location = new Point(372, 619), Size = new Size(62, 22), Minimum = 60, Maximum = 200, Increment = 5, Value = PctClamp(CrtTheme.SizeLog) };

            lblFontTitle = new CrtLabel { Text = Loc.S("Шрифт заголовков", "Heading font"), Location = new Point(18, 658), Size = new Size(150, 20) };
            cbFontTitle = new CrtDropdown { Location = new Point(180, 654), Size = new Size(230, 24) };
            lblFontHint = new CrtLabel { Text = Loc.S("Шрифт подсказок", "Hint font"), Location = new Point(18, 690), Size = new Size(150, 20) };
            cbFontHint = new CrtDropdown { Location = new Point(180, 686), Size = new Size(230, 24) };
            lblFontLog = new CrtLabel { Text = Loc.S("Шрифт терминала", "Terminal font"), Location = new Point(18, 722), Size = new Size(150, 20) };
            cbFontLog = new CrtDropdown { Location = new Point(180, 718), Size = new Size(230, 24) };
            lblSizeMode = new CrtLabel { Text = Loc.S("Пункты режима", "Mode items"), Location = new Point(18, 654), Size = new Size(150, 20) };
            slSizeMode = new CrtSlider { Location = new Point(180, 651), Size = new Size(180, 22), Minimum = 60, Maximum = 200, Step = 5, Value = PctClamp(CrtTheme.SizeMode) };
            numSizeMode = new CrtNumberBox { Location = new Point(372, 651), Size = new Size(62, 22), Minimum = 60, Maximum = 200, Increment = 5, Value = PctClamp(CrtTheme.SizeMode) };
            lblFontMode = new CrtLabel { Text = Loc.S("Шрифт пунктов режима", "Mode item font"), Location = new Point(18, 754), Size = new Size(150, 20) };
            cbFontMode = new CrtDropdown { Location = new Point(180, 750), Size = new Size(230, 24) };
            foreach (var fc in new[] { cbFontTitle, cbFontHint, cbFontLog, cbFontMode }) fc.Items.AddRange(FontChoices());
            cbFontTitle.SelectedIndex = FontIndex(CrtTheme.FontTitle);
            cbFontHint.SelectedIndex = FontIndex(CrtTheme.FontHint);
            cbFontLog.SelectedIndex = FontIndex(CrtTheme.FontLog);
            cbFontMode.SelectedIndex = FontIndex(CrtTheme.FontMode);

            lblOvAccent = new CrtLabel { Text = Loc.S("Акцент:", "Accent:"), Location = new Point(18, 500), Size = new Size(110, 20) };
            txtOvAccent = new CrtTextBox { Location = new Point(140, 498), Size = new Size(110, 22), Text = HexOrEmpty(CrtTheme.OvAccent) };
            btnPalAccent = new RoundButton { Text = "…", Location = new Point(254, 498), Size = new Size(26, 22) };
            lblOvBg = new CrtLabel { Text = Loc.S("Фон:", "Background:"), Location = new Point(18, 524), Size = new Size(110, 20) };
            txtOvBg = new CrtTextBox { Location = new Point(140, 522), Size = new Size(110, 22), Text = HexOrEmpty(CrtTheme.OvBg) };
            btnPalBg = new RoundButton { Text = "…", Location = new Point(254, 522), Size = new Size(26, 22) };
            lblOvText = new CrtLabel { Text = Loc.S("Текст:", "Text:"), Location = new Point(18, 548), Size = new Size(110, 20) };
            txtOvText = new CrtTextBox { Location = new Point(140, 546), Size = new Size(110, 22), Text = HexOrEmpty(CrtTheme.OvText) };
            btnPalText = new RoundButton { Text = "…", Location = new Point(254, 546), Size = new Size(26, 22) };
            lblOvBorder = new CrtLabel { Text = Loc.S("Рамка:", "Border:"), Location = new Point(18, 572), Size = new Size(110, 20) };
            txtOvBorder = new CrtTextBox { Location = new Point(140, 570), Size = new Size(110, 22), Text = HexOrEmpty(CrtTheme.OvBorder) };
            btnPalBorder = new RoundButton { Text = "…", Location = new Point(254, 570), Size = new Size(26, 22) };

            btnCrtSave = new RoundButton { Text = Loc.S("Сохранить", "Save"), Location = new Point(18, 606), Size = new Size(168, 30) };
            btnCrtLoad = new RoundButton { Text = Loc.S("Загрузить последнюю", "Load last saved"), Location = new Point(196, 606), Size = new Size(168, 30) };
            btnCrtReset = new RoundButton { Text = Loc.S("Сброс к дефолту", "Reset to defaults"), Location = new Point(374, 606), Size = new Size(168, 30) };

            cardCrt.Controls.AddRange(new Control[]
            {
                cbVivid, lblScheme, cbScheme, btnColor, txtHex,
                cbSweepTravelOn, slSweep, lblSweepVal,
                cbSweepCycleOn, slSweepCycle, lblSweepCycleVal,
                cbSweepOpOn, slSweepOp, lblSweepOpVal,
                cbSweepGlowOn, slSweepGlow, lblSweepGlowVal,
                cbBloomOn, slBloom, lblBloomVal,
                cbJitterOn, slJitter, lblJitterVal,
                cbJitterMsOn, slJitterMs, lblJitterMsVal,
                cbFlickerOn, slFlicker, lblFlickerVal,
                lblBrightness, slBrightness, lblBrightnessVal,
                lblContrast, slContrast, lblContrastVal,
                cbAnim, cbManual, cbAlt, cbText, cbScan,
                lblSizeTitle, slSizeTitle, numSizeTitle,
                lblSizeText, slSizeText, numSizeText,
                lblSizeHint, slSizeHint, numSizeHint,
                lblSizeLog, slSizeLog, numSizeLog,
                lblSizeMode, slSizeMode, numSizeMode,
                lblFontTitle, cbFontTitle, lblFontHint, cbFontHint, lblFontLog, cbFontLog, lblFontMode, cbFontMode,
                lblOvAccent, txtOvAccent, btnPalAccent,
                lblOvBg, txtOvBg, btnPalBg,
                lblOvText, txtOvText, btnPalText,
                lblOvBorder, txtOvBorder, btnPalBorder,
                btnCrtSave, btnCrtLoad, btnCrtReset
            });

            btnSave = new RoundButton { Text = Loc.S("Сохранить", "Save"), Location = new Point(486, 8), Size = new Size(116, 36), Font = new Font("Segoe UI", 9.5f, FontStyle.Bold), Anchor = AnchorStyles.Top | AnchorStyles.Right };
            btnCancel = new RoundButton { Text = Loc.S("Отмена", "Cancel"), Location = new Point(368, 8), Size = new Size(96, 36), Anchor = AnchorStyles.Top | AnchorStyles.Right };
            bottomPanel.Controls.Add(btnSave);
            bottomPanel.Controls.Add(btnCancel);
            AcceptButton = btnSave;
            CancelButton = btnCancel;

            rbLight.CheckedChanged += delegate { if (rbLight.Checked) OnThemeRadio(); };
            rbDark.CheckedChanged += delegate { if (rbDark.Checked) OnThemeRadio(); };
            rbCrt.CheckedChanged += delegate { if (rbCrt.Checked) OnThemeRadio(); };
            btnCrtToggle.Click += delegate { ToggleCrtBlock(); };
            btnSave.Click += delegate { Save(); };
            btnCancel.Click += delegate { DialogResult = DialogResult.Cancel; Close(); };

            cbVivid.CheckedChanged += delegate { ApplyCrtFromControls(); };
            cbScheme.SelectedIndexChanged += delegate { ApplyCrtFromControls(); };
            slSweep.ValueChanged += delegate { ApplyCrtFromControls(); };
            slSweepCycle.ValueChanged += delegate { ApplyCrtFromControls(); };
            slBloom.ValueChanged += delegate { ApplyCrtFromControls(); };
            slSweepOp.ValueChanged += delegate { ApplyCrtFromControls(); };
            slSweepGlow.ValueChanged += delegate { ApplyCrtFromControls(); };
            slJitter.ValueChanged += delegate { ApplyCrtFromControls(); };
            slJitterMs.ValueChanged += delegate { ApplyCrtFromControls(); };
            slFlicker.ValueChanged += delegate { ApplyCrtFromControls(); };
            cbSweepTravelOn.CheckedChanged += delegate { ApplyCrtFromControls(); };
            cbSweepCycleOn.CheckedChanged += delegate { ApplyCrtFromControls(); };
            cbSweepOpOn.CheckedChanged += delegate { ApplyCrtFromControls(); };
            cbSweepGlowOn.CheckedChanged += delegate { ApplyCrtFromControls(); };
            cbBloomOn.CheckedChanged += delegate { ApplyCrtFromControls(); };
            cbJitterOn.CheckedChanged += delegate { ApplyCrtFromControls(); };
            cbJitterMsOn.CheckedChanged += delegate { ApplyCrtFromControls(); };
            cbFlickerOn.CheckedChanged += delegate { ApplyCrtFromControls(); };
            slBrightness.ValueChanged += delegate { ApplyCrtFromControls(); };
            slContrast.ValueChanged += delegate { ApplyCrtFromControls(); };
            cbAnim.CheckedChanged += delegate { ApplyCrtFromControls(); };
            cbScan.CheckedChanged += delegate { ApplyCrtFromControls(); };
            cbManual.CheckedChanged += delegate { UpdateCrtLayout(); ApplyCrtFromControls(); };
            cbAlt.CheckedChanged += delegate { ApplyCrtFromControls(); };
            cbText.CheckedChanged += delegate { UpdateCrtLayout(); ApplyCrtFromControls(); };
            BindSize(slSizeTitle, numSizeTitle);
            BindSize(slSizeText, numSizeText);
            BindSize(slSizeHint, numSizeHint);
            BindSize(slSizeLog, numSizeLog);
            BindSize(slSizeMode, numSizeMode);
            cbFontTitle.SelectedIndexChanged += delegate { ApplyCrtFromControls(); };
            cbFontHint.SelectedIndexChanged += delegate { ApplyCrtFromControls(); };
            cbFontLog.SelectedIndexChanged += delegate { ApplyCrtFromControls(); };
            cbFontMode.SelectedIndexChanged += delegate { ApplyCrtFromControls(); };
            txtHex.Leave += delegate { ApplyCrtFromControls(); };
            txtOvAccent.Leave += delegate { ApplyCrtFromControls(); };
            txtOvBg.Leave += delegate { ApplyCrtFromControls(); };
            txtOvText.Leave += delegate { ApplyCrtFromControls(); };
            txtOvBorder.Leave += delegate { ApplyCrtFromControls(); };
            btnPalAccent.Click += delegate { PickFromPalette(txtOvAccent); };
            btnPalBg.Click += delegate { PickFromPalette(txtOvBg); };
            btnPalText.Click += delegate { PickFromPalette(txtOvText); };
            btnPalBorder.Click += delegate { PickFromPalette(txtOvBorder); };
            btnCrtSave.Click += delegate { ApplyCrtFromControls(); CrtTheme.Save(); };
            btnCrtLoad.Click += delegate
            {
                CrtTheme.Load();
                LoadCrtControls();
                ApplyCrtFromControls();
            };
            btnCrtReset.Click += delegate
            {
                CrtTheme.ResetDefaults();
                LoadCrtControls();
                ApplyCrtFromControls();
            };
            btnColor.Click += delegate
            {
                using (var dlg = new ColorDialog())
                {
                    dlg.FullOpen = true;
                    try { dlg.Color = CrtTheme.BaseColor; } catch { }
                    if (dlg.ShowDialog(this) == DialogResult.OK)
                    {
                        txtHex.Text = ColorTranslator.ToHtml(dlg.Color);
                        initCrt = true;
                        cbScheme.SelectedIndex = cbScheme.Items.Count - 1;
                        initCrt = false;
                        ApplyCrtFromControls();
                    }
                }
            };

            initCrt = false;
            UpdateCrtLayout();
            UpdateCrtSection();
            ApplyLocalTheme(isDark);
        }

        /// <summary>Раскладка карточек: блок настроек CRT встаёт сразу под выбором темы.</summary>
        private void LayoutCards()
        {
            if (cardLook == null || scrollPanel == null) return;
            int y = 50;
            cardLook.Location = new Point(14, y);
            y += cardLook.Height + 12;
            if (cardCrt != null && crtAnimH > 0)
            {
                cardCrt.Location = new Point(14, y);
                cardCrt.Height = Math.Max(1, crtAnimH);
                y += cardCrt.Height + 12;
            }
            RoundCard[] rest = { cardUpdates, cardTime, cardLang };
            foreach (var cd in rest)
            {
                if (cd == null) continue;
                cd.Location = new Point(14, y);
                y += cd.Height + 12;
            }
            scrollPanel.AutoScrollMinSize = new Size(0, y + 8);
        }

        /// <summary>Кнопка вызова настроек CRT видна только при выбранной CRT-теме.</summary>
        private void UpdateCrtSection()
        {
            bool crt = rbCrt != null && rbCrt.Checked;
            if (btnCrtToggle != null)
            {
                btnCrtToggle.Visible = crt;
                btnCrtToggle.Text = crtOpen
                    ? Loc.S("Скрыть настройки темы", "Hide theme settings")
                    : Loc.S("Настройки темы", "Theme settings");
            }
            if (cardLook != null) cardLook.Height = crt ? 106 : 70;
            if (!crt)
            {
                crtOpen = false;
                crtAnimH = 0;
                crtTargetH = 0;
                if (crtAnim != null) crtAnim.Stop();
                if (cardCrt != null) cardCrt.Visible = false;
            }
            LayoutCards();
        }

        private void ToggleCrtBlock()
        {
            if (rbCrt == null || !rbCrt.Checked) return;
            crtOpen = !crtOpen;
            crtTargetH = crtOpen ? crtCardH : 0;
            if (crtOpen && cardCrt != null) cardCrt.Visible = true;
            btnCrtToggle.Text = crtOpen
                ? Loc.S("Скрыть настройки темы", "Hide theme settings")
                : Loc.S("Настройки темы", "Theme settings");
            if (crtAnim == null)
            {
                crtAnim = new System.Windows.Forms.Timer { Interval = 15 };
                crtAnim.Tick += delegate { StepCrtAnim(); };
            }
            crtAnim.Start();
        }

        private void StepCrtAnim()
        {
            int diff = crtTargetH - crtAnimH;
            if (diff == 0)
            {
                crtAnim.Stop();
                if (crtAnimH == 0 && cardCrt != null) cardCrt.Visible = false;
                return;
            }
            int step = Math.Max(18, Math.Abs(diff) / 4);
            crtAnimH += Math.Sign(diff) * Math.Min(Math.Abs(diff), step);
            LayoutCards();
            if (crtAnimH == crtTargetH)
            {
                crtAnim.Stop();
                if (crtAnimH == 0 && cardCrt != null) cardCrt.Visible = false;
            }
        }

        private void OnThemeRadio()
        {
            if (initCrt) return;
            CrtTheme.Enabled = rbCrt.Checked;
            if (rbLight.Checked) ResultDark = false;
            if (rbDark.Checked) ResultDark = true;
            UpdateCrtSection();
            if (CrtTheme.Enabled) ApplyCrtFromControls();
            else Preview(ResultDark);
        }

        private void PickFromPalette(TextBox target)
        {
            using (var dlg = new ColorDialog())
            {
                dlg.FullOpen = true;
                try { dlg.Color = CrtTheme.ParseColor(target.Text, CrtTheme.Accent); } catch { }
                if (dlg.ShowDialog(this) == DialogResult.OK)
                {
                    target.Text = ColorTranslator.ToHtml(dlg.Color);
                    ApplyCrtFromControls();
                }
            }
        }

        private static int PctClamp(int v) { return Math.Max(60, Math.Min(200, v)); }

        // Список разный по стилю: моно, машинописный, гротеск, узкий гротеск, плакатный, серифные, рукописный, техно и готика (если установлены).
        private static readonly string[] FontCandidates =
        {
            "Consolas", "Courier New", "Segoe UI", "Franklin Gothic Medium", "Impact",
            "Georgia", "Times New Roman", "Palatino Linotype", "Comic Sans MS", "Bahnschrift",
            "Old English Text MT", "Blackadder ITC", "Lucida Blackletter", "UnifrakturMaguntia", "Cloister Black"
        };

        private static object[] fontChoicesCache;
        private static bool fontChoicesEnglish;

        private static object[] FontChoices()
        {
            if (fontChoicesCache != null && fontChoicesEnglish == Loc.English) return fontChoicesCache;
            var list = new System.Collections.Generic.List<object>();
            list.Add(Loc.English ? "(theme mono)" : "(моно темы)");
            var installed = new System.Collections.Generic.HashSet<string>(StringComparer.OrdinalIgnoreCase);
            try { foreach (var fam in FontFamily.Families) installed.Add(fam.Name); } catch { }
            foreach (var n in FontCandidates)
            {
                if (installed.Count == 0 || installed.Contains(n)) list.Add(n);
            }
            try
            {
                foreach (var n in CrtTheme.EmbeddedFamilies)
                {
                    if (!list.Contains(n)) list.Add(n);
                }
            }
            catch { }
            fontChoicesCache = list.ToArray();
            fontChoicesEnglish = Loc.English;
            return fontChoicesCache;
        }

        private static int FontIndex(string family)
        {
            if (string.IsNullOrEmpty(family)) return 0;
            object[] items = FontChoices();
            for (int i = 1; i < items.Length; i++)
                if (string.Equals(items[i].ToString(), family, StringComparison.OrdinalIgnoreCase)) return i;
            return 0;
        }

        private static string FontChoice(CrtDropdown c)
        {
            if (c == null || c.SelectedIndex <= 0 || c.SelectedItem == null) return "";
            return c.SelectedItem.ToString();
        }

        private void BindSize(CrtSlider sl, CrtNumberBox num)
        {
            sl.ValueChanged += delegate
            {
                int v = Math.Max((int)num.Minimum, Math.Min((int)num.Maximum, sl.Value));
                if (num.Value != v) num.Value = v;
                ApplyCrtFromControls();
            };
            num.ValueChanged += delegate
            {
                int v = Math.Max(sl.Minimum, Math.Min(sl.Maximum, (int)num.Value));
                if (sl.Value != v) sl.Value = v;
                ApplyCrtFromControls();
            };
        }

        /// <summary>Раскладка строк карточки: ручные оттенки и размеры/шрифты видны только при своих галочках.</summary>
        private void UpdateCrtLayout()
        {
            bool textOn = cbText != null && cbText.Checked;
            bool manOn = cbManual != null && cbManual.Checked;

            Control[] textRows = { lblSizeTitle, slSizeTitle, numSizeTitle, lblSizeText, slSizeText, numSizeText,
                lblSizeHint, slSizeHint, numSizeHint, lblSizeLog, slSizeLog, numSizeLog, lblSizeMode, slSizeMode, numSizeMode,
                lblFontTitle, cbFontTitle, lblFontHint, cbFontHint, lblFontLog, cbFontLog, lblFontMode, cbFontMode };
            foreach (var c in textRows) if (c != null) c.Visible = textOn;

            Control[] manualRows = { lblOvAccent, txtOvAccent, btnPalAccent, lblOvBg, txtOvBg, btnPalBg, lblOvText, txtOvText, btnPalText, lblOvBorder, txtOvBorder, btnPalBorder };
            foreach (var c in manualRows) if (c != null) c.Visible = manOn;

            int y = 524;
            if (textOn)
            {
                CrtLabel[] slLabels = { lblSizeTitle, lblSizeText, lblSizeHint, lblSizeLog, lblSizeMode };
                CrtSlider[] sliders = { slSizeTitle, slSizeText, slSizeHint, slSizeLog, slSizeMode };
                CrtNumberBox[] nums = { numSizeTitle, numSizeText, numSizeHint, numSizeLog, numSizeMode };
                for (int i = 0; i < 5; i++)
                {
                    int ry = y + i * 32;
                    if (slLabels[i] != null) slLabels[i].Location = new Point(18, ry + 2);
                    if (sliders[i] != null) sliders[i].Location = new Point(180, ry - 1);
                    if (nums[i] != null) nums[i].Location = new Point(372, ry - 1);
                }
                CrtLabel[] fLabels = { lblFontTitle, lblFontHint, lblFontLog, lblFontMode };
                CrtDropdown[] combos = { cbFontTitle, cbFontHint, cbFontLog, cbFontMode };
                for (int i = 0; i < 4; i++)
                {
                    int ry = y + (5 + i) * 32;
                    if (fLabels[i] != null) fLabels[i].Location = new Point(18, ry + 2);
                    if (combos[i] != null) combos[i].Location = new Point(180, ry - 2);
                }
                y += 9 * 32;
            }
            if (manOn)
            {
                Label[] hLabels = { lblOvAccent, lblOvBg, lblOvText, lblOvBorder };
                TextBox[] boxes = { txtOvAccent, txtOvBg, txtOvText, txtOvBorder };
                RoundButton[] pals = { btnPalAccent, btnPalBg, btnPalText, btnPalBorder };
                for (int i = 0; i < 4; i++)
                {
                    int ry = y + i * 32;
                    if (hLabels[i] != null) hLabels[i].Location = new Point(18, ry + 2);
                    if (boxes[i] != null) boxes[i].Location = new Point(140, ry - 2);
                    if (pals[i] != null) pals[i].Location = new Point(254, ry - 2);
                }
                y += 4 * 32;
            }
            int btnY = y + 8;
            if (btnCrtSave != null) btnCrtSave.Location = new Point(18, btnY);
            if (btnCrtLoad != null) btnCrtLoad.Location = new Point(196, btnY);
            if (btnCrtReset != null) btnCrtReset.Location = new Point(374, btnY);
            crtCardH = btnY + 30 + 12;
            if (cardCrt != null && cardCrt.Visible)
            {
                crtAnimH = crtCardH;
                crtTargetH = crtCardH;
                cardCrt.Height = crtCardH;
                LayoutCards();
            }
        }

        /// <summary>Заполнить контролы значениями из CrtTheme (после загрузки файла или сброса).</summary>
        private void LoadCrtControls()
        {
            initCrt = true;
            try
            {
                if (cbScheme.Items.Count > 0)
                    cbScheme.SelectedIndex = Math.Max(0, Math.Min(cbScheme.Items.Count - 1, CrtTheme.Scheme));
                txtHex.Text = ColorTranslator.ToHtml(CrtTheme.BaseColor);
                slSweep.Value = Math.Max(slSweep.Minimum, Math.Min(slSweep.Maximum, CrtTheme.SweepTravelMs));
                slSweepCycle.Value = Math.Max(slSweepCycle.Minimum, Math.Min(slSweepCycle.Maximum, CrtTheme.SweepMs));
                slBloom.Value = Math.Max(slBloom.Minimum, Math.Min(slBloom.Maximum, CrtTheme.Bloom));
                slSweepOp.Value = Math.Max(slSweepOp.Minimum, Math.Min(slSweepOp.Maximum, CrtTheme.SweepOpacity));
                slSweepGlow.Value = Math.Max(slSweepGlow.Minimum, Math.Min(slSweepGlow.Maximum, CrtTheme.SweepGlow));
                slJitter.Value = Math.Max(slJitter.Minimum, Math.Min(slJitter.Maximum, CrtTheme.Jitter));
                slJitterMs.Value = Math.Max(slJitterMs.Minimum, Math.Min(slJitterMs.Maximum, CrtTheme.JitterMs));
                slFlicker.Value = Math.Max(slFlicker.Minimum, Math.Min(slFlicker.Maximum, CrtTheme.Flicker));
                slBrightness.Value = Math.Max(slBrightness.Minimum, Math.Min(slBrightness.Maximum, CrtTheme.Brightness));
                slContrast.Value = Math.Max(slContrast.Minimum, Math.Min(slContrast.Maximum, CrtTheme.Contrast));
                cbVivid.Checked = CrtTheme.VividColors;
                cbAnim.Checked = CrtTheme.StatusAnim;
                cbScan.Checked = CrtTheme.Scanlines;
                cbManual.Checked = CrtTheme.Manual;
                cbAlt.Checked = CrtTheme.AltCards;
                cbSweepTravelOn.Checked = CrtTheme.SweepTravelOn;
                cbSweepCycleOn.Checked = CrtTheme.SweepCycleOn;
                cbSweepOpOn.Checked = CrtTheme.SweepOpOn;
                cbSweepGlowOn.Checked = CrtTheme.SweepGlowOn;
                cbBloomOn.Checked = CrtTheme.BloomOn;
                cbJitterOn.Checked = CrtTheme.JitterOn;
                cbJitterMsOn.Checked = CrtTheme.JitterPeriodOn;
                cbFlickerOn.Checked = CrtTheme.FlickerOn;
                txtOvAccent.Text = HexOrEmpty(CrtTheme.OvAccent);
                txtOvBg.Text = HexOrEmpty(CrtTheme.OvBg);
                txtOvText.Text = HexOrEmpty(CrtTheme.OvText);
                txtOvBorder.Text = HexOrEmpty(CrtTheme.OvBorder);
                cbText.Checked = CrtTheme.TextCustom;
                slSizeTitle.Value = PctClamp(CrtTheme.SizeTitle);
                slSizeText.Value = PctClamp(CrtTheme.SizeText);
                slSizeHint.Value = PctClamp(CrtTheme.SizeHint);
                slSizeLog.Value = PctClamp(CrtTheme.SizeLog);
                numSizeTitle.Value = PctClamp(CrtTheme.SizeTitle);
                numSizeText.Value = PctClamp(CrtTheme.SizeText);
                numSizeHint.Value = PctClamp(CrtTheme.SizeHint);
                numSizeLog.Value = PctClamp(CrtTheme.SizeLog);
                cbFontTitle.SelectedIndex = FontIndex(CrtTheme.FontTitle);
                cbFontHint.SelectedIndex = FontIndex(CrtTheme.FontHint);
                cbFontLog.SelectedIndex = FontIndex(CrtTheme.FontLog);
                slSizeMode.Value = PctClamp(CrtTheme.SizeMode);
                numSizeMode.Value = PctClamp(CrtTheme.SizeMode);
                cbFontMode.SelectedIndex = FontIndex(CrtTheme.FontMode);
            }
            catch { }
            finally { initCrt = false; }
            UpdateCrtLayout();
        }

        private static string SweepValText(int ms)
        {
            if (ms >= 1000) return (ms / 1000.0).ToString("0.0", System.Globalization.CultureInfo.InvariantCulture) + Loc.S(" с", " s");
            return ms + Loc.S(" мс", " ms");
        }

        private static string HexOrEmpty(Color c)
        {
            return c.IsEmpty ? "" : ColorTranslator.ToHtml(c);
        }

        private void ApplyCrtFromControls()
        {
            if (initCrt) return;
            CrtTheme.Enabled = rbCrt.Checked;
            CrtTheme.VividColors = cbVivid.Checked;
            CrtTheme.Scheme = cbScheme.SelectedIndex < 0 ? 0 : cbScheme.SelectedIndex;
            Color custom = CrtTheme.ParseColor(txtHex.Text, Color.Empty);
            if (!custom.IsEmpty) CrtTheme.Custom = custom;
            CrtTheme.SweepTravelMs = slSweep.Value;
            CrtTheme.SweepMs = slSweepCycle.Value;
            CrtTheme.Bloom = slBloom.Value;
            CrtTheme.SweepOpacity = slSweepOp.Value;
            CrtTheme.SweepGlow = slSweepGlow.Value;
            CrtTheme.Jitter = slJitter.Value;
            CrtTheme.JitterMs = slJitterMs.Value;
            CrtTheme.Flicker = slFlicker.Value;
            CrtTheme.SweepTravelOn = cbSweepTravelOn.Checked;
            CrtTheme.SweepCycleOn = cbSweepCycleOn.Checked;
            CrtTheme.SweepOpOn = cbSweepOpOn.Checked;
            CrtTheme.SweepGlowOn = cbSweepGlowOn.Checked;
            CrtTheme.BloomOn = cbBloomOn.Checked;
            CrtTheme.JitterOn = cbJitterOn.Checked;
            CrtTheme.JitterPeriodOn = cbJitterMsOn.Checked;
            CrtTheme.FlickerOn = cbFlickerOn.Checked;
            CrtTheme.Brightness = slBrightness.Value;
            CrtTheme.Contrast = slContrast.Value;
            CrtTheme.StatusAnim = cbAnim.Checked;
            CrtTheme.Scanlines = cbScan.Checked;
            CrtTheme.Manual = cbManual.Checked;
            CrtTheme.AltCards = cbAlt.Checked;
            CrtTheme.OvAccent = CrtTheme.ParseColor(txtOvAccent.Text, Color.Empty);
            CrtTheme.OvBg = CrtTheme.ParseColor(txtOvBg.Text, Color.Empty);
            CrtTheme.OvText = CrtTheme.ParseColor(txtOvText.Text, Color.Empty);
            CrtTheme.OvBorder = CrtTheme.ParseColor(txtOvBorder.Text, Color.Empty);
            CrtTheme.TextCustom = cbText.Checked;
            CrtTheme.SizeTitle = slSizeTitle.Value;
            CrtTheme.SizeText = slSizeText.Value;
            CrtTheme.SizeHint = slSizeHint.Value;
            CrtTheme.SizeLog = slSizeLog.Value;
            CrtTheme.SizeMode = slSizeMode.Value;
            CrtTheme.FontTitle = FontChoice(cbFontTitle);
            CrtTheme.FontHint = FontChoice(cbFontHint);
            CrtTheme.FontLog = FontChoice(cbFontLog);
            CrtTheme.FontMode = FontChoice(cbFontMode);
            CrtTheme.Rebuild();
            lblSweepVal.Text = SweepValText(CrtTheme.SweepTravelMs);
            lblSweepCycleVal.Text = SweepValText(CrtTheme.SweepMs);
            lblBloomVal.Text = slBloom.Value + "%";
            lblSweepOpVal.Text = slSweepOp.Value + "%";
            lblSweepGlowVal.Text = slSweepGlow.Value + "%";
            lblJitterVal.Text = slJitter.Value + "%";
            lblJitterMsVal.Text = slJitterMs.Value + Loc.S(" мс", " ms");
            lblFlickerVal.Text = slFlicker.Value + "%";
            lblBrightnessVal.Text = slBrightness.Value + "%";
            lblContrastVal.Text = slContrast.Value + "%";
            ApplyLocalTheme(ResultDark);
            if (previewTheme != null) previewTheme(ResultDark);
        }

        private void Preview(bool d)
        {
            ResultDark = d;
            ApplyLocalTheme(d);
            if (previewTheme != null) previewTheme(d);
        }

        private void Save()
        {
            if (!rbCrt.Checked) ResultDark = rbDark.Checked;
            ResultTimeMode = rbMode2.Checked ? 2 : 1;
            ResultCheckUpdates = cbCheckUpdates.Checked;
            ResultAutoUpdate = cbAutoUpdate.Checked;
            ResultEnglish = rbEn.Checked;
            ApplyCrtFromControls();
            Saved = true;
            DialogResult = DialogResult.OK;
            Close();
        }

        private static Color C(string hex) { return ColorTranslator.FromHtml(hex); }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            WindowChrome.Apply(this);
            scrollThemeApplied = false;
            ApplyScrollbars(CrtTheme.Enabled || ResultDark);
        }

        private bool scrollThemeApplied;
        private bool scrollThemeDark;

        /// <summary>Тёмная/светлая полоса прокрутки панели настроек: применяется только при смене темы, чтобы не сбрасывать прокрутку и не мигать белым ползунком.</summary>
        private void ApplyScrollbars(bool dark)
        {
            if (scrollPanel == null || !scrollPanel.IsHandleCreated) return;
            if (scrollThemeApplied && scrollThemeDark == dark) return;
            scrollThemeApplied = true;
            scrollThemeDark = dark;
            WindowChrome.ThemeScrollbars(scrollPanel, dark);
        }

        private void ApplyLocalTheme(bool d)
        {
            bool crt = CrtTheme.Enabled;
            Color bg, card, border, text, muted, btnFill, btnBorder, btnHover, btnPressed, accent, accentHover, accentPressed, accentText;

            if (crt)
            {
                CrtTheme.Rebuild();
                bg = CrtTheme.Bg; card = CrtTheme.Card; border = CrtTheme.CardBorder; text = CrtTheme.Text; muted = CrtTheme.Muted;
                btnFill = UiDraw.Mix(CrtTheme.Card, CrtTheme.Accent, 0.06f);
                btnBorder = border;
                btnHover = UiDraw.Mix(CrtTheme.Card, CrtTheme.Accent, 0.18f);
                btnPressed = UiDraw.Darken(CrtTheme.Card, 0.25f);
                accent = CrtTheme.Accent; accentHover = CrtTheme.AccentHover;
                accentPressed = CrtTheme.AccentPressed; accentText = CrtTheme.AccentText;
            }
            else
            {
                bg = C(d ? "#0F1419" : "#F4F6F8");
                card = C(d ? "#1A2129" : "#FFFFFF");
                border = C(d ? "#2A343D" : "#E4E8EC");
                text = C(d ? "#E6EDF3" : "#1F2A33");
                muted = C(d ? "#8B98A5" : "#6B7885");
                btnFill = C(d ? "#232C35" : "#EDF1F4");
                btnBorder = C(d ? "#33404B" : "#D9E0E6");
                btnHover = C(d ? "#2C3742" : "#E2E9EE");
                btnPressed = C(d ? "#1B232B" : "#D3DDE4");
                accent = C(d ? "#12B27E" : "#0FA86A");
                accentHover = C(d ? "#3ED39F" : "#22C786");
                accentPressed = C(d ? "#0C8A61" : "#0A8A57");
                accentText = Color.White;
            }

            BackColor = bg;
            if (scrollPanel != null) scrollPanel.BackColor = bg;
            if (bottomPanel != null) bottomPanel.BackColor = bg;
            ApplyScrollbars(crt || d);
            lblTitle.BackColor = bg;
            lblTitle.ForeColor = text;

            Color titleCol = crt ? accent : muted;
            RoundCard[] cards = { cardLook, cardUpdates, cardTime, cardLang, cardCrt };
            foreach (var cd in cards)
            {
                if (cd == null) continue;
                cd.CardColor = card; cd.BorderColor = border; cd.TitleColor = titleCol; cd.BackColor = card; cd.Invalidate();
            }

            foreach (Control r in new Control[] { rbLight, rbDark, rbCrt, rbMode1, rbMode2, rbRu, rbEn, cbCheckUpdates, cbAutoUpdate, cbAnim, cbManual, cbAlt, cbVivid, cbText, cbSweepTravelOn, cbSweepCycleOn, cbSweepOpOn, cbSweepGlowOn, cbBloomOn, cbJitterOn, cbJitterMsOn, cbFlickerOn, cbScan })
            {
                if (r == null) continue;
                r.BackColor = card;
                r.ForeColor = text;
            }
            foreach (Control r in new Control[] { cbScheme, txtHex, txtOvAccent, txtOvBg, txtOvText, txtOvBorder, cbFontTitle, cbFontHint, cbFontLog, cbFontMode, numSizeTitle, numSizeText, numSizeHint, numSizeLog, numSizeMode })
            {
                if (r == null) continue;
                r.BackColor = crt ? CrtTheme.InputBg : card;
                r.ForeColor = text;
                if (r is TextBox tbb) tbb.ForeColor = text;
            }
            Label[] hints = { hint1, hint2, hintUpdate, hintAuto, lblScheme, lblSweepVal, lblSweepCycleVal, lblBloomVal, lblSweepOpVal, lblSweepGlowVal, lblJitterVal, lblJitterMsVal, lblFlickerVal, lblBrightness, lblBrightnessVal, lblContrast, lblContrastVal, lblOvAccent, lblOvBg, lblOvText, lblOvBorder, lblSizeTitle, lblSizeText, lblSizeHint, lblSizeLog, lblSizeMode, lblFontTitle, lblFontHint, lblFontLog, lblFontMode };
            foreach (var h in hints)
            {
                if (h == null) continue;
                h.BackColor = card; h.ForeColor = muted; h.Invalidate();
            }

            Color sliderTrack = UiDraw.Mix(card, text, 0.30f);
            CrtSlider[] sliders = { slSweep, slSweepCycle, slBloom, slSweepOp, slSweepGlow, slJitter, slJitterMs, slFlicker, slBrightness, slContrast, slSizeTitle, slSizeText, slSizeHint, slSizeLog, slSizeMode };
            foreach (var s in sliders)
            {
                if (s == null) continue;
                s.BackColor = card;
                s.TrackColor = sliderTrack;
                s.FillColor = accent;
                s.ThumbColor = accent;
                s.Invalidate();
            }

            btnSave.FillColor = accent; btnSave.BorderColor = accent; btnSave.TextColor = accentText;
            btnSave.HoverFill = accentHover; btnSave.PressedFill = accentPressed; btnSave.BackColor = bg; btnSave.Invalidate();

            btnCancel.FillColor = btnFill; btnCancel.BorderColor = btnBorder; btnCancel.TextColor = text;
            btnCancel.HoverFill = btnHover; btnCancel.PressedFill = btnPressed; btnCancel.BackColor = bg; btnCancel.Invalidate();

            RoundButton[] small = { btnColor, btnCrtToggle, btnCrtSave, btnCrtLoad, btnCrtReset, btnPalAccent, btnPalBg, btnPalText, btnPalBorder };
            foreach (var b in small)
            {
                if (b == null) continue;
                bool inCard = b != btnCrtToggle;
                b.FillColor = btnFill; b.BorderColor = btnBorder; b.TextColor = text;
                b.HoverFill = btnHover; b.PressedFill = btnPressed; b.BackColor = inCard ? card : card;
                b.Invalidate();
            }

            ApplyFonts(this, crt);
            WindowChrome.Apply(this);
            Invalidate(true);
        }

        private void ApplyFonts(Control root, bool crt)
        {
            // окно настроек не подчиняется пользовательским размерам текста — только шрифту темы
            // в английской версии моно-шрифт подгоняется под более узкие латинские подписи и мельчает — поднимаем кегль на 25%
            CrtTheme.ApplyFonts(root, crt, false, (crt && Loc.English) ? 125f : 0f);
        }
    }
}
