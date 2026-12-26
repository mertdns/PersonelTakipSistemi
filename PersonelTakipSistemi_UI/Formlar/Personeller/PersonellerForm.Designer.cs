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
            txtBolumAra = new TextBox();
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
            grbPersonelAra = new GroupBox();
            btnAramayiTemizle = new Button();
            rdbBolumIleAra = new RadioButton();
            rdbAdIleAra = new RadioButton();
            btnPersonelAra = new Button();
            txtPersonelAra = new TextBox();
            ((System.ComponentModel.ISupportInitialize)dgwVeriler).BeginInit();
            grbPersonelBilgileri.SuspendLayout();
            grbAdresBilgileri.SuspendLayout();
            cmsFormStrip.SuspendLayout();
            grbPersonelResim.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pcbPersonelResim).BeginInit();
            grbPersonelAra.SuspendLayout();
            SuspendLayout();
            // 
            // txtAd
            // 
            txtAd.Location = new Point(41, 45);
            txtAd.Name = "txtAd";
            txtAd.PlaceholderText = "Ad";
            txtAd.Size = new Size(253, 23);
            txtAd.TabIndex = 0;
            // 
            // txtSoyad
            // 
            txtSoyad.Location = new Point(41, 91);
            txtSoyad.Name = "txtSoyad";
            txtSoyad.PlaceholderText = "Soyad";
            txtSoyad.Size = new Size(253, 23);
            txtSoyad.TabIndex = 1;
            // 
            // txtMaas
            // 
            txtMaas.Location = new Point(41, 141);
            txtMaas.Name = "txtMaas";
            txtMaas.PlaceholderText = "Maaş";
            txtMaas.Size = new Size(253, 23);
            txtMaas.TabIndex = 2;
            // 
            // rctAdresDetay
            // 
            rctAdresDetay.Location = new Point(32, 190);
            rctAdresDetay.MaxLength = 250;
            rctAdresDetay.Name = "rctAdresDetay";
            rctAdresDetay.Size = new Size(253, 96);
            rctAdresDetay.TabIndex = 3;
            rctAdresDetay.Text = "";
            // 
            // lblAdresDetay
            // 
            lblAdresDetay.AutoSize = true;
            lblAdresDetay.Location = new Point(32, 172);
            lblAdresDetay.Name = "lblAdresDetay";
            lblAdresDetay.Size = new Size(40, 15);
            lblAdresDetay.TabIndex = 4;
            lblAdresDetay.Text = "Detay:";
            // 
            // btnKaydet
            // 
            btnKaydet.BackColor = Color.FromArgb(255, 192, 192);
            btnKaydet.Font = new Font("Segoe UI", 11F);
            btnKaydet.Location = new Point(17, 615);
            btnKaydet.Name = "btnKaydet";
            btnKaydet.Size = new Size(342, 77);
            btnKaydet.TabIndex = 5;
            btnKaydet.Text = "Personel Kaydet";
            btnKaydet.UseVisualStyleBackColor = false;
            btnKaydet.Click += btnKaydet_Click;
            // 
            // dgwVeriler
            // 
            dgwVeriler.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgwVeriler.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgwVeriler.Location = new Point(374, 280);
            dgwVeriler.Name = "dgwVeriler";
            dgwVeriler.RowHeadersWidth = 51;
            dgwVeriler.Size = new Size(559, 412);
            dgwVeriler.TabIndex = 6;
            dgwVeriler.CellDoubleClick += dgwVeriler_CellDoubleClick;
            // 
            // cmbBolumler
            // 
            cmbBolumler.FormattingEnabled = true;
            cmbBolumler.Location = new Point(41, 209);
            cmbBolumler.Name = "cmbBolumler";
            cmbBolumler.Size = new Size(121, 23);
            cmbBolumler.TabIndex = 7;
            cmbBolumler.DropDown += cmbBolumler_DropDown;
            cmbBolumler.SelectionChangeCommitted += cmbBolumler_SelectionChangeCommitted;
            cmbBolumler.DropDownClosed += cmbBolumler_DropDownClosed;
            // 
            // lblBolumler
            // 
            lblBolumler.AutoSize = true;
            lblBolumler.Location = new Point(41, 189);
            lblBolumler.Name = "lblBolumler";
            lblBolumler.Size = new Size(93, 15);
            lblBolumler.TabIndex = 8;
            lblBolumler.Text = "Personel Bölüm:";
            // 
            // grbPersonelBilgileri
            // 
            grbPersonelBilgileri.BackColor = SystemColors.ControlLight;
            grbPersonelBilgileri.Controls.Add(txtBolumAra);
            grbPersonelBilgileri.Controls.Add(txtAd);
            grbPersonelBilgileri.Controls.Add(txtSoyad);
            grbPersonelBilgileri.Controls.Add(txtMaas);
            grbPersonelBilgileri.Controls.Add(lblBolumler);
            grbPersonelBilgileri.Controls.Add(cmbBolumler);
            grbPersonelBilgileri.Location = new Point(17, 22);
            grbPersonelBilgileri.Name = "grbPersonelBilgileri";
            grbPersonelBilgileri.Size = new Size(342, 252);
            grbPersonelBilgileri.TabIndex = 11;
            grbPersonelBilgileri.TabStop = false;
            grbPersonelBilgileri.Text = "Personel Bilgileri";
            // 
            // txtBolumAra
            // 
            txtBolumAra.Location = new Point(168, 209);
            txtBolumAra.Name = "txtBolumAra";
            txtBolumAra.PlaceholderText = "Bölüm Ara";
            txtBolumAra.Size = new Size(100, 23);
            txtBolumAra.TabIndex = 9;
            txtBolumAra.Visible = false;
            txtBolumAra.TextChanged += txtBolumAra_TextChanged;
            txtBolumAra.KeyDown += txtBolumAra_KeyDown;
            // 
            // grbAdresBilgileri
            // 
            grbAdresBilgileri.BackColor = SystemColors.GradientInactiveCaption;
            grbAdresBilgileri.Controls.Add(txtMahalle);
            grbAdresBilgileri.Controls.Add(txtIlce);
            grbAdresBilgileri.Controls.Add(txtSehir);
            grbAdresBilgileri.Controls.Add(rctAdresDetay);
            grbAdresBilgileri.Controls.Add(lblAdresDetay);
            grbAdresBilgileri.Location = new Point(17, 280);
            grbAdresBilgileri.Name = "grbAdresBilgileri";
            grbAdresBilgileri.Size = new Size(342, 329);
            grbAdresBilgileri.TabIndex = 12;
            grbAdresBilgileri.TabStop = false;
            grbAdresBilgileri.Text = "Adres Bilgileri";
            // 
            // txtMahalle
            // 
            txtMahalle.Location = new Point(32, 114);
            txtMahalle.Name = "txtMahalle";
            txtMahalle.PlaceholderText = "Mahalle";
            txtMahalle.Size = new Size(253, 23);
            txtMahalle.TabIndex = 7;
            // 
            // txtIlce
            // 
            txtIlce.Location = new Point(32, 73);
            txtIlce.Name = "txtIlce";
            txtIlce.PlaceholderText = "İlçe";
            txtIlce.Size = new Size(253, 23);
            txtIlce.TabIndex = 6;
            // 
            // txtSehir
            // 
            txtSehir.Location = new Point(32, 32);
            txtSehir.Name = "txtSehir";
            txtSehir.PlaceholderText = "İl";
            txtSehir.Size = new Size(253, 23);
            txtSehir.TabIndex = 5;
            // 
            // cmsFormStrip
            // 
            cmsFormStrip.ImageScalingSize = new Size(20, 20);
            cmsFormStrip.Items.AddRange(new ToolStripItem[] { btnYeniBolumOlustur });
            cmsFormStrip.Name = "contextMenuStrip1";
            cmsFormStrip.Size = new Size(177, 26);
            // 
            // btnYeniBolumOlustur
            // 
            btnYeniBolumOlustur.Name = "btnYeniBolumOlustur";
            btnYeniBolumOlustur.Size = new Size(176, 22);
            btnYeniBolumOlustur.Text = "Yeni Bölüm Oluştur";
            btnYeniBolumOlustur.Click += btnYeniBolumOlustur_Click;
            // 
            // grbPersonelResim
            // 
            grbPersonelResim.BackColor = Color.OldLace;
            grbPersonelResim.Controls.Add(btnResimTemizle);
            grbPersonelResim.Controls.Add(btnResimSec);
            grbPersonelResim.Controls.Add(pcbPersonelResim);
            grbPersonelResim.Location = new Point(375, 22);
            grbPersonelResim.Margin = new Padding(3, 2, 3, 2);
            grbPersonelResim.Name = "grbPersonelResim";
            grbPersonelResim.Padding = new Padding(3, 2, 3, 2);
            grbPersonelResim.Size = new Size(558, 171);
            grbPersonelResim.TabIndex = 13;
            grbPersonelResim.TabStop = false;
            grbPersonelResim.Text = "Resim Bilgisi";
            // 
            // btnResimTemizle
            // 
            btnResimTemizle.Location = new Point(257, 98);
            btnResimTemizle.Name = "btnResimTemizle";
            btnResimTemizle.Size = new Size(196, 27);
            btnResimTemizle.TabIndex = 13;
            btnResimTemizle.Text = "Fotoğrafı Kaldır";
            btnResimTemizle.UseVisualStyleBackColor = true;
            btnResimTemizle.Click += btnResimTemizle_Click;
            // 
            // btnResimSec
            // 
            btnResimSec.Location = new Point(257, 65);
            btnResimSec.Name = "btnResimSec";
            btnResimSec.Size = new Size(196, 27);
            btnResimSec.TabIndex = 12;
            btnResimSec.Text = "Fotoğraf Ekle";
            btnResimSec.UseVisualStyleBackColor = true;
            btnResimSec.Click += btnResimSec_Click;
            // 
            // pcbPersonelResim
            // 
            pcbPersonelResim.BorderStyle = BorderStyle.FixedSingle;
            pcbPersonelResim.Location = new Point(134, 44);
            pcbPersonelResim.Name = "pcbPersonelResim";
            pcbPersonelResim.Size = new Size(90, 108);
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
            // grbPersonelAra
            // 
            grbPersonelAra.BackColor = Color.LavenderBlush;
            grbPersonelAra.Controls.Add(btnAramayiTemizle);
            grbPersonelAra.Controls.Add(rdbBolumIleAra);
            grbPersonelAra.Controls.Add(rdbAdIleAra);
            grbPersonelAra.Controls.Add(btnPersonelAra);
            grbPersonelAra.Controls.Add(txtPersonelAra);
            grbPersonelAra.Location = new Point(375, 198);
            grbPersonelAra.Name = "grbPersonelAra";
            grbPersonelAra.Size = new Size(558, 76);
            grbPersonelAra.TabIndex = 14;
            grbPersonelAra.TabStop = false;
            grbPersonelAra.Text = "Personel Ara";
            // 
            // btnAramayiTemizle
            // 
            btnAramayiTemizle.BackColor = Color.Snow;
            btnAramayiTemizle.Enabled = false;
            btnAramayiTemizle.Font = new Font("Segoe UI", 8F);
            btnAramayiTemizle.Location = new Point(403, 33);
            btnAramayiTemizle.Name = "btnAramayiTemizle";
            btnAramayiTemizle.Size = new Size(139, 23);
            btnAramayiTemizle.TabIndex = 4;
            btnAramayiTemizle.Text = "Aramayı Temizle";
            btnAramayiTemizle.UseVisualStyleBackColor = false;
            btnAramayiTemizle.Click += btnAramayiTemizle_Click;
            // 
            // rdbBolumIleAra
            // 
            rdbBolumIleAra.AutoSize = true;
            rdbBolumIleAra.Location = new Point(288, 37);
            rdbBolumIleAra.Name = "rdbBolumIleAra";
            rdbBolumIleAra.Size = new Size(96, 19);
            rdbBolumIleAra.TabIndex = 3;
            rdbBolumIleAra.TabStop = true;
            rdbBolumIleAra.Text = "Bölüm İle Ara";
            rdbBolumIleAra.UseVisualStyleBackColor = true;
            // 
            // rdbAdIleAra
            // 
            rdbAdIleAra.AutoSize = true;
            rdbAdIleAra.Location = new Point(201, 37);
            rdbAdIleAra.Name = "rdbAdIleAra";
            rdbAdIleAra.Size = new Size(76, 19);
            rdbAdIleAra.TabIndex = 2;
            rdbAdIleAra.TabStop = true;
            rdbAdIleAra.Text = "Ad İle Ara";
            rdbAdIleAra.UseVisualStyleBackColor = true;
            // 
            // btnPersonelAra
            // 
            btnPersonelAra.BackColor = Color.Azure;
            btnPersonelAra.Font = new Font("Segoe UI", 8F);
            btnPersonelAra.Location = new Point(20, 51);
            btnPersonelAra.Name = "btnPersonelAra";
            btnPersonelAra.Size = new Size(165, 23);
            btnPersonelAra.TabIndex = 1;
            btnPersonelAra.Text = "Personel Ara";
            btnPersonelAra.UseVisualStyleBackColor = false;
            btnPersonelAra.Click += btnPersonelAra_Click;
            // 
            // txtPersonelAra
            // 
            txtPersonelAra.Location = new Point(20, 22);
            txtPersonelAra.Name = "txtPersonelAra";
            txtPersonelAra.PlaceholderText = "Personel Ara";
            txtPersonelAra.Size = new Size(165, 23);
            txtPersonelAra.TabIndex = 0;
            // 
            // PersonellerForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(955, 715);
            ContextMenuStrip = cmsFormStrip;
            Controls.Add(grbPersonelAra);
            Controls.Add(grbPersonelResim);
            Controls.Add(grbAdresBilgileri);
            Controls.Add(grbPersonelBilgileri);
            Controls.Add(btnKaydet);
            Controls.Add(dgwVeriler);
            FormBorderStyle = FormBorderStyle.FixedSingle;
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
            grbPersonelAra.ResumeLayout(false);
            grbPersonelAra.PerformLayout();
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
        private GroupBox grbPersonelAra;
        private Button btnPersonelAra;
        private TextBox txtPersonelAra;
        private Button btnAramayiTemizle;
        private RadioButton rdbBolumIleAra;
        private RadioButton rdbAdIleAra;
        private TextBox txtBolumAra;
    }
}