using Microsoft.EntityFrameworkCore.ChangeTracking.Internal;
using PersonelTakipSistemi_Business.Abstract;
using PersonelTakipSistemi_Business.Concrete;
using PersonelTakipSistemi_DTO.DTOs.Adres;
using PersonelTakipSistemi_DTO.DTOs.Bolum;
using PersonelTakipSistemi_DTO.DTOs.Personel;
using PersonelTakipSistemi_Entites.Model;
using PersonelTakipSistemi_UI.Helper;
using System.ComponentModel.DataAnnotations;

namespace PersonelTakipSistemi_UI.Formlar.PersonelDetay
{
    public partial class PersonelDetayForm : Form
    {
        private readonly IBolumService bolumService;
        private readonly IPersonelService personelService;
        private Personel personel;
        private FormDurumu ilkFOrmDurumu;
        private FormDurumu aktifFormDurumu;
        private string seciliResimYolu; // resim değişikliğini takip etmek için

        public PersonelDetayForm(Personel personel) : this(personel, new BolumService(), new PersonelService())
        {
        }

        public PersonelDetayForm(Personel personel, IBolumService bolumService, IPersonelService personelService)
        {
            InitializeComponent();
            this.personel = personel;
            this.bolumService = bolumService;
            this.personelService = personelService;
        }

        private readonly record struct FormDurumu(
                string Ad,
                string Soyad,
                decimal Maas,
                Guid BolumId,
                string Ulke,
                string Il,
                string Ilce,
                string Mahalle,
                string Detay,
                string? ResimYolu
        );

        private FormDurumu DurumOlustur()
        {
            return new FormDurumu(
                Ad: txtAd.Text,
                Soyad: txtSoyad.Text,
                Maas: decimal.TryParse(txtMaas.Text, out decimal maas) ? maas : 0,
                BolumId: cmbBolumler.SelectedValue is Guid id ? id : Guid.Empty,
                Ulke: txtUlke.Text,
                Il: txtIl.Text,
                Ilce: txtIlce.Text,
                Mahalle: txtMahalle.Text,
                Detay: txtDetay.Text,
                ResimYolu: this.seciliResimYolu
            );
        }

        private void FormAlanlariniDoldur(Personel personel, List<BolumListDTO> bolumler)
        {
            // Personel Bilgileri
            txtPersonelId.Text = personel.Id.ToString();
            txtAd.Text = personel.PersonelAd;
            txtSoyad.Text = personel.PersonelSoyad;
            txtMaas.Text = personel.PersonelMaas.ToString();

            // Bölüm Bilgileri
            cmbBolumler.DisplayMember = "BolumAd";
            cmbBolumler.ValueMember = "Id";
            cmbBolumler.DataSource = bolumler;
            cmbBolumler.SelectedValue = personel.Bolum.Id;

            // Adres Bilgileri
            txtUlke.Text = personel.Adres.Ulke;
            txtIl.Text = personel.Adres.Il;
            txtIlce.Text = personel.Adres.Ilce;
            txtMahalle.Text = personel.Adres.Mahalle;
            txtDetay.Text = personel.Adres.Detay;

            // Personel Resim Bilgisi
            if (personel.PersonelResimAd is { } personelResimAd)
            {
                PersonelResimHelper.Goster(pcbPersonelResim, personelResimAd);
                btnResimSec.Text = "Fotoğraf Değiştir";
            }
            else
            {
                btnResimTemizle.Enabled = false;
            }
        }

        private async void PersonelDetayForm_Load(object sender, EventArgs e)
        {
            this.seciliResimYolu = personel.PersonelResimAd;

            FormAlanlariniDoldur(personel, await bolumService.SListele());

            this.ilkFOrmDurumu = DurumOlustur();
            this.aktifFormDurumu = this.ilkFOrmDurumu;
            btnGuncelle.Enabled = false;
        }

        private async void chkDuzenle_CheckedChanged(object sender, EventArgs e)
        {
            bool duzenlemeAktif = chkDuzenle.Checked;

            grpPersonel.Enabled = duzenlemeAktif;
            grpAdres.Enabled = duzenlemeAktif;

            if (!duzenlemeAktif)
            {
                // Düzenleme kapatıldıysa yapılan değişiklikleri geri al (eski verileri bas)
                this.seciliResimYolu = personel.PersonelResimAd;
                FormAlanlariniDoldur(personel, cmbBolumler.DataSource as List<BolumListDTO>);
                btnGuncelle.Enabled = false;
            }
        }

        private void btnKapat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private async void btnSil_Click(object sender, EventArgs e)
        {
            DialogResult cevap = MessageBox.Show("Bu kayıt silinsinmi?", "Soru", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (cevap == DialogResult.Yes)
            {
                await personelService.SSil(this.personel.Id);
                PersonelResimHelper.Sil(this.personel.PersonelResimAd);
                MessageBox.Show($"{this.personel.PersonelAd} adlı personel silindi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
        }

        private void btnResimTemizle_Click(object sender, EventArgs e)
        {
            btnResimSec.Text = "Fotoğraf Ekle";
            ofdResim.FileName = string.Empty;
            this.seciliResimYolu = null;
            pcbPersonelResim.ImageLocation = null;

            AlanlarDegisti(sender, e);

            btnResimTemizle.Enabled = false;
        }

        // tüm girdi kutularından en az bir tanesi değiştiğinde bu ortak event tetiklenir
        private void AlanlarDegisti(object sender, EventArgs e)
        {
            if (!chkDuzenle.Checked)
            {
                btnGuncelle.Enabled = false;
                return;
            }

            this.aktifFormDurumu = DurumOlustur();
            btnGuncelle.Enabled = (this.aktifFormDurumu != this.ilkFOrmDurumu);
        }

        private async void btnGuncelle_Click(object sender, EventArgs e)
        {
            try
            {
                string eskiResimAdi = this.personel.PersonelResimAd;
                string veritabaninaYazilacakResimAdi = eskiResimAdi;
                bool resimTemizlendi = false;

                // a: resim tamamen temizlendiyse
                if (this.seciliResimYolu == null && eskiResimAdi != null)
                {
                    veritabaninaYazilacakResimAdi = null;
                    resimTemizlendi = true;
                }
                // b: Yeni bir resim seçildiyse
                else if (this.seciliResimYolu != null && this.seciliResimYolu != eskiResimAdi)
                {
                    veritabaninaYazilacakResimAdi = PersonelResimHelper.SeciliResmiKaydet(ofdResim, pcbPersonelResim);
                }

                var personelGuncelleDto = new PersonelGuncelleDTO()
                {
                    PersonelAd = this.aktifFormDurumu.Ad,
                    PersonelSoyad = this.aktifFormDurumu.Soyad,
                    BolumId = this.aktifFormDurumu.BolumId,
                    PersonelMaas = this.aktifFormDurumu.Maas,
                    PersonelResimAd = veritabaninaYazilacakResimAdi,
                    Adres = new AdresGuncelleDTO()
                    {
                        Ulke = this.aktifFormDurumu.Ulke,
                        Il = this.aktifFormDurumu.Il,
                        Ilce = this.aktifFormDurumu.Ilce,
                        Detay = this.aktifFormDurumu.Detay,
                        Mahalle = this.aktifFormDurumu.Mahalle,
                    }
                };

                await personelService.SGuncelle(this.personel.Id, personelGuncelleDto);

                // veritabanı güncellendikten sonra eski resmi diskten temizle
                if (resimTemizlendi || (eskiResimAdi != null && eskiResimAdi != veritabaninaYazilacakResimAdi))
                {
                    PersonelResimHelper.Sil(eskiResimAdi);
                }

                // Form durumunu sıfırla
                this.personel.PersonelResimAd = veritabaninaYazilacakResimAdi;
                this.seciliResimYolu = veritabaninaYazilacakResimAdi;
                this.ilkFOrmDurumu = DurumOlustur();
                btnGuncelle.Enabled = false;

                MessageBox.Show("Personel bilgileri güncellendi", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (ValidationException ex)
            {
                MessageBox.Show(ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnResimSec_Click(object sender, EventArgs e)
        {
            PersonelResimHelper.ResimSec(ofdResim, pcbPersonelResim);

            // Kullanıcı dosya seçtiyse (İptal'e basmadıysa)
            if (!string.IsNullOrWhiteSpace(ofdResim.FileName))
            {
                this.seciliResimYolu = Path.GetFileName(ofdResim.FileName);
                AlanlarDegisti(sender, e);
            }
        }

        private void ofdResim_FileOk(object sender, System.ComponentModel.CancelEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(( (OpenFileDialog) sender).FileName))
            {
                btnResimTemizle.Enabled = false;
            }
            else
            {
                btnResimTemizle.Enabled = true;
            }
        }
    }
}
