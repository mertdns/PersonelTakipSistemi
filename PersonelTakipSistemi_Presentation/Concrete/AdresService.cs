using PersonelTakipSistemi_Business.Abstract;
using PersonelTakipSistemi_Business.Config;
using PersonelTakipSistemi_DataAccess.Concrete;
using PersonelTakipSistemi_DataAccess.Repoistory;
using PersonelTakipSistemi_DTO.DTOs.Adres;
using PersonelTakipSistemi_Entites.Model;
using System.ComponentModel.DataAnnotations;

namespace PersonelTakipSistemi_Business.Concrete
{
    public class AdresService : GenericService<Adres>, IAdresService
    {
        private readonly IAdresRepository adresRepository;

        public AdresService() : this(new AdresRepository())
        {
        }

        public AdresService(IAdresRepository adresRepository) : base(adresRepository)
        {
            this.adresRepository = adresRepository;
        }

        public void Dogrula(AdresEkleDTO adresDto)
        {
            if (string.IsNullOrWhiteSpace(adresDto.Il) || string.IsNullOrWhiteSpace(adresDto.Ilce))
            {
                throw new ValidationException("Personel adresinde il ve ilçe değerleri zorunlu.");
            }

            if (string.IsNullOrWhiteSpace(adresDto.Detay) || string.IsNullOrWhiteSpace(adresDto.Mahalle))
            {
                throw new ValidationException("Personel adresinde mahalle ve detay bilgisi zorunlu.");
            }
        }

        public async Task<(AdresListDTO, Guid)> SEKle(AdresEkleDTO adresDto, Guid personelId)
        {
            Dogrula(adresDto);

            var adres = MapperConfig.Mapper.Map<Adres>(adresDto);
            adres.PersonelId = personelId;

            return (MapperConfig.Mapper.Map<AdresListDTO>(await adresRepository.EKle(adres)), adres.Id);
        }
    }
}
