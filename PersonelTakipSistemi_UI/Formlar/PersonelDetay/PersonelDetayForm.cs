using PersonelTakipSistemi_Business.Abstract;
using PersonelTakipSistemi_Business.Concrete;
using PersonelTakipSistemi_Entites.Model;

namespace PersonelTakipSistemi_UI.Formlar.PersonelDetay
{
    public partial class PersonelDetayForm : Form
    {
        private readonly IBolumService bolumService;
        private readonly Personel personel;

        public PersonelDetayForm(Personel personel) : this(personel, new BolumService())
        {   
        }

        public PersonelDetayForm(Personel personel, IBolumService bolumService)
        {
            InitializeComponent();
            this.personel = personel;
            this.bolumService = bolumService;
        }

        private async void PersonelDetayForm_Load(object sender, EventArgs e)
        {
            // Personel Bilgileri
            txtPersonelId.Text = personel.Id.ToString();
            txtAd.Text = personel.PersonelAd;
            txtSoyad.Text = personel.PersonelSoyad;
            txtPersonelId.Text = personel.PersonelAd;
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
        }

        private void chkDuzenle_CheckedChanged(object sender, EventArgs e)
        {
            bool duzenlemeAktif = chkDuzenle.Checked;

            grpPersonel.Enabled = duzenlemeAktif;
            grpAdres.Enabled = duzenlemeAktif;

            btnGuncelle.Enabled = duzenlemeAktif;
        }

        private void btnKapat_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
