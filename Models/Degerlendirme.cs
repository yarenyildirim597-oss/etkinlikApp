using System;
using System.Text.Json.Serialization;

namespace etkinlikApp.Models
{
    // Bir kullanıcının katıldığı bir etkinliğe verdiği puan ve yorum.
    public class Degerlendirme
    {
        public const int EnDusukPuan = 1;
        public const int EnYuksekPuan = 5;

        private int puan = EnYuksekPuan;

        public int Id { get; set; }
        public int KullaniciId { get; set; }
        public int EtkinlikId { get; set; }

        // Puan yalnızca 1 ile 5 arasında olabilir. Kontrol sınıfın içinde olduğu için
        // formdan, depodan ya da JSON dosyasından gelen hatalı bir puan nesneye giremez.
        public int Puan
        {
            get { return puan; }
            set
            {
                if (value < EnDusukPuan || value > EnYuksekPuan)
                    throw new ArgumentOutOfRangeException(nameof(Puan),
                        $"Puan {EnDusukPuan} ile {EnYuksekPuan} arasında olmalı.");
                puan = value;
            }
        }

        public string Yorum { get; set; } = "";
        public DateTime Tarih { get; set; } = DateTime.Now;

        // Ekranda göstermek için: Puan = 4 ise "★★★★☆". Dosyaya kaydedilmez, Puan'dan hesaplanır.
        [JsonIgnore]
        public string Yildizlar => new string('★', Puan) + new string('☆', EnYuksekPuan - Puan);
    }
}
