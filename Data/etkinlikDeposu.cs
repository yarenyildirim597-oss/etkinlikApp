using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;
using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace etkinlikApp.Data
{
    public static class EtkinlikDeposu
    {
        private static readonly string DosyaYolu =
            Path.Combine(AppContext.BaseDirectory, "etkinlikler.json");

        private static readonly JsonSerializerOptions Ayarlar = new JsonSerializerOptions
        {
            WriteIndented = true,
            Converters = { new JsonStringEnumConverter() }
        };

        public static List<Models.Etkinlik> Etkinlikler = Yukle();

        private static List<Models.Etkinlik> Yukle()
        {
            if (!File.Exists(DosyaYolu))
                return new List<Models.Etkinlik>();

            string json = File.ReadAllText(DosyaYolu);
            return JsonSerializer.Deserialize<List<Models.Etkinlik>>(json, Ayarlar)
                   ?? new List<Models.Etkinlik>();
        }

        private static void Kaydet()
        {
            string json = JsonSerializer.Serialize(Etkinlikler, Ayarlar);
            File.WriteAllText(DosyaYolu, json);
        }

        public static List<Models.Etkinlik> Hepsi()
        {
            return Etkinlikler.OrderBy(e => e.Tarih).ToList();
        }

        public static void Ekle(Models.Etkinlik e)
        {
            e.Id = Etkinlikler.Count == 0 ? 1 : Etkinlikler.Max(x => x.Id) + 1;
            Etkinlikler.Add(e);
            Kaydet();
        }

        public static void Guncelle(Models.Etkinlik e)
        {
            var m = Etkinlikler.FirstOrDefault(x => x.Id == e.Id);
            if (m == null) return;
            m.Ad = e.Ad;
            m.Kategori = e.Kategori;
            m.Ilce = e.Ilce;
            m.Fiyat = e.Fiyat;
            m.Tarih = e.Tarih;
            m.Mekan = e.Mekan;
            m.Aciklama = e.Aciklama;
            Kaydet();
        }

        public static void Sil(int id)
        {
            Etkinlikler.RemoveAll(x => x.Id == id);
            Kaydet();
        }
    }
}

