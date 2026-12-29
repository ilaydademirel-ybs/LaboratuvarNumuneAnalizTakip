using LaboratuvarNumuneAnalizTakip.DAL;
using LaboratuvarNumuneAnalizTakip.Entity;

namespace LaboratuvarNumuneAnalizTakip.BLL
{
    public class AnalizManager
    {
        private readonly IAnalizDal _analizDal;
        private readonly INumuneDal _numuneDal;
        private readonly IAnalizTuruDal _turDal;

        public AnalizManager() : this(
            DemoModu.Aktif ? new DemoAnalizDal() : new AnalizDal(),
            DemoModu.Aktif ? new DemoNumuneDal() : new NumuneDal(),
            DemoModu.Aktif ? new DemoAnalizTuruDal() : new AnalizTuruDal()) { }

        public AnalizManager(IAnalizDal analizDal, INumuneDal numuneDal, IAnalizTuruDal turDal)
        {
            _analizDal = analizDal;
            _numuneDal = numuneDal;
            _turDal = turDal;
        }

        public List<AnalizTuru> TurleriGetir() => _turDal.AktifleriGetir();

        public void IstekOlustur(string numuneKodu, AnalizTuru? tur)
        {
            if (tur == null)
                throw new UygulamaHatasi("Analiz türü seçin.") { Alan = "Tur" };

            Numune numune = _numuneDal.KodaGoreGetir(numuneKodu.Trim())
                ?? throw new UygulamaHatasi("Bu kodla kayıtlı numune yok. Önce numuneyi kaydedin.") { Alan = "Kod" };

            // Aynı numunede aynı türden tamamlanmamış istek varken yenisi açılmaz.
            bool acikIstekVar = _analizDal.Listele(numune.NumuneKodu, "", int.MaxValue).Any(x =>
                x.Numune.Id == numune.Id && x.AnalizTuru.Id == tur.Id && x.Durum != AnalizDurumu.Tamamlandi);
            if (acikIstekVar)
                throw new UygulamaHatasi("Bu analiz için tamamlanmamış bir istek zaten var.") { Alan = "Tur" };

            _analizDal.Ekle(numune.Id, tur.Id);
        }

        public List<Analiz> Listele(string numuneKodu = "", string durum = "", int adet = 500)
        {
            return _analizDal.Listele(numuneKodu.Trim(), durum, adet);
        }

        public Analiz Getir(int analizId)
        {
            return _analizDal.IdyeGoreGetir(analizId)
                ?? throw new UygulamaHatasi("Analiz kaydı bulunamadı.");
        }

        public Istatistik IstatistikGetir() => new Istatistik
        {
            ToplamNumune = _numuneDal.ToplamSayi(),
            Bekleyen = _analizDal.DurumSayisi(AnalizDurumu.Bekliyor),
            Islemde = _analizDal.DurumSayisi(AnalizDurumu.Islemde),
            Tamamlanan = _analizDal.DurumSayisi(AnalizDurumu.Tamamlandi)
        };

        public void Baslat(int analizId, DateTime islemTarihi)
        {
            Analiz analiz = Getir(analizId);

            if (analiz.Durum != AnalizDurumu.Bekliyor)
                throw new UygulamaHatasi("Yalnızca bekleyen analiz başlatılabilir.");
            if (islemTarihi.Date < analiz.Numune.TeslimTarihi.Date)
                throw new UygulamaHatasi("İşlem tarihi teslim tarihinden önce olamaz.") { Alan = "IslemTarihi" };
            if (islemTarihi.Date > DateTime.Today)
                throw new UygulamaHatasi("İşlem tarihi ileri bir tarih olamaz.") { Alan = "IslemTarihi" };

            Dogrula(_analizDal.Baslat(analizId, islemTarihi));
        }

        public void SonucKaydet(int analizId, string sonuc, string birim)
        {
            IslemdeOlmali(analizId);
            SonucKontrol(sonuc, birim);
            // Aynı değer tekrar kaydedilirse güncellenen satır 0 görünebilir, bu hata değildir.
            _analizDal.SonucKaydet(analizId, sonuc.Trim(), birim.Trim());
        }

        public void Tamamla(int analizId, string sonuc, string birim)
        {
            IslemdeOlmali(analizId);
            SonucKontrol(sonuc, birim);
            Dogrula(_analizDal.Tamamla(analizId, sonuc.Trim(), birim.Trim(), DateTime.Today));
        }

        private void IslemdeOlmali(int analizId)
        {
            string durum = Getir(analizId).Durum;

            if (durum == AnalizDurumu.Bekliyor)
                throw new UygulamaHatasi("Önce analizi başlatın.");
            if (durum == AnalizDurumu.Tamamlandi)
                throw new UygulamaHatasi("Bu analiz zaten tamamlanmış.");
        }

        private static void SonucKontrol(string sonuc, string birim)
        {
            if (string.IsNullOrWhiteSpace(sonuc))
                throw new UygulamaHatasi("Analiz sonucu boş olamaz.") { Alan = "Sonuc" };
            if (sonuc.Trim().Length > 500 || birim.Trim().Length > 30)
                throw new UygulamaHatasi("Sonuç en fazla 500, birim en fazla 30 karakter olabilir.") { Alan = sonuc.Trim().Length > 500 ? "Sonuc" : "Birim" };
        }

        private static void Dogrula(bool guncellendi)
        {
            if (!guncellendi)
                throw new UygulamaHatasi("Kayıt güncellenemedi. Listeyi yenileyip tekrar deneyin.");
        }
    }
}
