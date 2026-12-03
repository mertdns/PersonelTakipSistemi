using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PersonelTakipSistemi_Entites.Model
{
    public class Bolum : Base
    {
        public string BolumAd { get; set; }

        // Navigation Property
        public List<Personel> Personeller { get; set; }
    }
}
