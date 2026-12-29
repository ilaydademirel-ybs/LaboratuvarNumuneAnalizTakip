using LaboratuvarNumuneAnalizTakip.BLL;
using LaboratuvarNumuneAnalizTakip.Entity;

namespace LaboratuvarNumuneAnalizTakip.UI
{
    public partial class FrmAnaMenu : Form
    {
        public FrmAnaMenu()
        {
            InitializeComponent();
            btnAnaPanel.Simge = "\uE80F";
            btnNumuneKabul.Simge = "\uE710";
            btnAnalizIslemi.Simge = "\uE9D9";
            btnSorgulama.Simge = "\uE721";
        }

        private void FrmAnaMenu_Load(object? sender, EventArgs e)
        {
            if (Uygulama.DemoModu)
                Text += " (DEMO - veriler kaydedilmez)";
            AnaPanelAc();
        }

        public void AnaPanelAc() => Goster(new FrmAnaPanel(), btnAnaPanel);
        public void NumuneKabulAc() => Goster(new FrmNumuneEkle(), btnNumuneKabul);
        public void AnalizIslemiAc(int? analizId = null) => Goster(new FrmAnalizIslemi(analizId), btnAnalizIslemi);
        public void SorgulamaAc() => Goster(new FrmSonucSorgulama(), btnSorgulama);
        public void DetayAc(int analizId, Action geriDon) => Goster(new FrmAnalizDetay(analizId, geriDon), null);

        // Seçilen formu sağdaki alanda açar, önceki formu bellekten siler.
        private void Goster(Form form, Button? menuButonu)
        {
            foreach (Button buton in new[] { btnAnaPanel, btnNumuneKabul, btnAnalizIslemi, btnSorgulama })
                buton.BackColor = buton == menuButonu ? Tema.Mavi : pnlMenu.BackColor;

            List<Control> eskiler = pnlIcerik.Controls.Cast<Control>().ToList();

            form.TopLevel = false;
            form.FormBorderStyle = FormBorderStyle.None;
            form.Dock = DockStyle.Fill;
            pnlIcerik.Controls.Add(form);
            form.Show();
            form.BringToFront();

            foreach (Control eski in eskiler)
            {
                pnlIcerik.Controls.Remove(eski);
                // Tıklama olayı bitmeden form silinmesin diye silme işlemi sıraya alınır.
                BeginInvoke(eski.Dispose);
            }
        }

        private void btnAnaPanel_Click(object? sender, EventArgs e) => AnaPanelAc();
        private void btnNumuneKabul_Click(object? sender, EventArgs e) => NumuneKabulAc();
        private void btnAnalizIslemi_Click(object? sender, EventArgs e) => AnalizIslemiAc();
        private void btnSorgulama_Click(object? sender, EventArgs e) => SorgulamaAc();
    }
}
