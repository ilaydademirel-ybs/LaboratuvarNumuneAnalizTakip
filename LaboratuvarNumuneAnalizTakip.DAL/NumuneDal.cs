using LaboratuvarNumuneAnalizTakip.Entity;
using MySql.Data.MySqlClient;

namespace LaboratuvarNumuneAnalizTakip.DAL
{
    public class NumuneDal : TemelDal, INumuneDal
    {
        private const string Secim = "SELECT NumuneId, NumuneKodu, TeslimTarihi, Aciklama FROM Numuneler";

        public void Ekle(Numune numune)
        {
            Calistir("INSERT INTO Numuneler (NumuneKodu, TeslimTarihi, Aciklama) VALUES (@kod, @tarih, @aciklama)",
                ("@kod", numune.NumuneKodu),
                ("@tarih", numune.TeslimTarihi.Date),
                ("@aciklama", numune.Aciklama));
        }

        public Numune? KodaGoreGetir(string numuneKodu)
        {
            return Listele(Secim + " WHERE NumuneKodu = @kod", Donustur, ("@kod", numuneKodu)).FirstOrDefault();
        }

        public List<Numune> SonKayitlariGetir(int adet)
        {
            return Listele(Secim + " ORDER BY NumuneId DESC LIMIT @adet", Donustur, ("@adet", adet));
        }

        public int ToplamSayi() => Say("SELECT COUNT(*) FROM Numuneler");

        public bool Guncelle(Numune numune)
        {
            return Calistir(@"UPDATE Numuneler SET NumuneKodu = @kod, TeslimTarihi = @tarih, Aciklama = @aciklama
                              WHERE NumuneId = @id",
                ("@kod", numune.NumuneKodu),
                ("@tarih", numune.TeslimTarihi.Date),
                ("@aciklama", numune.Aciklama),
                ("@id", numune.Id)) == 1;
        }

        // Analizi olan numune silinmez; yabancı anahtar da aynı kuralı veritabanında korur.
        public bool Sil(int numuneId)
        {
            return Calistir(@"DELETE FROM Numuneler WHERE NumuneId = @id
                              AND NOT EXISTS (SELECT 1 FROM Analizler a WHERE a.NumuneId = @id)",
                ("@id", numuneId)) == 1;
        }

        public int AnalizSayisi(int numuneId) =>
            Say("SELECT COUNT(*) FROM Analizler WHERE NumuneId = @id", ("@id", numuneId));

        public DateTime? IlkIslemTarihi(int numuneId) =>
            Listele("SELECT MIN(IslemTarihi) AS Ilk FROM Analizler WHERE NumuneId = @id",
                o => Tarih(o, "Ilk"), ("@id", numuneId)).FirstOrDefault();

        private static Numune Donustur(MySqlDataReader o) => new Numune
        {
            Id = o.GetInt32("NumuneId"),
            NumuneKodu = o.GetString("NumuneKodu"),
            TeslimTarihi = o.GetDateTime("TeslimTarihi"),
            Aciklama = Metin(o, "Aciklama")
        };
    }
}
