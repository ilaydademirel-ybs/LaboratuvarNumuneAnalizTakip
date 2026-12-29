using LaboratuvarNumuneAnalizTakip.Entity;

namespace LaboratuvarNumuneAnalizTakip.DAL
{
    public interface IKullaniciDal
    {
        int ToplamSayi();
        Kullanici? AdaGoreGetir(string kullaniciAdi);
        void Ekle(Kullanici kullanici);
    }

    public class KullaniciDal : TemelDal, IKullaniciDal
    {
        public int ToplamSayi() => Say("SELECT COUNT(*) FROM Kullanicilar");

        public Kullanici? AdaGoreGetir(string kullaniciAdi)
        {
            return Listele(
                "SELECT KullaniciId, KullaniciAdi, ParolaOzeti, ParolaTuzu FROM Kullanicilar WHERE KullaniciAdi = @ad",
                o => new Kullanici
                {
                    Id = o.GetInt32("KullaniciId"),
                    KullaniciAdi = o.GetString("KullaniciAdi"),
                    ParolaOzeti = o.GetString("ParolaOzeti"),
                    ParolaTuzu = o.GetString("ParolaTuzu")
                },
                ("@ad", kullaniciAdi)).FirstOrDefault();
        }

        public void Ekle(Kullanici kullanici)
        {
            Calistir("INSERT INTO Kullanicilar (KullaniciAdi, ParolaOzeti, ParolaTuzu) VALUES (@ad, @ozet, @tuz)",
                ("@ad", kullanici.KullaniciAdi),
                ("@ozet", kullanici.ParolaOzeti),
                ("@tuz", kullanici.ParolaTuzu));
        }
    }

    // Demo modunda kullanıcı yalnızca bellekte durur.
    public class DemoKullaniciDal : IKullaniciDal
    {
        private static readonly List<Kullanici> Kullanicilar = new();

        public int ToplamSayi() => Kullanicilar.Count;

        public Kullanici? AdaGoreGetir(string kullaniciAdi) =>
            Kullanicilar.FirstOrDefault(k => k.KullaniciAdi.Equals(kullaniciAdi, StringComparison.OrdinalIgnoreCase));

        public void Ekle(Kullanici kullanici)
        {
            kullanici.Id = Kullanicilar.Count + 1;
            Kullanicilar.Add(kullanici);
        }
    }
}
