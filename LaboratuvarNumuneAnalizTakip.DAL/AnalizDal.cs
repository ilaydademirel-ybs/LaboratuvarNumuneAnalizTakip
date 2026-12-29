using LaboratuvarNumuneAnalizTakip.Entity;
using MySql.Data.MySqlClient;

namespace LaboratuvarNumuneAnalizTakip.DAL
{
    public class AnalizDal : TemelDal, IAnalizDal
    {
        private const string Secim = @"
            SELECT a.AnalizId, a.Durum, a.IslemTarihi, a.TamamlanmaTarihi, a.Sonuc, a.SonucBirimi,
                   n.NumuneId, n.NumuneKodu, n.TeslimTarihi, n.Aciklama,
                   t.AnalizTuruId, t.AnalizAdi, t.StandartMetot, t.ReferansAraligi,
                   t.SonucBirimi AS VarsayilanBirim
            FROM Analizler a
            INNER JOIN Numuneler n ON n.NumuneId = a.NumuneId
            INNER JOIN AnalizTurleri t ON t.AnalizTuruId = a.AnalizTuruId";

        public void Ekle(int numuneId, int analizTuruId)
        {
            Calistir("INSERT INTO Analizler (NumuneId, AnalizTuruId) VALUES (@numune, @tur)",
                ("@numune", numuneId), ("@tur", analizTuruId));
        }

        // Boş numune kodu veya boş durum, o filtrenin uygulanmayacağı anlamına gelir.
        public List<Analiz> Listele(string numuneKodu, string durum, int adet)
        {
            return Listele(Secim + @"
                WHERE (@kod = '' OR LOCATE(@kod, n.NumuneKodu) > 0)
                  AND (@durum = '' OR a.Durum = @durum)
                ORDER BY n.TeslimTarihi DESC, a.AnalizId DESC
                LIMIT @adet",
                Donustur, ("@kod", numuneKodu), ("@durum", durum), ("@adet", adet));
        }

        public Analiz? IdyeGoreGetir(int analizId)
        {
            return Listele(Secim + " WHERE a.AnalizId = @id", Donustur, ("@id", analizId)).FirstOrDefault();
        }

        public int DurumSayisi(string durum)
        {
            return Say("SELECT COUNT(*) FROM Analizler WHERE Durum = @durum", ("@durum", durum));
        }

        // WHERE içindeki durum şartı, geçersiz durum geçişini veritabanında da engeller.
        public bool Baslat(int analizId, DateTime islemTarihi)
        {
            return Calistir(@"UPDATE Analizler SET Durum = @yeni, IslemTarihi = @tarih
                              WHERE AnalizId = @id AND Durum = @eski",
                ("@yeni", AnalizDurumu.Islemde), ("@tarih", islemTarihi.Date),
                ("@id", analizId), ("@eski", AnalizDurumu.Bekliyor)) == 1;
        }

        public bool SonucKaydet(int analizId, string sonuc, string birim)
        {
            return Calistir(@"UPDATE Analizler SET Sonuc = @sonuc, SonucBirimi = @birim
                              WHERE AnalizId = @id AND Durum = @durum",
                ("@sonuc", sonuc), ("@birim", birim),
                ("@id", analizId), ("@durum", AnalizDurumu.Islemde)) == 1;
        }

        public bool Tamamla(int analizId, string sonuc, string birim, DateTime tamamlanmaTarihi)
        {
            return Calistir(@"UPDATE Analizler SET Sonuc = @sonuc, SonucBirimi = @birim,
                                     Durum = @yeni, TamamlanmaTarihi = @tarih
                              WHERE AnalizId = @id AND Durum = @eski",
                ("@sonuc", sonuc), ("@birim", birim), ("@yeni", AnalizDurumu.Tamamlandi),
                ("@tarih", tamamlanmaTarihi.Date), ("@id", analizId), ("@eski", AnalizDurumu.Islemde)) == 1;
        }

        private static Analiz Donustur(MySqlDataReader o) => new Analiz
        {
            Id = o.GetInt32("AnalizId"),
            Durum = o.GetString("Durum"),
            IslemTarihi = Tarih(o, "IslemTarihi"),
            TamamlanmaTarihi = Tarih(o, "TamamlanmaTarihi"),
            Sonuc = Metin(o, "Sonuc"),
            SonucBirimi = Metin(o, "SonucBirimi"),
            Numune = new Numune
            {
                Id = o.GetInt32("NumuneId"),
                NumuneKodu = o.GetString("NumuneKodu"),
                TeslimTarihi = o.GetDateTime("TeslimTarihi"),
                Aciklama = Metin(o, "Aciklama")
            },
            AnalizTuru = new AnalizTuru
            {
                Id = o.GetInt32("AnalizTuruId"),
                AnalizAdi = o.GetString("AnalizAdi"),
                StandartMetot = Metin(o, "StandartMetot"),
                ReferansAraligi = Metin(o, "ReferansAraligi"),
                SonucBirimi = Metin(o, "VarsayilanBirim")
            }
        };
    }
}
