using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using etkinlikApp.Models;

namespace etkinlikApp.Data
{
    // Değerlendirmeleri saklar (degerlendirmeler.json) ve değerlendirme kurallarını uygular.
    public static class DegerlendirmeDeposu
    {
        private static readonly string KlasorYolu = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "etkinlikApp");
        private static readonly string DosyaYolu = Path.Combine(KlasorYolu, "degerlendirmeler.json");

        // Liste dışarıya kapalı: değerlendirme yalnızca bu sınıfın metotlarıyla eklenir ya da silinir,
        // böylece kurallar (katılmış olmak, tek değerlendirme) atlanamaz.
        private static readonly List<Degerlendirme> degerlendirmeler = Yukle();

        // Dışarıya yalnızca okunabilir hali verilir.
        public static IReadOnlyList<Degerlendirme> Hepsi => degerlendirmeler;

        private static List<Degerlendirme> Yukle()
        {
            if (!File.Exists(DosyaYolu))
                return new List<Degerlendirme>();

            string json = File.ReadAllText(DosyaYolu);
            return JsonSerializer.Deserialize<List<Degerlendirme>>(json) ?? new List<Degerlendirme>();
        }

        private static void DosyayaYaz()
        {
            Directory.CreateDirectory(KlasorYolu); // Klasör yoksa oluştur (ilk çalıştırmada yok)
            string json = JsonSerializer.Serialize(degerlendirmeler, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(DosyaYolu, json);
        }

        // "Katıldığı etkinlik" kuralı: etkinlik kullanıcının listesinde ve tarihi geçmiş olmalı.
        public static bool DegerlendirilebilirMi(int kullaniciId, Etkinlik etkinlik)
        {
            bool listesindeMi = ListeDeposu.ListeKaydiVarMi(kullaniciId, etkinlik.Id);
            bool tarihiGectiMi = etkinlik.Tarih.Date < DateTime.Today;
            return listesindeMi && tarihiGectiMi;
        }

        // Kullanıcının değerlendirebileceği (katıldığı) etkinlikler, en yeniden eskiye.
        public static List<Etkinlik> DegerlendirilebilecekEtkinlikler(int kullaniciId)
        {
            return EtkinlikDeposu.Etkinlikler
                .Where(e => DegerlendirilebilirMi(kullaniciId, e))
                .OrderByDescending(e => e.Tarih)
                .ToList();
        }

        // Kullanıcının bu etkinliğe daha önce yaptığı değerlendirme; yoksa null.
        public static Degerlendirme? KullanicininDegerlendirmesi(int kullaniciId, int etkinlikId)
        {
            return degerlendirmeler.FirstOrDefault(d => d.KullaniciId == kullaniciId && d.EtkinlikId == etkinlikId);
        }

        // Bir kullanıcı bir etkinliğe tek değerlendirme yapar: daha önce yaptıysa güncellenir, yoksa eklenir.
        public static void Kaydet(int kullaniciId, Etkinlik etkinlik, int puan, string yorum)
        {
            if (!DegerlendirilebilirMi(kullaniciId, etkinlik))
                throw new InvalidOperationException("Yalnızca listenizdeki ve tarihi geçmiş etkinlikleri değerlendirebilirsiniz.");

            Degerlendirme? mevcut = KullanicininDegerlendirmesi(kullaniciId, etkinlik.Id);
            if (mevcut != null)
            {
                mevcut.Puan = puan;
                mevcut.Yorum = yorum.Trim();
                mevcut.Tarih = DateTime.Now;
            }
            else
            {
                degerlendirmeler.Add(new Degerlendirme
                {
                    Id = degerlendirmeler.Count == 0 ? 1 : degerlendirmeler.Max(d => d.Id) + 1,
                    KullaniciId = kullaniciId,
                    EtkinlikId = etkinlik.Id,
                    Puan = puan,
                    Yorum = yorum.Trim(),
                    Tarih = DateTime.Now
                });
            }
            DosyayaYaz();
        }

        // Bir etkinliğin bütün değerlendirmeleri, en yeniden eskiye.
        public static List<Degerlendirme> EtkinliginDegerlendirmeleri(int etkinlikId)
        {
            return degerlendirmeler
                .Where(d => d.EtkinlikId == etkinlikId)
                .OrderByDescending(d => d.Tarih)
                .ToList();
        }

        // Ortalama puan; hiç değerlendirme yoksa null.
        public static double? OrtalamaPuan(int etkinlikId)
        {
            var puanlar = degerlendirmeler.Where(d => d.EtkinlikId == etkinlikId).Select(d => d.Puan).ToList();
            if (puanlar.Count == 0)
                return null;
            return puanlar.Average();
        }

        public static void Sil(int degerlendirmeId)
        {
            if (degerlendirmeler.RemoveAll(d => d.Id == degerlendirmeId) > 0)
                DosyayaYaz();
        }
    }
}
