using System;
using System.IO;
using System.Text.Json;

namespace etkinlikApp.Data
{
    // Bütün depoların ortak dosya işlemleri: veriler AppData\etkinlikApp klasöründe tutulur.
    public static class JsonDosya
    {
        public static readonly string KlasorYolu = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "etkinlikApp");

        // Dosyayı okur. Dosya yoksa ya da bozuksa uygulama çökmez, "varsayilan" döner.
        // Bozuk dosya silinmez, yanına ".bozuk" uzantılı yedeği alınır (bir sonraki kayıtta üzerine yazılmasın diye).
        public static T Oku<T>(string dosyaYolu, Func<T> varsayilan, JsonSerializerOptions? ayarlar = null)
        {
            if (!File.Exists(dosyaYolu))
                return varsayilan();

            try
            {
                string json = File.ReadAllText(dosyaYolu);
                return JsonSerializer.Deserialize<T>(json, ayarlar) ?? varsayilan();
            }
            catch (Exception ex) when (ex is JsonException || ex is IOException || ex is ArgumentException || ex is NotSupportedException)
            {
                // ArgumentException: örneğin dosyadaki puan 1-5 dışındaysa Degerlendirme.Puan bunu fırlatır.
                try { File.Copy(dosyaYolu, dosyaYolu + ".bozuk", overwrite: true); } catch (IOException) { }
                return varsayilan();
            }
        }

        public static void Yaz<T>(string dosyaYolu, T veri, JsonSerializerOptions? ayarlar = null)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(dosyaYolu)!); // Klasör yoksa oluştur (ilk çalıştırmada yok)
            File.WriteAllText(dosyaYolu, JsonSerializer.Serialize(veri, ayarlar));
        }
    }
}
