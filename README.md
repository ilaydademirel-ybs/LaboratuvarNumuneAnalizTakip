# Laboratuvar Numune ve Analiz Sonucu Takip Sistemi

Laboratuvara gelen numunelerin kaydedilmesi, analiz isteklerinin yönetilmesi ve sonuçların sorgulanması için C# Windows Forms uygulaması (NYP dönem projesi).

## Teknolojiler
C#, .NET 10, Windows Forms, MySQL, MySql.Data 26.10.0 (NuGet; Visual Studio ilk derlemede indirir)

## Proje yapısı
| Proje | Görevi | Başvurduğu |
|---|---|---|
| Entity | Model sınıfları | - |
| DAL | Bağlantı ve SQL sorguları | Entity |
| BLL | Doğrulama ve iş kuralları | DAL, Entity |
| UI | Formlar (SQL içermez) | BLL, Entity |

## Veritabanı kurulumu
1. MySQL Workbench ile okul veritabanına bağlanın ve sol taraftan veritabanınızı çift tıklayarak seçin.
2. `database/kontrol.sql` dosyasını çalıştırıp sürümü, yetkileri ve mevcut tabloları kontrol edin.
3. `Numuneler`, `Analizler` veya `AnalizTurleri` adlı tablolar zaten varsa devam etmeden önce yapılarını kontrol edin: `schema.sql` var olan tabloyu değiştirmez.
4. `database/schema.sql`, ardından `database/seed.sql` dosyasını çalıştırın. İkisi de tekrar çalıştırılabilir; veri silmez.

`eski_tablolari_yedekle.sql` yalnızca kendi eski deneme tablolarınız varsa kullanılır; tabloları silmez, adlarını değiştirir.

İlişkiler: `Numuneler` 1 - N `Analizler` N - 1 `AnalizTurleri`. `NumuneKodu` benzersizdir.

## Giriş ekranı
Kurulum: `database/kullanicilar.sql` dosyasını çalıştırın (`schema.sql` de aynı tabloyu içerir). İlk açılışta kullanıcı adı ve parola (en az 8 karakter) belirlenir. Parola saklanmaz; tuzlanmış PBKDF2-SHA256 özeti saklanır.

Test: yanlış parola → "Kullanıcı adı veya parola hatalı."; doğru parola → Ana Panel.

## Gerekli yetkiler
- Uygulama çalışırken: `SELECT`, `INSERT`, `UPDATE`, `DELETE` (yalnızca analizi olmayan numuneyi silmek için)
- Yalnızca kurulumda: `CREATE`, `INDEX`, `REFERENCES`

## Bağlantı ayarı
`LaboratuvarNumuneAnalizTakip.UI/baglanti.ornek.txt` dosyasını aynı klasöre `baglanti.txt` adıyla kopyalayıp değerleri doldurun. Örnek dosyadaki alanlar bilerek boştur; gerçek bağlantı bilgisi içermez.

`baglanti.txt` `.gitignore` içindedir ve depoya eklenmez. Parolayı hata mesajlarında, ekran görüntülerinde ve paylaşımlarda göstermeyin.

## Demo modu
`baglanti.txt` yoksa veya `Server=` boşsa program veritabanına bağlanmaz, bellekteki örnek verilerle çalışır ve pencere başlığında **DEMO** yazar. Bu modda veriler program kapanınca silinir. Dosya doldurulunca MySQL kullanılır.

## Çalıştırma
`LaboratuvarNumuneAnalizTakip.slnx` dosyasını açın, UI projesini başlangıç projesi yapın, `F5`.

## NYP kavramları
| Kavram | Nerede |
|---|---|
| Soyutlama | `TemelVarlik`, `TemelDal` (abstract) |
| Kalıtım | `Numune : TemelVarlik`, `AnalizDal : TemelDal`, formlar `: Form` |
| Çok biçimlilik | `AnalizTuru.ToString()` override; Manager sınıfları DAL'a arayüz üzerinden erişir |
| Arayüz | `INumuneDal`, `IAnalizDal`, `IAnalizTuruDal` |
| Kapsülleme | Property'ler, `private readonly` alanlar |
| Constructor | Manager sınıflarına DAL nesnesi verilmesi, `FrmAnalizDetay(analizId, geriDon)` |
| Kompozisyon | `Analiz` içinde `Numune` ve `AnalizTuru` |

Her veri değişikliği tek bir SQL komutudur ve kendiliğinden bütün olarak uygulanır; bu yüzden ayrıca transaction kullanılmadı.

## Test senaryoları
Başlangıç: `schema.sql` ve `seed.sql` çalıştırılmış olmalı.

| No | İşlem | Beklenen |
|---|---|---|
| 1 | `NUM-2026-015` numunesini kaydet | "Numune kaydedildi" |
| 2 | Aynı kodu tekrar kaydet | "zaten kayıtlı" uyarısı |
| 3 | 015 için analiz isteği oluştur | İstek oluşur |
| 4 | 015 için | 4 | 015 için farklı türde ikinci istek oluştur | İkinci istek oluşur | oluştur | İkinci istek oluşur |
| 5 | Analiz İşlemi ekranını aç | İstekler "Bekliyor" görünür |
| 6 | Birini seçip Analizi Başlat | "İşlemde", işlem tarihi dolu |
| 7 | Sonuç boşken Analizi Tamamla | Uyarı, durum değişmez |
| 8 | Sonuç ve birim yazıp Sonucu Kaydet | Sonuç listede görünür |
| 9 | Analizi Tamamla | "Tamamlandı", butonlar kapanır |
| 10 | Sorgulamada `015` ara | 015 kayıtları listelenir |
| 11 | Durum: Tamamlandı | Yalnız tamamlananlar |
| 12 | `015` araması + Bekliyor | İki koşula uyanlar |
| 13 | Detay'a bas | Doğru kaydın bilgileri |
| 14 | Programı kapatıp aç | Veriler korunur |
| 15 | `baglanti.txt` içinde sunucu adresini bozup aç | Anlaşılır hata mesajı (sonra geri düzelt) |
| 16 | Listeden numune seçip açıklamayı değiştir, Güncelle | "Numune güncellendi" |
| 17 | Bir numunenin kodunu başka numunenin koduyla güncelle | Uyarı, kayıt değişmez |
| 18 | Analizi olmayan yeni numuneyi sil | Onaydan sonra silinir |
| 19 | Analizi olan numuneyi sil | "silinemez" uyarısı, kayıt kalır |

## Bilinen eksikler ve geliştirme önerileri
- Tek kullanıcı hesabı var; rol/yetki, parola değiştirme ve çıkış butonu yok.
- Giriş kontrolü uygulama düzeyindedir; veritabanı bağlantı bilgisine sahip biri tablolara doğrudan erişebilir.
- Analiz isteği silme ekranı yok; analizi olan numune bilerek silinemez.
- Analiz türleri uygulamadan yönetilemiyor.
- Ana panelde son 10, sorgulamada en fazla 500 kayıt gösteriliyor.
