using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Lab3Graphics
{
    public partial class Form1 : Form
    {
        private readonly System.Windows.Forms.Timer timer = new System.Windows.Forms.Timer();
        private const int CarWidth = 120;
        private int carX = -CarWidth;

        public Form1()
        {
            InitializeComponent();

            Text = "Lab 3 - Graphics Drawing";
            ClientSize = new Size(800, 450);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            BackColor = Color.SkyBlue;
            DoubleBuffered = true;   // titremeyi önler

            timer.Interval = 20;
            timer.Tick += (s, e) => MoveCar();
            timer.Start();
        }

        private void MoveCar()
        {
            carX += 4;
            if (carX > ClientSize.Width)
                carX = -CarWidth;    // sağdan çıkınca soldan tekrar girer

            Invalidate();            // formu yeniden çizdirir
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            // Çimen
            g.FillRectangle(Brushes.ForestGreen, 0, 270, ClientSize.Width, 180);

            DrawSun(g, 660, 40);
            DrawHouse(g, 120, 170);
            DrawTree(g, 480, 220);
            DrawRoad(g, 330, 90);
            DrawCar(g, carX, 340);
        }

        private void DrawSun(Graphics g, int x, int y)
        {
            const int size = 70;
            int cx = x + size / 2;
            int cy = y + size / 2;

            using (Pen rayPen = new Pen(Color.Orange, 3))
            {
                for (int angle = 0; angle < 360; angle += 30)
                {
                    double rad = angle * Math.PI / 180;
                    float cos = (float)Math.Cos(rad);
                    float sin = (float)Math.Sin(rad);
                    g.DrawLine(rayPen, cx + cos * 42, cy + sin * 42,
                                       cx + cos * 58, cy + sin * 58);
                }
            }
            g.FillEllipse(Brushes.Gold, x, y, size, size);
        }

        private void DrawHouse(Graphics g, int x, int y)
        {
            // Duvar
            g.FillRectangle(Brushes.Bisque, x, y, 180, 130);
            g.DrawRectangle(Pens.Black, x, y, 180, 130);

            // Çatı
            Point[] roof =
            {
                new Point(x - 20, y),
                new Point(x + 90, y - 80),
                new Point(x + 200, y)
            };
            g.FillPolygon(Brushes.Firebrick, roof);
            g.DrawPolygon(Pens.Black, roof);

            // Kapı
            g.FillRectangle(Brushes.SaddleBrown, x + 70, y + 60, 40, 70);
            g.FillEllipse(Brushes.Gold, x + 98, y + 95, 6, 6);

            // Pencereler
            DrawWindow(g, x + 18, y + 30);
            DrawWindow(g, x + 127, y + 30);
        }

        private void DrawWindow(Graphics g, int x, int y)
        {
            g.FillRectangle(Brushes.LightCyan, x, y, 35, 35);
            g.DrawRectangle(Pens.Black, x, y, 35, 35);
            g.DrawLine(Pens.Black, x + 17, y, x + 17, y + 35);
            g.DrawLine(Pens.Black, x, y + 17, x + 35, y + 17);
        }

        private void DrawTree(Graphics g, int x, int y)
        {
            // Gövde
            g.FillRectangle(Brushes.SaddleBrown, x, y, 25, 85);

            // Yapraklar
            g.FillEllipse(Brushes.DarkGreen, x - 45, y - 50, 70, 70);
            g.FillEllipse(Brushes.DarkGreen, x, y - 50, 70, 70);
            g.FillEllipse(Brushes.DarkGreen, x - 25, y - 95, 75, 75);
        }

        private void DrawRoad(Graphics g, int y, int height)
        {
            g.FillRectangle(Brushes.DimGray, 0, y, ClientSize.Width, height);

            // Kesikli şerit
            for (int x = 10; x < ClientSize.Width; x += 70)
                g.FillRectangle(Brushes.White, x, y + height / 2 - 2, 40, 5);
        }

        private void DrawCar(Graphics g, int x, int y)
        {
            // Üst kısım
            Point[] cabin =
            {
                new Point(x + 25, y + 25),
                new Point(x + 40, y),
                new Point(x + 80, y),
                new Point(x + 98, y + 25)
            };
            g.FillPolygon(Brushes.LightBlue, cabin);
            g.DrawPolygon(Pens.Black, cabin);
            g.DrawLine(Pens.Black, x + 60, y, x + 60, y + 25);

            // Gövde
            g.FillRectangle(Brushes.Crimson, x, y + 25, CarWidth, 28);
            g.FillRectangle(Brushes.Yellow, x + CarWidth - 6, y + 31, 6, 8);

            // Tekerlekler
            DrawWheel(g, x + 15, y + 40);
            DrawWheel(g, x + 80, y + 40);
        }

        private void DrawWheel(Graphics g, int x, int y)
        {
            g.FillEllipse(Brushes.Black, x, y, 26, 26);
            g.FillEllipse(Brushes.Silver, x + 8, y + 8, 10, 10);
        }
    }
}
