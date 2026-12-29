using LaboratuvarNumuneAnalizTakip.Entity;

namespace LaboratuvarNumuneAnalizTakip.DAL
{
    // Bağlantı ayarı yapılana kadar kullanılan geçici örnek veriler.
    // Veriler yalnızca bellekte durur, program kapanınca silinir.
    public static class DemoModu
    {
        // baglanti.txt doldurulunca demo modu kendiliğinden kapanır; kod değiştirmek gerekmez.
        public static readonly bool Aktif = !VeritabaniBaglanti.AyarlandiMi();
    }

    internal static class DemoVeri
    {
        public static readonly List<AnalizTuru> Turler = new()
        {
            new AnalizTuru { Id = 1, AnalizAdi = "İçme Suyu Mikrobiyoloji", StandartMetot = "TS EN ISO 9308-1", ReferansAraligi = "E. coli: 0", SonucBirimi = "KOB/100 mL" },
            new AnalizTuru { Id = 2, AnalizAdi = "Ağır Metal Taraması (ICP-MS)", StandartMetot = "EPA 200.8", SonucBirimi = "µg/L" },
            new AnalizTuru { Id = 3, AnalizAdi = "Toprak pH ve İletkenlik", StandartMetot = "TS ISO 10390 / 11265", ReferansAraligi = "pH 6.0 - 7.5" },
            new AnalizTuru { Id = 4, AnalizAdi = "Gıda Nem ve Kül Tayini", SonucBirimi = "%" }
        };

        public static readonly List<Numune> Numuneler = new()
        {
            new Numune { Id = 1, NumuneKodu = "NUM-2026-011", TeslimTarihi = new DateTime(2026, 12, 12), Aciklama = "Buğday Unu Numunesi (Parti B)" },
            new Numune { Id = 2, NumuneKodu = "NUM-2026-013", TeslimTarihi = new DateTime(2026, 12, 13), Aciklama = "Ziraat Deneme Parseli Toprak Örneği" },
            new Numune { Id = 3, NumuneKodu = "NUM-2026-014", TeslimTarihi = new DateTime(2026, 12, 14), Aciklama = "Kampüs İçme Suyu Deposu Örneği" }
        };

        public static readonly List<Analiz> Analizler = new()
        {
            new Analiz { Id = 1, Numune = Numuneler[0], AnalizTuru = Turler[3] },
            new Analiz { Id = 2, Numune = Numuneler[1], AnalizTuru = Turler[2], Durum = AnalizDurumu.Tamamlandi,
                IslemTarihi = new DateTime(2026, 12, 13), TamamlanmaTarihi = new DateTime(2026, 12, 13), Sonuc = "pH 6.84, EC 412 µS/cm" },
            new Analiz { Id = 3, Numune = Numuneler[2], AnalizTuru = Turler[1] },
            new Analiz { Id = 4, Numune = Numuneler[2], AnalizTuru = Turler[0], Durum = AnalizDurumu.Islemde,
                IslemTarihi = new DateTime(2026, 12, 14) }
        };
    }

    // Çok biçimlilik: aynı arayüzleri MySQL yerine bellekteki listelerle uygular.
    public class DemoNumuneDal : INumuneDal
    {
        public void Ekle(Numune numune)
        {
            numune.Id = DemoVeri.Numuneler.Select(n => n.Id).DefaultIfEmpty().Max() + 1;
            DemoVeri.Numuneler.Add(numune);
        }

        public Numune? KodaGoreGetir(string numuneKodu) =>
            DemoVeri.Numuneler.FirstOrDefault(n => n.NumuneKodu.Equals(numuneKodu, StringComparison.OrdinalIgnoreCase));

        public List<Numune> SonKayitlariGetir(int adet) =>
            DemoVeri.Numuneler.OrderByDescending(n => n.Id).Take(adet).ToList();

        public int ToplamSayi() => DemoVeri.Numuneler.Count;

        public bool Guncelle(Numune numune)
        {
            Numune? kayit = DemoVeri.Numuneler.FirstOrDefault(n => n.Id == numune.Id);
            if (kayit == null) return false;
            kayit.NumuneKodu = numune.NumuneKodu;
            kayit.TeslimTarihi = numune.TeslimTarihi;
            kayit.Aciklama = numune.Aciklama;
            return true;
        }

        public bool Sil(int numuneId) =>
            AnalizSayisi(numuneId) == 0 && DemoVeri.Numuneler.RemoveAll(n => n.Id == numuneId) == 1;

        public int AnalizSayisi(int numuneId) => DemoVeri.Analizler.Count(a => a.Numune.Id == numuneId);

        public DateTime? IlkIslemTarihi(int numuneId) =>
            DemoVeri.Analizler.Where(a => a.Numune.Id == numuneId).Min(a => a.IslemTarihi);
    }

    public class DemoAnalizTuruDal : IAnalizTuruDal
    {
        public List<AnalizTuru> AktifleriGetir() => DemoVeri.Turler.ToList();
    }

    public class DemoAnalizDal : IAnalizDal
    {
        public void Ekle(int numuneId, int analizTuruId)
        {
            DemoVeri.Analizler.Add(new Analiz
            {
                Id = DemoVeri.Analizler.Count + 1,
                Numune = DemoVeri.Numuneler.First(n => n.Id == numuneId),
                AnalizTuru = DemoVeri.Turler.First(t => t.Id == analizTuruId)
            });
        }

        public List<Analiz> Listele(string numuneKodu, string durum, int adet) =>
            DemoVeri.Analizler
                .Where(a => a.Numune.NumuneKodu.Contains(numuneKodu, StringComparison.OrdinalIgnoreCase))
                .Where(a => durum == "" || a.Durum == durum)
                .OrderByDescending(a => a.Numune.TeslimTarihi).ThenByDescending(a => a.Id)
                .Take(adet).ToList();

        public Analiz? IdyeGoreGetir(int analizId) => DemoVeri.Analizler.FirstOrDefault(a => a.Id == analizId);

        public int DurumSayisi(string durum) => DemoVeri.Analizler.Count(a => a.Durum == durum);

        public bool Baslat(int analizId, DateTime islemTarihi)
        {
            Analiz? a = IdyeGoreGetir(analizId);
            if (a?.Durum != AnalizDurumu.Bekliyor) return false;
            a.Durum = AnalizDurumu.Islemde;
            a.IslemTarihi = islemTarihi.Date;
            return true;
        }

        public bool SonucKaydet(int analizId, string sonuc, string birim)
        {
            Analiz? a = IdyeGoreGetir(analizId);
            if (a?.Durum != AnalizDurumu.Islemde) return false;
            a.Sonuc = sonuc;
            a.SonucBirimi = birim;
            return true;
        }

        public bool Tamamla(int analizId, string sonuc, string birim, DateTime tamamlanmaTarihi)
        {
            if (!SonucKaydet(analizId, sonuc, birim)) return false;
            Analiz a = IdyeGoreGetir(analizId)!;
            a.Durum = AnalizDurumu.Tamamlandi;
            a.TamamlanmaTarihi = tamamlanmaTarihi.Date;
            return true;
        }
    }
}
