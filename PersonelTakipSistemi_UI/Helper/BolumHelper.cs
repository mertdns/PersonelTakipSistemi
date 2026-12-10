using PersonelTakipSistemi_Business.Abstract;

namespace PersonelTakipSistemi_UI.Helper
{
    public class BolumHelper
    {
        public static async Task BolumleriYukleAsync(ComboBox cmbBolumler, IBolumService bolumService, string displayMember = "BolumAd", string valueMember = "Id")
        {
            cmbBolumler.Text = "";
            var seciliBolumId = cmbBolumler.SelectedValue;
            cmbBolumler.DisplayMember = displayMember;
            cmbBolumler.ValueMember = valueMember;
            cmbBolumler.DataSource = await bolumService.SListele();
            if (seciliBolumId != null)
            {
                cmbBolumler.SelectedValue = seciliBolumId;
            }
        }
    }
}
