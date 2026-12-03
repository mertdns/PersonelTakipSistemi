using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PersonelTakipSistemi_Entites.Model
{
    public class Adres : Base
    {
        [StringLength(50)]
        public string Ulke { get; set; } = "Türkiye";


        [StringLength(50)]
        public string Il { get; set; }


        [StringLength(50)]
        public string Ilce { get; set; }


        [StringLength(50)]
        public string Mahalle { get; set; }


        [StringLength(250)]
        public string Detay { get; set; }
        
        // Foreign Key
        public Guid PersonelId { get; set; }

        // Navigation Property
        [ForeignKey(nameof(PersonelId))]
        public Personel Personel { get; set; }
    }
}
