namespace PersonelTakipSistemi_UI.Formlar.AnaEkran
{
    partial class AnaEkranForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        private Panel pnlUstBar;
        private Label lblBaslik;
        private Label lblAltBaslik;
        private Button btnPersonelIslemleri;
        private Button btnBolumIslemleri;
        private Button btnCikis;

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
            pnlUstBar = new Panel();
            lblBaslik = new Label();
            lblAltBaslik = new Label();
            btnPersonelIslemleri = new Button();
            btnBolumIslemleri = new Button();
            btnCikis = new Button();
            pnlUstBar.SuspendLayout();
            SuspendLayout();
            // 
            // pnlUstBar
            // 
            pnlUstBar.BackColor = Color.FromArgb(30, 41, 59);
            pnlUstBar.Controls.Add(lblBaslik);
            pnlUstBar.Dock = DockStyle.Top;
            pnlUstBar.Location = new Point(0, 0);
            pnlUstBar.Name = "pnlUstBar";
            pnlUstBar.Size = new Size(600, 65);
            pnlUstBar.TabIndex = 0;
            // 
            // lblBaslik
            // 
            lblBaslik.AutoSize = true;
            lblBaslik.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblBaslik.ForeColor = Color.White;
            lblBaslik.Location = new Point(25, 19);
            lblBaslik.Name = "lblBaslik";
            lblBaslik.Size = new Size(242, 25);
            lblBaslik.TabIndex = 0;
            lblBaslik.Text = "PERSONEL TAKİP SİSTEMİ";
            // 
            // lblAltBaslik
            // 
            lblAltBaslik.AutoSize = true;
            lblAltBaslik.Font = new Font("Segoe UI", 10F);
            lblAltBaslik.ForeColor = Color.FromArgb(100, 116, 139);
            lblAltBaslik.Location = new Point(26, 85);
            lblAltBaslik.Name = "lblAltBaslik";
            lblAltBaslik.Size = new Size(296, 19);
            lblAltBaslik.TabIndex = 1;
            lblAltBaslik.Text = "Lütfen işlem yapmak istediğiniz modülü seçiniz.";
            // 
            // btnPersonelIslemleri
            // 
            btnPersonelIslemleri.BackColor = Color.FromArgb(37, 99, 235);
            btnPersonelIslemleri.Cursor = Cursors.Hand;
            btnPersonelIslemleri.FlatAppearance.BorderSize = 0;
            btnPersonelIslemleri.FlatStyle = FlatStyle.Flat;
            btnPersonelIslemleri.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnPersonelIslemleri.ForeColor = Color.White;
            btnPersonelIslemleri.Location = new Point(30, 125);
            btnPersonelIslemleri.Name = "btnPersonelIslemleri";
            btnPersonelIslemleri.Size = new Size(255, 115);
            btnPersonelIslemleri.TabIndex = 2;
            btnPersonelIslemleri.Text = "Personel İşlemleri";
            btnPersonelIslemleri.UseVisualStyleBackColor = false;
            btnPersonelIslemleri.Click += btnPersonelIslemleri_Click;
            // 
            // btnBolumIslemleri
            // 
            btnBolumIslemleri.BackColor = Color.FromArgb(13, 148, 136);
            btnBolumIslemleri.Cursor = Cursors.Hand;
            btnBolumIslemleri.FlatAppearance.BorderSize = 0;
            btnBolumIslemleri.FlatStyle = FlatStyle.Flat;
            btnBolumIslemleri.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnBolumIslemleri.ForeColor = Color.White;
            btnBolumIslemleri.Location = new Point(315, 125);
            btnBolumIslemleri.Name = "btnBolumIslemleri";
            btnBolumIslemleri.Size = new Size(255, 115);
            btnBolumIslemleri.TabIndex = 3;
            btnBolumIslemleri.Text = "Bölüm İşlemleri";
            btnBolumIslemleri.UseVisualStyleBackColor = false;
            btnBolumIslemleri.Click += btnBolumIslemleri_Click;
            // 
            // btnCikis
            // 
            btnCikis.BackColor = Color.FromArgb(225, 29, 72);
            btnCikis.Cursor = Cursors.Hand;
            btnCikis.FlatAppearance.BorderSize = 0;
            btnCikis.FlatStyle = FlatStyle.Flat;
            btnCikis.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnCikis.ForeColor = Color.White;
            btnCikis.Location = new Point(420, 275);
            btnCikis.Name = "btnCikis";
            btnCikis.Size = new Size(150, 40);
            btnCikis.TabIndex = 4;
            btnCikis.Text = "Uygulamayı Kapat";
            btnCikis.UseVisualStyleBackColor = false;
            btnCikis.Click += btnCikis_Click;
            // 
            // AnaEkranForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(241, 245, 249);
            ClientSize = new Size(600, 340);
            Controls.Add(btnCikis);
            Controls.Add(btnBolumIslemleri);
            Controls.Add(btnPersonelIslemleri);
            Controls.Add(lblAltBaslik);
            Controls.Add(pnlUstBar);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "AnaEkranForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Personel Takip Sistemi - Ana Ekran";
            FormClosed += AnaEkranForm_FormClosed;
            pnlUstBar.ResumeLayout(false);
            pnlUstBar.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
    }
}