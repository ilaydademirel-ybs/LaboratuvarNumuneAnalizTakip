using System.Drawing.Drawing2D;
using LaboratuvarNumuneAnalizTakip.Entity;

namespace LaboratuvarNumuneAnalizTakip.UI
{
    // Bütün formların kullandığı mesaj ve tablo işlemleri.
    internal static class Ortak
    {
        // "alanlar": hata bir form alanına aitse mesaj o alanın altında gösterilir.
        public static void Dene(Action islem, params (string Ad, Control Girdi)[] alanlar)
        {
            foreach (var (_, girdi) in alanlar)
                AlanHatasi.Temizle(girdi);

            try
            {
                islem();
            }
            catch (UygulamaHatasi hata)
            {
                Control? girdi = alanlar.FirstOrDefault(a => a.Ad == hata.Alan).Girdi;
                if (girdi != null)
                    AlanHatasi.Goster(girdi, hata.Message);
                else
                    Bildirim.Goster(hata.Message, hata: true);
            }
            catch (Exception hata)
            {
                MessageBox.Show("Beklenmeyen bir hata oluştu: " + hata.Message, "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public static void Bilgi(string mesaj) => Bildirim.Goster(mesaj);

        public static string Tarih(DateTime? tarih) => tarih?.ToString("dd.MM.yyyy") ?? "—";

        public static (Color Zemin, Color Yazi) DurumRengi(string durum) => durum switch
        {
            AnalizDurumu.Bekliyor => (Color.FromArgb(255, 237, 213), Color.FromArgb(194, 65, 12)),
            AnalizDurumu.Islemde => (Color.FromArgb(219, 234, 254), Color.FromArgb(29, 78, 216)),
            _ => (Color.FromArgb(209, 250, 229), Color.FromArgb(4, 120, 87))
        };

        public static void TabloHazirla(DataGridView tablo)
        {
            tablo.BorderStyle = BorderStyle.None;
            tablo.BackgroundColor = Color.White;
            tablo.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            tablo.GridColor = Tema.Kenarlik;
            tablo.EnableHeadersVisualStyles = false;
            tablo.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            tablo.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            tablo.ColumnHeadersHeight = Tema.Olcek(tablo, 36);
            tablo.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252);
            tablo.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(248, 250, 252);
            tablo.ColumnHeadersDefaultCellStyle.ForeColor = Tema.IkincilMetin;
            tablo.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            tablo.DefaultCellStyle.BackColor = Color.White;
            tablo.DefaultCellStyle.ForeColor = Tema.Metin;
            tablo.DefaultCellStyle.SelectionBackColor = Tema.AcikMavi;
            tablo.DefaultCellStyle.SelectionForeColor = Tema.Lacivert;
            tablo.RowTemplate.Height = Tema.Olcek(tablo, 40);
            tablo.AllowUserToResizeRows = false;

            foreach (DataGridViewButtonColumn sutun in tablo.Columns.OfType<DataGridViewButtonColumn>())
            {
                sutun.FlatStyle = FlatStyle.Flat;
                sutun.DefaultCellStyle.ForeColor = sutun.DefaultCellStyle.SelectionForeColor = Tema.Mavi;
            }

            // Fare hangi satırdaysa o satır hafifçe renklenir.
            tablo.CellMouseEnter += (_, e) => SatirRengi(tablo, e.RowIndex, Color.FromArgb(248, 250, 252));
            tablo.CellMouseLeave += (_, e) => SatirRengi(tablo, e.RowIndex, Color.Empty);

            tablo.CellPainting += (_, e) =>
            {
                if (e.RowIndex < 0 || e.ColumnIndex < 0)
                    return;

                if (tablo.Columns[e.ColumnIndex] is DataGridViewButtonColumn buton)
                {
                    TabloButonuCiz(tablo, e, buton.Text);
                    return;
                }

                if (tablo.Columns[e.ColumnIndex].Name != "colDurum" || e.Value is not string durum)
                    return;

                e.PaintBackground(e.CellBounds, (e.State & DataGridViewElementStates.Selected) != 0);

                var (zemin, yazi) = DurumRengi(durum);
                Graphics g = e.Graphics!;
                int yukseklik = Tema.Olcek(tablo, 22);
                int genislik = Math.Min(e.CellBounds.Width - 8, Tema.Olcek(tablo, 96));
                var alan = new Rectangle(e.CellBounds.X + 4,
                    e.CellBounds.Y + (e.CellBounds.Height - yukseklik) / 2, genislik, yukseklik);

                SmoothingMode onceki = g.SmoothingMode;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                using (GraphicsPath yol = Tema.Yuvarlak(alan, yukseklik / 2))
                using (var dolgu = new SolidBrush(zemin))
                    g.FillPath(dolgu, yol);
                g.SmoothingMode = onceki;

                TextRenderer.DrawText(g, durum, e.CellStyle!.Font, alan, yazi,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
                e.Handled = true;
            };
        }

        // Tablodaki "Detay / Görüntüle" butonu da yuvarlak köşeli çizilir.
        private static void TabloButonuCiz(DataGridView tablo, DataGridViewCellPaintingEventArgs e, string yaziMetni)
        {
            e.PaintBackground(e.CellBounds, (e.State & DataGridViewElementStates.Selected) != 0);

            Graphics g = e.Graphics!;
            var alan = Rectangle.Inflate(e.CellBounds, -Tema.Olcek(tablo, 6), -Tema.Olcek(tablo, 6));
            SmoothingMode onceki = g.SmoothingMode;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using (GraphicsPath yol = Tema.Yuvarlak(alan, Tema.Olcek(tablo, 7)))
            using (var dolgu = new SolidBrush(Color.White))
            using (var kalem = new Pen(Color.FromArgb(203, 214, 228)))
            {
                g.FillPath(dolgu, yol);
                g.DrawPath(kalem, yol);
            }
            g.SmoothingMode = onceki;

            TextRenderer.DrawText(g, yaziMetni, e.CellStyle!.Font, alan, Tema.Mavi,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            e.Handled = true;
        }

        private static void SatirRengi(DataGridView tablo, int satir, Color renk)
        {
            if (satir >= 0 && satir < tablo.Rows.Count)
                tablo.Rows[satir].DefaultCellStyle.BackColor = renk;
        }
    }
}
