using System;
using System.Collections.Generic;
using System.Text;


namespace etkinlikApp.Models
{
    public class Kullanici
    {
        public int Id { get; set; }
        public string KullaniciAdi { get; set; }
        public bool AdminMi { get; set; }
        public string Sifre { get; set; }
        public DateTime? SonGiris { get; set; }
    }
}
