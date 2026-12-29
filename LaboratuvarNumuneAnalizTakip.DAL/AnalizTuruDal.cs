using LaboratuvarNumuneAnalizTakip.Entity;

namespace LaboratuvarNumuneAnalizTakip.DAL
{
    public class AnalizTuruDal : TemelDal, IAnalizTuruDal
    {
        public List<AnalizTuru> AktifleriGetir()
        {
            return Listele(
                "SELECT AnalizTuruId, AnalizAdi, SonucBirimi FROM AnalizTurleri WHERE AktifMi = TRUE ORDER BY AnalizAdi",
                o => new AnalizTuru
                {
                    Id = o.GetInt32("AnalizTuruId"),
                    AnalizAdi = o.GetString("AnalizAdi"),
                    SonucBirimi = Metin(o, "SonucBirimi")
                });
        }
    }
}
