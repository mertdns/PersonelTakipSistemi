using AutoMapper;
using PersonelTakipSistemi_DTO.DTOs.Adres;
using PersonelTakipSistemi_Entites.Model;

namespace PersonelTakipSistemi_Business.Mapping
{
    public class AdresMap : Profile
    {
        public AdresMap()
        {
            CreateMap<Adres, AdresEkleDTO>()
                .ReverseMap()
                .ForMember(dest => dest.Ulke, opt => opt.MapFrom(src => string.IsNullOrWhiteSpace(src.Ulke) ? "Türkiye" : src.Ulke));

            CreateMap<Adres, AdresListDTO>().ReverseMap();

            CreateMap<Adres, AdresGuncelleDTO>()
                .ReverseMap()
                .ForMember(dest => dest.Id, opt => opt.Ignore()) // Mevcut adresin Id'sini bozmaz
                .ForMember(dest => dest.Ulke, opt => opt.MapFrom(src => string.IsNullOrWhiteSpace(src.Ulke) ? "Türkiye" : src.Ulke));
        }
    }
}
