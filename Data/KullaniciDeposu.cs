using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;//dosyadan veri okuma ve yazma işlemleri için gerekli kütüphane sonra kullanılacak

namespace etkinlikApp.Data
{
    public static class KullaniciDeposu
    {
        public static List<Models.Kullanici> Kullanicilar { get; set; } = new List<Models.Kullanici>
        {
            new Models.Kullanici { Id = 1, KullaniciAdi = "admin", AdminMi = "true", Sifre = "admin123" },
            new Models.Kullanici { Id = 2, KullaniciAdi = "yaren", AdminMi = "false", Sifre = "yaren123" },
            new Models.Kullanici { Id = 3, KullaniciAdi = "sena", AdminMi = "false", Sifre = "sena456" }
        };
    }
}
