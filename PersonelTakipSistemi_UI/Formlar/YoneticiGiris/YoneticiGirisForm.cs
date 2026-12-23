using PersonelTakipSistemi_Business.Abstract;
using PersonelTakipSistemi_Business.Concrete;
using PersonelTakipSistemi_DTO.DTOs.Yonetici;
using PersonelTakipSistemi_UI.Formlar.AnaEkran;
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

        private async void btnGirisYap_Click(object sender, EventArgs e)
        {
            try
            {
                var dto = new YoneticiGirisDTO()
                {
                    YoneticiEposta = txtEposta.Text,
                    YoneticiSifre = txtSifre.Text
                };

                await yoneticiService.GirisDogrula(dto);
                using AnaEkranForm anaEkranForm = new AnaEkranForm();
                this.Hide();
                anaEkranForm.ShowDialog();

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

        private async void YoneticiGirisForm_Load(object sender, EventArgs e)
        {
            /* Yönetici Hesap Giriş Bilgileri (şifre hashlendiği için unutmamak amacıyla buraya not aldım bu bilgiler ile sisteme giriş yapabilirsiniz.)
             
            await yoneticiService.SEKle(new YoneticiEkleDTO()
            {
                YoneticiAd = "Yönetici",
                YoneticiSoyad = "Hesap",
                YoneticiEposta = "yonetici@gmail.com",
                YoneticiSifre = "yonetici_123"
            }); */

            
        }
    }
}
