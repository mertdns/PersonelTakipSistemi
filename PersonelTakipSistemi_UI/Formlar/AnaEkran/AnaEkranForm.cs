using PersonelTakipSistemi_UI.Formlar.Bolumler;
using PersonelTakipSistemi_UI.Formlar.Personeller;

namespace PersonelTakipSistemi_UI.Formlar.AnaEkran
{
    public partial class AnaEkranForm : Form
    {
        public AnaEkranForm()
        {
            InitializeComponent();
        }

        private void btnCikis_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnPersonelIslemleri_Click(object sender, EventArgs e)
        {
            using PersonellerForm personellerForm = new PersonellerForm();
            this.Hide();
            personellerForm.ShowDialog();
            this.Show();
        }

        private void btnBolumIslemleri_Click(object sender, EventArgs e)
        {
            this.Hide();
            using BolumlerForm bolumlerForm = new BolumlerForm();
            bolumlerForm.ShowDialog();
            this.Show();
        }

        private void AnaEkranForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }
    }
}
