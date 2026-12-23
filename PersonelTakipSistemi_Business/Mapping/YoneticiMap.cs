using AutoMapper;
using PersonelTakipSistemi_DTO.DTOs.Yonetici;
using PersonelTakipSistemi_Entites.Model;

namespace PersonelTakipSistemi_Business.Mapping
{
    public class YoneticiMap : Profile
    {
        public YoneticiMap()
        {
            CreateMap<Yonetici, YoneticiEkleDTO>().ReverseMap();
            CreateMap<Yonetici, YoneticiListDTO>().ReverseMap();
            CreateMap<YoneticiEkleDTO, YoneticiGirisDTO>().ReverseMap();
        }
    }
}
