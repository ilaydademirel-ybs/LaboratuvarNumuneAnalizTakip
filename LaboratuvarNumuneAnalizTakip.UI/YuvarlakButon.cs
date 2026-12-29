using System.ComponentModel;
using System.Drawing.Drawing2D;

namespace LaboratuvarNumuneAnalizTakip.UI
{
    // Çok biçimlilik: Button'ın OnPaint ve fare metotları yeniden yazılır (override).
    public class YuvarlakButon : Button
    {
        private readonly System.Windows.Forms.Timer _zamanlayici = new System.Windows.Forms.Timer { Interval = 15 };
        private float _gecis;       // 0: normal, 1: fare üzerinde
        private float _hedef;
        private bool _basili;

        // Segoe MDL2 Assets yazı tipindeki simge kodu. Boşsa simge çizilmez.
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string Simge { get; set; } = "";

        public YuvarlakButon()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);

            _zamanlayici.Tick += (_, _) =>
            {
                _gecis = _hedef > _gecis ? Math.Min(_hedef, _gecis + 0.15f) : Math.Max(_hedef, _gecis - 0.15f);
                if (_gecis == _hedef)
                    _zamanlayici.Stop();
                Invalidate();
            };
        }

        protected override void OnMouseEnter(EventArgs e) { base.OnMouseEnter(e); _hedef = 1; _zamanlayici.Start(); }
        protected override void OnMouseLeave(EventArgs e) { base.OnMouseLeave(e); _hedef = 0; _basili = false; _zamanlayici.Start(); }
        protected override void OnMouseDown(MouseEventArgs e) { base.OnMouseDown(e); _basili = true; Invalidate(); }
        protected override void OnMouseUp(MouseEventArgs e) { base.OnMouseUp(e); _basili = false; Invalidate(); }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            Color ust = Parent?.BackColor ?? Tema.ArkaPlan;
            g.Clear(ust);
            g.SmoothingMode = SmoothingMode.AntiAlias;

            bool acikZemin = BackColor.GetBrightness() > 0.85f;
            Color uzerinde = acikZemin ? Tema.AcikMavi : Tema.Karistir(BackColor, Color.White, 0.14f);
            Color zemin = Tema.Karistir(BackColor, uzerinde, _gecis);
            if (_basili)
                zemin = Tema.Karistir(zemin, Color.Black, 0.12f);
            Color yazi = ForeColor;
            if (!Enabled)
            {
                zemin = Tema.Pasif;
                yazi = Tema.IkincilMetin;
            }

            var alan = new Rectangle(0, 0, Width - 1, Height - 1);
            using GraphicsPath yol = Tema.Yuvarlak(alan, Tema.Olcek(this, 8));
            using var dolgu = new SolidBrush(zemin);
            g.FillPath(dolgu, yol);

            if (acikZemin || !Enabled)
            {
                using var kalem = new Pen(Color.FromArgb(203, 214, 228));
                g.DrawPath(kalem, yol);
            }
            if (Focused && ShowFocusCues)
            {
                using var odak = new Pen(yazi) { DashStyle = DashStyle.Dot };
                using var ic = Tema.Yuvarlak(Rectangle.Inflate(alan, -3, -3), Tema.Olcek(this, 6));
                g.DrawPath(odak, ic);
            }

            const TextFormatFlags orta = TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine;

            if (Simge.Length > 0)
            {
                // Menü butonu: solda simge, yanında yazı.
                using var simgeYazi = new Font("Segoe MDL2 Assets", 11F);
                int sol = Tema.Olcek(this, 12);
                int genislik = Tema.Olcek(this, 24);
                TextRenderer.DrawText(g, Simge, simgeYazi, new Rectangle(sol, 0, genislik, Height), yazi, orta);
                int x = sol + genislik + Tema.Olcek(this, 6);
                TextRenderer.DrawText(g, Text, Font, new Rectangle(x, 0, Width - x, Height), yazi, orta);
            }
            else
            {
                TextRenderer.DrawText(g, Text, Font, ClientRectangle, yazi, orta | TextFormatFlags.HorizontalCenter);
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
                _zamanlayici.Dispose();
            base.Dispose(disposing);
        }
    }
}
