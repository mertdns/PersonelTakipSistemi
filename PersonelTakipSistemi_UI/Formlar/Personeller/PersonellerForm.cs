using PersonelTakipSistemi_Business.Abstract;
using PersonelTakipSistemi_Business.Concrete;
using PersonelTakipSistemi_DTO.DTOs.Adres;
using PersonelTakipSistemi_DTO.DTOs.Personel;
using PersonelTakipSistemi_UI.Formlar.Bolumler;
using System.ComponentModel.DataAnnotations;


namespace PersonelTakipSistemi_UI.Formlar.Personeller
{
    public partial class PersonellerForm : Form
    {
        private readonly IPersonelService personelService = new PersonelService();
        private readonly IBolumService bolumService = new BolumService();

        public PersonellerForm()
        {
            InitializeComponent();
        }

        private async Task BolumleriYukleAsync()
        {
            var seciliBolumId = cmbBolumler.SelectedValue;
            cmbBolumler.DisplayMember = "BolumAd";
            cmbBolumler.ValueMember = "Id";
            cmbBolumler.DataSource = await bolumService.SListele();
            if (seciliBolumId != null)
            {
                cmbBolumler.SelectedValue = seciliBolumId;
            }
        }

        private async void Form1_Load(object sender, EventArgs e)
        {
            dgwVeriler.DataSource = await personelService.SGetPersonellerWithBolumAsync();
            await BolumleriYukleAsync();
        }

        private async void btnKaydet_Click(object sender, EventArgs e)
        {
            try
            {
                var personelDto = new PersonelEkleDTO()
                {
                    PersonelAd = txtAd.Text,
                    PersonelSoyad = txtSoyad.Text,
                    PersonelMaas = decimal.TryParse(txtMaas.Text, out decimal maas) ? maas : null,
                    BolumId = cmbBolumler.SelectedValue != null && Guid.TryParse(cmbBolumler.SelectedValue.ToString(), out Guid bolumId) ? bolumId : null
                };

                var adresDto = new AdresEkleDTO()
                {
                    Il = txtSehir.Text,
                    Ilce = txtIlce.Text,
                    Mahalle = txtMahalle.Text,
                    Detay = rctAdresDetay.Text,
                };

                await personelService.SEKle(personelDto, adresDto);

                MessageBox.Show("Personel başarıyla eklendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);

                dgwVeriler.DataSource = null;
                dgwVeriler.DataSource = await personelService.SGetPersonellerWithBolumAsync();
            }
            catch (ValidationException ex)
            {
                MessageBox.Show(ex.Message, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Beklenmeyen bir hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnYeniBolumOlustur_Click(object sender, EventArgs e)
        {
            using var bolumlerForm = new BolumlerForm();
            bolumlerForm.ShowDialog();
            await BolumleriYukleAsync();
        }
    }
}
