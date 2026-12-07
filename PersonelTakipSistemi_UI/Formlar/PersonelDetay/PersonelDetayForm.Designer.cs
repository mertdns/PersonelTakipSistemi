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
            pbPersonelResim = new PictureBox();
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
            ((System.ComponentModel.ISupportInitialize)pbPersonelResim).BeginInit();
            grpAdres.SuspendLayout();
            SuspendLayout();
            // 
            // pnlUstBilgi
            // 
            pnlUstBilgi.BorderStyle = BorderStyle.FixedSingle;
            pnlUstBilgi.Controls.Add(chkDuzenle);
            pnlUstBilgi.Controls.Add(txtPersonelId);
            pnlUstBilgi.Controls.Add(lblPersonelId);
            pnlUstBilgi.Location = new Point(12, 12);
            pnlUstBilgi.Name = "pnlUstBilgi";
            pnlUstBilgi.Size = new Size(762, 42);
            pnlUstBilgi.TabIndex = 0;
            // 
            // chkDuzenle
            // 
            chkDuzenle.AutoSize = true;
            chkDuzenle.Checked = true;
            chkDuzenle.CheckState = CheckState.Checked;
            chkDuzenle.Location = new Point(625, 11);
            chkDuzenle.Name = "chkDuzenle";
            chkDuzenle.Size = new Size(111, 19);
            chkDuzenle.TabIndex = 2;
            chkDuzenle.Text = "Düzenlemeyi Aç";
            chkDuzenle.UseVisualStyleBackColor = true;
            chkDuzenle.CheckedChanged += chkDuzenle_CheckedChanged;
            // 
            // txtPersonelId
            // 
            txtPersonelId.BorderStyle = BorderStyle.None;
            txtPersonelId.Location = new Point(87, 13);
            txtPersonelId.Name = "txtPersonelId";
            txtPersonelId.ReadOnly = true;
            txtPersonelId.Size = new Size(270, 16);
            txtPersonelId.TabIndex = 1;
            txtPersonelId.TabStop = false;
            // 
            // lblPersonelId
            // 
            lblPersonelId.AutoSize = true;
            lblPersonelId.Location = new Point(12, 12);
            lblPersonelId.Name = "lblPersonelId";
            lblPersonelId.Size = new Size(72, 15);
            lblPersonelId.TabIndex = 0;
            lblPersonelId.Text = "Personel ID :";
            // 
            // grpPersonel
            // 
            grpPersonel.Controls.Add(txtMaas);
            grpPersonel.Controls.Add(btnResimTemizle);
            grpPersonel.Controls.Add(btnResimSec);
            grpPersonel.Controls.Add(pbPersonelResim);
            grpPersonel.Controls.Add(cmbBolumler);
            grpPersonel.Controls.Add(txtSoyad);
            grpPersonel.Controls.Add(txtAd);
            grpPersonel.Controls.Add(lblMaas);
            grpPersonel.Controls.Add(lblBolum);
            grpPersonel.Controls.Add(lblSoyad);
            grpPersonel.Controls.Add(lblAd);
            grpPersonel.Location = new Point(12, 64);
            grpPersonel.Name = "grpPersonel";
            grpPersonel.Size = new Size(410, 260);
            grpPersonel.TabIndex = 1;
            grpPersonel.TabStop = false;
            grpPersonel.Text = "Personel Bilgileri";
            // 
            // txtMaas
            // 
            txtMaas.Location = new Point(85, 143);
            txtMaas.MaxLength = 50;
            txtMaas.Name = "txtMaas";
            txtMaas.Size = new Size(175, 23);
            txtMaas.TabIndex = 6;
            // 
            // btnResimTemizle
            // 
            btnResimTemizle.Location = new Point(278, 207);
            btnResimTemizle.Name = "btnResimTemizle";
            btnResimTemizle.Size = new Size(115, 26);
            btnResimTemizle.TabIndex = 10;
            btnResimTemizle.Text = "Fotoğrafı Kaldır";
            btnResimTemizle.UseVisualStyleBackColor = true;
            // 
            // btnResimSec
            // 
            btnResimSec.Location = new Point(278, 175);
            btnResimSec.Name = "btnResimSec";
            btnResimSec.Size = new Size(115, 26);
            btnResimSec.TabIndex = 9;
            btnResimSec.Text = "Fotoğraf Değiştir";
            btnResimSec.UseVisualStyleBackColor = true;
            // 
            // pbPersonelResim
            // 
            pbPersonelResim.BorderStyle = BorderStyle.FixedSingle;
            pbPersonelResim.Location = new Point(278, 29);
            pbPersonelResim.Name = "pbPersonelResim";
            pbPersonelResim.Size = new Size(115, 138);
            pbPersonelResim.SizeMode = PictureBoxSizeMode.Zoom;
            pbPersonelResim.TabIndex = 8;
            pbPersonelResim.TabStop = false;
            // 
            // cmbBolumler
            // 
            cmbBolumler.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbBolumler.FormattingEnabled = true;
            cmbBolumler.Location = new Point(85, 105);
            cmbBolumler.Name = "cmbBolumler";
            cmbBolumler.Size = new Size(175, 23);
            cmbBolumler.TabIndex = 5;
            // 
            // txtSoyad
            // 
            txtSoyad.Location = new Point(85, 67);
            txtSoyad.MaxLength = 50;
            txtSoyad.Name = "txtSoyad";
            txtSoyad.Size = new Size(175, 23);
            txtSoyad.TabIndex = 3;
            // 
            // txtAd
            // 
            txtAd.Location = new Point(85, 29);
            txtAd.MaxLength = 50;
            txtAd.Name = "txtAd";
            txtAd.Size = new Size(175, 23);
            txtAd.TabIndex = 1;
            // 
            // lblMaas
            // 
            lblMaas.AutoSize = true;
            lblMaas.Location = new Point(15, 146);
            lblMaas.Name = "lblMaas";
            lblMaas.Size = new Size(41, 15);
            lblMaas.TabIndex = 6;
            lblMaas.Text = "Maaş :";
            // 
            // lblBolum
            // 
            lblBolum.AutoSize = true;
            lblBolum.Location = new Point(15, 108);
            lblBolum.Name = "lblBolum";
            lblBolum.Size = new Size(48, 15);
            lblBolum.TabIndex = 4;
            lblBolum.Text = "Bölüm :";
            // 
            // lblSoyad
            // 
            lblSoyad.AutoSize = true;
            lblSoyad.Location = new Point(15, 70);
            lblSoyad.Name = "lblSoyad";
            lblSoyad.Size = new Size(45, 15);
            lblSoyad.TabIndex = 2;
            lblSoyad.Text = "Soyad :";
            // 
            // lblAd
            // 
            lblAd.AutoSize = true;
            lblAd.Location = new Point(15, 32);
            lblAd.Name = "lblAd";
            lblAd.Size = new Size(28, 15);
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
            grpAdres.Location = new Point(434, 64);
            grpAdres.Name = "grpAdres";
            grpAdres.Size = new Size(340, 260);
            grpAdres.TabIndex = 2;
            grpAdres.TabStop = false;
            grpAdres.Text = "Adres Bilgileri";
            // 
            // txtDetay
            // 
            txtDetay.Location = new Point(85, 165);
            txtDetay.MaxLength = 250;
            txtDetay.Multiline = true;
            txtDetay.Name = "txtDetay";
            txtDetay.ScrollBars = ScrollBars.Vertical;
            txtDetay.Size = new Size(235, 75);
            txtDetay.TabIndex = 9;
            // 
            // txtMahalle
            // 
            txtMahalle.Location = new Point(85, 131);
            txtMahalle.MaxLength = 50;
            txtMahalle.Name = "txtMahalle";
            txtMahalle.Size = new Size(235, 23);
            txtMahalle.TabIndex = 7;
            // 
            // txtIlce
            // 
            txtIlce.Location = new Point(85, 97);
            txtIlce.MaxLength = 50;
            txtIlce.Name = "txtIlce";
            txtIlce.Size = new Size(235, 23);
            txtIlce.TabIndex = 5;
            // 
            // txtIl
            // 
            txtIl.Location = new Point(85, 63);
            txtIl.MaxLength = 50;
            txtIl.Name = "txtIl";
            txtIl.Size = new Size(235, 23);
            txtIl.TabIndex = 3;
            // 
            // txtUlke
            // 
            txtUlke.Location = new Point(85, 29);
            txtUlke.MaxLength = 50;
            txtUlke.Name = "txtUlke";
            txtUlke.Size = new Size(235, 23);
            txtUlke.TabIndex = 1;
            // 
            // lblDetay
            // 
            lblDetay.AutoSize = true;
            lblDetay.Location = new Point(15, 168);
            lblDetay.Name = "lblDetay";
            lblDetay.Size = new Size(43, 15);
            lblDetay.TabIndex = 8;
            lblDetay.Text = "Detay :";
            // 
            // lblMahalle
            // 
            lblMahalle.AutoSize = true;
            lblMahalle.Location = new Point(15, 134);
            lblMahalle.Name = "lblMahalle";
            lblMahalle.Size = new Size(55, 15);
            lblMahalle.TabIndex = 6;
            lblMahalle.Text = "Mahalle :";
            // 
            // lblIlce
            // 
            lblIlce.AutoSize = true;
            lblIlce.Location = new Point(15, 100);
            lblIlce.Name = "lblIlce";
            lblIlce.Size = new Size(31, 15);
            lblIlce.TabIndex = 4;
            lblIlce.Text = "İlçe :";
            // 
            // lblIl
            // 
            lblIl.AutoSize = true;
            lblIl.Location = new Point(15, 66);
            lblIl.Name = "lblIl";
            lblIl.Size = new Size(19, 15);
            lblIl.TabIndex = 2;
            lblIl.Text = "İl :";
            // 
            // lblUlke
            // 
            lblUlke.AutoSize = true;
            lblUlke.Location = new Point(15, 32);
            lblUlke.Name = "lblUlke";
            lblUlke.Size = new Size(36, 15);
            lblUlke.TabIndex = 0;
            lblUlke.Text = "Ülke :";
            // 
            // btnSil
            // 
            btnSil.BackColor = Color.Firebrick;
            btnSil.FlatStyle = FlatStyle.Flat;
            btnSil.ForeColor = Color.White;
            btnSil.Location = new Point(12, 338);
            btnSil.Name = "btnSil";
            btnSil.Size = new Size(115, 32);
            btnSil.TabIndex = 3;
            btnSil.Text = "Personeli Sil";
            btnSil.UseVisualStyleBackColor = false;
            // 
            // btnGuncelle
            // 
            btnGuncelle.Enabled = false;
            btnGuncelle.Location = new Point(558, 338);
            btnGuncelle.Name = "btnGuncelle";
            btnGuncelle.Size = new Size(105, 32);
            btnGuncelle.TabIndex = 4;
            btnGuncelle.Text = "Güncelle";
            btnGuncelle.UseVisualStyleBackColor = true;
            // 
            // btnKapat
            // 
            btnKapat.DialogResult = DialogResult.Cancel;
            btnKapat.Location = new Point(669, 338);
            btnKapat.Name = "btnKapat";
            btnKapat.Size = new Size(105, 32);
            btnKapat.TabIndex = 5;
            btnKapat.Text = "Kapat";
            btnKapat.UseVisualStyleBackColor = true;
            btnKapat.Click += btnKapat_Click;
            // 
            // ofdResim
            // 
            ofdResim.Filter = "Resim Dosyaları|.jpg;.jpeg;.png";
            ofdResim.Title = "Personel Fotoğrafı Seç";
            // 
            // PersonelDetayForm
            // 
            AcceptButton = btnGuncelle;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = btnKapat;
            ClientSize = new Size(786, 384);
            Controls.Add(btnKapat);
            Controls.Add(btnGuncelle);
            Controls.Add(btnSil);
            Controls.Add(grpAdres);
            Controls.Add(grpPersonel);
            Controls.Add(pnlUstBilgi);
            FormBorderStyle = FormBorderStyle.FixedDialog;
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
            ((System.ComponentModel.ISupportInitialize)pbPersonelResim).EndInit();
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
        private System.Windows.Forms.PictureBox pbPersonelResim;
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