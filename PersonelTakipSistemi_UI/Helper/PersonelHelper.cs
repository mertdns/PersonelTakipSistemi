using PersonelTakipSistemi_Business.Abstract;
using PersonelTakipSistemi_Business.Config;
using PersonelTakipSistemi_DTO.DTOs.Personel;
using PersonelTakipSistemi_Entites.Model;
using System.Linq.Expressions;

namespace PersonelTakipSistemi_UI.Helper
{
    public class PersonelHelper
    {
        public static async Task PersonelleriGetirAsync(DataGridView dgwVeriler, IPersonelService personelService)
        {
            dgwVeriler.DataSource = null;
            dgwVeriler.DataSource = await personelService.SGetPersonellerWithBolumAsync();

            DataGridViewHelper.KolonGizle(dgwVeriler, "Id");
        }

        public static async Task ArananPersonelleriGetir(DataGridView dgwVeriler, IPersonelService personelService, Expression<Func<Personel, bool>> kural)
        {
            var bulunanPersoneller = await personelService.SCogulFiltre(kural);

            dgwVeriler.DataSource = null;
            dgwVeriler.DataSource = MapperConfig.Mapper.Map<List<PersonelListDTO>>(bulunanPersoneller);

            DataGridViewHelper.KolonGizle(dgwVeriler, "Id");
        }
    }
}
