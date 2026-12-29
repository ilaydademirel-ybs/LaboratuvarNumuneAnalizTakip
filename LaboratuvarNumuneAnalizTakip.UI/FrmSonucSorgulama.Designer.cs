namespace LaboratuvarNumuneAnalizTakip.UI
{
    partial class FrmSonucSorgulama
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
            pnlFiltre = new YuvarlakPanel();
            lblAra = new Label();
            txtNumuneKodu = new TextBox();
            lblDurum = new Label();
            cmbDurum = new ComboBox();
            btnFiltreTemizle = new YuvarlakButon();
            lblListe = new Label();
            lblAdet = new Label();
            dgvAnalizler = new DataGridView();
            colKod = new DataGridViewTextBoxColumn();
            colTur = new DataGridViewTextBoxColumn();
            colDurum = new DataGridViewTextBoxColumn();
            colSonuc = new DataGridViewTextBoxColumn();
            colBitis = new DataGridViewTextBoxColumn();
            colDetay = new DataGridViewButtonColumn();
            SuspendLayout();
            colKod.HeaderText = "Numune Kodu";
            colKod.Name = "colKod";
            colKod.FillWeight = 80F;
            colKod.ReadOnly = true;
            colTur.HeaderText = "Analiz Türü";
            colTur.Name = "colTur";
            colTur.FillWeight = 140F;
            colTur.ReadOnly = true;
            colDurum.HeaderText = "Analiz Durumu";
            colDurum.Name = "colDurum";
            colDurum.FillWeight = 70F;
            colDurum.ReadOnly = true;
            colSonuc.HeaderText = "Analiz Sonucu";
            colSonuc.Name = "colSonuc";
            colSonuc.FillWeight = 150F;
            colSonuc.ReadOnly = true;
            colBitis.HeaderText = "Tamamlanma Tarihi";
            colBitis.Name = "colBitis";
            colBitis.FillWeight = 80F;
            colBitis.ReadOnly = true;
            colDetay.HeaderText = "Detay";
            colDetay.Name = "colDetay";
            colDetay.FillWeight = 55F;
            colDetay.ReadOnly = true;
            colDetay.Text = "Detay";
            colDetay.UseColumnTextForButtonValue = true;

            pnlBaslik.Dock = DockStyle.Top;
            pnlBaslik.Location = new Point(0, 0);
            pnlBaslik.Name = "pnlBaslik";
            pnlBaslik.Size = new Size(970, 64);
            pnlBaslik.BackColor = Color.FromArgb(255, 255, 255);
            pnlBaslik.Controls.Add(lblBaslik);
            pnlBaslik.Controls.Add(lblTarih);

            lblBaslik.Location = new Point(24, 16);
            lblBaslik.Name = "lblBaslik";
            lblBaslik.Size = new Size(400, 30);
            lblBaslik.Text = "Sonuç Sorgulama";
            lblBaslik.ForeColor = Color.FromArgb(15, 23, 42);
            lblBaslik.Font = new Font("Segoe UI", 15F, FontStyle.Bold);

            lblTarih.Location = new Point(670, 22);
            lblTarih.Name = "lblTarih";
            lblTarih.Size = new Size(90, 20);
            lblTarih.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblTarih.Text = "";
            lblTarih.ForeColor = Color.FromArgb(100, 116, 139);
            lblTarih.Font = new Font("Segoe UI", 9F);

            pnlFiltre.Location = new Point(24, 84);
            pnlFiltre.Name = "pnlFiltre";
            pnlFiltre.Size = new Size(922, 84);
            pnlFiltre.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlFiltre.BackColor = Color.FromArgb(255, 255, 255);
            pnlFiltre.Controls.Add(lblAra);
            pnlFiltre.Controls.Add(txtNumuneKodu);
            pnlFiltre.Controls.Add(lblDurum);
            pnlFiltre.Controls.Add(cmbDurum);
            pnlFiltre.Controls.Add(btnFiltreTemizle);

            lblAra.Location = new Point(20, 14);
            lblAra.Name = "lblAra";
            lblAra.Size = new Size(200, 18);
            lblAra.Text = "Numune Kodu ile Ara";
            lblAra.Font = new Font("Segoe UI", 9F, FontStyle.Bold);

            txtNumuneKodu.Location = new Point(20, 36);
            txtNumuneKodu.Name = "txtNumuneKodu";
            txtNumuneKodu.Size = new Size(500, 25);
            txtNumuneKodu.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtNumuneKodu.TextChanged += Filtre_Changed;

            lblDurum.Location = new Point(540, 14);
            lblDurum.Name = "lblDurum";
            lblDurum.Size = new Size(150, 18);
            lblDurum.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblDurum.Text = "Analiz Durumu";
            lblDurum.Font = new Font("Segoe UI", 9F, FontStyle.Bold);

            cmbDurum.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbDurum.Location = new Point(540, 36);
            cmbDurum.Name = "cmbDurum";
            cmbDurum.Size = new Size(220, 25);
            cmbDurum.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            cmbDurum.SelectedIndexChanged += Filtre_Changed;

            btnFiltreTemizle.FlatStyle = FlatStyle.Flat;
            btnFiltreTemizle.Cursor = Cursors.Hand;
            btnFiltreTemizle.UseVisualStyleBackColor = false;
            btnFiltreTemizle.FlatAppearance.BorderColor = Color.FromArgb(220, 38, 38);
            btnFiltreTemizle.Location = new Point(776, 34);
            btnFiltreTemizle.Name = "btnFiltreTemizle";
            btnFiltreTemizle.Size = new Size(124, 30);
            btnFiltreTemizle.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnFiltreTemizle.Text = "Filtreyi Temizle";
            btnFiltreTemizle.ForeColor = Color.FromArgb(15, 23, 42);
            btnFiltreTemizle.BackColor = Color.FromArgb(255, 255, 255);
            btnFiltreTemizle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnFiltreTemizle.Click += btnFiltreTemizle_Click;

            lblListe.Location = new Point(24, 184);
            lblListe.Name = "lblListe";
            lblListe.Size = new Size(400, 24);
            lblListe.Text = "Eşleşen Analiz İstekleri";
            lblListe.ForeColor = Color.FromArgb(15, 23, 42);
            lblListe.Font = new Font("Segoe UI", 12F, FontStyle.Bold);

            lblAdet.TextAlign = ContentAlignment.TopRight;
            lblAdet.Location = new Point(746, 188);
            lblAdet.Name = "lblAdet";
            lblAdet.Size = new Size(200, 20);
            lblAdet.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblAdet.Text = "";
            lblAdet.ForeColor = Color.FromArgb(100, 116, 139);
            lblAdet.Font = new Font("Segoe UI", 9F);

            dgvAnalizler.AllowUserToAddRows = false;
            dgvAnalizler.AllowUserToDeleteRows = false;
            dgvAnalizler.ReadOnly = true;
            dgvAnalizler.RowHeadersVisible = false;
            dgvAnalizler.MultiSelect = false;
            dgvAnalizler.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvAnalizler.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvAnalizler.Location = new Point(24, 216);
            dgvAnalizler.Name = "dgvAnalizler";
            dgvAnalizler.Size = new Size(922, 444);
            dgvAnalizler.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvAnalizler.BackgroundColor = Color.FromArgb(255, 255, 255);
            dgvAnalizler.CellContentClick += dgvAnalizler_CellContentClick;
            dgvAnalizler.Columns.AddRange(new DataGridViewColumn[] { colKod, colTur, colDurum, colSonuc, colBitis, colDetay });

            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            ClientSize = new Size(970, 680);
            BackColor = Color.FromArgb(243, 244, 246);
            Font = new Font("Segoe UI", 9F);
            Controls.Add(pnlBaslik);
            Controls.Add(pnlFiltre);
            Controls.Add(lblListe);
            Controls.Add(lblAdet);
            Controls.Add(dgvAnalizler);
            Name = "FrmSonucSorgulama";
            Text = "Sonuç Sorgulama";
            Load += FrmSonucSorgulama_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel pnlBaslik;
        private Label lblBaslik;
        private Label lblTarih;
        private YuvarlakPanel pnlFiltre;
        private Label lblAra;
        private TextBox txtNumuneKodu;
        private Label lblDurum;
        private ComboBox cmbDurum;
        private YuvarlakButon btnFiltreTemizle;
        private Label lblListe;
        private Label lblAdet;
        private DataGridView dgvAnalizler;
        private DataGridViewTextBoxColumn colKod;
        private DataGridViewTextBoxColumn colTur;
        private DataGridViewTextBoxColumn colDurum;
        private DataGridViewTextBoxColumn colSonuc;
        private DataGridViewTextBoxColumn colBitis;
        private DataGridViewButtonColumn colDetay;
    }
}
