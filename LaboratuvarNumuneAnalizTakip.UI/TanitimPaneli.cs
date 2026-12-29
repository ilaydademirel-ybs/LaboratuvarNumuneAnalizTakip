using System.Drawing.Drawing2D;
using System.Drawing.Text;

namespace LaboratuvarNumuneAnalizTakip.UI
{
    // Giriş ekranının sol tarafı. Görseller resim dosyası değil, GDI+ ile çizilir.
    public class TanitimPaneli : Panel
    {
        private static readonly Color Lacivert = Color.FromArgb(15, 61, 138);   // #0F3D8A
        private static readonly Color Mavi = Color.FromArgb(37, 99, 235);       // #2563EB
        private static readonly Color AcikMavi = Color.FromArgb(224, 242, 254); // #E0F2FE

        public TanitimPaneli()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            if (Width < 1 || Height < 1)
                return;

            using (var zemin = new LinearGradientBrush(ClientRectangle, Lacivert, Color.FromArgb(29, 82, 190), 60F))
                g.FillRectangle(zemin, ClientRectangle);

            // Çizim 440x600 ölçüsüne göre yapılır, ekran ölçeklendirmesine göre büyür.
            float olcek = Math.Min(Width / 440F, Height / 600F);
            g.ScaleTransform(olcek, olcek);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;

            using (var hale = new SolidBrush(Color.FromArgb(18, Color.White)))
            {
                g.FillEllipse(hale, 280, -90, 260, 260);
                g.FillEllipse(hale, -120, 400, 300, 300);
            }

            // Logo: beyaz kutu içinde deney şişesi.
            using (var kutu = Tema.Yuvarlak(new Rectangle(40, 40, 56, 56), 14))
                g.FillPath(Brushes.White, kutu);
            Sise(g, 52, 50, 0.4F, Lacivert, Mavi);

            using var baslik = new Font("Segoe UI", 40F, FontStyle.Bold, GraphicsUnit.Pixel);
            using var altBaslik = new Font("Segoe UI", 19F, FontStyle.Regular, GraphicsUnit.Pixel);
            using var aciklama = new Font("Segoe UI", 14F, FontStyle.Regular, GraphicsUnit.Pixel);
            using var acik = new SolidBrush(AcikMavi);
            g.DrawString("Laboratuvar", baslik, Brushes.White, 34, 112);
            g.DrawString("Numune ve Analiz Takip Sistemi", altBaslik, Brushes.White, 37, 168);
            g.DrawString("Numunelerinizi, analiz süreçlerinizi ve laboratuvar operasyonlarınızı tek bir platformdan yönetin.",
                aciklama, acik, new RectangleF(38, 208, 360, 60));

            // İllüstrasyon: tezgâh, deney tüpleri, deney şişesi ve mikroskop.
            using (var daire = new SolidBrush(Color.FromArgb(28, Color.White)))
                g.FillEllipse(daire, 90, 285, 260, 260);

            Tup(g, 62, 372, 70, Color.FromArgb(16, 185, 129));
            Tup(g, 94, 372, 100, Color.FromArgb(96, 165, 250));
            Tup(g, 126, 372, 55, Color.FromArgb(56, 189, 248));
            using (var askilik = new SolidBrush(AcikMavi))
            {
                g.FillRectangle(askilik, 52, 420, 108, 9);
                g.FillRectangle(askilik, 58, 429, 7, 75);
                g.FillRectangle(askilik, 147, 429, 7, 75);
            }

            Sise(g, 172, 370, 1.34F, Color.White, Color.FromArgb(96, 165, 250));
            Mikroskop(g, 285, 350);

            using (var tezgah = new Pen(AcikMavi, 6) { StartCap = LineCap.Round, EndCap = LineCap.Round })
                g.DrawLine(tezgah, 46, 508, 394, 508);
        }

        internal static void Sise(Graphics g, float x, float y, float k, Color cizgi, Color sivi)
        {
            PointF N(float a, float b) => new(x + a * k, y + b * k);

            using var siviFircasi = new SolidBrush(sivi);
            g.FillPolygon(siviFircasi, new[] { N(21, 62), N(59, 62), N(75, 94), N(72, 99), N(8, 99), N(5, 94) });

            using var kalem = new Pen(cizgi, 6 * k) { LineJoin = LineJoin.Round, StartCap = LineCap.Round, EndCap = LineCap.Round };
            g.DrawLines(kalem, new[] { N(28, 4), N(28, 38), N(2, 94), N(8, 102), N(72, 102), N(78, 94), N(52, 38), N(52, 4) });
            g.DrawLine(kalem, N(20, 4), N(60, 4));
        }

        private static void Tup(Graphics g, int x, int y, int doluluk, Color renk)
        {
            using var yol = new GraphicsPath();
            yol.AddLine(x, y, x, y + 112);
            yol.AddArc(x, y + 101, 22, 22, 180, -180);
            yol.AddLine(x + 22, y + 112, x + 22, y);

            GraphicsState durum = g.Save();
            g.SetClip(yol, CombineMode.Intersect);
            using (var sivi = new SolidBrush(renk))
                g.FillRectangle(sivi, x, y + 123 - doluluk, 22, doluluk);
            g.Restore(durum);

            using var kalem = new Pen(Color.White, 3) { StartCap = LineCap.Round, EndCap = LineCap.Round };
            g.DrawPath(kalem, yol);
            g.DrawLine(kalem, x - 4, y, x + 26, y);
        }

        private static void Mikroskop(Graphics g, int x, int y)
        {
            using var kalin = new Pen(Color.White, 12) { StartCap = LineCap.Round, EndCap = LineCap.Round };
            using var govde = new Pen(Color.White, 24);
            g.DrawArc(kalin, x + 5, y + 40, 90, 110, -90, 180);   // kol
            g.DrawLine(govde, x + 18, y + 8, x + 46, y + 78);     // mercek borusu
            g.DrawLine(kalin, x + 10, y, x + 26, y - 5);          // göz merceği
            g.DrawLine(kalin, x + 50, y + 88, x + 54, y + 98);    // objektif
            g.DrawLine(kalin, x + 14, y + 114, x + 72, y + 114);  // tabla
            g.DrawLine(kalin, x + 48, y + 150, x + 48, y + 138);
            using var taban = Tema.Yuvarlak(new Rectangle(x, y + 140, 100, 16), 7);
            g.FillPath(Brushes.White, taban);
        }
    }
}
