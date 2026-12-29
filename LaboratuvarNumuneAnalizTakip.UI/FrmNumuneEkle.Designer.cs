namespace LaboratuvarNumuneAnalizTakip.UI
{
    partial class FrmNumuneEkle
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
            btnAnalizeGit = new YuvarlakButon();
            pnlForm = new YuvarlakPanel();
            lblFormBaslik = new Label();
            lblKod = new Label();
            txtNumuneKodu = new TextBox();
            lblTeslim = new Label();
            dtpTeslim = new DateTimePicker();
            lblAciklama = new Label();
            txtAciklama = new TextBox();
            lblTur = new Label();
            cmbAnalizTuru = new ComboBox();
            lblBilgi = new Label();
            btnTemizle = new YuvarlakButon();
            btnNumuneKaydet = new YuvarlakButon();
            btnAnalizIstegi = new YuvarlakButon();
            btnNumuneGuncelle = new YuvarlakButon();
            btnNumuneSil = new YuvarlakButon();
            pnlSon = new YuvarlakPanel();
            lblSon = new Label();
            dgvNumuneler = new DataGridView();
            colKod = new DataGridViewTextBoxColumn();
            colTarih = new DataGridViewTextBoxColumn();
            SuspendLayout();
            colKod.HeaderText = "Numune Kodu";
            colKod.Name = "colKod";
            colKod.FillWeight = 100F;
            colKod.ReadOnly = true;
            colTarih.HeaderText = "Teslim Tarihi";
            colTarih.Name = "colTarih";
            colTarih.FillWeight = 75F;
            colTarih.ReadOnly = true;

            pnlBaslik.Dock = DockStyle.Top;
            pnlBaslik.Location = new Point(0, 0);
            pnlBaslik.Name = "pnlBaslik";
            pnlBaslik.Size = new Size(970, 64);
            pnlBaslik.BackColor = Color.FromArgb(255, 255, 255);
            pnlBaslik.Controls.Add(lblBaslik);
            pnlBaslik.Controls.Add(lblTarih);
            pnlBaslik.Controls.Add(btnAnalizeGit);

            lblBaslik.Location = new Point(24, 16);
            lblBaslik.Name = "lblBaslik";
            lblBaslik.Size = new Size(400, 30);
            lblBaslik.Text = "Numune Kabulü";
            lblBaslik.ForeColor = Color.FromArgb(15, 23, 42);
            lblBaslik.Font = new Font("Segoe UI", 15F, FontStyle.Bold);

            lblTarih.Location = new Point(670, 22);
            lblTarih.Name = "lblTarih";
            lblTarih.Size = new Size(90, 20);
            lblTarih.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblTarih.Text = "";
            lblTarih.ForeColor = Color.FromArgb(100, 116, 139);
            lblTarih.Font = new Font("Segoe UI", 9F);

            btnAnalizeGit.FlatStyle = FlatStyle.Flat;
            btnAnalizeGit.Cursor = Cursors.Hand;
            btnAnalizeGit.UseVisualStyleBackColor = false;
            btnAnalizeGit.FlatAppearance.BorderColor = Color.FromArgb(226, 232, 240);
            btnAnalizeGit.Location = new Point(770, 16);
            btnAnalizeGit.Name = "btnAnalizeGit";
            btnAnalizeGit.Size = new Size(176, 32);
            btnAnalizeGit.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnAnalizeGit.Text = "Analiz İşlemine Git";
            btnAnalizeGit.ForeColor = Color.FromArgb(15, 23, 42);
            btnAnalizeGit.BackColor = Color.FromArgb(255, 255, 255);
            btnAnalizeGit.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnAnalizeGit.Click += btnAnalizeGit_Click;

            pnlForm.Location = new Point(24, 84);
            pnlForm.Name = "pnlForm";
            pnlForm.Size = new Size(590, 450);
            pnlForm.BackColor = Color.FromArgb(255, 255, 255);
            pnlForm.Controls.Add(lblFormBaslik);
            pnlForm.Controls.Add(lblKod);
            pnlForm.Controls.Add(txtNumuneKodu);
            pnlForm.Controls.Add(lblTeslim);
            pnlForm.Controls.Add(dtpTeslim);
            pnlForm.Controls.Add(lblAciklama);
            pnlForm.Controls.Add(txtAciklama);
            pnlForm.Controls.Add(lblTur);
            pnlForm.Controls.Add(cmbAnalizTuru);
            pnlForm.Controls.Add(lblBilgi);
            pnlForm.Controls.Add(btnTemizle);
            pnlForm.Controls.Add(btnNumuneKaydet);
            pnlForm.Controls.Add(btnAnalizIstegi);
            pnlForm.Controls.Add(btnNumuneGuncelle);
            pnlForm.Controls.Add(btnNumuneSil);

            lblFormBaslik.Location = new Point(20, 18);
            lblFormBaslik.Name = "lblFormBaslik";
            lblFormBaslik.Size = new Size(540, 26);
            lblFormBaslik.Text = "Yeni Numune ve Analiz İsteği Kaydı";
            lblFormBaslik.ForeColor = Color.FromArgb(15, 23, 42);
            lblFormBaslik.Font = new Font("Segoe UI", 12F, FontStyle.Bold);

            lblKod.Location = new Point(20, 62);
            lblKod.Name = "lblKod";
            lblKod.Size = new Size(200, 18);
            lblKod.Text = "Numune Kodu";
            lblKod.Font = new Font("Segoe UI", 9F, FontStyle.Bold);

            txtNumuneKodu.Location = new Point(20, 82);
            txtNumuneKodu.Name = "txtNumuneKodu";
            txtNumuneKodu.Size = new Size(260, 25);

            lblTeslim.Location = new Point(300, 62);
            lblTeslim.Name = "lblTeslim";
            lblTeslim.Size = new Size(200, 18);
            lblTeslim.Text = "Teslim Tarihi";
            lblTeslim.Font = new Font("Segoe UI", 9F, FontStyle.Bold);

            dtpTeslim.Format = DateTimePickerFormat.Short;
            dtpTeslim.Location = new Point(300, 82);
            dtpTeslim.Name = "dtpTeslim";
            dtpTeslim.Size = new Size(266, 25);

            lblAciklama.Location = new Point(20, 126);
            lblAciklama.Name = "lblAciklama";
            lblAciklama.Size = new Size(200, 18);
            lblAciklama.Text = "Açıklama";
            lblAciklama.Font = new Font("Segoe UI", 9F, FontStyle.Bold);

            txtAciklama.Multiline = true;
            txtAciklama.Location = new Point(20, 146);
            txtAciklama.Name = "txtAciklama";
            txtAciklama.Size = new Size(546, 70);

            lblTur.Location = new Point(20, 232);
            lblTur.Name = "lblTur";
            lblTur.Size = new Size(200, 18);
            lblTur.Text = "Analiz Türü Seçimi";
            lblTur.Font = new Font("Segoe UI", 9F, FontStyle.Bold);

            cmbAnalizTuru.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbAnalizTuru.Location = new Point(20, 252);
            cmbAnalizTuru.Name = "cmbAnalizTuru";
            cmbAnalizTuru.Size = new Size(546, 25);

            lblBilgi.Location = new Point(20, 282);
            lblBilgi.Name = "lblBilgi";
            lblBilgi.Size = new Size(546, 20);
            lblBilgi.Text = "Aynı numune için birden fazla analiz isteği oluşturulabilir.";
            lblBilgi.ForeColor = Color.FromArgb(100, 116, 139);
            lblBilgi.Font = new Font("Segoe UI", 8.5F);

            btnTemizle.FlatStyle = FlatStyle.Flat;
            btnTemizle.Cursor = Cursors.Hand;
            btnTemizle.UseVisualStyleBackColor = false;
            btnTemizle.FlatAppearance.BorderColor = Color.FromArgb(220, 38, 38);
            btnTemizle.Location = new Point(20, 330);
            btnTemizle.Name = "btnTemizle";
            btnTemizle.Size = new Size(90, 34);
            btnTemizle.Text = "Temizle";
            btnTemizle.ForeColor = Color.FromArgb(15, 23, 42);
            btnTemizle.BackColor = Color.FromArgb(255, 255, 255);
            btnTemizle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnTemizle.Click += btnTemizle_Click;

            btnNumuneKaydet.FlatStyle = FlatStyle.Flat;
            btnNumuneKaydet.Cursor = Cursors.Hand;
            btnNumuneKaydet.UseVisualStyleBackColor = false;
            btnNumuneKaydet.FlatAppearance.BorderSize = 0;
            btnNumuneKaydet.Location = new Point(228, 330);
            btnNumuneKaydet.Name = "btnNumuneKaydet";
            btnNumuneKaydet.Size = new Size(140, 34);
            btnNumuneKaydet.Text = "Numune Kaydet";
            btnNumuneKaydet.ForeColor = Color.FromArgb(255, 255, 255);
            btnNumuneKaydet.BackColor = Color.FromArgb(15, 61, 138);
            btnNumuneKaydet.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnNumuneKaydet.Click += btnNumuneKaydet_Click;

            btnAnalizIstegi.FlatStyle = FlatStyle.Flat;
            btnAnalizIstegi.Cursor = Cursors.Hand;
            btnAnalizIstegi.UseVisualStyleBackColor = false;
            btnAnalizIstegi.FlatAppearance.BorderSize = 0;
            btnAnalizIstegi.Location = new Point(378, 330);
            btnAnalizIstegi.Name = "btnAnalizIstegi";
            btnAnalizIstegi.Size = new Size(188, 34);
            btnAnalizIstegi.Text = "Analiz İsteği Oluştur";
            btnAnalizIstegi.ForeColor = Color.FromArgb(255, 255, 255);
            btnAnalizIstegi.BackColor = Color.FromArgb(37, 99, 235);
            btnAnalizIstegi.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnAnalizIstegi.Click += btnAnalizIstegi_Click;

            btnNumuneGuncelle.FlatStyle = FlatStyle.Flat;
            btnNumuneGuncelle.Cursor = Cursors.Hand;
            btnNumuneGuncelle.UseVisualStyleBackColor = false;
            btnNumuneGuncelle.FlatAppearance.BorderColor = Color.FromArgb(226, 232, 240);
            btnNumuneGuncelle.Location = new Point(228, 374);
            btnNumuneGuncelle.Name = "btnNumuneGuncelle";
            btnNumuneGuncelle.Size = new Size(140, 34);
            btnNumuneGuncelle.Text = "Güncelle";
            btnNumuneGuncelle.ForeColor = Color.FromArgb(15, 23, 42);
            btnNumuneGuncelle.BackColor = Color.FromArgb(255, 255, 255);
            btnNumuneGuncelle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnNumuneGuncelle.Enabled = false;
            btnNumuneGuncelle.Click += btnNumuneGuncelle_Click;

            btnNumuneSil.FlatStyle = FlatStyle.Flat;
            btnNumuneSil.Cursor = Cursors.Hand;
            btnNumuneSil.UseVisualStyleBackColor = false;
            btnNumuneSil.FlatAppearance.BorderColor = Color.FromArgb(220, 38, 38);
            btnNumuneSil.Location = new Point(378, 374);
            btnNumuneSil.Name = "btnNumuneSil";
            btnNumuneSil.Size = new Size(188, 34);
            btnNumuneSil.Text = "Seçili Numuneyi Sil";
            btnNumuneSil.ForeColor = Color.FromArgb(255, 255, 255);
            btnNumuneSil.BackColor = Color.FromArgb(185, 28, 28);
            btnNumuneSil.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnNumuneSil.Enabled = false;
            btnNumuneSil.Click += btnNumuneSil_Click;

            pnlSon.Location = new Point(634, 84);
            pnlSon.Name = "pnlSon";
            pnlSon.Size = new Size(312, 450);
            pnlSon.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlSon.BackColor = Color.FromArgb(255, 255, 255);
            pnlSon.Controls.Add(lblSon);
            pnlSon.Controls.Add(dgvNumuneler);

            lblSon.Location = new Point(16, 18);
            lblSon.Name = "lblSon";
            lblSon.Size = new Size(270, 24);
            lblSon.Text = "Kayıtlı Numuneler";
            lblSon.ForeColor = Color.FromArgb(15, 23, 42);
            lblSon.Font = new Font("Segoe UI", 11F, FontStyle.Bold);

            dgvNumuneler.AllowUserToAddRows = false;
            dgvNumuneler.AllowUserToDeleteRows = false;
            dgvNumuneler.ReadOnly = true;
            dgvNumuneler.RowHeadersVisible = false;
            dgvNumuneler.MultiSelect = false;
            dgvNumuneler.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvNumuneler.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvNumuneler.Location = new Point(12, 54);
            dgvNumuneler.Name = "dgvNumuneler";
            dgvNumuneler.Size = new Size(286, 382);
            dgvNumuneler.BackgroundColor = Color.FromArgb(255, 255, 255);
            dgvNumuneler.CellClick += dgvNumuneler_CellClick;
            dgvNumuneler.Columns.AddRange(new DataGridViewColumn[] { colKod, colTarih });

            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            ClientSize = new Size(970, 680);
            BackColor = Color.FromArgb(243, 244, 246);
            Font = new Font("Segoe UI", 9F);
            AutoScroll = true;
            Controls.Add(pnlBaslik);
            Controls.Add(pnlForm);
            Controls.Add(pnlSon);
            Name = "FrmNumuneEkle";
            Text = "Numune Kabulü";
            Load += FrmNumuneEkle_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel pnlBaslik;
        private Label lblBaslik;
        private Label lblTarih;
        private YuvarlakButon btnAnalizeGit;
        private YuvarlakPanel pnlForm;
        private Label lblFormBaslik;
        private Label lblKod;
        private TextBox txtNumuneKodu;
        private Label lblTeslim;
        private DateTimePicker dtpTeslim;
        private Label lblAciklama;
        private TextBox txtAciklama;
        private Label lblTur;
        private ComboBox cmbAnalizTuru;
        private Label lblBilgi;
        private YuvarlakButon btnTemizle;
        private YuvarlakButon btnNumuneKaydet;
        private YuvarlakButon btnAnalizIstegi;
        private YuvarlakButon btnNumuneGuncelle;
        private YuvarlakButon btnNumuneSil;
        private YuvarlakPanel pnlSon;
        private Label lblSon;
        private DataGridView dgvNumuneler;
        private DataGridViewTextBoxColumn colKod;
        private DataGridViewTextBoxColumn colTarih;
    }
}
