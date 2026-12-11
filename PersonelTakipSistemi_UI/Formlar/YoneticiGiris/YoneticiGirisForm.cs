using PersonelTakipSistemi_Business.Abstract;
using PersonelTakipSistemi_Business.Concrete;
using System.ComponentModel.DataAnnotations;


namespace PersonelTakipSistemi_UI.Formlar.YoneticiGiris
{
    public partial class YoneticiGirisForm : Form
    {
        private readonly IYoneticiService yoneticiService = new YoneticiService();

        public YoneticiGirisForm()
        {
            InitializeComponent();
        }

        private void chkSifreGoster_CheckedChanged(object sender, EventArgs e)
        {
            txtSifre.PasswordChar = chkSifreGoster.Checked ? '\0' : '●';
        }

        private void btnGirisYap_Click(object sender, EventArgs e)
        {
            try
            {

            }
            catch (ValidationException ex)
            {
                MessageBox.Show(ex.Message, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnKapat_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
