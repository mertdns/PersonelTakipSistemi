using PersonelTakipSistemi_Business.Abstract;
using PersonelTakipSistemi_Business.Concrete;
using PersonelTakipSistemi_DTO.DTOs.Adres;
using PersonelTakipSistemi_DTO.DTOs.Personel;
using PersonelTakipSistemi_UI.Formlar.BolumEkle;
using System.ComponentModel.DataAnnotations;


namespace PersonelTakipSistemi_UI.Formlar.Personeller
{
    public partial class PersonellerForm : Form
    {
        private readonly IPersonelService personelService = new PersonelService();
        private readonly IBolumService bolumService = new BolumService();
        private readonly IAdresService adresService = new AdresService();

        public PersonellerForm()
        {
            InitializeComponent();
        }

        private async void Form1_Load(object sender, EventArgs e)
        {
            dgwVeriler.DataSource = await personelService.SGetPersonellerWithBolumAsync();
            cmbBolumler.DataSource = await bolumService.SListele();
            cmbBolumler.DisplayMember = "BolumAd";
            cmbBolumler.ValueMember = "Id";
        }

        private async void btnKaydet_Click(object sender, EventArgs e)
        {
            try
            {
                var (personelListDto, personelId) = await personelService.SEKle(new PersonelEkleDTO()
                {
                    PersonelAd = txtAd.Text,
                    PersonelSoyad = txtSoyad.Text,
                    PersonelMaas = decimal.TryParse(txtMaas.Text, out decimal maas) ? maas : null,
                    Id = cmbBolumler.SelectedValue != null && Guid.TryParse(cmbBolumler.SelectedValue.ToString(), out Guid bolumId) ? bolumId : null
                });

                var (adresListDto, adresId) = await adresService.SEKle(new AdresEkleDTO()
                {
                    Il = txtSehir.Text,
                    Ilce = txtIlce.Text,
                    Mahalle = txtMahalle.Text,
                    Detay = rctAdresDetay.Text,
                }, personelId);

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

        private void btnYeniBolumOlustur_Click(object sender, EventArgs e)
        {
            BolumlerForm bolumEkleForm = new BolumlerForm(cmbBolumler);
            bolumEkleForm.ShowDialog();
        }
    }
}
