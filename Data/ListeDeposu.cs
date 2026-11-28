using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace etkinlikApp.Data
{
    public static class ListeDeposu
    {
        public static string DosyaYolu { get; set; } =
        Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
        "etkinlikApp", "listeKayitlari.json");
        public static List<Models.ListeKaydi> ListeKayitlari { get; set; } = new List<Models.ListeKaydi>();

        public static void ListeKayitlariniYukle()
        {
            if (File.Exists(DosyaYolu))
            {
                string json = File.ReadAllText(DosyaYolu);
                ListeKayitlari = JsonSerializer.Deserialize<List<Models.ListeKaydi>>(json) ?? new List<Models.ListeKaydi>();
                
            }
        }

        public static void ListeKayitlariniKaydet()
        {
            Directory.CreateDirectory(Path.GetDirectoryName(DosyaYolu)!); // Klasör yoksa oluştur (ilk çalıştırmada yok)
            string json = JsonSerializer.Serialize(ListeKayitlari);
            File.WriteAllText(DosyaYolu, json);
        }

        public static void ListeKaydiEkle(Models.ListeKaydi kayit)
        {
            ListeKayitlari.Add(kayit);
            ListeKayitlariniKaydet();
        }

        public static void ListeKaydiSil(int kullaniciId, int etkinlikId)
        {
            var kayit = ListeKayitlari
                .FirstOrDefault(k => k.KullaniciId == kullaniciId && k.EtkinlikId == etkinlikId);

            if (kayit != null)
            {
                ListeKayitlari.Remove(kayit);
                ListeKayitlariniKaydet();
            }
        }

        public static List<Models.ListeKaydi> KullaniciyaAitListeKayitlariniGetir(int kullaniciId)
        {
            return ListeKayitlari.FindAll(k => k.KullaniciId == kullaniciId);
        }

        public static List<Models.ListeKaydi> EtkinligeAitListeKayitlariniGetir(int etkinlikId)
        {
            return ListeKayitlari.FindAll(k => k.EtkinlikId == etkinlikId);
        }

        public static bool ListeKaydiVarMi(int kullaniciId, int etkinlikId)
        {
            return ListeKayitlari.Exists(k => k.KullaniciId == kullaniciId && k.EtkinlikId == etkinlikId);
        }

      

    }
}
