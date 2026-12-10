using PersonelTakipSistemi_Business.Abstract;
using PersonelTakipSistemi_Business.Concrete;
using PersonelTakipSistemi_DTO.DTOs.Bolum;
using System.ComponentModel.DataAnnotations;

namespace PersonelTakipSistemi_UI.Formlar.Bolumler
{
    public partial class BolumlerForm : Form
    {
        private readonly IBolumService bolumService = new BolumService();
        private Guid seciliBolumId = Guid.Empty;

        public BolumlerForm()
        {
            InitializeComponent();
        }

        private async Task BolumleriYukleAsync()
        {
            dgwBolumler.DataSource = null;
            dgwBolumler.DataSource = await bolumService.SListele();

            if (dgwBolumler.Columns["Id"] is { } idKolonu)
            {
                idKolonu.Visible = false;
            }
        }

        private async void btnBolumEkle_Click(object sender, EventArgs e)
        {
            try
            {
                await bolumService.SEKle(new BolumEkleDTO() { BolumAd = txtBolumAd.Text });

                await BolumleriYukleAsync();
                txtBolumAd.Text = "";

                MessageBox.Show("Bölüm başarıyla eklendi", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (ValidationException ex)
            {
                txtBolumAd.Focus();
                MessageBox.Show(ex.Message, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Beklenmeyen bir hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void BolumEkle_Load(object sender, EventArgs e)
        {
            await BolumleriYukleAsync();
        }

        private void dgwBolumler_CellMouseDown(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right && e.RowIndex >= 0)
            {
                dgwBolumler.ClearSelection();
                dgwBolumler.Rows[e.RowIndex].Selected = true;

                var cellValue = dgwBolumler.Rows[e.RowIndex].Cells["Id"].Value;

                if (cellValue != null && Guid.TryParse(cellValue.ToString(), out Guid id))
                {
                    seciliBolumId = id;
                }

                // Menüyü farenin olduğu yerde aç
                cmsDataGridStrip.Show(Cursor.Position);
            }
        }

        private async void btnSil_Click(object sender, EventArgs e)
        {
            try
            {
                DialogResult cevap = MessageBox.Show("bu kayıt silinsinmi?", "Soru", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (cevap == DialogResult.Yes)
                {
                    if (this.seciliBolumId != null && this.seciliBolumId != Guid.Empty)
                    {
                        await bolumService.SSil(seciliBolumId);
                        seciliBolumId = Guid.Empty;

                        MessageBox.Show("Kayıt Silindi", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        await BolumleriYukleAsync();
                    }
                    else
                    {
                        MessageBox.Show("Lütfen silinecek olan bölümü seçin", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Beklenmeyen bir hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void txtBolumAd_TextChanged(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(txtBolumAd.Text))
            {
                btnBolumEkle.Enabled = true;
            }
            else
            {
                btnBolumEkle.Enabled = false;
            }
        }
    }
}
