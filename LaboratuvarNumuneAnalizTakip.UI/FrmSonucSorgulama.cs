using LaboratuvarNumuneAnalizTakip.BLL;
using LaboratuvarNumuneAnalizTakip.Entity;

namespace LaboratuvarNumuneAnalizTakip.UI
{
    public partial class FrmSonucSorgulama : Form
    {
        private readonly AnalizManager _analizManager = new AnalizManager();
        private bool _hazir;

        public FrmSonucSorgulama()
        {
            InitializeComponent();
            Tema.BaslikCizgisi(pnlBaslik);
            Ortak.TabloHazirla(dgvAnalizler);
            Tema.Cercevele(dgvAnalizler, txtNumuneKodu, cmbDurum);
            cmbDurum.Items.AddRange(new object[]
                { "Tüm Durumlar", AnalizDurumu.Bekliyor, AnalizDurumu.Islemde, AnalizDurumu.Tamamlandi });
            cmbDurum.SelectedIndex = 0;
        }

        private void FrmSonucSorgulama_Load(object? sender, EventArgs e)
        {
            lblTarih.Text = Ortak.Tarih(DateTime.Today);
            _hazir = true;
            Listele();
        }

        private void Listele()
        {
            if (!_hazir)
                return;

            Ortak.Dene(() =>
            {
                string durum = cmbDurum.SelectedIndex > 0 ? (string)cmbDurum.SelectedItem! : "";
                List<Analiz> liste = _analizManager.Listele(txtNumuneKodu.Text, durum);

                dgvAnalizler.Rows.Clear();
                foreach (Analiz a in liste)
                {
                    string sonuc = a.Sonuc.Length > 0 ? a.SonucMetni
                        : a.Durum == AnalizDurumu.Islemde ? "Bekleniyor" : "Henüz girilmedi";
                    int i = dgvAnalizler.Rows.Add(a.Numune.NumuneKodu, a.AnalizTuru.AnalizAdi, a.Durum,
                        sonuc, Ortak.Tarih(a.TamamlanmaTarihi));
                    dgvAnalizler.Rows[i].Tag = a.Id;
                }
                lblAdet.Text = $"{liste.Count} kayıt listeleniyor";
            });
        }

        private void Filtre_Changed(object? sender, EventArgs e) => Listele();

        private void btnFiltreTemizle_Click(object? sender, EventArgs e)
        {
            _hazir = false;
            txtNumuneKodu.Clear();
            cmbDurum.SelectedIndex = 0;
            _hazir = true;
            Listele();
        }

        private void dgvAnalizler_CellContentClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvAnalizler.Columns[e.ColumnIndex] == colDetay)
            {
                var ana = (FrmAnaMenu)ParentForm!;
                ana.DetayAc((int)dgvAnalizler.Rows[e.RowIndex].Tag!, ana.SorgulamaAc);
            }
        }
    }
}
