using PersonelTakipSistemi_DTO.DTOs.Yonetici;
using PersonelTakipSistemi_Entites.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace PersonelTakipSistemi_Business.Abstract
{
    public interface IYoneticiService : IGenericService<Yonetici>
    {
        Task<YoneticiListDTO> SEKle(YoneticiEkleDTO p);
        Task<List<YoneticiListDTO>> SListele();
        void Dogrula(YoneticiEkleDTO p);
    }
}
