using LaboratuvarNumuneAnalizTakip.DAL;

namespace LaboratuvarNumuneAnalizTakip.BLL
{
    public static class Uygulama
    {
        public static bool DemoModu => DAL.DemoModu.Aktif;
    }
}
