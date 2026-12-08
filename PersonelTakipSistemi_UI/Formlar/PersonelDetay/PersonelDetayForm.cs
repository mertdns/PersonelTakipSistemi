using PersonelTakipSistemi_Business.Abstract;
using PersonelTakipSistemi_Business.Concrete;
using PersonelTakipSistemi_Entites.Model;
using PersonelTakipSistemi_UI.Helper;

namespace PersonelTakipSistemi_UI.Formlar.PersonelDetay
{
    public partial class PersonelDetayForm : Form
    {
        private readonly IBolumService bolumService;
        private readonly IPersonelService personelService;
        private readonly Personel personel;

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

        private async void PersonelDetayForm_Load(object sender, EventArgs e)
        {
            // Personel Bilgileri
            txtPersonelId.Text = personel.Id.ToString();
            txtAd.Text = personel.PersonelAd;
            txtSoyad.Text = personel.PersonelSoyad;
            txtMaas.Text = personel.PersonelMaas.ToString();

            // Bölüm Bilgileri
            cmbBolumler.DisplayMember = "BolumAd";
            cmbBolumler.ValueMember = "Id";
            cmbBolumler.DataSource = await bolumService.SListele();
            cmbBolumler.SelectedValue = personel.Bolum.Id;

            // Adres Bilgileri
            txtUlke.Text = personel.Adres.Ulke;
            txtIl.Text = personel.Adres.Il;
            txtIlce.Text = personel.Adres.Ilce;
            txtMahalle.Text = personel.Adres.Mahalle;
            txtDetay.Text = personel.Adres.Detay;

            // Personel Resim Bilgisi
            if(personel.PersonelResimAd is { } personelResimAd)
            {
                PersonelResimHelper.Goster(pcbPersonelResim, personelResimAd);
            }
        }

        private void chkDuzenle_CheckedChanged(object sender, EventArgs e)
        {
            bool duzenlemeAktif = chkDuzenle.Checked;

            grpPersonel.Enabled = duzenlemeAktif;
            grpAdres.Enabled = duzenlemeAktif;

            btnGuncelle.Enabled = duzenlemeAktif;
            this.PersonelDetayForm_Load(null, new EventArgs());
        }

        private void btnKapat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private async void btnSil_Click(object sender, EventArgs e)
        {
            DialogResult cevap = MessageBox.Show("bu kaydı silmek istiyormusunuz ?", "Soru", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (cevap == DialogResult.Yes)
            {
                await personelService.SSil(this.personel.Id);
                PersonelResimHelper.Sil(this.personel.PersonelResimAd);
                MessageBox.Show($"{this.personel.PersonelAd} adlı personel silindi.");
                this.Close();
            }
        }
    }
}
