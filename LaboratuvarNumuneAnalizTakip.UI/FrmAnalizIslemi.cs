using LaboratuvarNumuneAnalizTakip.BLL;
using LaboratuvarNumuneAnalizTakip.Entity;

namespace LaboratuvarNumuneAnalizTakip.UI
{
    public partial class FrmAnalizIslemi : Form
    {
        private readonly AnalizManager _analizManager = new AnalizManager();
        private int? _seciliId;
        private bool _yukleniyor;

        public FrmAnalizIslemi(int? analizId = null)
        {
            InitializeComponent();
            Tema.BaslikCizgisi(pnlBaslik);
            Ortak.TabloHazirla(dgvAnalizler);
            Tema.Cercevele(dgvAnalizler, dtpIslem, txtSonuc, txtBirim);
            _seciliId = analizId;
        }

        private void FrmAnalizIslemi_Load(object? sender, EventArgs e)
        {
            lblTarih.Text = Ortak.Tarih(DateTime.Today);
            Ortak.Dene(Yenile);
        }

        private void Yenile()
        {
            List<Analiz> liste = _analizManager.Listele();

            _yukleniyor = true;
            dgvAnalizler.Rows.Clear();
            DataGridViewRow? secilecek = null;
            foreach (Analiz a in liste)
            {
                int i = dgvAnalizler.Rows.Add(a.Numune.NumuneKodu, a.AnalizTuru.AnalizAdi, a.Durum,
                    Ortak.Tarih(a.IslemTarihi), a.SonucMetni);
                dgvAnalizler.Rows[i].Tag = a;
                if (a.Id == _seciliId)
                    secilecek = dgvAnalizler.Rows[i];
            }

            dgvAnalizler.ClearSelection();
            if (secilecek != null)
            {
                dgvAnalizler.CurrentCell = secilecek.Cells[0];
                secilecek.Selected = true;
            }
            _yukleniyor = false;

            SecimiGoster(secilecek?.Tag as Analiz);
        }

        private void dgvAnalizler_SelectionChanged(object? sender, EventArgs e)
        {
            if (!_yukleniyor && dgvAnalizler.SelectedRows.Count > 0)
                SecimiGoster(dgvAnalizler.SelectedRows[0].Tag as Analiz);
        }

        // Seçilen analizin durumuna göre alanlar ve butonlar açılıp kapanır.
        private void SecimiGoster(Analiz? a)
        {
            _seciliId = a?.Id;
            foreach (Control girdi in new Control[] { dtpIslem, txtSonuc, txtBirim })
                AlanHatasi.Temizle(girdi);
            lblSecili.Text = a == null
                ? "Tablodan bir analiz seçin."
                : $"Seçili Analiz: {a.Numune.NumuneKodu} — {a.AnalizTuru.AnalizAdi} ({a.Durum})";

            dtpIslem.Value = a?.IslemTarihi ?? DateTime.Today;
            txtSonuc.Text = a?.Sonuc ?? "";
            txtBirim.Text = a == null ? "" : a.Durum == AnalizDurumu.Tamamlandi || a.Sonuc.Length > 0
                ? a.SonucBirimi : a.AnalizTuru.SonucBirimi;

            bool bekliyor = a?.Durum == AnalizDurumu.Bekliyor;
            bool islemde = a?.Durum == AnalizDurumu.Islemde;
            dtpIslem.Enabled = btnAnalizBaslat.Enabled = bekliyor;
            txtSonuc.Enabled = txtBirim.Enabled = islemde;
            btnSonucKaydet.Enabled = btnAnaliziTamamla.Enabled = islemde;
        }

        private void Uygula(Action<int> islem, string mesaj)
        {
            Ortak.Dene(() =>
            {
                if (_seciliId is not int id)
                    throw new UygulamaHatasi("Önce bir analiz seçin.");

                islem(id);
                Yenile();
                Ortak.Bilgi(mesaj);
            }, ("IslemTarihi", dtpIslem), ("Sonuc", txtSonuc), ("Birim", txtBirim));
        }

        private void btnAnalizBaslat_Click(object? sender, EventArgs e) =>
            Uygula(id => _analizManager.Baslat(id, dtpIslem.Value), "Analiz işleme alındı.");

        private void btnSonucKaydet_Click(object? sender, EventArgs e) =>
            Uygula(id => _analizManager.SonucKaydet(id, txtSonuc.Text, txtBirim.Text), "Sonuç kaydedildi.");

        private void btnAnaliziTamamla_Click(object? sender, EventArgs e) =>
            Uygula(id => _analizManager.Tamamla(id, txtSonuc.Text, txtBirim.Text), "Analiz tamamlandı.");

        private void btnSorgula_Click(object? sender, EventArgs e) => ((FrmAnaMenu)ParentForm!).SorgulamaAc();
    }
}
