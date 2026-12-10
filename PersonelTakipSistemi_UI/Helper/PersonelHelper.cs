using PersonelTakipSistemi_Business.Abstract;
using PersonelTakipSistemi_Business.Concrete;
using System;
using System.Collections.Generic;
using System.Text;

namespace PersonelTakipSistemi_UI.Helper
{
    public class PersonelHelper
    {
        public static async Task PersonelleriGetirAsync(DataGridView dgwVeriler, IPersonelService personelService)
        {
            dgwVeriler.DataSource = await personelService.SGetPersonellerWithBolumAsync();
            if (dgwVeriler.Columns["Id"] is { } idKolonu)
            {
                idKolonu.Visible = false;
            }
        }
    }
}
