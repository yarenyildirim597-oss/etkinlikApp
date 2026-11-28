using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;

namespace etkinlikApp.Data
{
    public static class EtkinlikDeposu
    {
        public static List<Models.Etkinlik> Etkinlikler = new List<Models.Etkinlik>
        {
            new Models.Etkinlik { Id = 1, Ad = "Perma Konseri", Kategori = Models.Kategori.Konser, Ilce = "Bostanlı", Fiyat = 980.00m, Tarih = new DateTime(2027, 1, 6), Mekan = "Bostanlı Fuat Taşer Tiyatrosu", Aciklama = "PERMAVERSE turnesi başlıyor!!!" },
            new Models.Etkinlik { Id = 2, Ad = "Çok Güzel Hareketler 2", Kategori = Models.Kategori.Tiyatro, Ilce = "Bostanlı", Fiyat = 100.00m, Tarih = new DateTime(2026, 11, 18), Mekan = "Bostanlı Fuat Taşer Tiyatrosu", Aciklama = "BKM Mutfak’ın 20 kişiden oluşan ekibi, atölyeden yeni çıkan skeçleri ile şehrinizde, sizlerle." },
            new Models.Etkinlik { Id = 3, Ad = "Sinema Gösterimi", Kategori = Models.Kategori.Sinema, Ilce = "Şişli", Fiyat = 50.00m, Tarih = new DateTime(2026, 12, 5), Mekan = "Cevahir Sineması", Aciklama = "Sinema Gösterimi" },
            new Models.Etkinlik { Id = 4, Ad = "Sanat Sergisi", Kategori = Models.Kategori.Sergi, Ilce = "Beyoğlu", Fiyat = 30.00m, Tarih = new DateTime(2026, 11, 20), Mekan = "Pera Müzesi", Aciklama = "Sanat Sergisi" },
            new Models.Etkinlik { Id = 5, Ad = "Opera Gösterisi", Kategori = Models.Kategori.Opera, Ilce = "Fatih", Fiyat = 200.00m, Tarih = new DateTime(2027, 1, 15), Mekan = "Süreyya Operası", Aciklama = "Opera Gösterisi" },
            new Models.Etkinlik { Id = 6, Ad = "Bale Performansı", Kategori = Models.Kategori.Bale, Ilce = "Kadıköy", Fiyat = 180.00m, Tarih = new DateTime(2027, 1, 5), Mekan = "Kadıköy Halk Eğitim Merkezi", Aciklama = "Bale Performansı" },
            new Models.Etkinlik { Id = 7, Ad = "Stand-Up Gösterisi", Kategori = Models.Kategori.StandUp, Ilce = "Beşiktaş", Fiyat = 80.00m, Tarih = new DateTime(2026, 12, 10), Mekan = "Beşiktaş Kültür Merkezi", Aciklama = "Stand-Up Gösterisi" },
            new Models.Etkinlik { Id = 8, Ad = "Müzik Festivali", Kategori = Models.Kategori.Konser, Ilce = "Kadıköy", Fiyat = 150.00m, Tarih = new DateTime(2026, 11, 20), Mekan = "Kadıköy Kültür Merkezi", Aciklama = "Müzik Festivali" }
        };
        public static List<Models.Etkinlik> Hepsi()
        {
            return Etkinlikler.OrderBy(e => e.Tarih).ToList();
        }

        public static void Ekle(Models.Etkinlik e)
        {
            e.Id = Etkinlikler.Count == 0 ? 1 : Etkinlikler.Max(x => x.Id) + 1;
            Etkinlikler.Add(e);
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
        }

        public static void Sil(int id)
        {
            Etkinlikler.RemoveAll(x => x.Id == id);
        }
    }
}

