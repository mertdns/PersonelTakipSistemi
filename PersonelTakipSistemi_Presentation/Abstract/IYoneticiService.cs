using PersonelTakipSistemi_DTO.DTOs.Yonetici;
using PersonelTakipSistemi_Entites.Model;

namespace PersonelTakipSistemi_Business.Abstract
{
    public interface IYoneticiService : IGenericService<Yonetici>
    {
        Task<YoneticiListDTO> SEKle(YoneticiEkleDTO p);
        Task<List<YoneticiListDTO>> SListele();
        Task<bool> GirisDogrula(YoneticiGirisDTO dto);
        void Dogrula(YoneticiEkleDTO p);
        void Dogrula(YoneticiGirisDTO p);
    }
}
