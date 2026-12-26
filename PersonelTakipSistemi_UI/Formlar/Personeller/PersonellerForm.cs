using PersonelTakipSistemi_Business.Abstract;
using PersonelTakipSistemi_Business.Concrete;
using PersonelTakipSistemi_DTO.DTOs.Adres;
using PersonelTakipSistemi_DTO.DTOs.Bolum;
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
        private Guid seciliBolumId = Guid.Empty;

        public PersonellerForm()
        {
            InitializeComponent();
        }

        private async void btnKaydet_Click(object sender, EventArgs e)
        {
            string kaydedilenResimAdi = null;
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

                await PersonelHelper.PersonelleriGetirAsync(dgwVeriler, personelService);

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
            await PersonelHelper.PersonelleriGetirAsync(dgwVeriler, personelService);

        }

        private async void dgwVeriler_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgwVeriler.CurrentRow is not null)
            {
                using PersonelDetayForm personelDetay = new PersonelDetayForm(
                    await personelService.SId(Guid.Parse(dgwVeriler.CurrentRow.Cells["Id"].Value.ToString())),
                    bolumService,
                    personelService
                );
                personelDetay.ShowDialog();
                await PersonelHelper.PersonelleriGetirAsync(dgwVeriler, personelService);
            }
        }

        private async void PersonellerForm_Load(object sender, EventArgs e)
        {
            await BolumHelper.BolumleriYukleAsync(cmbBolumler, bolumService);
            await PersonelHelper.PersonelleriGetirAsync(dgwVeriler, personelService);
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

        private async void btnPersonelAra_Click(object sender, EventArgs e)
        {
            string arananMetin = txtPersonelAra.Text.Trim();

            if (string.IsNullOrWhiteSpace(arananMetin))
            {
                MessageBox.Show("Lütfen aranacak olan metni girin", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (rdbAdIleAra.Checked)
            {
                await PersonelHelper.ArananPersonelleriGetir(dgwVeriler, personelService, x => x.PersonelAd.Contains(arananMetin));
            }
            else if (rdbBolumIleAra.Checked)
            {
                await PersonelHelper.ArananPersonelleriGetir(dgwVeriler, personelService, x => x.Bolum.BolumAd.Contains(arananMetin));
            }
            else
            {
                MessageBox.Show("Lütfen aranacak olan sütunu seçin", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            btnAramayiTemizle.Enabled = true;
        }

        private async void btnAramayiTemizle_Click(object sender, EventArgs e)
        {
            await PersonelHelper.PersonelleriGetirAsync(dgwVeriler, personelService);
            txtPersonelAra.Text = "";
            rdbAdIleAra.Checked = false;
            rdbBolumIleAra.Checked = false;
            btnAramayiTemizle.Enabled = false;
        }

        private void cmbBolumler_DropDown(object sender, EventArgs e)
        {
            txtBolumAra.Text = "";
            txtBolumAra.Visible = true;
            txtBolumAra.Focus();
        }

        private void cmbBolumler_DropDownClosed(object sender, EventArgs e)
        {
            txtBolumAra.Visible = false;

            cmbBolumler.DataSource = BolumHelper.Bolumler
                .Select(x => new BolumListDTO
                {
                    Id = x.Id,
                    BolumAd = x.BolumAd
                })
                .ToList();

            if (seciliBolumId != Guid.Empty)
            {
                cmbBolumler.SelectedValue = seciliBolumId;
            }
            else
            {
                cmbBolumler.SelectedIndex = -1;
            }
        }

        private void txtBolumAra_KeyDown(object sender, KeyEventArgs e)
        {
            BolumHelper.TxtBolumAraKeyDown(cmbBolumler, e, cmbBolumler_SelectionChangeCommitted);
        }

        private void cmbBolumler_SelectionChangeCommitted(object sender, EventArgs e)
        {
            if (cmbBolumler.SelectedValue is Guid bolumId)
            {
                seciliBolumId = bolumId;
            }
        }

        private void txtBolumAra_TextChanged(object sender, EventArgs e)
        {
            try
            {
                string arananMetin = txtBolumAra.Text.Trim();

                if (!string.IsNullOrWhiteSpace(arananMetin))
                {
                    cmbBolumler.DataSource = BolumHelper.DisktenFiltrele(
                        bolum => bolum.BolumAd.Contains(arananMetin, StringComparison.CurrentCultureIgnoreCase)
                    );
                }
                else
                {
                    cmbBolumler.DataSource = BolumHelper.Bolumler;
                }

                this.cmbBolumler_SelectionChangeCommitted(null, EventArgs.Empty);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
