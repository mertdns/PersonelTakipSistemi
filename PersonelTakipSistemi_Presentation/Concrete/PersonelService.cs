using PersonelTakipSistemi_Business.Abstract;
using PersonelTakipSistemi_Business.Config;
using PersonelTakipSistemi_DataAccess.Concrete;
using PersonelTakipSistemi_DataAccess.Repoistory;
using PersonelTakipSistemi_DTO.DTOs.Adres;
using PersonelTakipSistemi_DTO.DTOs.Personel;
using PersonelTakipSistemi_Entites.Model;
using System.ComponentModel.DataAnnotations;


namespace PersonelTakipSistemi_Business.Concrete
{
    public class PersonelService : GenericService<Personel>, IPersonelService
    {
        private readonly IPersonelRepository personelRepository;
        private readonly IAdresService adresService;

        public PersonelService() : this(new PersonelRepository(), new AdresService())
        {
        }

        public PersonelService(IPersonelRepository personelRepository, IAdresService adresService) : base(personelRepository)
        {
            this.personelRepository = personelRepository;
            this.adresService = adresService;
        }

        private static void DogrulaAlanlar(string? ad, string? soyad, decimal? maas, Guid? bolumId)
        {
            if (string.IsNullOrWhiteSpace(ad) || string.IsNullOrWhiteSpace(soyad))
            {
                throw new ValidationException("Personel adı ve soyadı boş olamaz.");
            }

            if (maas == null || maas <= 0)
            {
                throw new ValidationException("Maaş sıfırdan büyük ve doğru formatta olmalıdır.");
            }

            if (bolumId == null || bolumId == Guid.Empty)
            {
                throw new ValidationException("Personel bölümünü seçiniz.");
            }
        }

        private static void Dogrula(PersonelEkleDTO p)
            => DogrulaAlanlar(p.PersonelAd, p.PersonelSoyad, p.PersonelMaas, p.BolumId);

        private static void Dogrula(PersonelGuncelleDTO p)
            => DogrulaAlanlar(p.PersonelAd, p.PersonelSoyad, p.PersonelMaas, p.BolumId);

        public async Task<(PersonelListDTO, Guid)> SEKle(PersonelEkleDTO p)
        {
            Dogrula(p);

            var personel = await personelRepository.EKle(MapperConfig.Mapper.Map<Personel>(p));
            return (MapperConfig.Mapper.Map<PersonelListDTO>(personel), personel.Id);
        }

        public async Task<(PersonelListDTO, Guid)> SEKle(PersonelEkleDTO p, AdresEkleDTO adresDto)
        {
            Dogrula(p);
            adresService.Dogrula(adresDto);

            var personel = MapperConfig.Mapper.Map<Personel>(p);
            personel.Adres = MapperConfig.Mapper.Map<Adres>(adresDto);

            var eklenenPersonel = await personelRepository.EKle(personel);
            return (MapperConfig.Mapper.Map<PersonelListDTO>(eklenenPersonel), eklenenPersonel.Id);
        }

        public async Task SGuncelle(Guid id, PersonelGuncelleDTO p)
        {
            Dogrula(p);

            if (p.Adres is null)
            {
                throw new ValidationException("Personel adres bilgileri boş olamaz.");
            }

            adresService.Dogrula(p.Adres);

            var mevcutPersonel = await personelRepository.Id(id);
            if (mevcutPersonel is null)
            {
                throw new ValidationException("Güncellenecek personel bulunamadı.");
            }

            // Eski Bolum nesnesi yeni BolumId ile çakışmasın diye sıfırlanır.
            mevcutPersonel.Bolum = null!;
            MapperConfig.Mapper.Map(p, mevcutPersonel);
            mevcutPersonel.Id = id;

            await personelRepository.Guncelle(mevcutPersonel);
        }

        public async Task<List<PersonelListDTO>> SGetPersonellerWithBolumAsync()
        {
            var personeller = await personelRepository.GetPersonellerWithBolumAsync();
            return MapperConfig.Mapper.Map<List<PersonelListDTO>>(personeller);
        }
    }
}
