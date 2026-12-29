using LaboratuvarNumuneAnalizTakip.DAL;
using LaboratuvarNumuneAnalizTakip.Entity;

namespace LaboratuvarNumuneAnalizTakip.BLL
{
    public class NumuneManager
    {
        private readonly INumuneDal _numuneDal;

        public NumuneManager() : this(DemoModu.Aktif ? new DemoNumuneDal() : new NumuneDal()) { }

        public NumuneManager(INumuneDal numuneDal)
        {
            _numuneDal = numuneDal;
        }

        public bool KayitliMi(string numuneKodu) => _numuneDal.KodaGoreGetir(numuneKodu.Trim()) != null;

        public void Kaydet(Numune numune)
        {
            Dogrula(numune);
            if (_numuneDal.KodaGoreGetir(numune.NumuneKodu) != null)
                throw new UygulamaHatasi($"{numune.NumuneKodu} kodlu numune zaten kayıtlı.") { Alan = "Kod" };

            _numuneDal.Ekle(numune);
        }

        public void Guncelle(Numune numune)
        {
            Dogrula(numune);

            Numune? ayniKodlu = _numuneDal.KodaGoreGetir(numune.NumuneKodu);
            if (ayniKodlu != null && ayniKodlu.Id != numune.Id)
                throw new UygulamaHatasi($"{numune.NumuneKodu} kodu başka bir numunede kayıtlı.") { Alan = "Kod" };
            if (numune.TeslimTarihi.Date > _numuneDal.IlkIslemTarihi(numune.Id)?.Date)
                throw new UygulamaHatasi("Teslim tarihi, bu numunenin analiz işlem tarihinden sonra olamaz.") { Alan = "Tarih" };
            if (!_numuneDal.Guncelle(numune))
                throw new UygulamaHatasi("Numune bulunamadı. Listeyi yenileyip tekrar deneyin.");
        }

        public void Sil(int numuneId)
        {
            if (_numuneDal.AnalizSayisi(numuneId) > 0)
                throw new UygulamaHatasi("Bu numuneye ait analiz olduğu için silinemez.");
            if (!_numuneDal.Sil(numuneId))
                throw new UygulamaHatasi("Numune silinemedi. Listeyi yenileyip tekrar deneyin.");
        }

        public List<Numune> SonKayitlariGetir() => _numuneDal.SonKayitlariGetir(500);

        private static void Dogrula(Numune numune)
        {
            numune.NumuneKodu = numune.NumuneKodu.Trim().ToUpperInvariant();
            numune.Aciklama = numune.Aciklama.Trim();

            if (numune.NumuneKodu.Length == 0)
                throw new UygulamaHatasi("Numune kodu boş olamaz.") { Alan = "Kod" };
            if (numune.NumuneKodu.Length > 30)
                throw new UygulamaHatasi("Numune kodu en fazla 30 karakter olabilir.") { Alan = "Kod" };
            if (numune.Aciklama.Length > 500)
                throw new UygulamaHatasi("Açıklama en fazla 500 karakter olabilir.") { Alan = "Aciklama" };
            if (numune.TeslimTarihi.Date > DateTime.Today)
                throw new UygulamaHatasi("Teslim tarihi ileri bir tarih olamaz.") { Alan = "Tarih" };
        }
    }
}
