namespace LaboratuvarNumuneAnalizTakip.Entity
{
    public class Numune : TemelVarlik
    {
        public string NumuneKodu { get; set; } = string.Empty;
        public DateTime TeslimTarihi { get; set; }
        public string Aciklama { get; set; } = string.Empty;
    }
}
