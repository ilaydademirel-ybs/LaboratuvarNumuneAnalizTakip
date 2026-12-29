namespace LaboratuvarNumuneAnalizTakip.Entity
{
    // Kullanıcıya doğrudan gösterilebilecek, anlaşılır hata mesajları için.
    public class UygulamaHatasi : Exception
    {
        // Hata bir form alanıyla ilgiliyse alanın adı; ekranda o alanın altında gösterilir.
        public string Alan { get; init; } = "";

        public UygulamaHatasi(string mesaj) : base(mesaj) { }
        public UygulamaHatasi(string mesaj, Exception icHata) : base(mesaj, icHata) { }
    }
}
