namespace LaboratuvarNumuneAnalizTakip.UI
{
    partial class FrmGiris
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
            pnlTanitim = new TanitimPaneli();
            pnlKart = new YuvarlakPanel();
            lblBaslik = new Label();
            lblAlt = new Label();
            lblKullanici = new Label();
            txtKullanici = new TextBox();
            lblParola = new Label();
            txtParola = new TextBox();
            lblTekrar = new Label();
            txtTekrar = new TextBox();
            chkGoster = new CheckBox();
            lblMesaj = new Label();
            btnGiris = new YuvarlakButon();
            SuspendLayout();

            pnlTanitim.Name = "pnlTanitim";
            pnlTanitim.Dock = DockStyle.Left;
            pnlTanitim.Size = new Size(440, 600);

            pnlKart.Name = "pnlKart";
            pnlKart.Location = new Point(500, 50);
            pnlKart.Size = new Size(400, 500);
            pnlKart.BackColor = Color.White;
            pnlKart.Yaricap = 16;

            pnlKart.Controls.Add(lblBaslik);
            pnlKart.Controls.Add(lblAlt);
            pnlKart.Controls.Add(lblKullanici);
            pnlKart.Controls.Add(txtKullanici);
            pnlKart.Controls.Add(lblParola);
            pnlKart.Controls.Add(txtParola);
            pnlKart.Controls.Add(lblTekrar);
            pnlKart.Controls.Add(txtTekrar);
            pnlKart.Controls.Add(chkGoster);
            pnlKart.Controls.Add(lblMesaj);
            pnlKart.Controls.Add(btnGiris);

            lblBaslik.Name = "lblBaslik";
            lblBaslik.Location = new Point(36, 30);
            lblBaslik.Size = new Size(328, 40);
            lblBaslik.Text = "Sisteme Giriş";
            lblBaslik.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblBaslik.ForeColor = Color.FromArgb(15, 23, 42);
            lblBaslik.UseMnemonic = false;

            lblAlt.Name = "lblAlt";
            lblAlt.Location = new Point(36, 72);
            lblAlt.Size = new Size(328, 36);
            lblAlt.Text = "Devam etmek için kullanıcı bilgilerinizi girin.";
            lblAlt.Font = new Font("Segoe UI", 9.5F);
            lblAlt.ForeColor = Color.FromArgb(100, 116, 139);
            lblAlt.UseMnemonic = false;

            lblKullanici.Name = "lblKullanici";
            lblKullanici.Location = new Point(36, 118);
            lblKullanici.Size = new Size(328, 20);
            lblKullanici.Text = "Kullanıcı adı";
            lblKullanici.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblKullanici.ForeColor = Color.FromArgb(15, 23, 42);
            lblKullanici.UseMnemonic = false;

            txtKullanici.Name = "txtKullanici";
            txtKullanici.Location = new Point(36, 140);
            txtKullanici.Size = new Size(328, 38);
            txtKullanici.TabIndex = 0;
            txtKullanici.MaxLength = 100;
            txtKullanici.Font = new Font("Segoe UI", 10.5F);
            txtKullanici.ForeColor = Color.FromArgb(15, 23, 42);

            lblParola.Name = "lblParola";
            lblParola.Location = new Point(36, 192);
            lblParola.Size = new Size(328, 20);
            lblParola.Text = "Parola";
            lblParola.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblParola.ForeColor = Color.FromArgb(15, 23, 42);
            lblParola.UseMnemonic = false;

            txtParola.Name = "txtParola";
            txtParola.Location = new Point(36, 214);
            txtParola.Size = new Size(328, 38);
            txtParola.TabIndex = 1;
            txtParola.MaxLength = 100;
            txtParola.Font = new Font("Segoe UI", 10.5F);
            txtParola.ForeColor = Color.FromArgb(15, 23, 42);
            txtParola.UseSystemPasswordChar = true;

            lblTekrar.Name = "lblTekrar";
            lblTekrar.Location = new Point(36, 266);
            lblTekrar.Size = new Size(328, 20);
            lblTekrar.Text = "Parola (tekrar)";
            lblTekrar.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblTekrar.ForeColor = Color.FromArgb(15, 23, 42);
            lblTekrar.UseMnemonic = false;

            txtTekrar.Name = "txtTekrar";
            txtTekrar.Location = new Point(36, 288);
            txtTekrar.Size = new Size(328, 38);
            txtTekrar.TabIndex = 2;
            txtTekrar.MaxLength = 100;
            txtTekrar.Font = new Font("Segoe UI", 10.5F);
            txtTekrar.ForeColor = Color.FromArgb(15, 23, 42);
            txtTekrar.UseSystemPasswordChar = true;

            chkGoster.Name = "chkGoster";
            chkGoster.Location = new Point(36, 338);
            chkGoster.Size = new Size(200, 24);
            chkGoster.Text = "Parolayı göster";
            chkGoster.Font = new Font("Segoe UI", 9.5F);
            chkGoster.ForeColor = Color.FromArgb(100, 116, 139);
            chkGoster.TabIndex = 3;
            chkGoster.CheckedChanged += chkGoster_CheckedChanged;

            lblMesaj.Name = "lblMesaj";
            lblMesaj.Location = new Point(36, 366);
            lblMesaj.Size = new Size(328, 56);
            lblMesaj.Font = new Font("Segoe UI", 9.5F);
            lblMesaj.UseMnemonic = false;

            btnGiris.Name = "btnGiris";
            btnGiris.Location = new Point(36, 428);
            btnGiris.Size = new Size(328, 44);
            btnGiris.Text = "Giriş Yap";
            btnGiris.TabIndex = 4;
            btnGiris.FlatStyle = FlatStyle.Flat;
            btnGiris.FlatAppearance.BorderSize = 0;
            btnGiris.UseVisualStyleBackColor = false;
            btnGiris.Cursor = Cursors.Hand;
            btnGiris.BackColor = Color.FromArgb(15, 61, 138);
            btnGiris.ForeColor = Color.White;
            btnGiris.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            btnGiris.Click += btnGiris_Click;

            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            ClientSize = new Size(960, 600);
            BackColor = Color.FromArgb(243, 244, 246);
            Font = new Font("Segoe UI", 9F);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;
            AcceptButton = btnGiris;
            Controls.Add(pnlKart);
            Controls.Add(pnlTanitim);
            Name = "FrmGiris";
            Text = "Laboratuvar Takip - Giriş";
            Shown += FrmGiris_Shown;
            ResumeLayout(false);
        }

        #endregion

        private TanitimPaneli pnlTanitim;
        private YuvarlakPanel pnlKart;
        private Label lblBaslik;
        private Label lblAlt;
        private Label lblKullanici;
        private TextBox txtKullanici;
        private Label lblParola;
        private TextBox txtParola;
        private Label lblTekrar;
        private TextBox txtTekrar;
        private CheckBox chkGoster;
        private Label lblMesaj;
        private YuvarlakButon btnGiris;
    }
}
