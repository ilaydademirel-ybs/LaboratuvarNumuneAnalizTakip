namespace LaboratuvarNumuneAnalizTakip.Entity
{
    public class Analiz : TemelVarlik
    {
        public Numune Numune { get; set; } = new Numune();
        public AnalizTuru AnalizTuru { get; set; } = new AnalizTuru();
        public string Durum { get; set; } = AnalizDurumu.Bekliyor;
        public DateTime? IslemTarihi { get; set; }
        public DateTime? TamamlanmaTarihi { get; set; }
        public string Sonuc { get; set; } = string.Empty;
        public string SonucBirimi { get; set; } = string.Empty;

        public string IstekNo => $"#ANL-{Id:0000}";
        public string SonucMetni => $"{Sonuc} {SonucBirimi}".Trim();
    }
}
