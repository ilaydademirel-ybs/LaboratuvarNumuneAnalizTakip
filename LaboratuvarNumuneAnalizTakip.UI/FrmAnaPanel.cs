using LaboratuvarNumuneAnalizTakip.BLL;
using LaboratuvarNumuneAnalizTakip.Entity;

namespace LaboratuvarNumuneAnalizTakip.UI
{
    public partial class FrmAnaPanel : Form
    {
        private readonly AnalizManager _analizManager = new AnalizManager();

        public FrmAnaPanel()
        {
            InitializeComponent();
            Tema.BaslikCizgisi(pnlBaslik);
            Ortak.TabloHazirla(dgvAnalizler);
            Tema.Cercevele(dgvAnalizler);
        }

        private FrmAnaMenu Ana => (FrmAnaMenu)ParentForm!;

        private void FrmAnaPanel_Load(object? sender, EventArgs e)
        {
            lblTarih.Text = Ortak.Tarih(DateTime.Today);

            Ortak.Dene(() =>
            {
                Istatistik sayilar = _analizManager.IstatistikGetir();
                lblToplam.Text = sayilar.ToplamNumune.ToString();
                lblBekleyen.Text = sayilar.Bekleyen.ToString();
                lblIslemde.Text = sayilar.Islemde.ToString();
                lblTamamlanan.Text = sayilar.Tamamlanan.ToString();

                dgvAnalizler.Rows.Clear();
                foreach (Analiz a in _analizManager.Listele(adet: 10))
                {
                    int i = dgvAnalizler.Rows.Add(a.Numune.NumuneKodu, a.Numune.Aciklama, a.AnalizTuru.AnalizAdi,
                        Ortak.Tarih(a.Numune.TeslimTarihi), a.Durum);
                    dgvAnalizler.Rows[i].Tag = a.Id;
                }
            });
        }

        private void dgvAnalizler_CellContentClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvAnalizler.Columns[e.ColumnIndex] == colDetay)
            {
                FrmAnaMenu ana = Ana;
                ana.DetayAc((int)dgvAnalizler.Rows[e.RowIndex].Tag!, ana.AnaPanelAc);
            }
        }

        private void btnYeniNumune_Click(object? sender, EventArgs e) => Ana.NumuneKabulAc();
        private void btnTumunuSorgula_Click(object? sender, EventArgs e) => Ana.SorgulamaAc();
    }
}
