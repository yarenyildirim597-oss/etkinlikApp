using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;//dosyadan veri okuma ve yazma işlemleri için gerekli kütüphane 
using etkinlikApp.Models;


namespace etkinlikApp.Data
{
    public static class KullaniciDeposu
    {
        private static readonly string KlasorYolu = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "etkinlikApp");
        private static readonly string DosyaYolu = Path.Combine(KlasorYolu, "kullanicilar.json");

        public static List<Kullanici> Kullanicilar { get; } = Yukle();

        private static List<Kullanici> Yukle()
        {
            // Dosya yoksa ya da bozuksa varsayılan kullanıcılarla başlanır (admin her zaman giriş yapabilsin).
            return JsonDosya.Oku(DosyaYolu, () => new List<Kullanici>
            {
                new Kullanici { Id = 1, KullaniciAdi = "admin", Sifre = "1234", AdminMi = true },
                new Kullanici { Id = 2, KullaniciAdi = "ayse", Sifre = "1111", AdminMi = false },
                new Kullanici { Id = 3, KullaniciAdi = "mehmet", Sifre = "2222", AdminMi = false }
            });
        }

        public static void Kaydet()
        {
            JsonDosya.Yaz(DosyaYolu, Kullanicilar, new JsonSerializerOptions { WriteIndented = true });
        }

    }
}
