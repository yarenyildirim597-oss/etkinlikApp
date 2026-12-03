using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using etkinlikApp.Data;
using etkinlikApp.Models;

namespace etkinlikApp
{
    // "Değerlendirmelerim" bölümü: kullanıcı katıldığı etkinlikleri puanlar ve yorumlar.
    // Form yalnızca gösterir ve kullanıcıdan bilgi alır; kurallar DegerlendirmeDeposu'nda.
    public partial class DegerlendirmeForm : Form
    {
        private readonly Button[] yildizButonlari = new Button[Degerlendirme.EnYuksekPuan];
        private int seciliPuan = 0; // 0: kullanıcı henüz yıldız seçmedi

        public DegerlendirmeForm()
        {
            InitializeComponent();
            Tema.Uygula(this);   // yıldız butonlarından önce: yıldızlar kendi stilini kullanır
            YildizlariOlustur();
        }

        // Bu form yalnızca giriş yapılmışken açılır (AnaForm kontrol ediyor).
        private static Kullanici Kullanici => Oturum.GirisYapanKullanıcı!;

        private Etkinlik? SeciliEtkinlik => lstEtkinlikler.SelectedItem as Etkinlik;

        private void DegerlendirmeForm_Load(object? sender, EventArgs e)
        {
            ListeDeposu.ListeKayitlariniYukle();

            // Listede etkinliğin adı ve tarihi görünsün.
            lstEtkinlikler.Format += (s, args) =>
            {
                if (args.ListItem is Etkinlik etkinlik)
                    args.Value = $"{etkinlik.Ad}   ({etkinlik.Tarih:dd.MM.yyyy})";
            };

            EtkinlikleriYukle();
        }

        private void EtkinlikleriYukle()
        {
            var etkinlikler = DegerlendirmeDeposu.DegerlendirilebilecekEtkinlikler(Kullanici.Id);
            lstEtkinlikler.DataSource = etkinlikler;

            bool bosMu = etkinlikler.Count == 0;
            lblBos.Visible = bosMu;
            lblBos.BringToFront();
            pnlDegerlendirme.Enabled = !bosMu;
        }

        private void lstEtkinlikler_SelectedIndexChanged(object? sender, EventArgs e)
        {
            SeciliEtkinligiGoster();
        }

        private void SeciliEtkinligiGoster()
        {
            Etkinlik? etkinlik = SeciliEtkinlik;
            if (etkinlik == null)
                return;

            lblEtkinlikAdi.Text = etkinlik.Ad;
            OrtalamayiGoster(etkinlik);

            // Daha önce değerlendirdiyse eski puanı ve yorumu getir, düzenleyebilsin.
            Degerlendirme? oncekiDegerlendirme = DegerlendirmeDeposu.KullanicininDegerlendirmesi(Kullanici.Id, etkinlik.Id);
            PuaniSec(oncekiDegerlendirme?.Puan ?? 0);
            txtYorum.Text = oncekiDegerlendirme?.Yorum ?? "";
            btnKaydet.Text = oncekiDegerlendirme == null ? "Kaydet" : "Güncelle";

            YorumlariGoster(etkinlik);
        }

        private void OrtalamayiGoster(Etkinlik etkinlik)
        {
            double? ortalama = DegerlendirmeDeposu.OrtalamaPuan(etkinlik.Id);
            int sayi = DegerlendirmeDeposu.EtkinliginDegerlendirmeleri(etkinlik.Id).Count;
            lblOrtalama.Text = ortalama == null
                ? "Henüz değerlendirilmedi"
                : $"Ortalama: ★ {ortalama:0.0}   ({sayi} değerlendirme)";
        }

        private void YorumlariGoster(Etkinlik etkinlik)
        {
            lstYorumlar.Items.Clear();
            foreach (Degerlendirme d in DegerlendirmeDeposu.EtkinliginDegerlendirmeleri(etkinlik.Id))
            {
                string kullaniciAdi = KullaniciDeposu.Kullanicilar
                    .FirstOrDefault(k => k.Id == d.KullaniciId)?.KullaniciAdi ?? "Silinmiş kullanıcı";
                string yorum = string.IsNullOrWhiteSpace(d.Yorum) ? "(yorum yazılmamış)" : d.Yorum;
                lstYorumlar.Items.Add($"{d.Yildizlar}   {kullaniciAdi}: {yorum}   ({d.Tarih:dd.MM.yyyy})");
            }
            if (lstYorumlar.Items.Count == 0)
                lstYorumlar.Items.Add("Henüz yorum yok. İlk değerlendiren siz olun!");
        }

        // Yıldız butonları kodla oluşturulur (EnYuksekPuan kadar, yani 5); tıklanan yıldızın sırası puan olur.
        private void YildizlariOlustur()
        {
            for (int i = 0; i < yildizButonlari.Length; i++)
            {
                Button yildiz = new Button
                {
                    Font = new Font("Segoe UI Symbol", 16F),
                    // Boyut yazıya göre ayarlanır; ekran ölçeği (%100, %150...) ne olursa olsun 5 yıldız sığar.
                    AutoSize = true,
                    AutoSizeMode = AutoSizeMode.GrowAndShrink,
                    Margin = new Padding(2),
                    FlatStyle = FlatStyle.Flat,
                    Cursor = Cursors.Hand,
                    Tag = i + 1 // bu yıldızın puanı
                };
                yildiz.FlatAppearance.BorderSize = 0;
                yildiz.Click += (s, e) => PuaniSec((int)((Button)s!).Tag!);
                flpYildizlar.Controls.Add(yildiz);
                yildizButonlari[i] = yildiz;
            }
            PuaniSec(0);
        }

        private void PuaniSec(int puan)
        {
            seciliPuan = puan;
            for (int i = 0; i < yildizButonlari.Length; i++)
            {
                bool dolu = i < puan;
                yildizButonlari[i].Text = dolu ? "★" : "☆";
                yildizButonlari[i].ForeColor = dolu ? Color.Goldenrod : Color.Gray;
            }
        }

        private void btnKaydet_Click(object? sender, EventArgs e)
        {
            Etkinlik? etkinlik = SeciliEtkinlik;
            if (etkinlik == null)
                return;

            if (seciliPuan == 0)
            {
                MessageBox.Show("Lütfen yıldızlara tıklayarak 1 ile 5 arasında bir puan seçin.");
                return;
            }

            try
            {
                DegerlendirmeDeposu.Kaydet(Kullanici.Id, etkinlik, seciliPuan, txtYorum.Text);
                MessageBox.Show("Değerlendirmeniz kaydedildi. Teşekkürler!");
                SeciliEtkinligiGoster(); // ortalama ve yorum listesi yenilensin
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
