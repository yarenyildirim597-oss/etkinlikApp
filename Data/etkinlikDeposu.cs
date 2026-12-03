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
        // Etkinlikler de diğer veriler gibi AppData'da tutulur. Eskiden program klasörüne (bin) yazılıyordu;
        // Rebuild/Clean yapınca ya da proje kopyalanınca admin'in eklediği etkinlikler kayboluyordu.
        private static readonly string DosyaYolu = Path.Combine(JsonDosya.KlasorYolu, "etkinlikler.json");

        // İlk çalıştırmada başlangıç verisi olarak program klasöründeki Etkinlikler.json kullanılır.
        private static readonly string BaslangicDosyasi = Path.Combine(AppContext.BaseDirectory, "Etkinlikler.json");

        private static readonly JsonSerializerOptions Ayarlar = new JsonSerializerOptions
        {
            WriteIndented = true,
            Converters = { new JsonStringEnumConverter() }
        };

        public static List<Models.Etkinlik> Etkinlikler = Yukle();

        private static List<Models.Etkinlik> Yukle()
        {
            string okunacak = File.Exists(DosyaYolu) ? DosyaYolu : BaslangicDosyasi;
            return JsonDosya.Oku(okunacak, () => new List<Models.Etkinlik>(), Ayarlar);
        }

        private static void Kaydet()
        {
            JsonDosya.Yaz(DosyaYolu, Etkinlikler, Ayarlar);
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

        // Etkinlik silinince ona bağlı liste kayıtları ve değerlendirmeler de silinir.
        // Yoksa aynı Id ile eklenen yeni bir etkinlik eskisinin yorumlarını ve liste kayıtlarını devralıyordu.
        public static void Sil(int id)
        {
            Etkinlikler.RemoveAll(x => x.Id == id);
            Kaydet();
            ListeDeposu.EtkinligeAitKayitlariSil(id);
            DegerlendirmeDeposu.EtkinligeAitleriSil(id);
        }
    }
}
