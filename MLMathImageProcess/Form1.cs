using System;
using System.Drawing;
using System.Windows.Forms;

namespace MLMathImageProcess
{
    public partial class Form1 : Form
    {
        private PictureBox picOriginal, picResult;
        private Button btnLoad, btnSave, btnGray, btnSmooth, btnEdge, btnThreshold, btnInvert;
        private Label lblTitle;
        private Bitmap originalBitmap;

        public Form1()
        {
            InitializeCustomDesign();
        }

        private void InitializeCustomDesign()
        {
            // Form Ayarlarý
            this.Text = "ML Görüntü Ýþleme Projesi";
            this.Size = new Size(900, 600);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.BackColor = Color.FromArgb(45, 45, 48); // Koyu Tema

            // Baþlýk
            lblTitle = new Label();
            lblTitle.Text = "Matematiksel Görüntü Ýþleme & ML Filtreleri";
            lblTitle.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            lblTitle.ForeColor = Color.White;
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(230, 15);
            this.Controls.Add(lblTitle);

            // Resim Kutularý
            picOriginal = CreatePictureBox(20, 60);
            picResult = CreatePictureBox(460, 60);

            // Butonlar
            int btnY = 460;
            int btnW = 130;
            int btnH = 40;
            int gap = 15;

            // Sýra 1: Dosya Ýþlemleri ve Ön Ýþleme
            btnLoad = CreateButton("Resim Yükle", 20, btnY, btnW, btnH, Color.FromArgb(0, 122, 204), BtnLoad_Click);
            btnSave = CreateButton("Kaydet", 710, btnY, btnW, btnH, Color.SeaGreen, BtnSave_Click);

            // Sýra 2: Filtreler (Ortalanmýþ)
            int filterY = 510;
            btnGray = CreateButton("Gri Ton", 100, filterY, btnW, btnH, Color.Gray, BtnGray_Click);
            btnSmooth = CreateButton("Yumuþat", 245, filterY, btnW, btnH, Color.Gray, BtnSmooth_Click);
            btnEdge = CreateButton("Kenar Bul (Sobel)", 390, filterY, btnW, btnH, Color.DarkOrange, BtnEdge_Click);
            btnThreshold = CreateButton("Binary Eþik", 535, filterY, btnW, btnH, Color.Gray, BtnThreshold_Click);
            btnInvert = CreateButton("Ters Çevir", 680, filterY, btnW, btnH, Color.Gray, BtnInvert_Click);
        }

        // Tasarým Yardýmcý Metotlarý
        private PictureBox CreatePictureBox(int x, int y)
        {
            PictureBox pb = new PictureBox();
            pb.Location = new Point(x, y);
            pb.Size = new Size(400, 380);
            pb.BorderStyle = BorderStyle.FixedSingle;
            pb.SizeMode = PictureBoxSizeMode.Zoom;
            pb.BackColor = Color.FromArgb(60, 60, 60);
            this.Controls.Add(pb);
            return pb;
        }

        private Button CreateButton(string text, int x, int y, int w, int h, Color bg, EventHandler action)
        {
            Button btn = new Button();
            btn.Text = text;
            btn.Location = new Point(x, y);
            btn.Size = new Size(w, h);
            btn.BackColor = bg;
            btn.ForeColor = Color.White;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.Font = new Font("Segoe UI", 9, FontStyle.Regular);
            btn.Cursor = Cursors.Hand;
            btn.Click += action;
            this.Controls.Add(btn);
            return btn;
        }

        // --- Olay Yönetimi ---

        private void BtnLoad_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog { Filter = "Resimler|*.jpg;*.png;*.bmp" };
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                originalBitmap = new Bitmap(ofd.FileName);
                picOriginal.Image = originalBitmap;
                picResult.Image = null;
            }
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (picResult.Image == null) return;
            SaveFileDialog sfd = new SaveFileDialog { Filter = "JPG|*.jpg|PNG|*.png" };
            if (sfd.ShowDialog() == DialogResult.OK) picResult.Image.Save(sfd.FileName);
        }

        private void BtnGray_Click(object sender, EventArgs e) => ApplyFilter(MakeGrayscale);
        private void BtnSmooth_Click(object sender, EventArgs e) => ApplyFilter(ApplySmoothing);
        private void BtnEdge_Click(object sender, EventArgs e) => ApplyFilter(ApplySobel);
        private void BtnThreshold_Click(object sender, EventArgs e) => ApplyFilter(ApplyThreshold);
        private void BtnInvert_Click(object sender, EventArgs e) => ApplyFilter(ApplyInvert);

        private void ApplyFilter(Func<Bitmap, Bitmap> filterMethod)
        {
            Bitmap source = picResult.Image != null ? (Bitmap)picResult.Image : originalBitmap;
            if (source == null) { MessageBox.Show("Lütfen önce resim yükleyin."); return; }

            Cursor = Cursors.WaitCursor; // Ýþlem sýrasýnda imleci deðiþtir
            picResult.Image = filterMethod(source);
            Cursor = Cursors.Default;
        }

        // --- Görüntü Ýþleme Algoritmalarý ---

        private Bitmap MakeGrayscale(Bitmap bmp)
        {
            Bitmap res = new Bitmap(bmp.Width, bmp.Height);
            for (int i = 0; i < bmp.Width; i++)
                for (int j = 0; j < bmp.Height; j++)
                {
                    Color c = bmp.GetPixel(i, j);
                    int gray = (int)(c.R * 0.3 + c.G * 0.59 + c.B * 0.11);
                    res.SetPixel(i, j, Color.FromArgb(gray, gray, gray));
                }
            return res;
        }

        private Bitmap ApplySmoothing(Bitmap bmp)
        {
            // 3x3 Ortalama Filtresi (Blur)
            Bitmap res = new Bitmap(bmp.Width, bmp.Height);
            for (int x = 1; x < bmp.Width - 1; x++)
            {
                for (int y = 1; y < bmp.Height - 1; y++)
                {
                    int avgR = 0, avgG = 0, avgB = 0;
                    for (int i = -1; i <= 1; i++)
                    {
                        for (int j = -1; j <= 1; j++)
                        {
                            Color c = bmp.GetPixel(x + i, y + j);
                            avgR += c.R; avgG += c.G; avgB += c.B;
                        }
                    }
                    res.SetPixel(x, y, Color.FromArgb(avgR / 9, avgG / 9, avgB / 9));
                }
            }
            return res;
        }

        private Bitmap ApplySobel(Bitmap bmp)
        {
            Bitmap res = new Bitmap(bmp.Width, bmp.Height);
            int[,] gx = { { -1, 0, 1 }, { -2, 0, 2 }, { -1, 0, 1 } };
            int[,] gy = { { 1, 2, 1 }, { 0, 0, 0 }, { -1, -2, -1 } };

            for (int x = 1; x < bmp.Width - 1; x++)
            {
                for (int y = 1; y < bmp.Height - 1; y++)
                {
                    double sumX = 0, sumY = 0;
                    for (int i = -1; i <= 1; i++)
                    {
                        for (int j = -1; j <= 1; j++)
                        {
                            // Basitleþtirilmiþ: Sadece R kanalýna göre kenar bulur
                            Color c = bmp.GetPixel(x + i, y + j);
                            sumX += c.R * gx[i + 1, j + 1];
                            sumY += c.R * gy[i + 1, j + 1];
                        }
                    }
                    int val = (int)Math.Sqrt(sumX * sumX + sumY * sumY);
                    val = Math.Min(255, Math.Max(0, val));
                    res.SetPixel(x, y, Color.FromArgb(val, val, val));
                }
            }
            return res;
        }

        private Bitmap ApplyThreshold(Bitmap bmp)
        {
            // Eþik deðeri 128 (Siyah/Beyaz ayrýmý)
            Bitmap res = new Bitmap(bmp.Width, bmp.Height);
            for (int i = 0; i < bmp.Width; i++)
                for (int j = 0; j < bmp.Height; j++)
                {
                    Color c = bmp.GetPixel(i, j);
                    int gray = (int)(c.R * 0.3 + c.G * 0.59 + c.B * 0.11);
                    int binary = gray > 128 ? 255 : 0;
                    res.SetPixel(i, j, Color.FromArgb(binary, binary, binary));
                }
            return res;
        }

        private Bitmap ApplyInvert(Bitmap bmp)
        {
            Bitmap res = new Bitmap(bmp.Width, bmp.Height);
            for (int i = 0; i < bmp.Width; i++)
                for (int j = 0; j < bmp.Height; j++)
                {
                    Color c = bmp.GetPixel(i, j);
                    res.SetPixel(i, j, Color.FromArgb(255 - c.R, 255 - c.G, 255 - c.B));
                }
            return res;
        }
    }
}