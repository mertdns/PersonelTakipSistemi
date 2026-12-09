
using PersonelTakipSistemi_DTO.DTOs.Adres;

namespace PersonelTakipSistemi_DTO.DTOs.Personel
{
    public class PersonelGuncelleDTO
    {
        public string? PersonelAd { get; set; }
        public string? PersonelSoyad { get; set; }
        public decimal? PersonelMaas { get; set; }
        public string? PersonelResimAd { get; set; }
        public Guid? BolumId { get; set; }
        public AdresGuncelleDTO Adres { get; set; }
        public DateTime GuncellenmeTarih { get; set; } = DateTime.Now;

    }
}
