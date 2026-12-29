using System.Drawing.Drawing2D;

namespace LaboratuvarNumuneAnalizTakip.UI
{
    // Sağ üstte beliren ve yavaşça kaybolan küçük bildirim penceresi.
    internal class Bildirim : Form
    {
        private static Bildirim? _acik;
        private readonly System.Windows.Forms.Timer _zamanlayici = new System.Windows.Forms.Timer { Interval = 30 };
        private readonly string _mesaj;
        private readonly bool _hata;
        private int _kalan;

        private Bildirim(string mesaj, bool hata)
        {
            _mesaj = mesaj;
            _hata = hata;
            // Uzun hata mesajları okunabilsin diye daha uzun süre ekranda kalır.
            _kalan = !hata ? 80 : mesaj.Length > 100 ? 330 : 150;   // yaklaşık 2,5 / 10 / 4,5 saniye

            FormBorderStyle = FormBorderStyle.None;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.Manual;
            BackColor = hata ? Tema.AcikKirmizi : Color.FromArgb(230, 245, 238);
            Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            Opacity = 0;

            _zamanlayici.Tick += (_, _) =>
            {
                if (_kalan-- > 0)
                    Opacity = Math.Min(1, Opacity + 0.15);
                else if (Opacity > 0.1)
                    Opacity -= 0.08;
                else
                    Close();
            };
            Click += (_, _) => Close();
        }

        // Bildirim açılırken ana pencerenin odağını almaz.
        protected override bool ShowWithoutActivation => true;

        public static void Goster(string mesaj, bool hata = false)
        {
            Form? ana = Application.OpenForms.Cast<Form>().FirstOrDefault(f => f is FrmAnaMenu);
            _acik?.Close();
            _acik = new Bildirim(mesaj, hata);

            int genislik = Tema.Olcek(_acik, 340);
            // Yükseklik mesajın uzunluğuna göre büyür.
            Size metin = TextRenderer.MeasureText(mesaj, _acik.Font,
                new Size(genislik - Tema.Olcek(_acik, hata ? 54 : 26), 0), TextFormatFlags.WordBreak);
            int yukseklik = Math.Max(Tema.Olcek(_acik, 64), metin.Height + Tema.Olcek(_acik, 24));
            _acik.Size = new Size(genislik, yukseklik);
            if (ana != null)
            {
                Point sagUst = ana.PointToScreen(new Point(ana.ClientSize.Width, 0));
                _acik.Location = new Point(sagUst.X - genislik - Tema.Olcek(_acik, 24), sagUst.Y + Tema.Olcek(_acik, 72));
            }

            using (GraphicsPath yol = Tema.Yuvarlak(new Rectangle(0, 0, genislik, yukseklik), Tema.Olcek(_acik, 10)))
                _acik.Region = new Region(yol);

            _acik.Show(ana);
            _acik._zamanlayici.Start();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Color vurgu = _hata ? Tema.Kirmizi : Color.FromArgb(30, 127, 92);
            Color yazi = _hata ? Tema.KoyuKirmizi : Color.FromArgb(18, 84, 60);

            using var serit = new SolidBrush(vurgu);
            e.Graphics.FillRectangle(serit, 0, 0, Tema.Olcek(this, 6), Height);
            int sol = Tema.Olcek(this, 18);
            if (_hata)
            {
                // Hata bildiriminde ince kırmızı kenarlık ve ünlem simgesi bulunur.
                using (GraphicsPath kenar = Tema.Yuvarlak(new Rectangle(0, 0, Width - 1, Height - 1), Tema.Olcek(this, 10)))
                using (var kalem = new Pen(Tema.KirmiziKenarlik))
                    e.Graphics.DrawPath(kalem, kenar);

                int cap = Tema.Olcek(this, 22);
                var daire = new Rectangle(sol - Tema.Olcek(this, 2), (Height - cap) / 2, cap, cap);
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using (var dolgu = new SolidBrush(Tema.Kirmizi))
                    e.Graphics.FillEllipse(dolgu, daire);
                TextRenderer.DrawText(e.Graphics, "!", Font, daire, Color.White,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
                sol += cap + Tema.Olcek(this, 6);
            }
            TextRenderer.DrawText(e.Graphics, _mesaj, Font, new Rectangle(sol, 0, Width - sol - 8, Height), yazi,
                TextFormatFlags.VerticalCenter | TextFormatFlags.WordBreak);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
                _zamanlayici.Dispose();
            base.Dispose(disposing);
        }
    }
}
