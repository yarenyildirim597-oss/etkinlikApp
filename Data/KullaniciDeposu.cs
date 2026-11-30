using System;
using System.Collections.Generic;
using System.Text;
using System.IO;
using System.Text.Json;//dosyadan veri okuma ve yazma işlemleri için gerekli kütüphane 
using etkinlikApp.Models;
using System.IO;

namespace etkinlikApp.Data
{
    public static class KullaniciDeposu
    {
        private static readonly string DosyaYolu =
        Path.Combine(AppContext.BaseDirectory, "kullanicilar.json");

        public static List<Kullanici> Kullanicilar { get; } = Yukle();

        private static List<Kullanici> Yukle()
        {
            if (File.Exists(DosyaYolu))
            {
                string json = File.ReadAllText(DosyaYolu);
                return JsonSerializer.Deserialize<List<Kullanici>>(json) ?? new List<Kullanici>();
            }
            else
                return new List<Kullanici>();
        }

        public static void Kaydet()
        {
            string json = JsonSerializer.Serialize(Kullanicilar, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(DosyaYolu, json); 
        }

    }
}
