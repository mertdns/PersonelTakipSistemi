using PersonelTakipSistemi_Business.Abstract;
using PersonelTakipSistemi_Business.Concrete;
using PersonelTakipSistemi_DTO.DTOs.Bolum;
using System.ComponentModel.DataAnnotations;

namespace PersonelTakipSistemi_UI.Formlar.Bolumler
{
    public partial class BolumlerForm : Form
    {
        private readonly IBolumService bolumService = new BolumService();

        public BolumlerForm()
        {
            InitializeComponent();
        }

        private async Task BolumleriYukleAsync()
        {
            dgwBolumler.DataSource = null;
            dgwBolumler.DataSource = await bolumService.SListele();

            if (dgwBolumler.Columns["Id"] is { } idKolonu)
            {
                idKolonu.Visible = false;
            }
        }

        private async void btnBolumEkle_Click(object sender, EventArgs e)
        {
            try
            {
                await bolumService.SEKle(new BolumEkleDTO() { BolumAd = txtBolumAd.Text });

                await BolumleriYukleAsync();
                txtBolumAd.Text = "";

                MessageBox.Show("Bölüm başarıyla eklendi", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (ValidationException ex)
            {
                txtBolumAd.Focus();
                MessageBox.Show(ex.Message, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Beklenmeyen bir hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void BolumEkle_Load(object sender, EventArgs e)
        {
            await BolumleriYukleAsync();
        }
    }
}
