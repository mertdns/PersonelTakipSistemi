using PersonelTakipSistemi_Business.Abstract;
using PersonelTakipSistemi_Business.Concrete;
using System;
using System.Collections.Generic;
using System.Text;

namespace PersonelTakipSistemi_UI.Helper
{
    public class BolumHelper
    {
        public static async Task BolumleriYukleAsync(ComboBox cmbBolumler, IBolumService bolumService)
        {
            var seciliBolumId = cmbBolumler.SelectedValue;
            cmbBolumler.DisplayMember = "BolumAd";
            cmbBolumler.ValueMember = "Id";
            cmbBolumler.DataSource = await bolumService.SListele();
            if (seciliBolumId != null)
            {
                cmbBolumler.SelectedValue = seciliBolumId;
            }
        }
    }
}
