namespace LaboratuvarNumuneAnalizTakip.Entity
{
    public class AnalizTuru : TemelVarlik
    {
        public string AnalizAdi { get; set; } = string.Empty;
        public string StandartMetot { get; set; } = string.Empty;
        public string ReferansAraligi { get; set; } = string.Empty;
        public string SonucBirimi { get; set; } = string.Empty;

        // Çok biçimlilik: ComboBox nesneyi ekrana yazarken bu metodu kullanır.
        public override string ToString() => AnalizAdi;
    }
}
