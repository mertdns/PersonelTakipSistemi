namespace PersonelTakipSistemi_UI.Formlar.PersonelDetay
{
    partial class PersonelDetayForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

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
            pnlUstBilgi = new Panel();
            chkDuzenle = new CheckBox();
            txtPersonelId = new TextBox();
            lblPersonelId = new Label();
            grpPersonel = new GroupBox();
            txtMaas = new TextBox();
            btnResimTemizle = new Button();
            btnResimSec = new Button();
            pcbPersonelResim = new PictureBox();
            cmbBolumler = new ComboBox();
            txtSoyad = new TextBox();
            txtAd = new TextBox();
            lblMaas = new Label();
            lblBolum = new Label();
            lblSoyad = new Label();
            lblAd = new Label();
            grpAdres = new GroupBox();
            txtDetay = new TextBox();
            txtMahalle = new TextBox();
            txtIlce = new TextBox();
            txtIl = new TextBox();
            txtUlke = new TextBox();
            lblDetay = new Label();
            lblMahalle = new Label();
            lblIlce = new Label();
            lblIl = new Label();
            lblUlke = new Label();
            btnSil = new Button();
            btnGuncelle = new Button();
            btnKapat = new Button();
            ofdResim = new OpenFileDialog();
            pnlUstBilgi.SuspendLayout();
            grpPersonel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pcbPersonelResim).BeginInit();
            grpAdres.SuspendLayout();
            SuspendLayout();
            // 
            // pnlUstBilgi
            // 
            pnlUstBilgi.BorderStyle = BorderStyle.FixedSingle;
            pnlUstBilgi.Controls.Add(chkDuzenle);
            pnlUstBilgi.Controls.Add(txtPersonelId);
            pnlUstBilgi.Controls.Add(lblPersonelId);
            pnlUstBilgi.Location = new Point(14, 16);
            pnlUstBilgi.Margin = new Padding(3, 4, 3, 4);
            pnlUstBilgi.Name = "pnlUstBilgi";
            pnlUstBilgi.Size = new Size(871, 55);
            pnlUstBilgi.TabIndex = 0;
            // 
            // chkDuzenle
            // 
            chkDuzenle.AutoSize = true;
            chkDuzenle.Location = new Point(714, 15);
            chkDuzenle.Margin = new Padding(3, 4, 3, 4);
            chkDuzenle.Name = "chkDuzenle";
            chkDuzenle.Size = new Size(138, 24);
            chkDuzenle.TabIndex = 2;
            chkDuzenle.Text = "Düzenlemeyi Aç";
            chkDuzenle.UseVisualStyleBackColor = true;
            chkDuzenle.CheckedChanged += chkDuzenle_CheckedChanged;
            // 
            // txtPersonelId
            // 
            txtPersonelId.BorderStyle = BorderStyle.None;
            txtPersonelId.Location = new Point(99, 17);
            txtPersonelId.Margin = new Padding(3, 4, 3, 4);
            txtPersonelId.Name = "txtPersonelId";
            txtPersonelId.ReadOnly = true;
            txtPersonelId.Size = new Size(309, 20);
            txtPersonelId.TabIndex = 1;
            txtPersonelId.TabStop = false;
            // 
            // lblPersonelId
            // 
            lblPersonelId.AutoSize = true;
            lblPersonelId.Location = new Point(14, 16);
            lblPersonelId.Name = "lblPersonelId";
            lblPersonelId.Size = new Size(90, 20);
            lblPersonelId.TabIndex = 0;
            lblPersonelId.Text = "Personel ID :";
            // 
            // grpPersonel
            // 
            grpPersonel.Controls.Add(txtMaas);
            grpPersonel.Controls.Add(btnResimTemizle);
            grpPersonel.Controls.Add(btnResimSec);
            grpPersonel.Controls.Add(pcbPersonelResim);
            grpPersonel.Controls.Add(cmbBolumler);
            grpPersonel.Controls.Add(txtSoyad);
            grpPersonel.Controls.Add(txtAd);
            grpPersonel.Controls.Add(lblMaas);
            grpPersonel.Controls.Add(lblBolum);
            grpPersonel.Controls.Add(lblSoyad);
            grpPersonel.Controls.Add(lblAd);
            grpPersonel.Enabled = false;
            grpPersonel.Location = new Point(14, 85);
            grpPersonel.Margin = new Padding(3, 4, 3, 4);
            grpPersonel.Name = "grpPersonel";
            grpPersonel.Padding = new Padding(3, 4, 3, 4);
            grpPersonel.Size = new Size(469, 347);
            grpPersonel.TabIndex = 1;
            grpPersonel.TabStop = false;
            grpPersonel.Text = "Personel Bilgileri";
            // 
            // txtMaas
            // 
            txtMaas.Location = new Point(97, 191);
            txtMaas.Margin = new Padding(3, 4, 3, 4);
            txtMaas.MaxLength = 50;
            txtMaas.Name = "txtMaas";
            txtMaas.Size = new Size(199, 27);
            txtMaas.TabIndex = 6;
            txtMaas.TextChanged += AlanlarDegisti;
            // 
            // btnResimTemizle
            // 
            btnResimTemizle.Location = new Point(318, 276);
            btnResimTemizle.Margin = new Padding(3, 4, 3, 4);
            btnResimTemizle.Name = "btnResimTemizle";
            btnResimTemizle.Size = new Size(131, 35);
            btnResimTemizle.TabIndex = 10;
            btnResimTemizle.Text = "Fotoğrafı Kaldır";
            btnResimTemizle.UseVisualStyleBackColor = true;
            btnResimTemizle.Click += btnResimTemizle_Click;
            // 
            // btnResimSec
            // 
            btnResimSec.Location = new Point(318, 233);
            btnResimSec.Margin = new Padding(3, 4, 3, 4);
            btnResimSec.Name = "btnResimSec";
            btnResimSec.Size = new Size(131, 35);
            btnResimSec.TabIndex = 9;
            btnResimSec.Text = "Fotoğraf Değiştir";
            btnResimSec.UseVisualStyleBackColor = true;
            btnResimSec.Click += btnResimSec_Click;
            // 
            // pcbPersonelResim
            // 
            pcbPersonelResim.BorderStyle = BorderStyle.FixedSingle;
            pcbPersonelResim.Location = new Point(318, 39);
            pcbPersonelResim.Margin = new Padding(3, 4, 3, 4);
            pcbPersonelResim.Name = "pcbPersonelResim";
            pcbPersonelResim.Size = new Size(131, 183);
            pcbPersonelResim.SizeMode = PictureBoxSizeMode.Zoom;
            pcbPersonelResim.TabIndex = 8;
            pcbPersonelResim.TabStop = false;
            // 
            // cmbBolumler
            // 
            cmbBolumler.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbBolumler.FormattingEnabled = true;
            cmbBolumler.Location = new Point(97, 140);
            cmbBolumler.Margin = new Padding(3, 4, 3, 4);
            cmbBolumler.Name = "cmbBolumler";
            cmbBolumler.Size = new Size(199, 28);
            cmbBolumler.TabIndex = 5;
            // 
            // txtSoyad
            // 
            txtSoyad.Location = new Point(97, 89);
            txtSoyad.Margin = new Padding(3, 4, 3, 4);
            txtSoyad.MaxLength = 50;
            txtSoyad.Name = "txtSoyad";
            txtSoyad.Size = new Size(199, 27);
            txtSoyad.TabIndex = 3;
            txtSoyad.TextChanged += AlanlarDegisti;
            // 
            // txtAd
            // 
            txtAd.Location = new Point(97, 39);
            txtAd.Margin = new Padding(3, 4, 3, 4);
            txtAd.MaxLength = 50;
            txtAd.Name = "txtAd";
            txtAd.Size = new Size(199, 27);
            txtAd.TabIndex = 1;
            txtAd.TextChanged += AlanlarDegisti;
            // 
            // lblMaas
            // 
            lblMaas.AutoSize = true;
            lblMaas.Location = new Point(17, 195);
            lblMaas.Name = "lblMaas";
            lblMaas.Size = new Size(51, 20);
            lblMaas.TabIndex = 6;
            lblMaas.Text = "Maaş :";
            // 
            // lblBolum
            // 
            lblBolum.AutoSize = true;
            lblBolum.Location = new Point(17, 144);
            lblBolum.Name = "lblBolum";
            lblBolum.Size = new Size(59, 20);
            lblBolum.TabIndex = 4;
            lblBolum.Text = "Bölüm :";
            // 
            // lblSoyad
            // 
            lblSoyad.AutoSize = true;
            lblSoyad.Location = new Point(17, 93);
            lblSoyad.Name = "lblSoyad";
            lblSoyad.Size = new Size(57, 20);
            lblSoyad.TabIndex = 2;
            lblSoyad.Text = "Soyad :";
            // 
            // lblAd
            // 
            lblAd.AutoSize = true;
            lblAd.Location = new Point(17, 43);
            lblAd.Name = "lblAd";
            lblAd.Size = new Size(35, 20);
            lblAd.TabIndex = 0;
            lblAd.Text = "Ad :";
            // 
            // grpAdres
            // 
            grpAdres.Controls.Add(txtDetay);
            grpAdres.Controls.Add(txtMahalle);
            grpAdres.Controls.Add(txtIlce);
            grpAdres.Controls.Add(txtIl);
            grpAdres.Controls.Add(txtUlke);
            grpAdres.Controls.Add(lblDetay);
            grpAdres.Controls.Add(lblMahalle);
            grpAdres.Controls.Add(lblIlce);
            grpAdres.Controls.Add(lblIl);
            grpAdres.Controls.Add(lblUlke);
            grpAdres.Enabled = false;
            grpAdres.Location = new Point(496, 85);
            grpAdres.Margin = new Padding(3, 4, 3, 4);
            grpAdres.Name = "grpAdres";
            grpAdres.Padding = new Padding(3, 4, 3, 4);
            grpAdres.Size = new Size(389, 347);
            grpAdres.TabIndex = 2;
            grpAdres.TabStop = false;
            grpAdres.Text = "Adres Bilgileri";
            grpAdres.TextChanged += AlanlarDegisti;
            // 
            // txtDetay
            // 
            txtDetay.Location = new Point(97, 220);
            txtDetay.Margin = new Padding(3, 4, 3, 4);
            txtDetay.MaxLength = 250;
            txtDetay.Multiline = true;
            txtDetay.Name = "txtDetay";
            txtDetay.ScrollBars = ScrollBars.Vertical;
            txtDetay.Size = new Size(268, 99);
            txtDetay.TabIndex = 9;
            txtDetay.TextChanged += AlanlarDegisti;
            // 
            // txtMahalle
            // 
            txtMahalle.Location = new Point(97, 175);
            txtMahalle.Margin = new Padding(3, 4, 3, 4);
            txtMahalle.MaxLength = 50;
            txtMahalle.Name = "txtMahalle";
            txtMahalle.Size = new Size(268, 27);
            txtMahalle.TabIndex = 7;
            txtMahalle.TextChanged += AlanlarDegisti;
            // 
            // txtIlce
            // 
            txtIlce.Location = new Point(97, 129);
            txtIlce.Margin = new Padding(3, 4, 3, 4);
            txtIlce.MaxLength = 50;
            txtIlce.Name = "txtIlce";
            txtIlce.Size = new Size(268, 27);
            txtIlce.TabIndex = 5;
            txtIlce.TextChanged += AlanlarDegisti;
            // 
            // txtIl
            // 
            txtIl.Location = new Point(97, 84);
            txtIl.Margin = new Padding(3, 4, 3, 4);
            txtIl.MaxLength = 50;
            txtIl.Name = "txtIl";
            txtIl.Size = new Size(268, 27);
            txtIl.TabIndex = 3;
            txtIl.TextChanged += AlanlarDegisti;
            // 
            // txtUlke
            // 
            txtUlke.Location = new Point(97, 39);
            txtUlke.Margin = new Padding(3, 4, 3, 4);
            txtUlke.MaxLength = 50;
            txtUlke.Name = "txtUlke";
            txtUlke.Size = new Size(268, 27);
            txtUlke.TabIndex = 1;
            txtUlke.TextChanged += AlanlarDegisti;
            // 
            // lblDetay
            // 
            lblDetay.AutoSize = true;
            lblDetay.Location = new Point(17, 224);
            lblDetay.Name = "lblDetay";
            lblDetay.Size = new Size(55, 20);
            lblDetay.TabIndex = 8;
            lblDetay.Text = "Detay :";
            // 
            // lblMahalle
            // 
            lblMahalle.AutoSize = true;
            lblMahalle.Location = new Point(17, 179);
            lblMahalle.Name = "lblMahalle";
            lblMahalle.Size = new Size(69, 20);
            lblMahalle.TabIndex = 6;
            lblMahalle.Text = "Mahalle :";
            // 
            // lblIlce
            // 
            lblIlce.AutoSize = true;
            lblIlce.Location = new Point(17, 133);
            lblIlce.Name = "lblIlce";
            lblIlce.Size = new Size(39, 20);
            lblIlce.TabIndex = 4;
            lblIlce.Text = "İlçe :";
            // 
            // lblIl
            // 
            lblIl.AutoSize = true;
            lblIl.Location = new Point(17, 88);
            lblIl.Name = "lblIl";
            lblIl.Size = new Size(24, 20);
            lblIl.TabIndex = 2;
            lblIl.Text = "İl :";
            // 
            // lblUlke
            // 
            lblUlke.AutoSize = true;
            lblUlke.Location = new Point(17, 43);
            lblUlke.Name = "lblUlke";
            lblUlke.Size = new Size(45, 20);
            lblUlke.TabIndex = 0;
            lblUlke.Text = "Ülke :";
            // 
            // btnSil
            // 
            btnSil.BackColor = Color.Firebrick;
            btnSil.FlatStyle = FlatStyle.Flat;
            btnSil.ForeColor = Color.White;
            btnSil.Location = new Point(14, 451);
            btnSil.Margin = new Padding(3, 4, 3, 4);
            btnSil.Name = "btnSil";
            btnSil.Size = new Size(131, 43);
            btnSil.TabIndex = 3;
            btnSil.Text = "Personeli Sil";
            btnSil.UseVisualStyleBackColor = false;
            btnSil.Click += btnSil_Click;
            // 
            // btnGuncelle
            // 
            btnGuncelle.Enabled = false;
            btnGuncelle.Location = new Point(638, 451);
            btnGuncelle.Margin = new Padding(3, 4, 3, 4);
            btnGuncelle.Name = "btnGuncelle";
            btnGuncelle.Size = new Size(120, 43);
            btnGuncelle.TabIndex = 4;
            btnGuncelle.Text = "Güncelle";
            btnGuncelle.UseVisualStyleBackColor = true;
            btnGuncelle.Click += btnGuncelle_Click;
            // 
            // btnKapat
            // 
            btnKapat.DialogResult = DialogResult.Cancel;
            btnKapat.Location = new Point(765, 451);
            btnKapat.Margin = new Padding(3, 4, 3, 4);
            btnKapat.Name = "btnKapat";
            btnKapat.Size = new Size(120, 43);
            btnKapat.TabIndex = 5;
            btnKapat.Text = "Kapat";
            btnKapat.UseVisualStyleBackColor = true;
            btnKapat.Click += btnKapat_Click;
            // 
            // ofdResim
            // 
            ofdResim.Filter = "Resim Dosyaları|*.jpg;*.jpeg;*.png;*.bmp";
            ofdResim.Title = "Personel Fotoğrafı Seç";
            ofdResim.FileOk += ofdResim_FileOk;
            // 
            // PersonelDetayForm
            // 
            AcceptButton = btnGuncelle;
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = btnKapat;
            ClientSize = new Size(898, 512);
            Controls.Add(btnKapat);
            Controls.Add(btnGuncelle);
            Controls.Add(btnSil);
            Controls.Add(grpAdres);
            Controls.Add(grpPersonel);
            Controls.Add(pnlUstBilgi);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Margin = new Padding(3, 4, 3, 4);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "PersonelDetayForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Personel Detayları";
            Load += PersonelDetayForm_Load;
            pnlUstBilgi.ResumeLayout(false);
            pnlUstBilgi.PerformLayout();
            grpPersonel.ResumeLayout(false);
            grpPersonel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pcbPersonelResim).EndInit();
            grpAdres.ResumeLayout(false);
            grpAdres.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlUstBilgi;
        private System.Windows.Forms.Label lblPersonelId;
        private System.Windows.Forms.TextBox txtPersonelId;
        private System.Windows.Forms.CheckBox chkDuzenle;
        private System.Windows.Forms.GroupBox grpPersonel;
        private System.Windows.Forms.Label lblAd;
        private System.Windows.Forms.TextBox txtAd;
        private System.Windows.Forms.Label lblSoyad;
        private System.Windows.Forms.TextBox txtSoyad;
        private System.Windows.Forms.Label lblBolum;
        private System.Windows.Forms.ComboBox cmbBolumler;
        private System.Windows.Forms.Label lblMaas;
        private System.Windows.Forms.PictureBox pcbPersonelResim;
        private System.Windows.Forms.Button btnResimSec;
        private System.Windows.Forms.Button btnResimTemizle;
        private System.Windows.Forms.GroupBox grpAdres;
        private System.Windows.Forms.Label lblUlke;
        private System.Windows.Forms.TextBox txtUlke;
        private System.Windows.Forms.Label lblIl;
        private System.Windows.Forms.TextBox txtIl;
        private System.Windows.Forms.Label lblIlce;
        private System.Windows.Forms.TextBox txtIlce;
        private System.Windows.Forms.Label lblMahalle;
        private System.Windows.Forms.TextBox txtMahalle;
        private System.Windows.Forms.Label lblDetay;
        private System.Windows.Forms.TextBox txtDetay;
        private System.Windows.Forms.Button btnSil;
        private System.Windows.Forms.Button btnGuncelle;
        private System.Windows.Forms.Button btnKapat;
        private System.Windows.Forms.OpenFileDialog ofdResim;
        private TextBox txtMaas;
    }
}