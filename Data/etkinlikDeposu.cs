using System;
using System.Collections.Generic;
using System.Text;

namespace etkinlikApp.Data
{
    public static class EtkinlikDeposu
    {
        public static List<Models.Etkinlik> Etkinlikler = new List<Models.Etkinlik>
        {
            new Models.Etkinlik { Id = 1, Ad = "Rock Konseri", Kategori = Models.Kategori.Konser, Ilce = "Kadıköy", Fiyat = 150.00m, Tarih = new DateTime(2026, 12, 15), Mekan = "Moda Sahnesi" },
            new Models.Etkinlik { Id = 2, Ad = "Tiyatro Oyunu", Kategori = Models.Kategori.Tiyatro, Ilce = "Beşiktaş", Fiyat = 100.00m, Tarih = new DateTime(2026, 11, 18), Mekan = "Beşiktaş Kültür Merkezi" },
            new Models.Etkinlik { Id = 3, Ad = "Sinema Gösterimi", Kategori = Models.Kategori.Sinema, Ilce = "Şişli", Fiyat = 50.00m, Tarih = new DateTime(2026, 12, 5), Mekan = "Cevahir Sineması" },
            new Models.Etkinlik { Id = 4, Ad = "Sanat Sergisi", Kategori = Models.Kategori.Sergi, Ilce = "Beyoğlu", Fiyat = 30.00m, Tarih = new DateTime(2026, 11, 20), Mekan = "Pera Müzesi" },
            new Models.Etkinlik { Id = 5, Ad = "Opera Gösterisi", Kategori = Models.Kategori.Opera, Ilce = "Fatih", Fiyat = 200.00m, Tarih = new DateTime(2027, 1, 15), Mekan = "Süreyya Operası" },
            new Models.Etkinlik { Id = 6, Ad = "Bale Performansı", Kategori = Models.Kategori.Bale, Ilce = "Kadıköy", Fiyat = 180.00m, Tarih = new DateTime(2027, 1, 5), Mekan = "Kadıköy Halk Eğitim Merkezi" },
            new Models.Etkinlik { Id = 7, Ad = "Stand-Up Gösterisi", Kategori = Models.Kategori.StandUp, Ilce = "Beşiktaş", Fiyat = 80.00m, Tarih = new DateTime(2026, 12, 10), Mekan = "Beşiktaş Kültür Merkezi" }
        };
    };
}
