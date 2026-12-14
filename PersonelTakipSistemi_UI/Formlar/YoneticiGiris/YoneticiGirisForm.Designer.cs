namespace PersonelTakipSistemi_UI.Formlar.YoneticiGiris
{
    partial class YoneticiGirisForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        private Panel pnlSolMenu;
        private Label lblSistemBaslik;
        private Label lblSistemAciklama;
        private Label lblGirisBaslik;
        private Label lblAltBilgi;
        private Label lblEposta;
        private TextBox txtEposta;
        private Label lblSifre;
        private TextBox txtSifre;
        private CheckBox chkSifreGoster;
        private Button btnGirisYap;
        private Button btnKapat;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            pnlSolMenu = new Panel();
            lblSistemAciklama = new Label();
            lblSistemBaslik = new Label();
            lblGirisBaslik = new Label();
            lblAltBilgi = new Label();
            lblEposta = new Label();
            txtEposta = new TextBox();
            lblSifre = new Label();
            txtSifre = new TextBox();
            chkSifreGoster = new CheckBox();
            btnGirisYap = new Button();
            btnKapat = new Button();
            pnlSolMenu.SuspendLayout();
            SuspendLayout();
            // 
            // pnlSolMenu
            // 
            pnlSolMenu.BackColor = Color.FromArgb(30, 41, 59);
            pnlSolMenu.Controls.Add(lblSistemAciklama);
            pnlSolMenu.Controls.Add(lblSistemBaslik);
            pnlSolMenu.Dock = DockStyle.Left;
            pnlSolMenu.Location = new Point(0, 0);
            pnlSolMenu.Name = "pnlSolMenu";
            pnlSolMenu.Size = new Size(230, 380);
            pnlSolMenu.TabIndex = 0;
            // 
            // lblSistemAciklama
            // 
            lblSistemAciklama.Font = new Font("Segoe UI", 9.5F);
            lblSistemAciklama.ForeColor = Color.FromArgb(148, 163, 184);
            lblSistemAciklama.Location = new Point(23, 185);
            lblSistemAciklama.Name = "lblSistemAciklama";
            lblSistemAciklama.Size = new Size(185, 60);
            lblSistemAciklama.TabIndex = 1;
            lblSistemAciklama.Text = "Yönetici hesabınız ile oturum açarak sisteme erişebilirsiniz.";
            // 
            // lblSistemBaslik
            // 
            lblSistemBaslik.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            lblSistemBaslik.ForeColor = Color.White;
            lblSistemBaslik.Location = new Point(22, 115);
            lblSistemBaslik.Name = "lblSistemBaslik";
            lblSistemBaslik.Size = new Size(185, 65);
            lblSistemBaslik.TabIndex = 0;
            lblSistemBaslik.Text = "PERSONEL TAKİP\r\nSİSTEMİ";
            // 
            // lblGirisBaslik
            // 
            lblGirisBaslik.AutoSize = true;
            lblGirisBaslik.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            lblGirisBaslik.ForeColor = Color.FromArgb(30, 41, 59);
            lblGirisBaslik.Location = new Point(265, 30);
            lblGirisBaslik.Name = "lblGirisBaslik";
            lblGirisBaslik.Size = new Size(142, 28);
            lblGirisBaslik.TabIndex = 1;
            lblGirisBaslik.Text = "Yönetici Girişi";
            // 
            // lblAltBilgi
            // 
            lblAltBilgi.AutoSize = true;
            lblAltBilgi.Font = new Font("Segoe UI", 9.5F);
            lblAltBilgi.ForeColor = Color.FromArgb(100, 116, 139);
            lblAltBilgi.Location = new Point(267, 62);
            lblAltBilgi.Name = "lblAltBilgi";
            lblAltBilgi.Size = new Size(246, 17);
            lblAltBilgi.TabIndex = 2;
            lblAltBilgi.Text = "Lütfen e-posta ve şifre bilgilerinizi giriniz.";
            // 
            // lblEposta
            // 
            lblEposta.AutoSize = true;
            lblEposta.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblEposta.ForeColor = Color.FromArgb(51, 65, 85);
            lblEposta.Location = new Point(268, 105);
            lblEposta.Name = "lblEposta";
            lblEposta.Size = new Size(97, 17);
            lblEposta.TabIndex = 3;
            lblEposta.Text = "E-Posta Adresi";
            // 
            // txtEposta
            // 
            txtEposta.BorderStyle = BorderStyle.FixedSingle;
            txtEposta.Font = new Font("Segoe UI", 11F);
            txtEposta.Location = new Point(268, 127);
            txtEposta.MaxLength = 100;
            txtEposta.Name = "txtEposta";
            txtEposta.Size = new Size(320, 27);
            txtEposta.TabIndex = 4;
            // 
            // lblSifre
            // 
            lblSifre.AutoSize = true;
            lblSifre.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblSifre.ForeColor = Color.FromArgb(51, 65, 85);
            lblSifre.Location = new Point(268, 170);
            lblSifre.Name = "lblSifre";
            lblSifre.Size = new Size(36, 17);
            lblSifre.TabIndex = 5;
            lblSifre.Text = "Şifre";
            // 
            // txtSifre
            // 
            txtSifre.BorderStyle = BorderStyle.FixedSingle;
            txtSifre.Font = new Font("Segoe UI", 11F);
            txtSifre.Location = new Point(268, 192);
            txtSifre.Name = "txtSifre";
            txtSifre.PasswordChar = '●';
            txtSifre.Size = new Size(320, 27);
            txtSifre.TabIndex = 6;
            // 
            // chkSifreGoster
            // 
            chkSifreGoster.AutoSize = true;
            chkSifreGoster.Cursor = Cursors.Hand;
            chkSifreGoster.Font = new Font("Segoe UI", 9F);
            chkSifreGoster.ForeColor = Color.FromArgb(71, 85, 105);
            chkSifreGoster.Location = new Point(268, 228);
            chkSifreGoster.Name = "chkSifreGoster";
            chkSifreGoster.Size = new Size(95, 19);
            chkSifreGoster.TabIndex = 7;
            chkSifreGoster.Text = "Şifreyi Göster";
            chkSifreGoster.UseVisualStyleBackColor = true;
            chkSifreGoster.CheckedChanged += chkSifreGoster_CheckedChanged;
            // 
            // btnGirisYap
            // 
            btnGirisYap.BackColor = Color.FromArgb(37, 99, 235);
            btnGirisYap.Cursor = Cursors.Hand;
            btnGirisYap.FlatAppearance.BorderSize = 0;
            btnGirisYap.FlatStyle = FlatStyle.Flat;
            btnGirisYap.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            btnGirisYap.ForeColor = Color.White;
            btnGirisYap.Location = new Point(268, 270);
            btnGirisYap.Name = "btnGirisYap";
            btnGirisYap.Size = new Size(320, 42);
            btnGirisYap.TabIndex = 8;
            btnGirisYap.Text = "Giriş Yap";
            btnGirisYap.UseVisualStyleBackColor = false;
            btnGirisYap.Click += btnGirisYap_Click;
            // 
            // btnKapat
            // 
            btnKapat.BackColor = Color.Transparent;
            btnKapat.Cursor = Cursors.Hand;
            btnKapat.FlatAppearance.BorderSize = 0;
            btnKapat.FlatAppearance.MouseOverBackColor = Color.FromArgb(226, 232, 240);
            btnKapat.FlatStyle = FlatStyle.Flat;
            btnKapat.Font = new Font("Segoe UI", 9F);
            btnKapat.ForeColor = Color.FromArgb(100, 116, 139);
            btnKapat.Location = new Point(268, 322);
            btnKapat.Name = "btnKapat";
            btnKapat.Size = new Size(320, 30);
            btnKapat.TabIndex = 9;
            btnKapat.Text = "Uygulamayı Kapat";
            btnKapat.UseVisualStyleBackColor = false;
            btnKapat.Click += btnKapat_Click;
            // 
            // YoneticiGirisForm
            // 
            AcceptButton = btnGirisYap;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(241, 245, 249);
            ClientSize = new Size(630, 380);
            Controls.Add(btnKapat);
            Controls.Add(btnGirisYap);
            Controls.Add(chkSifreGoster);
            Controls.Add(txtSifre);
            Controls.Add(lblSifre);
            Controls.Add(txtEposta);
            Controls.Add(lblEposta);
            Controls.Add(lblAltBilgi);
            Controls.Add(lblGirisBaslik);
            Controls.Add(pnlSolMenu);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "YoneticiGirisForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Personel Takip Sistemi - Yönetici Girişi";
            Load += YoneticiGirisForm_Load;
            pnlSolMenu.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
    }
}