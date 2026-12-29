using System.Drawing.Drawing2D;

namespace LaboratuvarNumuneAnalizTakip.UI
{
    // Sol menüdeki logo: beyaz kutu içinde deney şişesi (giriş ekranıyla aynı).
    public class LogoKutusu : Control
    {
        public LogoKutusu()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.Clear(Parent?.BackColor ?? Tema.Lacivert);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            float olcek = Width / 44F;
            g.ScaleTransform(olcek, olcek);
            using (GraphicsPath kutu = Tema.Yuvarlak(new Rectangle(0, 0, 43, 43), 11))
                g.FillPath(Brushes.White, kutu);
            TanitimPaneli.Sise(g, 9, 8, 0.32F, Tema.Lacivert, Tema.Mavi);
        }
    }
}
