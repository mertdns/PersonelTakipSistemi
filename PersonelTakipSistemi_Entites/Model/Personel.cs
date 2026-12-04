using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PersonelTakipSistemi_Entites.Model
{
    public class Personel : Base
    {

        [StringLength(50)]
        public string PersonelAd { get; set; }

        [StringLength(50)]
        public string PersonelSoyad { get; set; }

        public decimal PersonelMaas { get; set; }

        public string? PersonelResimAd { get; set; }

        // Foreign Key
        public Guid BolumId { get; set; }


        // Navigation Properties

        [ForeignKey(nameof(BolumId))]
        public Bolum Bolum { get; set; }

        public Adres? Adres { get; set; }
    }
}
