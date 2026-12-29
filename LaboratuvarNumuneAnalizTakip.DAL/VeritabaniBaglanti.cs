using System.Data.Common;
using LaboratuvarNumuneAnalizTakip.Entity;
using MySql.Data.MySqlClient;

namespace LaboratuvarNumuneAnalizTakip.DAL
{
    public static class VeritabaniBaglanti
    {
        // Bağlantı bilgileri kodda değil, programın yanındaki baglanti.txt dosyasında tutulur.
        private static string Dosya => Path.Combine(AppContext.BaseDirectory, "baglanti.txt");

        // Dosya yoksa veya sunucu adresi boşsa bağlantı henüz ayarlanmamış demektir.
        public static bool AyarlandiMi()
        {
            if (!File.Exists(Dosya))
                return false;

            try
            {
                var ayar = new DbConnectionStringBuilder { ConnectionString = File.ReadAllText(Dosya).Trim() };
                return ayar.TryGetValue("Server", out object? deger)
                    && deger is string sunucu && sunucu != "" && sunucu != "SUNUCU_ADRESI";
            }
            catch (ArgumentException)
            {
                // Dosya hatalı yazılmışsa demo moduna sessizce geçilmez, bağlanırken hata gösterilir.
                return true;
            }
        }

        public static MySqlConnection Olustur()
        {
            if (!File.Exists(Dosya))
                throw new UygulamaHatasi("baglanti.txt bulunamadı. baglanti.ornek.txt dosyasını örnek alarak oluşturun.");

            try
            {
                var ayar = new MySqlConnectionStringBuilder(File.ReadAllText(Dosya).Trim())
                {
                    CharacterSet = "utf8mb4"
                };
                return new MySqlConnection(ayar.ConnectionString);
            }
            catch (ArgumentException)
            {
                // Asıl hata metni dosyadaki bilgileri içerebileceği için gösterilmez.
                throw new UygulamaHatasi("baglanti.txt dosyasının biçimi hatalı. baglanti.ornek.txt ile karşılaştırın.");
            }
        }
    }
}
