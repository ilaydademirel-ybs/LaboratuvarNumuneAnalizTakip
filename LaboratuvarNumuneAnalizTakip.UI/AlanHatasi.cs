namespace LaboratuvarNumuneAnalizTakip.UI
{
    // Hatalı alanın kenarlığını kırmızı yapar ve altına kısa bir açıklama yazar.
    // Girdiler Tema.Cercevele ile yuvarlak bir kutunun içine alınmış olmalıdır.
    internal static class AlanHatasi
    {
        private static readonly Dictionary<Control, Label> Etiketler = new();

        public static void Goster(Control girdi, string mesaj)
        {
            if (girdi.Parent is not YuvarlakPanel kutu || kutu.Parent is not Control zemin)
                return;

            Label etiket = Etiket(girdi);
            zemin.Controls.Add(etiket);

            etiket.Text = "⚠ " + mesaj;
            Size boyut = TextRenderer.MeasureText(etiket.Text, etiket.Font);
            // Sağdaki alanlarda mesaj kartın dışına taşmasın diye sola kaydırılır.
            int sol = Math.Max(0, Math.Min(kutu.Left, zemin.ClientSize.Width - boyut.Width - 8));
            etiket.Bounds = new Rectangle(sol, kutu.Bottom + 1, boyut.Width, boyut.Height);
            etiket.Visible = true;
            etiket.BringToFront();

            kutu.Hata = true;
            girdi.Focus();
        }

        public static void Temizle(Control girdi)
        {
            if (girdi.Parent is YuvarlakPanel kutu)
                kutu.Hata = false;
            if (Etiketler.TryGetValue(girdi, out Label? etiket))
                etiket.Visible = false;
        }

        // Etiket her alan için bir kez oluşturulur; alan düzeltilince hata görünümü kalkar.
        private static Label Etiket(Control girdi)
        {
            if (Etiketler.TryGetValue(girdi, out Label? etiket))
                return etiket;

            etiket = new Label
            {
                Font = new Font("Segoe UI", 8F),
                ForeColor = Tema.KoyuKirmizi,
                BackColor = Color.Transparent,
                UseMnemonic = false
            };
            Etiketler[girdi] = etiket;

            EventHandler duzeltildi = (_, _) => Temizle(girdi);
            if (girdi is DateTimePicker tarih)
                tarih.ValueChanged += duzeltildi;
            else if (girdi is ComboBox liste)
                liste.SelectedIndexChanged += duzeltildi;
            else
                girdi.TextChanged += duzeltildi;

            girdi.Disposed += (_, _) => Etiketler.Remove(girdi);
            return etiket;
        }
    }
}
