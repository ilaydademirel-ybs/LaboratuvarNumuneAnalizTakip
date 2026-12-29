namespace LaboratuvarNumuneAnalizTakip.Entity
{
    // Parolanın kendisi tutulmaz; yalnızca tuzlanmış özeti saklanır.
    public class Kullanici : TemelVarlik
    {
        public string KullaniciAdi { get; set; } = "";
        public string ParolaOzeti { get; set; } = "";
        public string ParolaTuzu { get; set; } = "";
    }
}
