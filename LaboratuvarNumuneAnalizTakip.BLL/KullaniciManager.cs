using System.Security.Cryptography;
using LaboratuvarNumuneAnalizTakip.DAL;
using LaboratuvarNumuneAnalizTakip.Entity;

namespace LaboratuvarNumuneAnalizTakip.BLL
{
    public class KullaniciManager
    {
        private const int Tekrar = 100_000;
        private readonly IKullaniciDal _kullaniciDal;

        public KullaniciManager() : this(DemoModu.Aktif ? new DemoKullaniciDal() : new KullaniciDal()) { }

        public KullaniciManager(IKullaniciDal kullaniciDal)
        {
            _kullaniciDal = kullaniciDal;
        }

        public bool HesapVarMi() => _kullaniciDal.ToplamSayi() > 0;

        // Yalnızca hiç kullanıcı yokken ilk hesabı açar.
        public void IlkHesabiOlustur(string kullaniciAdi, string parola, string parolaTekrar)
        {
            kullaniciAdi = kullaniciAdi.Trim();

            if (kullaniciAdi.Length < 3 || kullaniciAdi.Length > 50)
                throw new UygulamaHatasi("Kullanıcı adı 3-50 karakter olmalı.") { Alan = "KullaniciAdi" };
            if (parola.Length < 8)
                throw new UygulamaHatasi("Parola en az 8 karakter olmalı.") { Alan = "Parola" };
            if (parola != parolaTekrar)
                throw new UygulamaHatasi("Parolalar aynı değil.") { Alan = "Tekrar" };
            if (HesapVarMi())
                throw new UygulamaHatasi("Zaten bir hesap var. Programı yeniden açın.");

            byte[] tuz = RandomNumberGenerator.GetBytes(16);
            _kullaniciDal.Ekle(new Kullanici
            {
                KullaniciAdi = kullaniciAdi,
                ParolaTuzu = Convert.ToBase64String(tuz),
                ParolaOzeti = Convert.ToBase64String(Ozetle(parola, tuz))
            });
        }

        public void GirisYap(string kullaniciAdi, string parola)
        {
            kullaniciAdi = kullaniciAdi.Trim();
            if (kullaniciAdi.Length == 0 || parola.Length == 0)
                throw new UygulamaHatasi("Kullanıcı adı ve parolayı girin.") { Alan = kullaniciAdi.Length == 0 ? "KullaniciAdi" : "Parola" };

            Kullanici? kullanici = _kullaniciDal.AdaGoreGetir(kullaniciAdi);

            // Hangisinin yanlış olduğu bilerek söylenmez.
            if (kullanici == null || !CryptographicOperations.FixedTimeEquals(
                    Ozetle(parola, Convert.FromBase64String(kullanici.ParolaTuzu)),
                    Convert.FromBase64String(kullanici.ParolaOzeti)))
                throw new UygulamaHatasi("Kullanıcı adı veya parola hatalı.");
        }

        private static byte[] Ozetle(string parola, byte[] tuz) =>
            Rfc2898DeriveBytes.Pbkdf2(parola, tuz, Tekrar, HashAlgorithmName.SHA256, 32);
    }
}
