using PersonelTakipSistemi_DTO.DTOs.Adres;
using PersonelTakipSistemi_Entites.Model;

namespace PersonelTakipSistemi_Business.Abstract
{
    public interface IAdresService : IGenericService<Adres>
    {
        Task<(AdresListDTO, Guid)> SEKle(AdresEkleDTO adres, Guid personelId);
    }
}
