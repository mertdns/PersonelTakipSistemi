using AutoMapper;
using PersonelTakipSistemi_DTO.DTOs.Personel;
using PersonelTakipSistemi_Entites.Model;

namespace PersonelTakipSistemi_Business.Mapping
{
    public class PersonelMap : Profile
    {
        public PersonelMap()
        {
            CreateMap<Personel, PersonelEkleDTO>()
                .ReverseMap()
                .ForMember(dest => dest.Id, opt => opt.Ignore());

            CreateMap<Personel, PersonelListDTO>()
                .ForMember(dest => dest.BolumAd, opt => opt.MapFrom(src => src.Bolum != null ? src.Bolum.BolumAd : string.Empty))
                .ForMember(dest => dest.PersonelAdres, opt => opt.MapFrom(src =>
                    src.Adres != null
                        ? $"{src.Adres.Mahalle}, {src.Adres.Detay} {src.Adres.Ilce}/{src.Adres.Il}"
                        : null))
                .ReverseMap()
                .ForMember(dest => dest.Bolum, opt => opt.Ignore())
                .ForMember(dest => dest.Adres, opt => opt.Ignore());

            CreateMap<Personel, PersonelGuncelleDTO>().ReverseMap();
        }
    }
}
