using System;
using System.Collections.Generic;
using System.Text;

namespace PersonelTakipSistemi_DTO.DTOs.Adres
{
    public class AdresGuncelleDTO
    {
        public string? Ulke { get; set; }

        public string? Il { get; set; }

        public string? Ilce { get; set; }

        public string? Mahalle { get; set; }

        public string? Detay { get; set; }
        public DateTime GuncellenmeTarih { get; set; } = DateTime.Now;

    }
}
