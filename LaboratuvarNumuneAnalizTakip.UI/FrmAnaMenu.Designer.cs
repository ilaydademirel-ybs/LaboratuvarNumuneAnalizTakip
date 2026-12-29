namespace LaboratuvarNumuneAnalizTakip.UI
{
    partial class FrmAnaMenu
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
            pnlIcerik = new Panel();
            pnlMenu = new Panel();
            logo = new LogoKutusu();
            lblUygulama = new Label();
            lblAlt = new Label();
            btnAnaPanel = new YuvarlakButon();
            btnNumuneKabul = new YuvarlakButon();
            btnAnalizIslemi = new YuvarlakButon();
            btnSorgulama = new YuvarlakButon();
            SuspendLayout();

            pnlIcerik.Dock = DockStyle.Fill;
            pnlIcerik.Location = new Point(210, 0);
            pnlIcerik.Name = "pnlIcerik";
            pnlIcerik.Size = new Size(970, 680);

            pnlMenu.Dock = DockStyle.Left;
            pnlMenu.Location = new Point(0, 0);
            pnlMenu.Name = "pnlMenu";
            pnlMenu.Size = new Size(210, 680);
            pnlMenu.BackColor = Color.FromArgb(15, 61, 138);
            pnlMenu.Controls.Add(logo);
            pnlMenu.Controls.Add(lblUygulama);
            pnlMenu.Controls.Add(lblAlt);
            pnlMenu.Controls.Add(btnAnaPanel);
            pnlMenu.Controls.Add(btnNumuneKabul);
            pnlMenu.Controls.Add(btnAnalizIslemi);
            pnlMenu.Controls.Add(btnSorgulama);

            logo.Location = new Point(18, 20);
            logo.Name = "logo";
            logo.Size = new Size(44, 44);

            lblUygulama.Location = new Point(14, 76);
            lblUygulama.Name = "lblUygulama";
            lblUygulama.Size = new Size(185, 24);
            lblUygulama.Text = "Laboratuvar Takip";
            lblUygulama.ForeColor = Color.FromArgb(255, 255, 255);
            lblUygulama.Font = new Font("Segoe UI", 11.5F, FontStyle.Bold);

            lblAlt.Location = new Point(16, 102);
            lblAlt.Name = "lblAlt";
            lblAlt.UseMnemonic = false;
            lblAlt.Size = new Size(185, 20);
            lblAlt.Text = "Numune & Analiz Sistemi";
            lblAlt.ForeColor = Color.FromArgb(219, 234, 254);
            lblAlt.Font = new Font("Segoe UI", 8.5F);

            btnAnaPanel.FlatStyle = FlatStyle.Flat;
            btnAnaPanel.FlatAppearance.BorderSize = 0;
            btnAnaPanel.TextAlign = ContentAlignment.MiddleLeft;
            btnAnaPanel.Padding = new Padding(10, 0, 0, 0);
            btnAnaPanel.Cursor = Cursors.Hand;
            btnAnaPanel.UseVisualStyleBackColor = false;
            btnAnaPanel.Location = new Point(12, 144);
            btnAnaPanel.Name = "btnAnaPanel";
            btnAnaPanel.Size = new Size(186, 42);
            btnAnaPanel.Text = "Ana Panel";
            btnAnaPanel.ForeColor = Color.FromArgb(255, 255, 255);
            btnAnaPanel.BackColor = Color.FromArgb(15, 61, 138);
            btnAnaPanel.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnAnaPanel.Click += btnAnaPanel_Click;

            btnNumuneKabul.FlatStyle = FlatStyle.Flat;
            btnNumuneKabul.FlatAppearance.BorderSize = 0;
            btnNumuneKabul.TextAlign = ContentAlignment.MiddleLeft;
            btnNumuneKabul.Padding = new Padding(10, 0, 0, 0);
            btnNumuneKabul.Cursor = Cursors.Hand;
            btnNumuneKabul.UseVisualStyleBackColor = false;
            btnNumuneKabul.Location = new Point(12, 192);
            btnNumuneKabul.Name = "btnNumuneKabul";
            btnNumuneKabul.Size = new Size(186, 42);
            btnNumuneKabul.Text = "Numune Kabulü";
            btnNumuneKabul.ForeColor = Color.FromArgb(255, 255, 255);
            btnNumuneKabul.BackColor = Color.FromArgb(15, 61, 138);
            btnNumuneKabul.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnNumuneKabul.Click += btnNumuneKabul_Click;

            btnAnalizIslemi.FlatStyle = FlatStyle.Flat;
            btnAnalizIslemi.FlatAppearance.BorderSize = 0;
            btnAnalizIslemi.TextAlign = ContentAlignment.MiddleLeft;
            btnAnalizIslemi.Padding = new Padding(10, 0, 0, 0);
            btnAnalizIslemi.Cursor = Cursors.Hand;
            btnAnalizIslemi.UseVisualStyleBackColor = false;
            btnAnalizIslemi.Location = new Point(12, 240);
            btnAnalizIslemi.Name = "btnAnalizIslemi";
            btnAnalizIslemi.Size = new Size(186, 42);
            btnAnalizIslemi.Text = "Analiz İşlemi";
            btnAnalizIslemi.ForeColor = Color.FromArgb(255, 255, 255);
            btnAnalizIslemi.BackColor = Color.FromArgb(15, 61, 138);
            btnAnalizIslemi.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnAnalizIslemi.Click += btnAnalizIslemi_Click;

            btnSorgulama.FlatStyle = FlatStyle.Flat;
            btnSorgulama.FlatAppearance.BorderSize = 0;
            btnSorgulama.TextAlign = ContentAlignment.MiddleLeft;
            btnSorgulama.Padding = new Padding(10, 0, 0, 0);
            btnSorgulama.Cursor = Cursors.Hand;
            btnSorgulama.UseVisualStyleBackColor = false;
            btnSorgulama.Location = new Point(12, 288);
            btnSorgulama.Name = "btnSorgulama";
            btnSorgulama.Size = new Size(186, 42);
            btnSorgulama.Text = "Sonuç Sorgulama";
            btnSorgulama.ForeColor = Color.FromArgb(255, 255, 255);
            btnSorgulama.BackColor = Color.FromArgb(15, 61, 138);
            btnSorgulama.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnSorgulama.Click += btnSorgulama_Click;

            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            ClientSize = new Size(1180, 680);
            BackColor = Color.FromArgb(243, 244, 246);
            Font = new Font("Segoe UI", 9F);
            StartPosition = FormStartPosition.CenterScreen;
            MinimumSize = new Size(1100, 650);
            Controls.Add(pnlIcerik);
            Controls.Add(pnlMenu);
            Name = "FrmAnaMenu";
            Text = "Laboratuvar Takip - Numune ve Analiz Sistemi";
            Load += FrmAnaMenu_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel pnlIcerik;
        private Panel pnlMenu;
        private LogoKutusu logo;
        private Label lblUygulama;
        private Label lblAlt;
        private YuvarlakButon btnAnaPanel;
        private YuvarlakButon btnNumuneKabul;
        private YuvarlakButon btnAnalizIslemi;
        private YuvarlakButon btnSorgulama;
    }
}
