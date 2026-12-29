namespace LaboratuvarNumuneAnalizTakip.UI
{
    partial class FrmAnaPanel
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
            lblTarih = new Label();
            btnYeniNumune = new YuvarlakButon();
            tblKartlar = new TableLayoutPanel();
            pnlToplam = new IstatistikKarti();
            lblToplamBaslik = new Label();
            lblToplam = new Label();
            pnlBekleyen = new IstatistikKarti();
            lblBekleyenBaslik = new Label();
            lblBekleyen = new Label();
            pnlIslemde = new IstatistikKarti();
            lblIslemdeBaslik = new Label();
            lblIslemde = new Label();
            pnlTamamlanan = new IstatistikKarti();
            lblTamamlananBaslik = new Label();
            lblTamamlanan = new Label();
            lblListe = new Label();
            btnTumunuSorgula = new YuvarlakButon();
            dgvAnalizler = new DataGridView();
            colKod = new DataGridViewTextBoxColumn();
            colAciklama = new DataGridViewTextBoxColumn();
            colTur = new DataGridViewTextBoxColumn();
            colTeslim = new DataGridViewTextBoxColumn();
            colDurum = new DataGridViewTextBoxColumn();
            colDetay = new DataGridViewButtonColumn();
            SuspendLayout();
            colKod.HeaderText = "Numune Kodu";
            colKod.Name = "colKod";
            colKod.FillWeight = 80F;
            colKod.ReadOnly = true;
            colAciklama.HeaderText = "Açıklama";
            colAciklama.Name = "colAciklama";
            colAciklama.FillWeight = 170F;
            colAciklama.ReadOnly = true;
            colTur.HeaderText = "Analiz Türü";
            colTur.Name = "colTur";
            colTur.FillWeight = 140F;
            colTur.ReadOnly = true;
            colTeslim.HeaderText = "Teslim Tarihi";
            colTeslim.Name = "colTeslim";
            colTeslim.FillWeight = 70F;
            colTeslim.ReadOnly = true;
            colDurum.HeaderText = "Durum";
            colDurum.Name = "colDurum";
            colDurum.FillWeight = 65F;
            colDurum.ReadOnly = true;
            colDetay.HeaderText = "Görüntüle";
            colDetay.Name = "colDetay";
            colDetay.FillWeight = 60F;
            colDetay.ReadOnly = true;
            colDetay.Text = "Görüntüle";
            colDetay.UseColumnTextForButtonValue = true;

            pnlBaslik.Dock = DockStyle.Top;
            pnlBaslik.Location = new Point(0, 0);
            pnlBaslik.Name = "pnlBaslik";
            pnlBaslik.Size = new Size(970, 64);
            pnlBaslik.BackColor = Color.FromArgb(255, 255, 255);
            pnlBaslik.Controls.Add(lblBaslik);
            pnlBaslik.Controls.Add(lblTarih);
            pnlBaslik.Controls.Add(btnYeniNumune);

            lblBaslik.Location = new Point(24, 16);
            lblBaslik.Name = "lblBaslik";
            lblBaslik.Size = new Size(400, 30);
            lblBaslik.Text = "Ana Panel";
            lblBaslik.ForeColor = Color.FromArgb(15, 23, 42);
            lblBaslik.Font = new Font("Segoe UI", 15F, FontStyle.Bold);

            lblTarih.Location = new Point(670, 22);
            lblTarih.Name = "lblTarih";
            lblTarih.Size = new Size(90, 20);
            lblTarih.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblTarih.Text = "";
            lblTarih.ForeColor = Color.FromArgb(100, 116, 139);
            lblTarih.Font = new Font("Segoe UI", 9F);

            btnYeniNumune.FlatStyle = FlatStyle.Flat;
            btnYeniNumune.Cursor = Cursors.Hand;
            btnYeniNumune.UseVisualStyleBackColor = false;
            btnYeniNumune.FlatAppearance.BorderSize = 0;
            btnYeniNumune.Location = new Point(770, 16);
            btnYeniNumune.Name = "btnYeniNumune";
            btnYeniNumune.Size = new Size(176, 32);
            btnYeniNumune.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnYeniNumune.Text = "Yeni Numune Kabulü";
            btnYeniNumune.ForeColor = Color.FromArgb(255, 255, 255);
            btnYeniNumune.BackColor = Color.FromArgb(15, 61, 138);
            btnYeniNumune.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnYeniNumune.Click += btnYeniNumune_Click;

            tblKartlar.ColumnCount = 4;
            tblKartlar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tblKartlar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tblKartlar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tblKartlar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tblKartlar.RowCount = 1;
            tblKartlar.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tblKartlar.Location = new Point(24, 80);
            tblKartlar.Name = "tblKartlar";
            tblKartlar.Size = new Size(922, 110);
            tblKartlar.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            tblKartlar.Controls.Add(pnlToplam, 0, 0);
            tblKartlar.Controls.Add(pnlBekleyen, 1, 0);
            tblKartlar.Controls.Add(pnlIslemde, 2, 0);
            tblKartlar.Controls.Add(pnlTamamlanan, 3, 0);

            pnlToplam.Dock = DockStyle.Fill;
            pnlToplam.Location = new Point(0, 0);
            pnlToplam.Name = "pnlToplam";
            pnlToplam.Simge = KartSimgesi.Sise;
            pnlToplam.Renk = Color.FromArgb(37, 99, 235);
            pnlToplam.Size = new Size(218, 104);
            pnlToplam.BackColor = Color.FromArgb(255, 255, 255);
            pnlToplam.Controls.Add(lblToplamBaslik);
            pnlToplam.Controls.Add(lblToplam);

            lblToplamBaslik.Location = new Point(16, 16);
            lblToplamBaslik.Name = "lblToplamBaslik";
            lblToplamBaslik.Size = new Size(190, 20);
            lblToplamBaslik.Text = "Toplam Numune";
            lblToplamBaslik.ForeColor = Color.FromArgb(100, 116, 139);
            lblToplamBaslik.Font = new Font("Segoe UI", 9F, FontStyle.Bold);

            lblToplam.Location = new Point(14, 44);
            lblToplam.Name = "lblToplam";
            lblToplam.Size = new Size(100, 44);
            lblToplam.Text = "0";
            lblToplam.ForeColor = Color.FromArgb(15, 23, 42);
            lblToplam.Font = new Font("Segoe UI", 22F, FontStyle.Bold);

            pnlBekleyen.Dock = DockStyle.Fill;
            pnlBekleyen.Location = new Point(0, 0);
            pnlBekleyen.Name = "pnlBekleyen";
            pnlBekleyen.Simge = KartSimgesi.Saat;
            pnlBekleyen.Renk = Color.FromArgb(249, 115, 22);
            pnlBekleyen.Size = new Size(218, 104);
            pnlBekleyen.BackColor = Color.FromArgb(255, 255, 255);
            pnlBekleyen.Controls.Add(lblBekleyenBaslik);
            pnlBekleyen.Controls.Add(lblBekleyen);

            lblBekleyenBaslik.Location = new Point(16, 16);
            lblBekleyenBaslik.Name = "lblBekleyenBaslik";
            lblBekleyenBaslik.Size = new Size(190, 20);
            lblBekleyenBaslik.Text = "Bekleyen Analizler";
            lblBekleyenBaslik.ForeColor = Color.FromArgb(100, 116, 139);
            lblBekleyenBaslik.Font = new Font("Segoe UI", 9F, FontStyle.Bold);

            lblBekleyen.Location = new Point(14, 44);
            lblBekleyen.Name = "lblBekleyen";
            lblBekleyen.Size = new Size(100, 44);
            lblBekleyen.Text = "0";
            lblBekleyen.ForeColor = Color.FromArgb(15, 23, 42);
            lblBekleyen.Font = new Font("Segoe UI", 22F, FontStyle.Bold);

            pnlIslemde.Dock = DockStyle.Fill;
            pnlIslemde.Location = new Point(0, 0);
            pnlIslemde.Name = "pnlIslemde";
            pnlIslemde.Simge = KartSimgesi.Dongu;
            pnlIslemde.Renk = Color.FromArgb(15, 61, 138);
            pnlIslemde.Size = new Size(218, 104);
            pnlIslemde.BackColor = Color.FromArgb(255, 255, 255);
            pnlIslemde.Controls.Add(lblIslemdeBaslik);
            pnlIslemde.Controls.Add(lblIslemde);

            lblIslemdeBaslik.Location = new Point(16, 16);
            lblIslemdeBaslik.Name = "lblIslemdeBaslik";
            lblIslemdeBaslik.Size = new Size(190, 20);
            lblIslemdeBaslik.Text = "İşlemdeki Analizler";
            lblIslemdeBaslik.ForeColor = Color.FromArgb(100, 116, 139);
            lblIslemdeBaslik.Font = new Font("Segoe UI", 9F, FontStyle.Bold);

            lblIslemde.Location = new Point(14, 44);
            lblIslemde.Name = "lblIslemde";
            lblIslemde.Size = new Size(100, 44);
            lblIslemde.Text = "0";
            lblIslemde.ForeColor = Color.FromArgb(15, 23, 42);
            lblIslemde.Font = new Font("Segoe UI", 22F, FontStyle.Bold);

            pnlTamamlanan.Dock = DockStyle.Fill;
            pnlTamamlanan.Location = new Point(0, 0);
            pnlTamamlanan.Name = "pnlTamamlanan";
            pnlTamamlanan.Simge = KartSimgesi.Onay;
            pnlTamamlanan.Renk = Color.FromArgb(16, 185, 129);
            pnlTamamlanan.Size = new Size(218, 104);
            pnlTamamlanan.BackColor = Color.FromArgb(255, 255, 255);
            pnlTamamlanan.Controls.Add(lblTamamlananBaslik);
            pnlTamamlanan.Controls.Add(lblTamamlanan);

            lblTamamlananBaslik.Location = new Point(16, 16);
            lblTamamlananBaslik.Name = "lblTamamlananBaslik";
            lblTamamlananBaslik.Size = new Size(190, 20);
            lblTamamlananBaslik.Text = "Tamamlanan Analizler";
            lblTamamlananBaslik.ForeColor = Color.FromArgb(100, 116, 139);
            lblTamamlananBaslik.Font = new Font("Segoe UI", 9F, FontStyle.Bold);

            lblTamamlanan.Location = new Point(14, 44);
            lblTamamlanan.Name = "lblTamamlanan";
            lblTamamlanan.Size = new Size(100, 44);
            lblTamamlanan.Text = "0";
            lblTamamlanan.ForeColor = Color.FromArgb(15, 23, 42);
            lblTamamlanan.Font = new Font("Segoe UI", 22F, FontStyle.Bold);

            lblListe.Location = new Point(24, 206);
            lblListe.Name = "lblListe";
            lblListe.Size = new Size(500, 26);
            lblListe.Text = "Son Numuneler ve Analiz Durumları";
            lblListe.ForeColor = Color.FromArgb(15, 23, 42);
            lblListe.Font = new Font("Segoe UI", 12F, FontStyle.Bold);

            btnTumunuSorgula.FlatStyle = FlatStyle.Flat;
            btnTumunuSorgula.Cursor = Cursors.Hand;
            btnTumunuSorgula.UseVisualStyleBackColor = false;
            btnTumunuSorgula.FlatAppearance.BorderColor = Color.FromArgb(226, 232, 240);
            btnTumunuSorgula.Location = new Point(806, 204);
            btnTumunuSorgula.Name = "btnTumunuSorgula";
            btnTumunuSorgula.Size = new Size(140, 30);
            btnTumunuSorgula.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnTumunuSorgula.Text = "Tümünü Sorgula";
            btnTumunuSorgula.ForeColor = Color.FromArgb(15, 23, 42);
            btnTumunuSorgula.BackColor = Color.FromArgb(255, 255, 255);
            btnTumunuSorgula.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnTumunuSorgula.Click += btnTumunuSorgula_Click;

            dgvAnalizler.AllowUserToAddRows = false;
            dgvAnalizler.AllowUserToDeleteRows = false;
            dgvAnalizler.ReadOnly = true;
            dgvAnalizler.RowHeadersVisible = false;
            dgvAnalizler.MultiSelect = false;
            dgvAnalizler.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvAnalizler.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvAnalizler.Location = new Point(24, 242);
            dgvAnalizler.Name = "dgvAnalizler";
            dgvAnalizler.Size = new Size(922, 418);
            dgvAnalizler.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvAnalizler.BackgroundColor = Color.FromArgb(255, 255, 255);
            dgvAnalizler.CellContentClick += dgvAnalizler_CellContentClick;
            dgvAnalizler.Columns.AddRange(new DataGridViewColumn[] { colKod, colAciklama, colTur, colTeslim, colDurum, colDetay });

            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            ClientSize = new Size(970, 680);
            BackColor = Color.FromArgb(243, 244, 246);
            Font = new Font("Segoe UI", 9F);
            Controls.Add(pnlBaslik);
            Controls.Add(tblKartlar);
            Controls.Add(lblListe);
            Controls.Add(btnTumunuSorgula);
            Controls.Add(dgvAnalizler);
            Name = "FrmAnaPanel";
            Text = "Ana Panel";
            Load += FrmAnaPanel_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel pnlBaslik;
        private Label lblBaslik;
        private Label lblTarih;
        private YuvarlakButon btnYeniNumune;
        private TableLayoutPanel tblKartlar;
        private IstatistikKarti pnlToplam;
        private Label lblToplamBaslik;
        private Label lblToplam;
        private IstatistikKarti pnlBekleyen;
        private Label lblBekleyenBaslik;
        private Label lblBekleyen;
        private IstatistikKarti pnlIslemde;
        private Label lblIslemdeBaslik;
        private Label lblIslemde;
        private IstatistikKarti pnlTamamlanan;
        private Label lblTamamlananBaslik;
        private Label lblTamamlanan;
        private Label lblListe;
        private YuvarlakButon btnTumunuSorgula;
        private DataGridView dgvAnalizler;
        private DataGridViewTextBoxColumn colKod;
        private DataGridViewTextBoxColumn colAciklama;
        private DataGridViewTextBoxColumn colTur;
        private DataGridViewTextBoxColumn colTeslim;
        private DataGridViewTextBoxColumn colDurum;
        private DataGridViewButtonColumn colDetay;
    }
}
