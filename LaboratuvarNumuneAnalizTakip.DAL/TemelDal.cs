using LaboratuvarNumuneAnalizTakip.Entity;
using MySql.Data.MySqlClient;

namespace LaboratuvarNumuneAnalizTakip.DAL
{
    // Kalıtım: bütün DAL sınıfları ortak veritabanı işlemlerini buradan alır.
    public abstract class TemelDal
    {
        protected int Calistir(string sql, params (string Ad, object? Deger)[] parametreler)
        {
            return Islem(sql, parametreler, komut => komut.ExecuteNonQuery());
        }

        protected int Say(string sql, params (string Ad, object? Deger)[] parametreler)
        {
            return Islem(sql, parametreler, komut => Convert.ToInt32(komut.ExecuteScalar()));
        }

        protected List<T> Listele<T>(string sql, Func<MySqlDataReader, T> donustur,
            params (string Ad, object? Deger)[] parametreler)
        {
            return Islem(sql, parametreler, komut =>
            {
                var liste = new List<T>();
                using MySqlDataReader okuyucu = komut.ExecuteReader();
                while (okuyucu.Read())
                    liste.Add(donustur(okuyucu));
                return liste;
            });
        }

        protected static string Metin(MySqlDataReader okuyucu, string sutun)
        {
            int sira = okuyucu.GetOrdinal(sutun);
            return okuyucu.IsDBNull(sira) ? string.Empty : okuyucu.GetString(sira);
        }

        protected static DateTime? Tarih(MySqlDataReader okuyucu, string sutun)
        {
            int sira = okuyucu.GetOrdinal(sutun);
            return okuyucu.IsDBNull(sira) ? null : okuyucu.GetDateTime(sira);
        }

        private static T Islem<T>(string sql, (string Ad, object? Deger)[] parametreler, Func<MySqlCommand, T> is_)
        {
            try
            {
                using MySqlConnection baglanti = VeritabaniBaglanti.Olustur();
                baglanti.Open();
                using var komut = new MySqlCommand(sql, baglanti);

                foreach (var (ad, deger) in parametreler)
                    komut.Parameters.AddWithValue(ad, deger ?? DBNull.Value);

                return is_(komut);
            }
            catch (MySqlException hata)
            {
                throw new UygulamaHatasi(HataMesaji(hata), hata);
            }
        }

        // Sunucunun hata metni kullanıcı adı ve adres içerebilir; ekrana yalnızca sade bir açıklama yazılır.
        private static string HataMesaji(MySqlException hata)
        {
            int kod = hata.Number;
            // Bazı bağlantı hatalarında asıl hata numarası iç hatada bulunur.
            if (kod == 0 && hata.InnerException is MySqlException icHata)
                kod = icHata.Number;

            return kod switch
            {
                1062 => "Bu kayıt zaten var.",
                1451 => "Bu kayda bağlı analiz olduğu için silinemez.",
                1044 or 1045 => "Veritabanı girişi reddedildi. Kullanıcı adı, parola ve veritabanı adını kontrol edin.",
                1049 => "Veritabanı bulunamadı. baglanti.txt içindeki veritabanı adını kontrol edin.",
                1142 or 1143 => "Kullanıcı hesabınızın bu işlem için yetkisi yok.",
                // Bu iki hatada sunucunun metni yalnızca eksik tablo veya sütun adını içerir.
                1146 or 1054 => "Tablolar eksik veya farklı. database/schema.sql kurulumunu kontrol edin.\nAyrıntı: " + hata.Message,
                1042 => "Sunucuya ulaşılamadı. Sunucu adresini, portu ve okul ağı/VPN bağlantısını kontrol edin.",
                _ => $"Veritabanı işlemi başarısız (hata kodu {kod}). Bağlantı ayarlarını ve ağ bağlantısını kontrol edin."
            };
        }
    }
}
