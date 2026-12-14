using System;
using System.IO;
using System.Windows;
using System.Windows.Threading;

namespace PirateParrot.Installer
{
    public partial class MainWindow : Window
    {
        private int step = 1;
        private DispatcherTimer timer;
        private double prog = 0;

        public MainWindow()
        {
            InitializeComponent();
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
            if (step == 6) { Close(); return; }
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
            SumPath.Text = "Папка: " + PathBox.Text;
            SumDesktop.Text = "Ярлык на рабочем столе: " + (ChkDesktop.IsChecked == true ? "да" : "нет");
            ShowStep(5);

            prog = 0;
            timer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(30) };
            timer.Tick += delegate
            {
                prog += 2;
                if (prog >= 100)
                {
                    prog = 100;
                    Prog.Value = 100;
                    ProgText.Text = "Готово";
                    timer.Stop();
                    ShowStep(6);
                }
                else
                {
                    Prog.Value = prog;
                    ProgText.Text = prog < 25 ? "Распаковка программы…" :
                                    prog < 45 ? "Распаковка yt-dlp…" :
                                    prog < 70 ? "Установка ffmpeg…" :
                                    prog < 90 ? "Распаковка deno…" : "Создание ярлыков…";
                }
            };
            timer.Start();
        }
    }
}
