using PersonelTakipSistemi_Business.Abstract;
using PersonelTakipSistemi_Business.Concrete;
using PersonelTakipSistemi_DTO.DTOs.Adres;
using PersonelTakipSistemi_DTO.DTOs.Personel;
using PersonelTakipSistemi_UI.Formlar.Bolumler;
using PersonelTakipSistemi_UI.Formlar.PersonelDetay;
using PersonelTakipSistemi_UI.Helper;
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

        private async void btnKaydet_Click(object sender, EventArgs e)
        {
            string? kaydedilenResimAdi = null;
            bool kayitBasarili = false;

            try
            {
                var personelDto = new PersonelEkleDTO()
                {
                    PersonelAd = txtAd.Text,
                    PersonelSoyad = txtSoyad.Text,
                    PersonelMaas = decimal.TryParse(txtMaas.Text, out decimal maas) ? maas : null,
                    BolumId = cmbBolumler.SelectedValue != null && Guid.TryParse(cmbBolumler.SelectedValue.ToString(), out Guid bolumId) ? bolumId : null
                };

                if (!string.IsNullOrWhiteSpace(ofdResim.FileName) && File.Exists(ofdResim.FileName))
                {
                    kaydedilenResimAdi = PersonelResimHelper.SeciliResmiKaydet(ofdResim, pcbPersonelResim);
                    personelDto.PersonelResimAd = kaydedilenResimAdi;
                }

                var adresDto = new AdresEkleDTO()
                {
                    Il = txtSehir.Text,
                    Ilce = txtIlce.Text,
                    Mahalle = txtMahalle.Text,
                    Detay = rctAdresDetay.Text,
                };

                await personelService.SEKle(personelDto, adresDto);
                kayitBasarili = true;

                MessageBox.Show("Personel başarıyla eklendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);

                dgwVeriler.DataSource = null;
                dgwVeriler.DataSource = await personelService.SGetPersonellerWithBolumAsync();

                // Kayıt başarılı olursa değerleri sıfırla
                pcbPersonelResim.ImageLocation = null;
                ofdResim.FileName = null;

                TextBoxHelper.MetinKutulariniTemizle(txtAd, txtSoyad, txtMaas, txtSehir, txtIlce, txtMahalle, rctAdresDetay);
            }
            catch (ValidationException ex)
            {
                MessageBox.Show(ex.Message, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Beklenmeyen bir hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (!kayitBasarili && kaydedilenResimAdi is not null)
                {
                    PersonelResimHelper.Sil(kaydedilenResimAdi);

                    // resim kopyası silindikten sorna kaybolmaması için openfiledialog taki asıl dosyaya bağladık.
                    if (File.Exists(ofdResim.FileName))
                    {
                        pcbPersonelResim.ImageLocation = ofdResim.FileName;
                    }
                }
            }
        }

        private async void btnYeniBolumOlustur_Click(object sender, EventArgs e)
        {
            using BolumlerForm bolumlerForm = new BolumlerForm();
            bolumlerForm.ShowDialog();
            await BolumHelper.BolumleriYukleAsync(cmbBolumler, bolumService);
        }

        private async void dgwVeriler_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgwVeriler.CurrentRow is not null)
            {
                Guid personelId = Guid.Parse(dgwVeriler.CurrentRow.Cells["Id"].Value.ToString());
                using PersonelDetayForm personelDetay = new PersonelDetayForm(
                    await personelService.SId(personelId),
                    bolumService,
                    personelService
                );
                personelDetay.ShowDialog();
                dgwVeriler.DataSource = null;
                dgwVeriler.DataSource = await personelService.SGetPersonellerWithBolumAsync();
            }
        }

        private async void PersonellerForm_Load(object sender, EventArgs e)
        {
            dgwVeriler.DataSource = await personelService.SGetPersonellerWithBolumAsync();
            await BolumHelper.BolumleriYukleAsync(cmbBolumler, bolumService);

            if (dgwVeriler.Columns["Id"] is { } idKolonu)
            {
                idKolonu.Visible = false;
            }
        }

        private void btnResimSec_Click(object sender, EventArgs e)
        {
            try
            {
                PersonelResimHelper.ResimSec(ofdResim, pcbPersonelResim);
            }
            catch (Exception ex)
            {
                MessageBox.Show("resim seçerken bir hata oluştu " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnResimTemizle_Click(object sender, EventArgs e)
        {
            pcbPersonelResim.ImageLocation = null;
            ofdResim.FileName = null;
        }
    }
}
