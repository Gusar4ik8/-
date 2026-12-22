using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Lab5
{
    // Часть I - вариант Г, часть II - вариант 3 (GroupBox + RadioButton)
    public partial class Form1 : Form
    {
        private Color shapeColor = Color.DarkBlue;
        private Font textFont = new Font("Times New Roman", 18, FontStyle.Bold | FontStyle.Italic);
        private Point figurePoint = new Point(330, 450);   // положение фигуры GraphicsPath
        private Bitmap original;    // загруженное изображение
        private Bitmap modified;    // изменяемая копия

        public Form1()
        {
            InitializeComponent();
        }

        // ---------- Части I и III: рисование на форме ----------
        private void Form1_Paint(object sender, PaintEventArgs e)
        {
            Graphics canvas = e.Graphics;
            canvas.SmoothingMode = SmoothingMode.AntiAlias;
            float width = (float)numWidth.Value;

            using (Pen pen = new Pen(shapeColor, width))
            using (Brush textBrush = new SolidBrush(shapeColor))
            {
                pen.EndCap = LineCap.ArrowAnchor;          // свойство EndCap (вариант Г)

                // 1. Эллипс с градиентной заливкой
                Rectangle oval = new Rectangle(20, 20, 200, 100);
                using (Brush gradient = new LinearGradientBrush(oval, Color.Gold, Color.OrangeRed, 45f))
                    canvas.FillEllipse(gradient, oval);
                canvas.DrawEllipse(pen, oval);

                // 2. Набор линий
                canvas.DrawLines(pen, new Point[] {
                    new Point(250, 110), new Point(290, 30), new Point(330, 110),
                    new Point(370, 30), new Point(430, 90) });

                // 3. Последовательность кривых Безье: 1 начальная точка + по 3 на кривую
                canvas.DrawBeziers(pen, new Point[] {
                    new Point(20, 200),
                    new Point(60, 110), new Point(120, 290), new Point(180, 200),
                    new Point(240, 110), new Point(300, 290), new Point(420, 180) });

                // 4. Однострочная надпись
                canvas.DrawString("Лабораторная работа № 5", textFont, textBrush, 20, 270);

                // Часть III: сложная фигура (домик) на основе GraphicsPath
                using (GraphicsPath path = new GraphicsPath())
                using (Matrix shift = new Matrix())
                using (Brush fill = new HatchBrush(HatchStyle.Percent30, shapeColor, Color.White))
                {
                    path.AddRectangle(new Rectangle(-40, 0, 80, 60));                       // стены
                    path.AddPolygon(new Point[] { new Point(-52, 0), new Point(0, -45), new Point(52, 0) }); // крыша
                    path.StartFigure();
                    path.AddEllipse(-12, -27, 24, 20);                                      // чердачное окно
                    path.AddRectangle(new Rectangle(-12, 25, 24, 35));                      // дверь
                    shift.Translate(figurePoint.X, figurePoint.Y);
                    path.Transform(shift);
                    canvas.FillPath(fill, path);
                    using (Pen outline = new Pen(shapeColor, width))
                        canvas.DrawPath(outline, path);
                }
            }

            // Часть II, п.4: изображение из ресурса
            using (Bitmap picture = resBMP.ImageExample)
                canvas.DrawImage(picture, 20, 520, picture.Width, picture.Height);
        }

        // Щелчок по левой части формы перемещает фигуру
        private void Form1_MouseClick(object sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left || e.X > 460) return;
            figurePoint = e.Location;
            Invalidate();
        }

        // ---------- Часть II: параметры фигур ----------
        private void btnColor_Click(object sender, EventArgs e)
        {
            using (ColorDialog dialog = new ColorDialog())
            {
                dialog.Color = shapeColor;
                if (dialog.ShowDialog() != DialogResult.OK) return;
                shapeColor = dialog.Color;
                Invalidate();
            }
        }

        private void btnFont_Click(object sender, EventArgs e)
        {
            using (FontDialog dialog = new FontDialog())
            {
                dialog.Font = textFont;
                if (dialog.ShowDialog() != DialogResult.OK) return;
                textFont.Dispose();
                textFont = (Font)dialog.Font.Clone();
                Invalidate();
            }
        }

        private void numWidth_ValueChanged(object sender, EventArgs e)
        {
            Invalidate();
        }

        // ---------- Часть II: PictureBox ----------
        private void btnLoad_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog dialog = new OpenFileDialog())
            {
                dialog.Title = "Загрузка изображения";
                dialog.Filter = "Изображения|*.bmp;*.jpg;*.jpeg;*.png;*.gif";
                if (dialog.ShowDialog() != DialogResult.OK) return;
                try
                {
                    using (Bitmap file = new Bitmap(dialog.FileName))
                    {
                        // Уменьшаем большие снимки, чтобы попиксельная обработка не тормозила
                        double k = Math.Min(1.0, 600.0 / Math.Max(file.Width, file.Height));
                        Size size = new Size(Math.Max(1, (int)(file.Width * k)), Math.Max(1, (int)(file.Height * k)));
                        pictureBox.Image = null;
                        if (original != null) original.Dispose();
                        original = new Bitmap(file, size);
                    }
                    pictureBox.Image = original;
                    ResetModified();
                }
                catch (ArgumentException)
                {
                    MessageBox.Show("Не удалось открыть изображение.");
                }
            }
        }

        private void Mode_CheckedChanged(object sender, EventArgs e)
        {
            if (rbNormal.Checked) pictureBox.SizeMode = PictureBoxSizeMode.Normal;
            else if (rbStretch.Checked) pictureBox.SizeMode = PictureBoxSizeMode.StretchImage;
            else if (rbAuto.Checked) pictureBox.SizeMode = PictureBoxSizeMode.AutoSize;
            else if (rbCenter.Checked) pictureBox.SizeMode = PictureBoxSizeMode.CenterImage;
            else pictureBox.SizeMode = PictureBoxSizeMode.Zoom;

            if (pictureBox.SizeMode != PictureBoxSizeMode.AutoSize)
                pictureBox.Size = new Size(250, 200);
        }

        // ---------- Вывод на панель и часть III: пиксели ----------
        private void ResetModified()
        {
            if (original == null) return;
            if (modified != null) modified.Dispose();
            modified = new Bitmap(original);
            pnlCopy.Invalidate();
        }

        private void pnlCopy_Paint(object sender, PaintEventArgs e)
        {
            if (modified == null) return;
            // Двойная буферизация: сначала рисуем в образ, затем переносим на панель
            using (Bitmap buffer = new Bitmap(pnlCopy.ClientSize.Width, pnlCopy.ClientSize.Height))
            {
                using (Graphics g = Graphics.FromImage(buffer))
                {
                    g.Clear(Color.White);
                    double k = Math.Min((double)buffer.Width / modified.Width, (double)buffer.Height / modified.Height);
                    g.DrawImage(modified, 0, 0, (int)(modified.Width * k), (int)(modified.Height * k));
                }
                e.Graphics.DrawImage(buffer, 0, 0);
            }
        }

        private void ChangePixels(bool negative)
        {
            if (modified == null)
            {
                MessageBox.Show("Сначала загрузите изображение.");
                return;
            }
            Cursor = Cursors.WaitCursor;
            for (int x = 0; x < modified.Width; x++)
                for (int y = 0; y < modified.Height; y++)
                {
                    Color c = modified.GetPixel(x, y);
                    int gray = (c.R * 30 + c.G * 59 + c.B * 11) / 100;
                    modified.SetPixel(x, y, negative
                        ? Color.FromArgb(c.A, 255 - c.R, 255 - c.G, 255 - c.B)
                        : Color.FromArgb(c.A, gray, gray, gray));
                }
            Cursor = Cursors.Default;
            pnlCopy.Invalidate();
        }

        private void btnNegative_Click(object sender, EventArgs e) { ChangePixels(true); }
        private void btnGray_Click(object sender, EventArgs e) { ChangePixels(false); }
        private void btnReset_Click(object sender, EventArgs e) { ResetModified(); }
    }
}
