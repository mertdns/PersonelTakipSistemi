namespace PersonelTakipSistemi_UI.Formlar.Bolumler.BolumGuncelle
{
    partial class BolumGuncelleForm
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
            txtBolumAd = new TextBox();
            btnGuncelle = new Button();
            SuspendLayout();
            // 
            // txtBolumAd
            // 
            txtBolumAd.Location = new Point(47, 19);
            txtBolumAd.Name = "txtBolumAd";
            txtBolumAd.PlaceholderText = "Bölüm Ad";
            txtBolumAd.Size = new Size(184, 23);
            txtBolumAd.TabIndex = 0;
            txtBolumAd.TextChanged += txtBolumAd_TextChanged;
            // 
            // btnGuncelle
            // 
            btnGuncelle.Enabled = false;
            btnGuncelle.Location = new Point(86, 58);
            btnGuncelle.Name = "btnGuncelle";
            btnGuncelle.Size = new Size(100, 30);
            btnGuncelle.TabIndex = 1;
            btnGuncelle.Text = "Güncelle";
            btnGuncelle.UseVisualStyleBackColor = true;
            btnGuncelle.Click += btnGuncelle_Click;
            // 
            // BolumGuncelleForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(302, 104);
            Controls.Add(btnGuncelle);
            Controls.Add(txtBolumAd);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "BolumGuncelleForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Bölüm Güncelle";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtBolumAd;
        private Button btnGuncelle;
    }
}