using AutoMapper;
using PersonelTakipSistemi_DTO.DTOs.Adres;
using PersonelTakipSistemi_Entites.Model;

namespace PersonelTakipSistemi_Business.Mapping
{
    public class AdresMap : Profile
    {
        public AdresMap()
        {
            CreateMap<Adres, AdresEkleDTO>().ReverseMap();
            CreateMap<Adres, AdresListDTO>().ReverseMap();
        }
    }
}
