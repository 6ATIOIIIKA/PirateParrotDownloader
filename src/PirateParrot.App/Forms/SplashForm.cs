using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Windows.Forms;

namespace PirateParrot.App
{
    public class SplashForm : Form
    {
        private int percent = 0;
        private Image splashImage;
        public string Status;

        public int Percent
        {
            get { return percent; }
            set { percent = Math.Max(0, Math.Min(100, value)); Invalidate(); }
        }

        public SplashForm()
        {
            FormBorderStyle = FormBorderStyle.None;
            StartPosition = FormStartPosition.CenterScreen;
            ShowInTaskbar = false;
            TopMost = true;
            Size = new Size(420, 420);
            BackColor = Color.FromArgb(8, 46, 22);
            DoubleBuffered = true;
            try
            {
                var sp = Path.Combine(AppContext.BaseDirectory, "LoadScreen.png");
                if (File.Exists(sp)) splashImage = Image.FromFile(sp);
            }
            catch { }
            var gp = new GraphicsPath();
            gp.AddEllipse(9, 9, 402, 402);
            Region = new Region(gp);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;
            if (splashImage != null) g.DrawImage(splashImage, 0, 0, Width, Height);
            else g.Clear(Color.FromArgb(8, 46, 22));

            if (!string.IsNullOrEmpty(Status))
            {
                using (var f = new Font("Segoe UI", 9.5f))
                {
                    using (var br = new SolidBrush(Color.FromArgb(220, 255, 255, 255)))
                    {
                        var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
                        g.DrawString(Status, f, br, new RectangleF(0.15f * Width, 0.68f * Height, 0.70f * Width, 24), sf);
                    }
                }
            }

            float fw = Width, fh = Height;
            float tx0 = 0.2073f * fw;
            float tx1 = 0.7879f * fw;
            float tw = tx1 - tx0;
            float ty0 = 0.7935f * fh;
            float th = 0.0311f * fh;

            double progFrac = Math.Min(100, Math.Max(0, percent)) / 100.0;
            float progW = tw * (float)progFrac;
            if (progW > 2)
            {
                using (var br = new SolidBrush(Color.FromArgb(255, 255, 205, 40)))
                {
                    var fillPath = new GraphicsPath();
                    if (progW >= th)
                    {
                        fillPath.AddArc(tx0, ty0, th, th, 90, 180);
                        fillPath.AddArc(tx0 + progW - th, ty0, th, th, 270, 180);
                        fillPath.CloseFigure();
                    }
                    else
                    {
                        fillPath.AddEllipse(tx0, ty0, th, th);
                    }
                    var trackPath = new GraphicsPath();
                    trackPath.AddArc(tx0, ty0, th, th, 90, 180);
                    trackPath.AddArc(tx1 - th, ty0, th, th, 270, 180);
                    trackPath.CloseFigure();
                    g.SetClip(trackPath);
                    g.FillPath(br, fillPath);
                    g.ResetClip();
                }
            }
        }
    }
}
