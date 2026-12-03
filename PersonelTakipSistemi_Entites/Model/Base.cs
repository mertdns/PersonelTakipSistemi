using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PersonelTakipSistemi_Entites.Model
{
    public class Base
    {
        [Key]
        public Guid Id { get; set; }

        public DateTime OlusturulmaTarih { get; set; } = DateTime.Now;

        public DateTime GuncellenmeTarih { get; set; } = DateTime.Now;

    }
}
