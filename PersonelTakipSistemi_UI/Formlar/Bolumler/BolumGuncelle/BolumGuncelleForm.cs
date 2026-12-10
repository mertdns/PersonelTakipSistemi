using PersonelTakipSistemi_Business.Abstract;
using PersonelTakipSistemi_DTO.DTOs.Bolum;
using PersonelTakipSistemi_Entites.Model;
using System.ComponentModel.DataAnnotations;

namespace PersonelTakipSistemi_UI.Formlar.Bolumler.BolumGuncelle
{
    public partial class BolumGuncelleForm : Form
    {
        private readonly Bolum seciliBolum;
        private readonly IBolumService bolumService;

        public BolumGuncelleForm(Bolum seciliBolum, IBolumService bolumService)
        {
            InitializeComponent();
            this.seciliBolum = seciliBolum;
            this.bolumService = bolumService;
        }

        private void txtBolumAd_TextChanged(object sender, EventArgs e)
        {
            if (this.seciliBolum.BolumAd != txtBolumAd.Text && !string.IsNullOrWhiteSpace(txtBolumAd.Text))
            {
                btnGuncelle.Enabled = true;
            }
            else if (this.seciliBolum.BolumAd == txtBolumAd.Text || string.IsNullOrWhiteSpace(txtBolumAd.Text))
            {
                btnGuncelle.Enabled = false;
            }
        }

        private async void btnGuncelle_Click(object sender, EventArgs e)
        {
            try
            {
                await bolumService.SGuncelle(new BolumGuncelleDTO()
                {
                    BolumAd = txtBolumAd.Text
                }, this.seciliBolum.Id);

                MessageBox.Show("Bölüm adı başarıyla güncellendi", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);

                this.Close();
            }
            catch (ValidationException ex)
            {
                MessageBox.Show(ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"beklenmedik bir hata oluştu {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
