using System;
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

        private readonly Action<bool> previewTheme;
        private RadioButton rbLight, rbDark, rbMode1, rbMode2, rbRu, rbEn;
        private CheckBox cbCheckUpdates, cbAutoUpdate;
        private RoundCard cardLook, cardTime, cardUpdates, cardLang;
        private RoundButton btnSave, btnCancel;
        private Label lblTitle, hint1, hint2, hintUpdate, hintAuto;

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
            ClientSize = new Size(600, 666);
            Font = new Font("Segoe UI", 9f);
            try { var ic = Res.Icon("parrot_head.ico"); if (ic != null) Icon = ic; } catch { }

            lblTitle = new Label { Text = Loc.S("Настройки", "Settings"), Location = new Point(18, 14), Size = new Size(300, 26), Font = new Font("Segoe UI", 14f, FontStyle.Bold) };
            Controls.Add(lblTitle);

            cardLook = new RoundCard { Text = Loc.S("Оформление", "Appearance"), Location = new Point(14, 50), Size = new Size(572, 96) };
            Controls.Add(cardLook);
            rbLight = new RadioButton { Text = Loc.S("Светлая тема", "Light theme"), AutoSize = true, Location = new Point(18, 32), Checked = !isDark };
            rbDark = new RadioButton { Text = Loc.S("Тёмная тема", "Dark theme"), AutoSize = true, Location = new Point(150, 32), Checked = isDark };
            cardLook.Controls.Add(rbLight);
            cardLook.Controls.Add(rbDark);

            cardUpdates = new RoundCard { Text = Loc.S("Обновления", "Updates"), Location = new Point(14, 160), Size = new Size(572, 158) };
            Controls.Add(cardUpdates);
            cbCheckUpdates = new CheckBox { Text = Loc.S("Проверять обновления пакетов при запуске", "Check for package updates at startup"), AutoSize = true, Location = new Point(18, 32), Checked = checkUpdates };
            hintUpdate = new Label { Text = Loc.S("При включённой галочке при запуске проверяется и обновляется yt-dlp. Снимите, если обновления не нужны или замедляют запуск.", "When checked, yt-dlp is checked and updated at startup. Uncheck if you do not need updates or they slow down the startup."), Location = new Point(40, 56), Size = new Size(520, 30), Font = new Font("Segoe UI", 8.5f) };
            cbAutoUpdate = new CheckBox { Text = Loc.S("Автообновление программы при запуске", "Auto-update the app at startup"), AutoSize = true, Location = new Point(18, 94), Checked = autoUpdate };
            hintAuto = new Label { Text = Loc.S("Проверяет новые версии программы на GitHub и предлагает обновиться (всегда с вопросом «да/нет»). Скачиваются только файлы программы — движки не перекачиваются.", "Checks GitHub for new app versions and offers to update (always asks yes/no first). Only the app files are downloaded — the engines are not re-downloaded."), Location = new Point(40, 118), Size = new Size(520, 32), Font = new Font("Segoe UI", 8.5f) };
            cardUpdates.Controls.AddRange(new Control[] { cbCheckUpdates, hintUpdate, cbAutoUpdate, hintAuto });

            cardTime = new RoundCard { Text = Loc.S("Формат ввода временных рамок (режимы 3 и 4)", "Time range input format (modes 3 and 4)"), Location = new Point(14, 328), Size = new Size(572, 190) };
            Controls.Add(cardTime);
            rbMode1 = new RadioButton { Text = Loc.S("Начало + Длительность", "Start + Duration"), AutoSize = true, Location = new Point(18, 32), Checked = timeMode != 2 };
            rbMode2 = new RadioButton { Text = Loc.S("От и До", "From and To"), AutoSize = true, Location = new Point(18, 92), Checked = timeMode == 2 };
            hint1 = new Label { Text = Loc.S("«Начало» — таймкод стартовой точки отрезка, «Длительность» — длина отрезка от этой точки (не время окончания). Конец считается автоматически: Начало + Длительность. По умолчанию.", "«Start» is the timecode of the fragment start, «Duration» is the length of the fragment from that point (not the end time). The end is computed automatically: Start + Duration (default)."), Location = new Point(40, 56), Size = new Size(520, 32), Font = new Font("Segoe UI", 8.5f) };
            hint2 = new Label { Text = Loc.S("«От» и «До» — два таймкода: начало и конец отрезка. Длительность считается автоматически: До − От.", "«From» and «To» are two timecodes: the start and the end of the fragment. The duration is calculated automatically: To − From."), Location = new Point(40, 116), Size = new Size(520, 32), Font = new Font("Segoe UI", 8.5f) };
            cardTime.Controls.AddRange(new Control[] { rbMode1, hint1, rbMode2, hint2 });

            cardLang = new RoundCard { Text = "Язык / Language", Location = new Point(14, 526), Size = new Size(572, 82) };
            Controls.Add(cardLang);
            rbRu = new RadioButton { Text = "Русский", AutoSize = true, Location = new Point(18, 32), Checked = !english };
            rbEn = new RadioButton { Text = "English", AutoSize = true, Location = new Point(150, 32), Checked = english };
            cardLang.Controls.Add(rbRu);
            cardLang.Controls.Add(rbEn);

            btnSave = new RoundButton { Text = Loc.S("Сохранить", "Save"), Location = new Point(366, 618), Size = new Size(116, 36), Font = new Font("Segoe UI", 9.5f, FontStyle.Bold) };
            btnCancel = new RoundButton { Text = Loc.S("Отмена", "Cancel"), Location = new Point(490, 618), Size = new Size(96, 36) };
            Controls.Add(btnSave);
            Controls.Add(btnCancel);
            AcceptButton = btnSave;
            CancelButton = btnCancel;

            rbLight.CheckedChanged += delegate { if (rbLight.Checked) Preview(false); };
            rbDark.CheckedChanged += delegate { if (rbDark.Checked) Preview(true); };
            btnSave.Click += delegate { Save(); };
            btnCancel.Click += delegate { DialogResult = DialogResult.Cancel; Close(); };

            ApplyLocalTheme(isDark);
        }

        private void Preview(bool d)
        {
            ResultDark = d;
            ApplyLocalTheme(d);
            if (previewTheme != null) previewTheme(d);
        }

        private void Save()
        {
            ResultDark = rbDark.Checked;
            ResultTimeMode = rbMode2.Checked ? 2 : 1;
            ResultCheckUpdates = cbCheckUpdates.Checked;
            ResultAutoUpdate = cbAutoUpdate.Checked;
            ResultEnglish = rbEn.Checked;
            Saved = true;
            DialogResult = DialogResult.OK;
            Close();
        }

        private static Color C(string hex) { return ColorTranslator.FromHtml(hex); }

        private void ApplyLocalTheme(bool d)
        {
            Color bg = C(d ? "#0F1419" : "#F4F6F8");
            Color card = C(d ? "#1A2129" : "#FFFFFF");
            Color border = C(d ? "#2A343D" : "#E4E8EC");
            Color text = C(d ? "#E6EDF3" : "#1F2A33");
            Color muted = C(d ? "#8B98A5" : "#6B7885");
            Color btnFill = C(d ? "#232C35" : "#EDF1F4");
            Color btnBorder = C(d ? "#33404B" : "#D9E0E6");
            Color btnHover = C(d ? "#2C3742" : "#E2E9EE");
            Color btnPressed = C(d ? "#1B232B" : "#D3DDE4");
            Color accent = C(d ? "#12B27E" : "#0FA86A");
            Color accentHover = C(d ? "#3ED39F" : "#22C786");
            Color accentPressed = C(d ? "#0C8A61" : "#0A8A57");

            BackColor = bg;
            lblTitle.BackColor = bg;
            lblTitle.ForeColor = text;

            cardLook.CardColor = card; cardLook.BorderColor = border; cardLook.TitleColor = muted; cardLook.BackColor = card; cardLook.Invalidate();
            cardUpdates.CardColor = card; cardUpdates.BorderColor = border; cardUpdates.TitleColor = muted; cardUpdates.BackColor = card; cardUpdates.Invalidate();
            cardTime.CardColor = card; cardTime.BorderColor = border; cardTime.TitleColor = muted; cardTime.BackColor = card; cardTime.Invalidate();
            cardLang.CardColor = card; cardLang.BorderColor = border; cardLang.TitleColor = muted; cardLang.BackColor = card; cardLang.Invalidate();

            foreach (Control r in new Control[] { rbLight, rbDark, rbMode1, rbMode2, rbRu, rbEn, cbCheckUpdates, cbAutoUpdate })
            {
                r.BackColor = card;
                r.ForeColor = text;
            }
            hint1.BackColor = card; hint1.ForeColor = muted;
            hint2.BackColor = card; hint2.ForeColor = muted;
            hintUpdate.BackColor = card; hintUpdate.ForeColor = muted;
            hintAuto.BackColor = card; hintAuto.ForeColor = muted;

            btnSave.FillColor = accent; btnSave.BorderColor = accent; btnSave.TextColor = Color.White;
            btnSave.HoverFill = accentHover; btnSave.PressedFill = accentPressed; btnSave.BackColor = bg; btnSave.Invalidate();

            btnCancel.FillColor = btnFill; btnCancel.BorderColor = btnBorder; btnCancel.TextColor = text;
            btnCancel.HoverFill = btnHover; btnCancel.PressedFill = btnPressed; btnCancel.BackColor = bg; btnCancel.Invalidate();

            Invalidate(true);
        }
    }
}
