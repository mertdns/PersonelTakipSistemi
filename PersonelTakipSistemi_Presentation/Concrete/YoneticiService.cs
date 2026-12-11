using PersonelTakipSistemi_Business.Abstract;
using PersonelTakipSistemi_Business.Config;
using PersonelTakipSistemi_Business.Helper;
using PersonelTakipSistemi_DataAccess.Concrete;
using PersonelTakipSistemi_DataAccess.Repoistory;
using PersonelTakipSistemi_DTO.DTOs.Yonetici;
using PersonelTakipSistemi_Entites.Model;
using System.ComponentModel.DataAnnotations;


namespace PersonelTakipSistemi_Business.Concrete
{
    public class YoneticiService : GenericService<Yonetici>, IYoneticiService
    {
        private readonly IYoneticiRepository yoneticiRepository;

        public YoneticiService() : this(new YoneticiRepository())
        {
            
        }

        public YoneticiService(IYoneticiRepository yoneticiRepository) : base(yoneticiRepository)
        {
            this.yoneticiRepository = yoneticiRepository;
        }

        public void Dogrula(YoneticiEkleDTO p)
        {
            if (string.IsNullOrWhiteSpace(p.YoneticiAd) || string.IsNullOrWhiteSpace(p.YoneticiSoyad))
            {
                throw new ValidationException("Yönetici ad ve soyad alanları zorunlu.");
            }

            if (string.IsNullOrWhiteSpace(p.YoneticiEposta) || string.IsNullOrWhiteSpace(p.YoneticiSifre))
            {
                throw new ValidationException("Yönetici eposta ve şifre alanları zorunlu.");
            }
        }

        public async Task<YoneticiListDTO> SEKle(YoneticiEkleDTO p)
        {
            Dogrula(p);

            p.YoneticiSifre = SifreleHelper.Sha256Hashle(p.YoneticiSifre);

            var eklenen = await yoneticiRepository.EKle(MapperConfig.Mapper.Map<Yonetici>(p));

            return MapperConfig.Mapper.Map<YoneticiListDTO>(eklenen);
        }

        public async Task<List<YoneticiListDTO>> SListele()
        {
            return MapperConfig.Mapper.Map<List<YoneticiListDTO>>(await yoneticiRepository.Listele());
        }
    }
}
