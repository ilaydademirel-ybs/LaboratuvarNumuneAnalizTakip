namespace LaboratuvarNumuneAnalizTakip.UI
{
    partial class FrmAnalizDetay
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            pnlBaslik = new Panel();
            lblBaslik = new Label();
            btnIslemdeAc = new YuvarlakButon();
            btnGeri = new YuvarlakButon();
            pnlUst = new YuvarlakPanel();
            lblIstek = new Label();
            lblAnaliz = new Label();
            lblRozet = new YuvarlakEtiket();
            pnlNumune = new YuvarlakPanel();
            pnlNumuneBaslik = new Label();
            lblKodAd = new Label();
            lblKod = new Label();
            lblTeslimAd = new Label();
            lblTeslim = new Label();
            lblAciklamaAd = new Label();
            lblAciklama = new Label();
            pnlTur = new YuvarlakPanel();
            pnlTurBaslik = new Label();
            lblTurAd = new Label();
            lblTur = new Label();
            lblMetotAd = new Label();
            lblMetot = new Label();
            lblReferansAd = new Label();
            lblReferans = new Label();
            pnlSonuc = new YuvarlakPanel();
            pnlSonucBaslik = new Label();
            lblDurumAd = new Label();
            lblDurum = new Label();
            lblIslemAd = new Label();
            lblIslem = new Label();
            lblBitisAd = new Label();
            lblBitis = new Label();
            lblBirimAd = new Label();
            lblBirim = new Label();
            lblSonucAd = new Label();
            lblSonuc = new Label();
            SuspendLayout();

            pnlBaslik.Dock = DockStyle.Top;
            pnlBaslik.Location = new Point(0, 0);
            pnlBaslik.Name = "pnlBaslik";
            pnlBaslik.Size = new Size(970, 64);
            pnlBaslik.BackColor = Color.FromArgb(255, 255, 255);
            pnlBaslik.Controls.Add(lblBaslik);
            pnlBaslik.Controls.Add(btnIslemdeAc);
            pnlBaslik.Controls.Add(btnGeri);

            lblBaslik.Location = new Point(136, 16);
            lblBaslik.Name = "lblBaslik";
            lblBaslik.Size = new Size(400, 30);
            lblBaslik.Text = "Analiz Detayı";
            lblBaslik.ForeColor = Color.FromArgb(15, 23, 42);
            lblBaslik.Font = new Font("Segoe UI", 15F, FontStyle.Bold);

            btnIslemdeAc.FlatStyle = FlatStyle.Flat;
            btnIslemdeAc.Cursor = Cursors.Hand;
            btnIslemdeAc.UseVisualStyleBackColor = false;
            btnIslemdeAc.FlatAppearance.BorderSize = 0;
            btnIslemdeAc.Location = new Point(756, 16);
            btnIslemdeAc.Name = "btnIslemdeAc";
            btnIslemdeAc.Size = new Size(190, 32);
            btnIslemdeAc.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnIslemdeAc.Text = "Analiz İşleminde Aç";
            btnIslemdeAc.ForeColor = Color.FromArgb(255, 255, 255);
            btnIslemdeAc.BackColor = Color.FromArgb(15, 61, 138);
            btnIslemdeAc.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnIslemdeAc.Click += btnIslemdeAc_Click;

            btnGeri.FlatStyle = FlatStyle.Flat;
            btnGeri.Cursor = Cursors.Hand;
            btnGeri.UseVisualStyleBackColor = false;
            btnGeri.FlatAppearance.BorderColor = Color.FromArgb(226, 232, 240);
            btnGeri.Location = new Point(24, 16);
            btnGeri.Name = "btnGeri";
            btnGeri.Size = new Size(100, 32);
            btnGeri.Text = "Geri Dön";
            btnGeri.ForeColor = Color.FromArgb(15, 23, 42);
            btnGeri.BackColor = Color.FromArgb(255, 255, 255);
            btnGeri.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnGeri.Click += btnGeri_Click;

            pnlUst.Location = new Point(24, 80);
            pnlUst.Name = "pnlUst";
            pnlUst.Size = new Size(922, 80);
            pnlUst.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlUst.BackColor = Color.FromArgb(255, 255, 255);
            pnlUst.Controls.Add(lblIstek);
            pnlUst.Controls.Add(lblAnaliz);
            pnlUst.Controls.Add(lblRozet);

            lblIstek.Location = new Point(18, 12);
            lblIstek.Name = "lblIstek";
            lblIstek.Size = new Size(500, 20);
            lblIstek.Text = "";
            lblIstek.ForeColor = Color.FromArgb(100, 116, 139);
            lblIstek.Font = new Font("Segoe UI", 9F);

            lblAnaliz.Location = new Point(18, 36);
            lblAnaliz.Name = "lblAnaliz";
            lblAnaliz.Size = new Size(700, 30);
            lblAnaliz.Text = "";
            lblAnaliz.ForeColor = Color.FromArgb(15, 23, 42);
            lblAnaliz.Font = new Font("Segoe UI", 14F, FontStyle.Bold);

            lblRozet.TextAlign = ContentAlignment.MiddleCenter;
            lblRozet.Location = new Point(780, 24);
            lblRozet.Name = "lblRozet";
            lblRozet.Size = new Size(120, 28);
            lblRozet.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblRozet.Text = "";
            lblRozet.Font = new Font("Segoe UI", 9F, FontStyle.Bold);

            pnlNumune.Location = new Point(24, 176);
            pnlNumune.Name = "pnlNumune";
            pnlNumune.Size = new Size(453, 180);
            pnlNumune.BackColor = Color.FromArgb(255, 255, 255);
            pnlNumune.Controls.Add(pnlNumuneBaslik);
            pnlNumune.Controls.Add(lblKodAd);
            pnlNumune.Controls.Add(lblKod);
            pnlNumune.Controls.Add(lblTeslimAd);
            pnlNumune.Controls.Add(lblTeslim);
            pnlNumune.Controls.Add(lblAciklamaAd);
            pnlNumune.Controls.Add(lblAciklama);

            pnlNumuneBaslik.Location = new Point(18, 14);
            pnlNumuneBaslik.Name = "pnlNumuneBaslik";
            pnlNumuneBaslik.Size = new Size(413, 24);
            pnlNumuneBaslik.Text = "Numune Bilgileri";
            pnlNumuneBaslik.ForeColor = Color.FromArgb(15, 23, 42);
            pnlNumuneBaslik.Font = new Font("Segoe UI", 11F, FontStyle.Bold);

            lblKodAd.Location = new Point(18, 52);
            lblKodAd.Name = "lblKodAd";
            lblKodAd.Size = new Size(200, 18);
            lblKodAd.Text = "Numune Kodu";
            lblKodAd.ForeColor = Color.FromArgb(100, 116, 139);
            lblKodAd.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);

            lblKod.Location = new Point(18, 72);
            lblKod.Name = "lblKod";
            lblKod.Size = new Size(200, 22);
            lblKod.Text = "—";
            lblKod.Font = new Font("Segoe UI", 10F);

            lblTeslimAd.Location = new Point(240, 52);
            lblTeslimAd.Name = "lblTeslimAd";
            lblTeslimAd.Size = new Size(180, 18);
            lblTeslimAd.Text = "Teslim Tarihi";
            lblTeslimAd.ForeColor = Color.FromArgb(100, 116, 139);
            lblTeslimAd.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);

            lblTeslim.Location = new Point(240, 72);
            lblTeslim.Name = "lblTeslim";
            lblTeslim.Size = new Size(180, 22);
            lblTeslim.Text = "—";
            lblTeslim.Font = new Font("Segoe UI", 10F);

            lblAciklamaAd.Location = new Point(18, 108);
            lblAciklamaAd.Name = "lblAciklamaAd";
            lblAciklamaAd.Size = new Size(415, 18);
            lblAciklamaAd.Text = "Açıklama";
            lblAciklamaAd.ForeColor = Color.FromArgb(100, 116, 139);
            lblAciklamaAd.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);

            lblAciklama.Location = new Point(18, 128);
            lblAciklama.Name = "lblAciklama";
            lblAciklama.Size = new Size(415, 40);
            lblAciklama.Text = "—";
            lblAciklama.Font = new Font("Segoe UI", 10F);

            pnlTur.Location = new Point(493, 176);
            pnlTur.Name = "pnlTur";
            pnlTur.Size = new Size(453, 180);
            pnlTur.BackColor = Color.FromArgb(255, 255, 255);
            pnlTur.Controls.Add(pnlTurBaslik);
            pnlTur.Controls.Add(lblTurAd);
            pnlTur.Controls.Add(lblTur);
            pnlTur.Controls.Add(lblMetotAd);
            pnlTur.Controls.Add(lblMetot);
            pnlTur.Controls.Add(lblReferansAd);
            pnlTur.Controls.Add(lblReferans);

            pnlTurBaslik.Location = new Point(18, 14);
            pnlTurBaslik.Name = "pnlTurBaslik";
            pnlTurBaslik.Size = new Size(413, 24);
            pnlTurBaslik.Text = "Analiz Türü Bilgileri";
            pnlTurBaslik.ForeColor = Color.FromArgb(15, 23, 42);
            pnlTurBaslik.Font = new Font("Segoe UI", 11F, FontStyle.Bold);

            lblTurAd.Location = new Point(18, 52);
            lblTurAd.Name = "lblTurAd";
            lblTurAd.Size = new Size(200, 18);
            lblTurAd.Text = "Analiz Türü";
            lblTurAd.ForeColor = Color.FromArgb(100, 116, 139);
            lblTurAd.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);

            lblTur.Location = new Point(18, 72);
            lblTur.Name = "lblTur";
            lblTur.Size = new Size(200, 40);
            lblTur.Text = "—";
            lblTur.Font = new Font("Segoe UI", 10F);

            lblMetotAd.Location = new Point(240, 52);
            lblMetotAd.Name = "lblMetotAd";
            lblMetotAd.Size = new Size(195, 18);
            lblMetotAd.Text = "Standart Metot";
            lblMetotAd.ForeColor = Color.FromArgb(100, 116, 139);
            lblMetotAd.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);

            lblMetot.Location = new Point(240, 72);
            lblMetot.Name = "lblMetot";
            lblMetot.Size = new Size(195, 40);
            lblMetot.Text = "—";
            lblMetot.Font = new Font("Segoe UI", 10F);

            lblReferansAd.Location = new Point(18, 108);
            lblReferansAd.Name = "lblReferansAd";
            lblReferansAd.Size = new Size(415, 18);
            lblReferansAd.Text = "Referans Değer Aralığı";
            lblReferansAd.ForeColor = Color.FromArgb(100, 116, 139);
            lblReferansAd.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);

            lblReferans.Location = new Point(18, 128);
            lblReferans.Name = "lblReferans";
            lblReferans.Size = new Size(415, 40);
            lblReferans.Text = "—";
            lblReferans.Font = new Font("Segoe UI", 10F);

            pnlSonuc.Location = new Point(24, 372);
            pnlSonuc.Name = "pnlSonuc";
            pnlSonuc.Size = new Size(922, 220);
            pnlSonuc.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlSonuc.BackColor = Color.FromArgb(255, 255, 255);
            pnlSonuc.Controls.Add(pnlSonucBaslik);
            pnlSonuc.Controls.Add(lblDurumAd);
            pnlSonuc.Controls.Add(lblDurum);
            pnlSonuc.Controls.Add(lblIslemAd);
            pnlSonuc.Controls.Add(lblIslem);
            pnlSonuc.Controls.Add(lblBitisAd);
            pnlSonuc.Controls.Add(lblBitis);
            pnlSonuc.Controls.Add(lblBirimAd);
            pnlSonuc.Controls.Add(lblBirim);
            pnlSonuc.Controls.Add(lblSonucAd);
            pnlSonuc.Controls.Add(lblSonuc);

            pnlSonucBaslik.Location = new Point(18, 14);
            pnlSonucBaslik.Name = "pnlSonucBaslik";
            pnlSonucBaslik.Size = new Size(882, 24);
            pnlSonucBaslik.Text = "Analiz Sonucu ve İşlem Tarihçesi";
            pnlSonucBaslik.ForeColor = Color.FromArgb(15, 23, 42);
            pnlSonucBaslik.Font = new Font("Segoe UI", 11F, FontStyle.Bold);

            lblDurumAd.Location = new Point(18, 52);
            lblDurumAd.Name = "lblDurumAd";
            lblDurumAd.Size = new Size(200, 18);
            lblDurumAd.Text = "Mevcut Durum";
            lblDurumAd.ForeColor = Color.FromArgb(100, 116, 139);
            lblDurumAd.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);

            lblDurum.Location = new Point(18, 72);
            lblDurum.Name = "lblDurum";
            lblDurum.Size = new Size(200, 22);
            lblDurum.Text = "—";
            lblDurum.Font = new Font("Segoe UI", 10F);

            lblIslemAd.Location = new Point(240, 52);
            lblIslemAd.Name = "lblIslemAd";
            lblIslemAd.Size = new Size(180, 18);
            lblIslemAd.Text = "İşlem Tarihi";
            lblIslemAd.ForeColor = Color.FromArgb(100, 116, 139);
            lblIslemAd.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);

            lblIslem.Location = new Point(240, 72);
            lblIslem.Name = "lblIslem";
            lblIslem.Size = new Size(180, 22);
            lblIslem.Text = "—";
            lblIslem.Font = new Font("Segoe UI", 10F);

            lblBitisAd.Location = new Point(450, 52);
            lblBitisAd.Name = "lblBitisAd";
            lblBitisAd.Size = new Size(200, 18);
            lblBitisAd.Text = "Tamamlanma Tarihi";
            lblBitisAd.ForeColor = Color.FromArgb(100, 116, 139);
            lblBitisAd.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);

            lblBitis.Location = new Point(450, 72);
            lblBitis.Name = "lblBitis";
            lblBitis.Size = new Size(200, 22);
            lblBitis.Text = "—";
            lblBitis.Font = new Font("Segoe UI", 10F);

            lblBirimAd.Location = new Point(680, 52);
            lblBirimAd.Name = "lblBirimAd";
            lblBirimAd.Size = new Size(180, 18);
            lblBirimAd.Text = "Sonuç Birimi";
            lblBirimAd.ForeColor = Color.FromArgb(100, 116, 139);
            lblBirimAd.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);

            lblBirim.Location = new Point(680, 72);
            lblBirim.Name = "lblBirim";
            lblBirim.Size = new Size(180, 22);
            lblBirim.Text = "—";
            lblBirim.Font = new Font("Segoe UI", 10F);

            lblSonucAd.Location = new Point(18, 120);
            lblSonucAd.Name = "lblSonucAd";
            lblSonucAd.Size = new Size(880, 18);
            lblSonucAd.Text = "Kaydedilen Analiz Sonucu";
            lblSonucAd.ForeColor = Color.FromArgb(100, 116, 139);
            lblSonucAd.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);

            lblSonuc.Location = new Point(18, 140);
            lblSonuc.Name = "lblSonuc";
            lblSonuc.Size = new Size(880, 70);
            lblSonuc.Text = "—";
            lblSonuc.Font = new Font("Segoe UI", 10F);

            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            ClientSize = new Size(970, 680);
            BackColor = Color.FromArgb(243, 244, 246);
            Font = new Font("Segoe UI", 9F);
            AutoScroll = true;
            Controls.Add(pnlBaslik);
            Controls.Add(pnlUst);
            Controls.Add(pnlNumune);
            Controls.Add(pnlTur);
            Controls.Add(pnlSonuc);
            Name = "FrmAnalizDetay";
            Text = "Analiz Detayı";
            Load += FrmAnalizDetay_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel pnlBaslik;
        private Label lblBaslik;
        private YuvarlakButon btnIslemdeAc;
        private YuvarlakButon btnGeri;
        private YuvarlakPanel pnlUst;
        private Label lblIstek;
        private Label lblAnaliz;
        private YuvarlakEtiket lblRozet;
        private YuvarlakPanel pnlNumune;
        private Label pnlNumuneBaslik;
        private Label lblKodAd;
        private Label lblKod;
        private Label lblTeslimAd;
        private Label lblTeslim;
        private Label lblAciklamaAd;
        private Label lblAciklama;
        private YuvarlakPanel pnlTur;
        private Label pnlTurBaslik;
        private Label lblTurAd;
        private Label lblTur;
        private Label lblMetotAd;
        private Label lblMetot;
        private Label lblReferansAd;
        private Label lblReferans;
        private YuvarlakPanel pnlSonuc;
        private Label pnlSonucBaslik;
        private Label lblDurumAd;
        private Label lblDurum;
        private Label lblIslemAd;
        private Label lblIslem;
        private Label lblBitisAd;
        private Label lblBitis;
        private Label lblBirimAd;
        private Label lblBirim;
        private Label lblSonucAd;
        private Label lblSonuc;
    }
}
