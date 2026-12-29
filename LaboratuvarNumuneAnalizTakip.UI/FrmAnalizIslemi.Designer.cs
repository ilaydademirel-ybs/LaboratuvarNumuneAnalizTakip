namespace LaboratuvarNumuneAnalizTakip.UI
{
    partial class FrmAnalizIslemi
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
            btnSorgula = new YuvarlakButon();
            lblListe = new Label();
            dgvAnalizler = new DataGridView();
            colKod = new DataGridViewTextBoxColumn();
            colTur = new DataGridViewTextBoxColumn();
            colDurum = new DataGridViewTextBoxColumn();
            colIslem = new DataGridViewTextBoxColumn();
            colSonuc = new DataGridViewTextBoxColumn();
            pnlSecili = new YuvarlakPanel();
            lblSecili = new Label();
            lblIslemTarihi = new Label();
            dtpIslem = new DateTimePicker();
            lblSonuc = new Label();
            txtSonuc = new TextBox();
            lblBirim = new Label();
            txtBirim = new TextBox();
            btnAnalizBaslat = new YuvarlakButon();
            btnSonucKaydet = new YuvarlakButon();
            btnAnaliziTamamla = new YuvarlakButon();
            SuspendLayout();
            colKod.HeaderText = "Numune Kodu";
            colKod.Name = "colKod";
            colKod.FillWeight = 80F;
            colKod.ReadOnly = true;
            colTur.HeaderText = "Analiz Türü";
            colTur.Name = "colTur";
            colTur.FillWeight = 160F;
            colTur.ReadOnly = true;
            colDurum.HeaderText = "Durum";
            colDurum.Name = "colDurum";
            colDurum.FillWeight = 70F;
            colDurum.ReadOnly = true;
            colIslem.HeaderText = "İşlem Tarihi";
            colIslem.Name = "colIslem";
            colIslem.FillWeight = 75F;
            colIslem.ReadOnly = true;
            colSonuc.HeaderText = "Sonuç";
            colSonuc.Name = "colSonuc";
            colSonuc.FillWeight = 150F;
            colSonuc.ReadOnly = true;

            pnlBaslik.Dock = DockStyle.Top;
            pnlBaslik.Location = new Point(0, 0);
            pnlBaslik.Name = "pnlBaslik";
            pnlBaslik.Size = new Size(970, 64);
            pnlBaslik.BackColor = Color.FromArgb(255, 255, 255);
            pnlBaslik.Controls.Add(lblBaslik);
            pnlBaslik.Controls.Add(lblTarih);
            pnlBaslik.Controls.Add(btnSorgula);

            lblBaslik.Location = new Point(24, 16);
            lblBaslik.Name = "lblBaslik";
            lblBaslik.Size = new Size(400, 30);
            lblBaslik.Text = "Analiz İşlemi";
            lblBaslik.ForeColor = Color.FromArgb(15, 23, 42);
            lblBaslik.Font = new Font("Segoe UI", 15F, FontStyle.Bold);

            lblTarih.Location = new Point(670, 22);
            lblTarih.Name = "lblTarih";
            lblTarih.Size = new Size(90, 20);
            lblTarih.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblTarih.Text = "";
            lblTarih.ForeColor = Color.FromArgb(100, 116, 139);
            lblTarih.Font = new Font("Segoe UI", 9F);

            btnSorgula.FlatStyle = FlatStyle.Flat;
            btnSorgula.Cursor = Cursors.Hand;
            btnSorgula.UseVisualStyleBackColor = false;
            btnSorgula.FlatAppearance.BorderColor = Color.FromArgb(226, 232, 240);
            btnSorgula.Location = new Point(770, 16);
            btnSorgula.Name = "btnSorgula";
            btnSorgula.Size = new Size(176, 32);
            btnSorgula.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnSorgula.Text = "Sonuç Sorgula";
            btnSorgula.ForeColor = Color.FromArgb(15, 23, 42);
            btnSorgula.BackColor = Color.FromArgb(255, 255, 255);
            btnSorgula.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnSorgula.Click += btnSorgula_Click;

            lblListe.Location = new Point(24, 78);
            lblListe.Name = "lblListe";
            lblListe.Size = new Size(400, 24);
            lblListe.Text = "Analiz İstekleri";
            lblListe.ForeColor = Color.FromArgb(15, 23, 42);
            lblListe.Font = new Font("Segoe UI", 12F, FontStyle.Bold);

            dgvAnalizler.AllowUserToAddRows = false;
            dgvAnalizler.AllowUserToDeleteRows = false;
            dgvAnalizler.ReadOnly = true;
            dgvAnalizler.RowHeadersVisible = false;
            dgvAnalizler.MultiSelect = false;
            dgvAnalizler.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvAnalizler.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvAnalizler.Location = new Point(24, 110);
            dgvAnalizler.Name = "dgvAnalizler";
            dgvAnalizler.Size = new Size(922, 336);
            dgvAnalizler.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvAnalizler.BackgroundColor = Color.FromArgb(255, 255, 255);
            dgvAnalizler.SelectionChanged += dgvAnalizler_SelectionChanged;
            dgvAnalizler.Columns.AddRange(new DataGridViewColumn[] { colKod, colTur, colDurum, colIslem, colSonuc });

            pnlSecili.Location = new Point(24, 462);
            pnlSecili.Name = "pnlSecili";
            pnlSecili.Size = new Size(922, 198);
            pnlSecili.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            pnlSecili.BackColor = Color.FromArgb(255, 255, 255);
            pnlSecili.Controls.Add(lblSecili);
            pnlSecili.Controls.Add(lblIslemTarihi);
            pnlSecili.Controls.Add(dtpIslem);
            pnlSecili.Controls.Add(lblSonuc);
            pnlSecili.Controls.Add(txtSonuc);
            pnlSecili.Controls.Add(lblBirim);
            pnlSecili.Controls.Add(txtBirim);
            pnlSecili.Controls.Add(btnAnalizBaslat);
            pnlSecili.Controls.Add(btnSonucKaydet);
            pnlSecili.Controls.Add(btnAnaliziTamamla);

            lblSecili.Location = new Point(20, 16);
            lblSecili.Name = "lblSecili";
            lblSecili.Size = new Size(880, 24);
            lblSecili.Text = "Tablodan bir analiz seçin.";
            lblSecili.ForeColor = Color.FromArgb(15, 23, 42);
            lblSecili.Font = new Font("Segoe UI", 11F, FontStyle.Bold);

            lblIslemTarihi.Location = new Point(20, 56);
            lblIslemTarihi.Name = "lblIslemTarihi";
            lblIslemTarihi.Size = new Size(150, 18);
            lblIslemTarihi.Text = "İşlem Tarihi";
            lblIslemTarihi.Font = new Font("Segoe UI", 9F, FontStyle.Bold);

            dtpIslem.Format = DateTimePickerFormat.Short;
            dtpIslem.Location = new Point(20, 76);
            dtpIslem.Name = "dtpIslem";
            dtpIslem.Size = new Size(180, 25);

            lblSonuc.Location = new Point(220, 56);
            lblSonuc.Name = "lblSonuc";
            lblSonuc.Size = new Size(150, 18);
            lblSonuc.Text = "Analiz Sonucu";
            lblSonuc.Font = new Font("Segoe UI", 9F, FontStyle.Bold);

            txtSonuc.Location = new Point(220, 76);
            txtSonuc.Name = "txtSonuc";
            txtSonuc.Size = new Size(540, 25);
            txtSonuc.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

            lblBirim.Location = new Point(780, 56);
            lblBirim.Name = "lblBirim";
            lblBirim.Size = new Size(100, 18);
            lblBirim.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblBirim.Text = "Birim";
            lblBirim.Font = new Font("Segoe UI", 9F, FontStyle.Bold);

            txtBirim.Location = new Point(780, 76);
            txtBirim.Name = "txtBirim";
            txtBirim.Size = new Size(120, 25);
            txtBirim.Anchor = AnchorStyles.Top | AnchorStyles.Right;

            btnAnalizBaslat.FlatStyle = FlatStyle.Flat;
            btnAnalizBaslat.Cursor = Cursors.Hand;
            btnAnalizBaslat.UseVisualStyleBackColor = false;
            btnAnalizBaslat.FlatAppearance.BorderSize = 0;
            btnAnalizBaslat.Location = new Point(20, 130);
            btnAnalizBaslat.Name = "btnAnalizBaslat";
            btnAnalizBaslat.Size = new Size(160, 36);
            btnAnalizBaslat.Text = "Analizi Başlat";
            btnAnalizBaslat.ForeColor = Color.FromArgb(255, 255, 255);
            btnAnalizBaslat.BackColor = Color.FromArgb(37, 99, 235);
            btnAnalizBaslat.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnAnalizBaslat.Click += btnAnalizBaslat_Click;

            btnSonucKaydet.FlatStyle = FlatStyle.Flat;
            btnSonucKaydet.Cursor = Cursors.Hand;
            btnSonucKaydet.UseVisualStyleBackColor = false;
            btnSonucKaydet.FlatAppearance.BorderSize = 0;
            btnSonucKaydet.Location = new Point(580, 130);
            btnSonucKaydet.Name = "btnSonucKaydet";
            btnSonucKaydet.Size = new Size(140, 36);
            btnSonucKaydet.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnSonucKaydet.Text = "Sonucu Kaydet";
            btnSonucKaydet.ForeColor = Color.FromArgb(255, 255, 255);
            btnSonucKaydet.BackColor = Color.FromArgb(15, 61, 138);
            btnSonucKaydet.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnSonucKaydet.Click += btnSonucKaydet_Click;

            btnAnaliziTamamla.FlatStyle = FlatStyle.Flat;
            btnAnaliziTamamla.Cursor = Cursors.Hand;
            btnAnaliziTamamla.UseVisualStyleBackColor = false;
            btnAnaliziTamamla.FlatAppearance.BorderSize = 0;
            btnAnaliziTamamla.Location = new Point(732, 130);
            btnAnaliziTamamla.Name = "btnAnaliziTamamla";
            btnAnaliziTamamla.Size = new Size(168, 36);
            btnAnaliziTamamla.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnAnaliziTamamla.Text = "Analizi Tamamla";
            btnAnaliziTamamla.ForeColor = Color.FromArgb(255, 255, 255);
            btnAnaliziTamamla.BackColor = Color.FromArgb(5, 150, 105);
            btnAnaliziTamamla.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnAnaliziTamamla.Click += btnAnaliziTamamla_Click;

            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            ClientSize = new Size(970, 680);
            BackColor = Color.FromArgb(243, 244, 246);
            Font = new Font("Segoe UI", 9F);
            Controls.Add(pnlBaslik);
            Controls.Add(lblListe);
            Controls.Add(dgvAnalizler);
            Controls.Add(pnlSecili);
            Name = "FrmAnalizIslemi";
            Text = "Analiz İşlemi";
            Load += FrmAnalizIslemi_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel pnlBaslik;
        private Label lblBaslik;
        private Label lblTarih;
        private YuvarlakButon btnSorgula;
        private Label lblListe;
        private DataGridView dgvAnalizler;
        private DataGridViewTextBoxColumn colKod;
        private DataGridViewTextBoxColumn colTur;
        private DataGridViewTextBoxColumn colDurum;
        private DataGridViewTextBoxColumn colIslem;
        private DataGridViewTextBoxColumn colSonuc;
        private YuvarlakPanel pnlSecili;
        private Label lblSecili;
        private Label lblIslemTarihi;
        private DateTimePicker dtpIslem;
        private Label lblSonuc;
        private TextBox txtSonuc;
        private Label lblBirim;
        private TextBox txtBirim;
        private YuvarlakButon btnAnalizBaslat;
        private YuvarlakButon btnSonucKaydet;
        private YuvarlakButon btnAnaliziTamamla;
    }
}
