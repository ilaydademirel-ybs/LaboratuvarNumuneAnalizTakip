using LaboratuvarNumuneAnalizTakip.BLL;
using LaboratuvarNumuneAnalizTakip.Entity;

namespace LaboratuvarNumuneAnalizTakip.UI
{
    public partial class FrmAnalizDetay : Form
    {
        private readonly AnalizManager _analizManager = new AnalizManager();
        private readonly int _analizId;
        private readonly Action _geriDon;

        public FrmAnalizDetay(int analizId, Action geriDon)
        {
            InitializeComponent();
            Tema.BaslikCizgisi(pnlBaslik);
            _analizId = analizId;
            _geriDon = geriDon;
        }

        private void FrmAnalizDetay_Load(object? sender, EventArgs e)
        {
            Ortak.Dene(() =>
            {
                Analiz a = _analizManager.Getir(_analizId);

                lblIstek.Text = $"{a.Numune.NumuneKodu} • İstek No: {a.IstekNo}";
                lblAnaliz.Text = a.AnalizTuru.AnalizAdi;
                lblRozet.Text = lblDurum.Text = a.Durum;
                (lblRozet.BackColor, lblRozet.ForeColor) = Ortak.DurumRengi(a.Durum);

                lblKod.Text = a.Numune.NumuneKodu;
                lblTeslim.Text = Ortak.Tarih(a.Numune.TeslimTarihi);
                lblAciklama.Text = Dolu(a.Numune.Aciklama);
                lblTur.Text = a.AnalizTuru.AnalizAdi;
                lblMetot.Text = Dolu(a.AnalizTuru.StandartMetot);
                lblReferans.Text = Dolu(a.AnalizTuru.ReferansAraligi);
                lblIslem.Text = Ortak.Tarih(a.IslemTarihi);
                lblBitis.Text = Ortak.Tarih(a.TamamlanmaTarihi);
                lblSonuc.Text = Dolu(a.Sonuc);
                lblBirim.Text = Dolu(a.SonucBirimi);
            });
        }

        private static string Dolu(string metin) => metin.Length > 0 ? metin : "—";

        private void btnGeri_Click(object? sender, EventArgs e) => _geriDon();

        private void btnIslemdeAc_Click(object? sender, EventArgs e) => ((FrmAnaMenu)ParentForm!).AnalizIslemiAc(_analizId);
    }
}
