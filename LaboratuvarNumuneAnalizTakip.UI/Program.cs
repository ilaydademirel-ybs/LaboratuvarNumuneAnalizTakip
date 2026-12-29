namespace LaboratuvarNumuneAnalizTakip.UI
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            // Ana pencere yalnızca giriş başarılı olursa açılır.
            using (var giris = new FrmGiris())
            {
                if (giris.ShowDialog() != DialogResult.OK)
                    return;
            }
            Application.Run(new FrmAnaMenu());
        }
    }
}
