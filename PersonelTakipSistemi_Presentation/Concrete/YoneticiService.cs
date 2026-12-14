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

        public void Dogrula(YoneticiEkleDTO dto)
        {
            if (string.IsNullOrWhiteSpace(dto.YoneticiAd) || string.IsNullOrWhiteSpace(dto.YoneticiSoyad))
            {
                throw new ValidationException("Yönetici ad ve soyad alanları zorunlu.");
            }

            if (string.IsNullOrWhiteSpace(dto.YoneticiEposta) || string.IsNullOrWhiteSpace(dto.YoneticiSifre))
            {
                throw new ValidationException("Yönetici eposta ve şifre alanları zorunlu.");
            }
            else
            {
                Dogrula(MapperConfig.Mapper.Map<YoneticiGirisDTO>(dto));
            }
        }

        public void Dogrula(YoneticiGirisDTO dto)
        {
            if (dto is null)
            {
                throw new ValidationException("Giriş bilgileri boş olamaz.");
            }

            if (string.IsNullOrWhiteSpace(dto.YoneticiEposta))
            {
                throw new ValidationException("E-posta alanı zorunludur.");
            }

            if (string.IsNullOrWhiteSpace(dto.YoneticiSifre))
            {
                throw new ValidationException("Şifre alanı zorunludur.");
            }

            if (dto.YoneticiEposta.Length > 254)
            {
                throw new ValidationException("E-posta adresi çok uzun.");
            }

            if (!(new EmailAddressAttribute().IsValid(dto.YoneticiEposta)))
            {
                throw new ValidationException("Geçerli bir e-posta adresi giriniz.");
            }

            if (dto.YoneticiSifre.Length < 8)
            {
                throw new ValidationException("Şifre en az 8 karakter olmalıdır.");
            }

            if (dto.YoneticiSifre.Length > 128)
            {
                throw new ValidationException("Şifre en fazla 128 karakter olabilir.");
            }
        }

        public async Task<bool> GirisDogrula(YoneticiGirisDTO dto)
        {
            Dogrula(dto);

            var kullanici = await yoneticiRepository.TekilFiltre(x => x.YoneticiEposta == dto.YoneticiEposta);

            if (kullanici != null)
            {
                bool dogruMu = SifreleHelper.Dogrula(dto.YoneticiSifre, kullanici.YoneticiSifre);

                if (dogruMu)
                {
                    return dogruMu;
                }
            }

            throw new ValidationException("Yönetici E-Posta veya Şifre alanı yanlış");
        }

        public async Task<YoneticiListDTO> SEKle(YoneticiEkleDTO dto)
        {
            Dogrula(dto);

            dto.YoneticiSifre = SifreleHelper.Sha256Hashle(dto.YoneticiSifre);

            var eklenen = await yoneticiRepository.EKle(MapperConfig.Mapper.Map<Yonetici>(dto));

            return MapperConfig.Mapper.Map<YoneticiListDTO>(eklenen);
        }

        public async Task<List<YoneticiListDTO>> SListele()
        {
            return MapperConfig.Mapper.Map<List<YoneticiListDTO>>(await yoneticiRepository.Listele());
        }
    }
}
