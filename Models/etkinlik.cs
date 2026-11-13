using System;
using System.Collections.Generic;
using System.Text;

namespace etkinlikApp.Models
{
    public enum Kategori
    {
        Konser, Tiyatro, Sinema, Sergi, Opera, Bale, StandUp, Workshop, Spor
    }
    public class Etkinlik
    {
        public int Id { get; set; }
        public string Ad { get; set; }
        public Kategori Kategori { get; set; }
        public string Ilce { get; set; }
        public decimal Fiyat { get; set; }
        public DateTime Tarih { get; set; }
        public string Mekan { get; set; }
        public string Aciklama { get; set; }

    }
}
