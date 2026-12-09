using PersonelTakipSistemi_DTO.DTOs.Adres;
using PersonelTakipSistemi_Entites.Model;

namespace PersonelTakipSistemi_Business.Abstract
{
    public interface IAdresService : IGenericService<Adres>
    {
        void Dogrula(AdresEkleDTO adres);
        void Dogrula(AdresGuncelleDTO adres);
        Task<(AdresListDTO, Guid)> SEKle(AdresEkleDTO adres, Guid personelId);
    }
}
