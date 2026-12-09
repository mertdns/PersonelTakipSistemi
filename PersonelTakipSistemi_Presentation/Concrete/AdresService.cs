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

        private static void DogrulaAlanlar(string? il, string? ilce, string? mahalle, string? detay)
        {
            if (string.IsNullOrWhiteSpace(il) || string.IsNullOrWhiteSpace(ilce))
            {
                throw new ValidationException("Personel adresinde il ve ilçe değerleri zorunlu.");
            }

            if (string.IsNullOrWhiteSpace(detay) || string.IsNullOrWhiteSpace(mahalle))
            {
                throw new ValidationException("Personel adresinde mahalle ve detay bilgisi zorunlu.");
            }
        }

        public void Dogrula(AdresEkleDTO adresDto)
            => DogrulaAlanlar(adresDto.Il, adresDto.Ilce, adresDto.Mahalle, adresDto.Detay);

        public void Dogrula(AdresGuncelleDTO adresDto)
            => DogrulaAlanlar(adresDto.Il, adresDto.Ilce, adresDto.Mahalle, adresDto.Detay);

        public async Task<(AdresListDTO, Guid)> SEKle(AdresEkleDTO adresDto, Guid personelId)
        {
            Dogrula(adresDto);

            var adres = MapperConfig.Mapper.Map<Adres>(adresDto);
            adres.PersonelId = personelId;

            return (MapperConfig.Mapper.Map<AdresListDTO>(await adresRepository.EKle(adres)), adres.Id);
        }
    }
}
