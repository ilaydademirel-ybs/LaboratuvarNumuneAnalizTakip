using System.Drawing.Drawing2D;

namespace LaboratuvarNumuneAnalizTakip.UI
{
    // Durum yazısını kapsül biçiminde gösteren etiket.
    public class YuvarlakEtiket : Label
    {
        public YuvarlakEtiket()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.Clear(Parent?.BackColor ?? Color.White);
            if (Text.Length == 0)
                return;

            g.SmoothingMode = SmoothingMode.AntiAlias;
            using GraphicsPath yol = Tema.Yuvarlak(new Rectangle(0, 0, Width - 1, Height - 1), Height / 2);
            using var dolgu = new SolidBrush(BackColor);
            g.FillPath(dolgu, yol);
            TextRenderer.DrawText(g, Text, Font, ClientRectangle, ForeColor,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        }
    }
}
