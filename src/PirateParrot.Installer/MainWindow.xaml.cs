using System;
using System.IO;
using System.Windows;

namespace PirateParrot.Installer
{
    public partial class MainWindow : Window
    {
        private int step = 1;
        private string installTarget;

        public MainWindow()
        {
            InitializeComponent();
            VerText.Text = "v" + InstallerEngine.Version + " — программа полностью бесплатна.";
            ShowStep(1);
        }

        private void ShowStep(int n)
        {
            step = n;
            Page1.Visibility = n == 1 ? Visibility.Visible : Visibility.Collapsed;
            Page2.Visibility = n == 2 ? Visibility.Visible : Visibility.Collapsed;
            Page3.Visibility = n == 3 ? Visibility.Visible : Visibility.Collapsed;
            Page4.Visibility = n == 4 ? Visibility.Visible : Visibility.Collapsed;
            Page5.Visibility = n == 5 ? Visibility.Visible : Visibility.Collapsed;
            Page6.Visibility = n == 6 ? Visibility.Visible : Visibility.Collapsed;

            StepText.Text = "Шаг " + n + " из 6";
            BtnBack.Visibility = (n == 1 || n >= 5) ? Visibility.Collapsed : Visibility.Visible;
            BtnCancel.Visibility = (n >= 5) ? Visibility.Collapsed : Visibility.Visible;
            BtnNext.Visibility = (n == 5) ? Visibility.Collapsed : Visibility.Visible;
            BtnNext.Content = n == 4 ? "Установить" : (n == 6 ? "Готово" : "Далее");
        }

        private void BtnNext_Click(object sender, RoutedEventArgs e)
        {
            if (step == 4) { StartInstall(); return; }
            if (step == 6) { RunIfNeeded(); Close(); return; }
            if (step < 6) ShowStep(step + 1);
        }

        private void BtnBack_Click(object sender, RoutedEventArgs e)
        {
            if (step > 1) ShowStep(step - 1);
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        private void Browse_Click(object sender, RoutedEventArgs e)
        {
            var dlg = new Microsoft.Win32.OpenFolderDialog();
            dlg.Title = "Куда установить программу";
            if (dlg.ShowDialog() == true)
            {
                PathBox.Text = Path.Combine(dlg.FolderName, "PirateParrotDownloader");
            }
        }

        private void StartInstall()
        {
            installTarget = PathBox.Text.Trim();
            bool desk = ChkDesktop.IsChecked == true;
            bool start = ChkStart.IsChecked == true;

            SumPath.Text = "Папка: " + installTarget;
            SumDesktop.Text = "Ярлык на рабочем столе: " + (desk ? "да" : "нет");

            ShowStep(5);
            Prog.Value = 0;
            ProgText.Text = "Подготовка…";

            var task = System.Threading.Tasks.Task.Run(delegate
            {
                try
                {
                    InstallerEngine.InstallTo(installTarget, delegate (int pct, string status)
                    {
                        Dispatcher.BeginInvoke(new Action(delegate
                        {
                            Prog.Value = pct;
                            ProgText.Text = status;
                        }));
                    }, desk, start);
                }
                catch (Exception ex)
                {
                    Dispatcher.BeginInvoke(new Action(delegate { ProgText.Text = "Ошибка: " + ex.Message; }));
                }
            });

            task.ContinueWith(delegate
            {
                Dispatcher.BeginInvoke(new Action(delegate
                {
                    Prog.Value = 100;
                    ProgText.Text = "Готово";
                    ShowStep(6);
                }));
            });
        }

        private void RunIfNeeded()
        {
            try
            {
                if (ChkRun.IsChecked == true && !string.IsNullOrEmpty(installTarget))
                {
                    var exe = Path.Combine(installTarget, InstallerEngine.AppExeName);
                    if (File.Exists(exe))
                    {
                        System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                        {
                            FileName = exe,
                            WorkingDirectory = installTarget,
                            UseShellExecute = true
                        });
                    }
                }
            }
            catch { }
        }
    }
}
