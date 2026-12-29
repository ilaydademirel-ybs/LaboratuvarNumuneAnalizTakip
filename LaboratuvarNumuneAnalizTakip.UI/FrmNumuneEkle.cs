using LaboratuvarNumuneAnalizTakip.BLL;
using LaboratuvarNumuneAnalizTakip.Entity;

namespace LaboratuvarNumuneAnalizTakip.UI
{
    public partial class FrmNumuneEkle : Form
    {
        private readonly NumuneManager _numuneManager = new NumuneManager();
        private readonly AnalizManager _analizManager = new AnalizManager();

        // Listeden seçilen kayıt; güncelleme ve silme bunun üzerinde yapılır.
        private Numune? _secili;

        public FrmNumuneEkle()
        {
            InitializeComponent();
            Tema.BaslikCizgisi(pnlBaslik);
            Ortak.TabloHazirla(dgvNumuneler);
            Tema.Cercevele(txtNumuneKodu, dtpTeslim, txtAciklama, cmbAnalizTuru, dgvNumuneler);
        }

        private void FrmNumuneEkle_Load(object? sender, EventArgs e)
        {
            lblTarih.Text = Ortak.Tarih(DateTime.Today);

            Ortak.Dene(() =>
            {
                cmbAnalizTuru.DataSource = _analizManager.TurleriGetir();
                NumuneleriYukle();
            });
        }

        private (string, Control)[] Alanlar => new (string, Control)[]
            { ("Kod", txtNumuneKodu), ("Tarih", dtpTeslim), ("Aciklama", txtAciklama), ("Tur", cmbAnalizTuru) };

        private void NumuneleriYukle()
        {
            dgvNumuneler.Rows.Clear();
            foreach (Numune n in _numuneManager.SonKayitlariGetir())
            {
                int i = dgvNumuneler.Rows.Add(n.NumuneKodu, Ortak.Tarih(n.TeslimTarihi));
                dgvNumuneler.Rows[i].Tag = n;
                dgvNumuneler.Rows[i].Cells[0].ToolTipText = n.Aciklama;
            }
            dgvNumuneler.ClearSelection();
            Sec(null);
        }

        private void Sec(Numune? numune)
        {
            _secili = numune;
            btnNumuneGuncelle.Enabled = btnNumuneSil.Enabled = numune != null;
        }

        private void btnNumuneGuncelle_Click(object? sender, EventArgs e)
        {
            if (_secili == null || !Onay($"{_secili.NumuneKodu} numunesi güncellensin mi?"))
                return;

            Ortak.Dene(() =>
            {
                _numuneManager.Guncelle(new Numune
                {
                    Id = _secili.Id,
                    NumuneKodu = txtNumuneKodu.Text,
                    TeslimTarihi = dtpTeslim.Value,
                    Aciklama = txtAciklama.Text
                });
                NumuneleriYukle();
                FormuTemizle();
                Ortak.Bilgi("Numune güncellendi.");
            }, Alanlar);
        }

        private void btnNumuneSil_Click(object? sender, EventArgs e)
        {
            if (_secili == null || !Onay($"{_secili.NumuneKodu} numunesi silinsin mi? Bu işlem geri alınamaz."))
                return;

            Ortak.Dene(() =>
            {
                _numuneManager.Sil(_secili.Id);
                NumuneleriYukle();
                FormuTemizle();
                Ortak.Bilgi("Numune silindi.");
            });
        }

        private static bool Onay(string soru) =>
            MessageBox.Show(soru, "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question,
                MessageBoxDefaultButton.Button2) == DialogResult.Yes;

        private void btnNumuneKaydet_Click(object? sender, EventArgs e)
        {
            // Kod zaten kayıtlıysa numune ikinci kez eklenmez; seçili tür için analiz isteği önerilir.
            if (cmbAnalizTuru.SelectedItem is AnalizTuru tur && KayitliKodMu())
            {
                string kod = txtNumuneKodu.Text.Trim().ToUpperInvariant();
                if (Onay($"{kod} zaten kayıtlı. Bu numuneye \"{tur.AnalizAdi}\" analiz isteği eklensin mi?"))
                    btnAnalizIstegi_Click(sender, e);
                return;
            }

            Ortak.Dene(() =>
            {
                var numune = new Numune
                {
                    NumuneKodu = txtNumuneKodu.Text,
                    TeslimTarihi = dtpTeslim.Value,
                    Aciklama = txtAciklama.Text
                };
                _numuneManager.Kaydet(numune);
                txtNumuneKodu.Text = numune.NumuneKodu;
                NumuneleriYukle();
                Ortak.Bilgi("Numune kaydedildi. Şimdi analiz isteği oluşturabilirsiniz.");
            }, Alanlar);
        }

        private bool KayitliKodMu()
        {
            bool kayitli = false;
            Ortak.Dene(() => kayitli = _numuneManager.KayitliMi(txtNumuneKodu.Text));
            return kayitli;
        }

        private void btnAnalizIstegi_Click(object? sender, EventArgs e)
        {
            Ortak.Dene(() =>
            {
                _analizManager.IstekOlustur(txtNumuneKodu.Text, cmbAnalizTuru.SelectedItem as AnalizTuru);
                Ortak.Bilgi($"{txtNumuneKodu.Text.Trim().ToUpperInvariant()} için analiz isteği oluşturuldu.");
            }, Alanlar);
        }

        // Listeden bir numune seçilirse, ona yeni analiz isteği eklenebilir.
        private void dgvNumuneler_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || dgvNumuneler.Rows[e.RowIndex].Tag is not Numune n)
                return;

            txtNumuneKodu.Text = n.NumuneKodu;
            dtpTeslim.Value = n.TeslimTarihi;
            txtAciklama.Text = n.Aciklama;
            Sec(n);
        }

        private void btnTemizle_Click(object? sender, EventArgs e) => FormuTemizle();

        private void FormuTemizle()
        {
            foreach (var (_, girdi) in Alanlar)
                AlanHatasi.Temizle(girdi);
            txtNumuneKodu.Clear();
            txtAciklama.Clear();
            dtpTeslim.Value = DateTime.Today;
            if (cmbAnalizTuru.Items.Count > 0)
                cmbAnalizTuru.SelectedIndex = 0;
            dgvNumuneler.ClearSelection();
            Sec(null);
            txtNumuneKodu.Focus();
        }

        private void btnAnalizeGit_Click(object? sender, EventArgs e) => ((FrmAnaMenu)ParentForm!).AnalizIslemiAc();
    }
}
