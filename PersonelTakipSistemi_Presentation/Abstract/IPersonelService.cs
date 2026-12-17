using PersonelTakipSistemi_DTO.DTOs.Adres;
using PersonelTakipSistemi_DTO.DTOs.Personel;
using PersonelTakipSistemi_Entites.Model;
using System.Linq.Expressions;

namespace PersonelTakipSistemi_Business.Abstract
{
    public interface IPersonelService : IGenericService<Personel>
    {
        Task<List<PersonelListDTO>> SGetPersonellerWithBolumAsync();
        Task<(PersonelListDTO, Guid)> SEKle(PersonelEkleDTO p);
        Task<(PersonelListDTO, Guid)> SEKle(PersonelEkleDTO p, AdresEkleDTO adres);
        Task SGuncelle(Guid id, PersonelGuncelleDTO p);
    }
}
