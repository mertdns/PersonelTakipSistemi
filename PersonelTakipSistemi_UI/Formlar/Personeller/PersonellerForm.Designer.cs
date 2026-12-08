namespace PersonelTakipSistemi_UI.Formlar.Personeller
{
    partial class PersonellerForm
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            txtAd = new TextBox();
            txtSoyad = new TextBox();
            txtMaas = new TextBox();
            rctAdresDetay = new RichTextBox();
            lblAdresDetay = new Label();
            btnKaydet = new Button();
            dgwVeriler = new DataGridView();
            cmbBolumler = new ComboBox();
            lblBolumler = new Label();
            grbPersonelBilgileri = new GroupBox();
            grbAdresBilgileri = new GroupBox();
            txtMahalle = new TextBox();
            txtIlce = new TextBox();
            txtSehir = new TextBox();
            cmsFormStrip = new ContextMenuStrip(components);
            btnYeniBolumOlustur = new ToolStripMenuItem();
            grbPersonelResim = new GroupBox();
            btnResimTemizle = new Button();
            btnResimSec = new Button();
            pcbPersonelResim = new PictureBox();
            ofdResim = new OpenFileDialog();
            ((System.ComponentModel.ISupportInitialize)dgwVeriler).BeginInit();
            grbPersonelBilgileri.SuspendLayout();
            grbAdresBilgileri.SuspendLayout();
            cmsFormStrip.SuspendLayout();
            grbPersonelResim.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pcbPersonelResim).BeginInit();
            SuspendLayout();
            // 
            // txtAd
            // 
            txtAd.Location = new Point(47, 60);
            txtAd.Margin = new Padding(3, 4, 3, 4);
            txtAd.Name = "txtAd";
            txtAd.PlaceholderText = "Ad";
            txtAd.Size = new Size(289, 27);
            txtAd.TabIndex = 0;
            // 
            // txtSoyad
            // 
            txtSoyad.Location = new Point(47, 121);
            txtSoyad.Margin = new Padding(3, 4, 3, 4);
            txtSoyad.Name = "txtSoyad";
            txtSoyad.PlaceholderText = "Soyad";
            txtSoyad.Size = new Size(289, 27);
            txtSoyad.TabIndex = 1;
            // 
            // txtMaas
            // 
            txtMaas.Location = new Point(47, 188);
            txtMaas.Margin = new Padding(3, 4, 3, 4);
            txtMaas.Name = "txtMaas";
            txtMaas.PlaceholderText = "Maaş";
            txtMaas.Size = new Size(289, 27);
            txtMaas.TabIndex = 2;
            // 
            // rctAdresDetay
            // 
            rctAdresDetay.Location = new Point(37, 253);
            rctAdresDetay.Margin = new Padding(3, 4, 3, 4);
            rctAdresDetay.MaxLength = 250;
            rctAdresDetay.Name = "rctAdresDetay";
            rctAdresDetay.Size = new Size(289, 127);
            rctAdresDetay.TabIndex = 3;
            rctAdresDetay.Text = "";
            // 
            // lblAdresDetay
            // 
            lblAdresDetay.AutoSize = true;
            lblAdresDetay.Location = new Point(37, 229);
            lblAdresDetay.Name = "lblAdresDetay";
            lblAdresDetay.Size = new Size(51, 20);
            lblAdresDetay.TabIndex = 4;
            lblAdresDetay.Text = "Detay:";
            // 
            // btnKaydet
            // 
            btnKaydet.BackColor = Color.FromArgb(255, 192, 192);
            btnKaydet.Location = new Point(406, 848);
            btnKaydet.Margin = new Padding(3, 4, 3, 4);
            btnKaydet.Name = "btnKaydet";
            btnKaydet.Size = new Size(298, 63);
            btnKaydet.TabIndex = 5;
            btnKaydet.Text = "Personel Kaydet";
            btnKaydet.UseVisualStyleBackColor = false;
            btnKaydet.Click += btnKaydet_Click;
            // 
            // dgwVeriler
            // 
            dgwVeriler.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgwVeriler.Location = new Point(444, 281);
            dgwVeriler.Margin = new Padding(3, 4, 3, 4);
            dgwVeriler.Name = "dgwVeriler";
            dgwVeriler.RowHeadersWidth = 51;
            dgwVeriler.Size = new Size(624, 549);
            dgwVeriler.TabIndex = 6;
            dgwVeriler.CellDoubleClick += dgwVeriler_CellDoubleClick;
            // 
            // cmbBolumler
            // 
            cmbBolumler.FormattingEnabled = true;
            cmbBolumler.Location = new Point(47, 279);
            cmbBolumler.Margin = new Padding(3, 4, 3, 4);
            cmbBolumler.Name = "cmbBolumler";
            cmbBolumler.Size = new Size(138, 28);
            cmbBolumler.TabIndex = 7;
            // 
            // lblBolumler
            // 
            lblBolumler.AutoSize = true;
            lblBolumler.Location = new Point(47, 252);
            lblBolumler.Name = "lblBolumler";
            lblBolumler.Size = new Size(114, 20);
            lblBolumler.TabIndex = 8;
            lblBolumler.Text = "Personel Bölüm:";
            // 
            // grbPersonelBilgileri
            // 
            grbPersonelBilgileri.BackColor = SystemColors.ControlLight;
            grbPersonelBilgileri.Controls.Add(txtAd);
            grbPersonelBilgileri.Controls.Add(txtSoyad);
            grbPersonelBilgileri.Controls.Add(txtMaas);
            grbPersonelBilgileri.Controls.Add(lblBolumler);
            grbPersonelBilgileri.Controls.Add(cmbBolumler);
            grbPersonelBilgileri.Location = new Point(31, 29);
            grbPersonelBilgileri.Margin = new Padding(3, 4, 3, 4);
            grbPersonelBilgileri.Name = "grbPersonelBilgileri";
            grbPersonelBilgileri.Padding = new Padding(3, 4, 3, 4);
            grbPersonelBilgileri.Size = new Size(391, 336);
            grbPersonelBilgileri.TabIndex = 11;
            grbPersonelBilgileri.TabStop = false;
            grbPersonelBilgileri.Text = "Personel Bilgileri";
            // 
            // grbAdresBilgileri
            // 
            grbAdresBilgileri.BackColor = SystemColors.GradientInactiveCaption;
            grbAdresBilgileri.Controls.Add(txtMahalle);
            grbAdresBilgileri.Controls.Add(txtIlce);
            grbAdresBilgileri.Controls.Add(txtSehir);
            grbAdresBilgileri.Controls.Add(rctAdresDetay);
            grbAdresBilgileri.Controls.Add(lblAdresDetay);
            grbAdresBilgileri.Location = new Point(31, 391);
            grbAdresBilgileri.Margin = new Padding(3, 4, 3, 4);
            grbAdresBilgileri.Name = "grbAdresBilgileri";
            grbAdresBilgileri.Padding = new Padding(3, 4, 3, 4);
            grbAdresBilgileri.Size = new Size(391, 439);
            grbAdresBilgileri.TabIndex = 12;
            grbAdresBilgileri.TabStop = false;
            grbAdresBilgileri.Text = "Adres Bilgileri";
            // 
            // txtMahalle
            // 
            txtMahalle.Location = new Point(37, 152);
            txtMahalle.Margin = new Padding(3, 4, 3, 4);
            txtMahalle.Name = "txtMahalle";
            txtMahalle.PlaceholderText = "Mahalle";
            txtMahalle.Size = new Size(289, 27);
            txtMahalle.TabIndex = 7;
            // 
            // txtIlce
            // 
            txtIlce.Location = new Point(37, 97);
            txtIlce.Margin = new Padding(3, 4, 3, 4);
            txtIlce.Name = "txtIlce";
            txtIlce.PlaceholderText = "İlçe";
            txtIlce.Size = new Size(289, 27);
            txtIlce.TabIndex = 6;
            // 
            // txtSehir
            // 
            txtSehir.Location = new Point(37, 43);
            txtSehir.Margin = new Padding(3, 4, 3, 4);
            txtSehir.Name = "txtSehir";
            txtSehir.PlaceholderText = "İl";
            txtSehir.Size = new Size(289, 27);
            txtSehir.TabIndex = 5;
            // 
            // cmsFormStrip
            // 
            cmsFormStrip.ImageScalingSize = new Size(20, 20);
            cmsFormStrip.Items.AddRange(new ToolStripItem[] { btnYeniBolumOlustur });
            cmsFormStrip.Name = "contextMenuStrip1";
            cmsFormStrip.Size = new Size(204, 28);
            // 
            // btnYeniBolumOlustur
            // 
            btnYeniBolumOlustur.Name = "btnYeniBolumOlustur";
            btnYeniBolumOlustur.Size = new Size(203, 24);
            btnYeniBolumOlustur.Text = "Yeni Bölüm Oluştur";
            btnYeniBolumOlustur.Click += btnYeniBolumOlustur_Click;
            // 
            // grbPersonelResim
            // 
            grbPersonelResim.BackColor = Color.OldLace;
            grbPersonelResim.Controls.Add(btnResimTemizle);
            grbPersonelResim.Controls.Add(btnResimSec);
            grbPersonelResim.Controls.Add(pcbPersonelResim);
            grbPersonelResim.Location = new Point(444, 29);
            grbPersonelResim.Name = "grbPersonelResim";
            grbPersonelResim.Size = new Size(623, 228);
            grbPersonelResim.TabIndex = 13;
            grbPersonelResim.TabStop = false;
            grbPersonelResim.Text = "groupBox1";
            // 
            // btnResimTemizle
            // 
            btnResimTemizle.Location = new Point(297, 131);
            btnResimTemizle.Margin = new Padding(3, 4, 3, 4);
            btnResimTemizle.Name = "btnResimTemizle";
            btnResimTemizle.Size = new Size(224, 36);
            btnResimTemizle.TabIndex = 13;
            btnResimTemizle.Text = "Fotoğrafı Kaldır";
            btnResimTemizle.UseVisualStyleBackColor = true;
            btnResimTemizle.Click += btnResimTemizle_Click;
            // 
            // btnResimSec
            // 
            btnResimSec.Location = new Point(297, 87);
            btnResimSec.Margin = new Padding(3, 4, 3, 4);
            btnResimSec.Name = "btnResimSec";
            btnResimSec.Size = new Size(224, 36);
            btnResimSec.TabIndex = 12;
            btnResimSec.Text = "Fotoğraf Ekle";
            btnResimSec.UseVisualStyleBackColor = true;
            btnResimSec.Click += btnResimSec_Click;
            // 
            // pcbPersonelResim
            // 
            pcbPersonelResim.BorderStyle = BorderStyle.FixedSingle;
            pcbPersonelResim.Location = new Point(157, 59);
            pcbPersonelResim.Margin = new Padding(3, 4, 3, 4);
            pcbPersonelResim.Name = "pcbPersonelResim";
            pcbPersonelResim.Size = new Size(103, 144);
            pcbPersonelResim.SizeMode = PictureBoxSizeMode.Zoom;
            pcbPersonelResim.TabIndex = 11;
            pcbPersonelResim.TabStop = false;
            // 
            // ofdResim
            // 
            ofdResim.FileName = "openFileDialog1";
            ofdResim.Filter = "Resim Dosyaları|*.jpg;*.jpeg;*.png;*.bmp";
            ofdResim.Title = "Personel Fotoğrafı Seç";
            // 
            // PersonellerForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1091, 927);
            ContextMenuStrip = cmsFormStrip;
            Controls.Add(grbPersonelResim);
            Controls.Add(grbAdresBilgileri);
            Controls.Add(grbPersonelBilgileri);
            Controls.Add(btnKaydet);
            Controls.Add(dgwVeriler);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(3, 4, 3, 4);
            MaximizeBox = false;
            Name = "PersonellerForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Personel İşlemleri";
            Load += PersonellerForm_Load;
            ((System.ComponentModel.ISupportInitialize)dgwVeriler).EndInit();
            grbPersonelBilgileri.ResumeLayout(false);
            grbPersonelBilgileri.PerformLayout();
            grbAdresBilgileri.ResumeLayout(false);
            grbAdresBilgileri.PerformLayout();
            cmsFormStrip.ResumeLayout(false);
            grbPersonelResim.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pcbPersonelResim).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private TextBox txtAd;
        private TextBox txtSoyad;
        private TextBox txtMaas;
        private RichTextBox rctAdresDetay;
        private Label lblAdresDetay;
        private Button btnKaydet;
        private DataGridView dgwVeriler;
        private ComboBox cmbBolumler;
        private Label lblBolumler;
        private GroupBox grbPersonelBilgileri;
        private GroupBox grbAdresBilgileri;
        private TextBox txtSehir;
        private TextBox txtMahalle;
        private TextBox txtIlce;
        private ContextMenuStrip cmsFormStrip;
        private ToolStripMenuItem btnYeniBolumOlustur;
        private GroupBox grbPersonelResim;
        private Button btnResimTemizle;
        private Button btnResimSec;
        private PictureBox pcbPersonelResim;
        private OpenFileDialog ofdResim;
    }
}