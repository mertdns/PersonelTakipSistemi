using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PersonelTakipSistemi_DTO.DTOs.Yonetici
{
    public class YoneticiEkleDTO
    {
        public string YoneticiAd { get; set; }
        public string YoneticiSoyad { get; set; }
        public string YoneticiEposta { get; set; }
        public string YoneticiSifre { get; set; }
    }
}
