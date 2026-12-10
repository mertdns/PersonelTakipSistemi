using PersonelTakipSistemi_Business.Abstract;
using PersonelTakipSistemi_Business.Concrete;
using PersonelTakipSistemi_DTO.DTOs.Bolum;
using PersonelTakipSistemi_UI.Formlar.Bolumler.BolumGuncelle;
using System.ComponentModel.DataAnnotations;
using PersonelTakipSistemi_Entites.Model;

namespace PersonelTakipSistemi_UI.Formlar.Bolumler
{
    public partial class BolumlerForm : Form
    {
        private readonly IBolumService bolumService = new BolumService();
        private Bolum seciliBolum = null;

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

        private async void btnSil_Click(object sender, EventArgs e)
        {
            try
            {
                DialogResult cevap = MessageBox.Show("bu kayıt silinsinmi?", "Soru", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (cevap == DialogResult.Yes)
                {
                    if (this.seciliBolum.Id != null && this.seciliBolum.Id != Guid.Empty)
                    {
                        await bolumService.SSil(this.seciliBolum.Id);
                        seciliBolum = null;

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

        private async void btnDuzenle_Click(object sender, EventArgs e)
        {
            using BolumGuncelleForm bolumGuncelleForm =
                new BolumGuncelleForm(seciliBolum, bolumService);

            bolumGuncelleForm.ShowDialog();

            await BolumleriYukleAsync();
        }

        private async void dgwBolumler_CellMouseDown(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right && e.RowIndex >= 0)
            {
                dgwBolumler.ClearSelection();
                dgwBolumler.Rows[e.RowIndex].Selected = true;

                var cellValue = dgwBolumler.Rows[e.RowIndex].Cells["Id"].Value;

                if (cellValue != null && Guid.TryParse(cellValue.ToString(), out Guid id))
                {
                    seciliBolum = await bolumService.SId(id);
                }

                // Menüyü farenin olduğu yerde aç
                cmsDataGridStrip.Show(Cursor.Position);
            }
        }
    }
}
