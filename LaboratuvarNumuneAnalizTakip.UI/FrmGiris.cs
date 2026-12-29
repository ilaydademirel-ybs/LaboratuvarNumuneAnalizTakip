using LaboratuvarNumuneAnalizTakip.BLL;
using LaboratuvarNumuneAnalizTakip.Entity;

namespace LaboratuvarNumuneAnalizTakip.UI
{
    public partial class FrmGiris : Form
    {
        private readonly KullaniciManager _kullaniciManager = new KullaniciManager();
        private bool _hazir;      // hesap kontrolü yapılabildi mi
        private bool _ilkKurulum; // henüz hiç kullanıcı yok

        public FrmGiris()
        {
            InitializeComponent();
            Tema.Cercevele(txtKullanici, txtParola, txtTekrar);
        }

        private void FrmGiris_Shown(object? sender, EventArgs e)
        {
            if (Uygulama.DemoModu)
                Text += " (DEMO - veriler kaydedilmez)";
            Dene(HesapKontrolEt);
            txtKullanici.Focus();
        }

        // Hiç hesap yoksa form "ilk kullanıcıyı oluştur" görünümüne geçer.
        private void HesapKontrolEt()
        {
            _ilkKurulum = !_kullaniciManager.HesapVarMi();
            _hazir = true;
            if (_ilkKurulum)
            {
                lblBaslik.Text = "İlk Hesabı Oluştur";
                lblAlt.Text = "Sistemde kullanıcı yok. Kendi hesabınızı belirleyin.";
                btnGiris.Text = "Hesap Oluştur";
            }
            else
            {
                TekrarAlaniniGizle();
            }
        }

        private void TekrarAlaniniGizle()
        {
            Control kutu = txtTekrar.Parent!;
            if (!kutu.Visible)
                return;

            int fark = kutu.Top - txtParola.Parent!.Top;
            lblTekrar.Visible = kutu.Visible = false;
            foreach (Control kontrol in new Control[] { chkGoster, lblMesaj, btnGiris })
                kontrol.Top -= fark;

            // Kart kısalır ve dikeyde ortalanır.
            pnlKart.Height -= fark;
            pnlKart.Top += fark / 2;
        }

        private void btnGiris_Click(object? sender, EventArgs e)
        {
            Dene(() =>
            {
                if (!_hazir)
                {
                    HesapKontrolEt();
                    return;
                }

                if (_ilkKurulum)
                {
                    _kullaniciManager.IlkHesabiOlustur(txtKullanici.Text, txtParola.Text, txtTekrar.Text);
                    _ilkKurulum = false;
                    lblBaslik.Text = "Sisteme Giriş";
                    lblAlt.Text = "Devam etmek için kullanıcı bilgilerinizi girin.";
                    btnGiris.Text = "Giriş Yap";
                    txtParola.Clear();
                    TekrarAlaniniGizle();
                    Mesaj("Hesap oluşturuldu. Şimdi giriş yapın.", Color.FromArgb(16, 185, 129));
                    txtParola.Focus();
                    return;
                }

                _kullaniciManager.GirisYap(txtKullanici.Text, txtParola.Text);
                DialogResult = DialogResult.OK;
            });
        }

        private void chkGoster_CheckedChanged(object? sender, EventArgs e)
        {
            txtParola.UseSystemPasswordChar = txtTekrar.UseSystemPasswordChar = !chkGoster.Checked;
        }

        private void Dene(Action islem)
        {
            lblMesaj.Text = "";
            foreach (Control girdi in new Control[] { txtKullanici, txtParola, txtTekrar })
                AlanHatasi.Temizle(girdi);
            Cursor = Cursors.WaitCursor;
            try
            {
                islem();
            }
            catch (UygulamaHatasi hata)
            {
                TextBox? girdi = hata.Alan switch
                {
                    "KullaniciAdi" => txtKullanici,
                    "Parola" => txtParola,
                    "Tekrar" => txtTekrar,
                    _ => null
                };
                if (girdi != null)
                    AlanHatasi.Goster(girdi, hata.Message);
                else
                    Mesaj(hata.Message, Tema.KoyuKirmizi);
            }
            catch (Exception hata)
            {
                Mesaj("Beklenmeyen bir hata oluştu: " + hata.Message, Tema.KoyuKirmizi);
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }

        private void Mesaj(string metin, Color renk)
        {
            lblMesaj.ForeColor = renk;
            lblMesaj.Text = metin;
        }
    }
}
