using System.ComponentModel;
using System.Drawing.Drawing2D;

namespace LaboratuvarNumuneAnalizTakip.UI
{
    public enum KartSimgesi { Sise, Saat, Dongu, Onay }

    // Kalıtım: YuvarlakPanel'in çizimine renkli şerit ve simge eklenir.
    public class IstatistikKarti : YuvarlakPanel
    {
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public KartSimgesi Simge { get; set; }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Color Renk { get; set; } = Tema.Mavi;

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            float k = Tema.Olcek(this, 100) / 100F;
            using (var serit = new SolidBrush(Renk))
                g.FillRectangle(serit, 0, 18 * k, 4 * k, Height - 40 * k);

            // Simge 44x44'lük bir alana çizilir ve kartın sağ altına yerleştirilir.
            g.TranslateTransform(Width - 60 * k, Height - 60 * k);
            g.ScaleTransform(k, k);
            using (var zemin = new SolidBrush(Color.FromArgb(32, Renk)))
                g.FillEllipse(zemin, 0, 0, 44, 44);

            using var kalem = new Pen(Renk, 2.4F) { StartCap = LineCap.Round, EndCap = LineCap.Round, LineJoin = LineJoin.Round };
            switch (Simge)
            {
                case KartSimgesi.Sise:
                    g.DrawLines(kalem, new[] { new PointF(19, 12), new PointF(19, 20), new PointF(13, 31),
                        new PointF(31, 31), new PointF(25, 20), new PointF(25, 12) });
                    g.DrawLine(kalem, 17, 12, 27, 12);
                    break;
                case KartSimgesi.Saat:
                    g.DrawEllipse(kalem, 12, 12, 20, 20);
                    g.DrawLines(kalem, new[] { new Point(22, 16), new Point(22, 22), new Point(27, 25) });
                    break;
                case KartSimgesi.Dongu:
                    g.DrawArc(kalem, 13, 13, 18, 18, 30, 290);
                    g.DrawLines(kalem, new[] { new Point(31, 13), new Point(30, 19), new Point(24, 18) });
                    break;
                default:
                    g.DrawLines(kalem, new[] { new Point(13, 23), new Point(19, 29), new Point(31, 16) });
                    break;
            }
            g.ResetTransform();
        }
    }
}
