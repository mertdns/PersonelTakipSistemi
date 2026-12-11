using System.ComponentModel.DataAnnotations;

namespace PersonelTakipSistemi_Entites.Model
{
    public class Yonetici : Base
    {
        [StringLength(50)]
        public string YoneticiAd { get; set; }


        [StringLength(50)]
        public string YoneticiSoyad { get; set; }


        [StringLength(100)]
        public string YoneticiEposta { get; set; }


        public string YoneticiSifre { get; set; }
    }
}
