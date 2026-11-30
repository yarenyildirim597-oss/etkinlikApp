using System;
using System.Collections.Generic;
using System.Text;
using System.IO;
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
            if (File.Exists(DosyaYolu))
            {
                string json = File.ReadAllText(DosyaYolu);
                return JsonSerializer.Deserialize<List<Kullanici>>(json) ?? new List<Kullanici>();
            }
            else
            {
                return new List<Kullanici>
                {
                new Kullanici { Id = 1, KullaniciAdi = "admin", Sifre = "1234", AdminMi = true },
                new Kullanici { Id = 2, KullaniciAdi = "ayse", Sifre = "1111", AdminMi = false },
                new Kullanici { Id = 3, KullaniciAdi = "mehmet", Sifre = "2222", AdminMi = false }
                };
            }
        }

        public static void Kaydet()
        {
            Directory.CreateDirectory(KlasorYolu);// Klasör yoksa oluştur
            string json = JsonSerializer.Serialize(Kullanicilar, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(DosyaYolu, json); 
        }

    }
}
