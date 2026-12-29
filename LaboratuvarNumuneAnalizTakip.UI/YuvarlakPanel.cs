using System.ComponentModel;
using System.Drawing.Drawing2D;

namespace LaboratuvarNumuneAnalizTakip.UI
{
    // Kalıtım: Panel sınıfından türetilir, yalnızca çizimi değiştirilir.
    public class YuvarlakPanel : Panel
    {
        private bool _uzerinde;
        private bool _hata;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int Yaricap { get; set; } = 12;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool Golge { get; set; } = true;

        // Doğrulama hatasında kutunun kenarlığı kırmızı olur.
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool Hata
        {
            get => _hata;
            set { _hata = value; Invalidate(); }
        }

        public YuvarlakPanel()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.Clear(Parent?.BackColor ?? Tema.ArkaPlan);
            g.SmoothingMode = SmoothingMode.AntiAlias;

            int yaricap = Tema.Olcek(this, Yaricap);
            int pay = Golge ? Tema.Olcek(this, 3) : 0;
            var alan = new Rectangle(0, 0, Width - 1, Height - 1 - pay);

            // Hafif gölge: giderek açılan birkaç saydam katman.
            for (int i = pay; i > 0; i--)
            {
                using var golgeYolu = Tema.Yuvarlak(new Rectangle(alan.X, alan.Y + i, alan.Width, alan.Height), yaricap);
                using var golge = new SolidBrush(Color.FromArgb(14, Tema.Lacivert));
                g.FillPath(golge, golgeYolu);
            }

            using GraphicsPath yol = Tema.Yuvarlak(alan, yaricap);
            using var zemin = new SolidBrush(BackColor);
            using var kalem = new Pen(_hata ? Tema.Kirmizi : _uzerinde ? Color.FromArgb(147, 197, 253) : Tema.Kenarlik);
            g.FillPath(zemin, yol);
            g.DrawPath(kalem, yol);
        }

        // Fare kartın üzerine gelince kenarlık rengi hafifçe değişir.
        protected override void OnControlAdded(ControlEventArgs e)
        {
            base.OnControlAdded(e);
            e.Control!.MouseEnter += (_, _) => Vurgula(true);
            e.Control.MouseLeave += (_, _) => Vurgula(ClientRectangle.Contains(PointToClient(MousePosition)));
        }

        protected override void OnMouseEnter(EventArgs e)
        {
            base.OnMouseEnter(e);
            Vurgula(true);
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            Vurgula(ClientRectangle.Contains(PointToClient(MousePosition)));
        }

        private void Vurgula(bool uzerinde)
        {
            if (!Golge || _uzerinde == uzerinde)
                return;
            _uzerinde = uzerinde;
            Invalidate();
        }
    }
}
