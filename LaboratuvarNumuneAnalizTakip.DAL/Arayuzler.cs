using LaboratuvarNumuneAnalizTakip.Entity;

namespace LaboratuvarNumuneAnalizTakip.DAL
{
    public interface INumuneDal
    {
        void Ekle(Numune numune);
        Numune? KodaGoreGetir(string numuneKodu);
        List<Numune> SonKayitlariGetir(int adet);
        int ToplamSayi();
        bool Guncelle(Numune numune);
        bool Sil(int numuneId);
        int AnalizSayisi(int numuneId);
        DateTime? IlkIslemTarihi(int numuneId);
    }

    public interface IAnalizTuruDal
    {
        List<AnalizTuru> AktifleriGetir();
    }

    public interface IAnalizDal
    {
        void Ekle(int numuneId, int analizTuruId);
        List<Analiz> Listele(string numuneKodu, string durum, int adet);
        Analiz? IdyeGoreGetir(int analizId);
        int DurumSayisi(string durum);
        bool Baslat(int analizId, DateTime islemTarihi);
        bool SonucKaydet(int analizId, string sonuc, string birim);
        bool Tamamla(int analizId, string sonuc, string birim, DateTime tamamlanmaTarihi);
    }
}
