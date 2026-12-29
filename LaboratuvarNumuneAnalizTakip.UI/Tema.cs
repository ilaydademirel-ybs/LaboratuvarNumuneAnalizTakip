using System.Drawing.Drawing2D;

namespace LaboratuvarNumuneAnalizTakip.UI
{
    // Tasarımın renkleri ve ortak çizim metotları tek yerde durur.
    internal static class Tema
    {
        public static readonly Color Lacivert = Color.FromArgb(15, 61, 138);
        public static readonly Color Lacivert2 = Color.FromArgb(30, 64, 175);
        public static readonly Color Mavi = Color.FromArgb(37, 99, 235);
        public static readonly Color AcikMavi = Color.FromArgb(224, 242, 254);
        public static readonly Color ArkaPlan = Color.FromArgb(243, 244, 246);
        public static readonly Color Metin = Color.FromArgb(15, 23, 42);
        public static readonly Color IkincilMetin = Color.FromArgb(100, 116, 139);
        public static readonly Color Kirmizi = Color.FromArgb(239, 68, 68);          // #EF4444
        public static readonly Color KoyuKirmizi = Color.FromArgb(185, 28, 28);      // #B91C1C
        public static readonly Color AcikKirmizi = Color.FromArgb(254, 242, 242);  // #FEF2F2
        public static readonly Color KirmiziKenarlik = Color.FromArgb(254, 202, 202); // #FECACA
        public static readonly Color Kenarlik = Color.FromArgb(226, 232, 240);
        public static readonly Color Pasif = Color.FromArgb(236, 239, 244);

        // Üst başlık şeridinin altına ince bir ayırıcı çizgi ekler.
        public static void BaslikCizgisi(Control baslik)
        {
            baslik.Paint += (_, e) =>
            {
                using var kalem = new Pen(Kenarlik);
                e.Graphics.DrawLine(kalem, 0, baslik.Height - 1, baslik.Width, baslik.Height - 1);
            };
            baslik.Resize += (_, _) => baslik.Invalidate();
        }

        // Ölçüler ekran ölçeklendirmesine (%125, %150) göre büyütülür.
        public static int Olcek(Control kontrol, int deger)
        {
            using Graphics g = kontrol.CreateGraphics();
            return (int)Math.Round(deger * g.DpiX / 96f);
        }

        public static GraphicsPath Yuvarlak(Rectangle alan, int yaricap)
        {
            int cap = Math.Max(1, Math.Min(yaricap * 2, Math.Min(alan.Width, alan.Height)));
            var yol = new GraphicsPath();
            yol.AddArc(alan.Left, alan.Top, cap, cap, 180, 90);
            yol.AddArc(alan.Right - cap, alan.Top, cap, cap, 270, 90);
            yol.AddArc(alan.Right - cap, alan.Bottom - cap, cap, cap, 0, 90);
            yol.AddArc(alan.Left, alan.Bottom - cap, cap, cap, 90, 90);
            yol.CloseFigure();
            return yol;
        }

        public static Color Karistir(Color a, Color b, float oran) => Color.FromArgb(
            (int)(a.R + (b.R - a.R) * oran),
            (int)(a.G + (b.G - a.G) * oran),
            (int)(a.B + (b.B - a.B) * oran));

        // TextBox, ComboBox, DateTimePicker ve DataGridView'i yuvarlak bir kutunun içine alır.
        // Kontrolün adı, olayları ve yeri değişmez.
        public static void Cercevele(params Control[] kontroller)
        {
            foreach (Control ic in kontroller)
            {
                Control ust = ic.Parent!;
                int sira = ust.Controls.GetChildIndex(ic);
                bool tablo = ic is DataGridView;

                var kutu = new YuvarlakPanel
                {
                    Bounds = ic.Bounds,
                    Anchor = ic.Anchor,
                    Yaricap = tablo ? 12 : 7,
                    Golge = false,
                    BackColor = ic.Enabled ? Color.White : Pasif
                };

                ust.Controls.Remove(ic);
                ic.Anchor = AnchorStyles.Top | AnchorStyles.Left;
                kutu.Controls.Add(ic);
                ust.Controls.Add(kutu);
                ust.Controls.SetChildIndex(kutu, sira);

                if (ic is TextBox yazi)
                    yazi.BorderStyle = BorderStyle.None;
                if (ic is ComboBox liste)
                    liste.FlatStyle = FlatStyle.Flat;

                kutu.Layout += (_, _) => Yerlestir(kutu, ic);
                ic.SizeChanged += (_, _) => Yerlestir(kutu, ic);
                ic.EnabledChanged += (_, _) =>
                {
                    kutu.BackColor = ic.Enabled ? Color.White : Pasif;
                    ic.BackColor = kutu.BackColor;
                };
                if (!tablo)
                    ic.BackColor = kutu.BackColor;
                Yerlestir(kutu, ic);
            }
        }

        private static void Yerlestir(Control kutu, Control ic)
        {
            int bosluk = Olcek(kutu, 8);

            if (ic is DataGridView)
            {
                ic.Bounds = new Rectangle(bosluk, bosluk, kutu.Width - 2 * bosluk, kutu.Height - 2 * bosluk);
                return;
            }

            if (ic is TextBox { Multiline: true })
            {
                ic.Bounds = new Rectangle(bosluk, bosluk, kutu.Width - 2 * bosluk, kutu.Height - 2 * bosluk);
                return;
            }

            var hedef = new Rectangle(bosluk, (kutu.Height - ic.Height) / 2, kutu.Width - 2 * bosluk, ic.Height);
            if (ic.Bounds != hedef)
                ic.Bounds = hedef;

            // Windows'un kendi köşeli çerçevesi kırpılır.
            if (ic is ComboBox || ic is DateTimePicker)
                ic.Region = new Region(new Rectangle(2, 2, Math.Max(0, ic.Width - 4), Math.Max(0, ic.Height - 4)));
        }
    }
}
