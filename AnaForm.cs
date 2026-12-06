using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Linq;
using etkinlikApp.Data;
using etkinlikApp.Models;

namespace etkinlikApp
{
    public partial class AnaForm : Form
    {
        // Form "Çıkış Yap" ile mi kapandı, yoksa ✕ ile mi? GirisForm buna bakarak
        // giriş ekranına döner ya da uygulamayı kapatır.
        public bool CikisYapildi { get; private set; }

        public AnaForm()
        {
            InitializeComponent();
            this.Load += AnaForm_Load;
            btnFiltrele.Click += btnFiltrele_Click;
            btnTemizle.Click += btnTemizle_Click;

            // Görünüm: ortak renkler ve buton stilleri Tema sınıfından gelir
            Tema.Uygula(this);
            Tema.IkincilButon(btnTemizle);
            Tema.IkincilButon(btnCikis);

            this.WindowState = FormWindowState.Maximized;   // sunumda tam ekran açılsın
            pnlAlt.Dock = DockStyle.Bottom;                  // alt butonlar her zaman en altta dursun
            label1.Left = pictureBox1.Right + 10;            // "Etkinlikler" yazısı logonun üstüne binmesin
        }

        // Titremeyi önler: Windows formu ve içindeki tüm kontrolleri önce arka planda çizip
        // ekrana tek seferde basar (çift tamponlama). Filtrele/Temizle'de kartlar artık titremez.
        protected override CreateParams CreateParams
        {
            get
            {
                CreateParams cp = base.CreateParams;
                cp.ExStyle |= 0x02000000; // WS_EX_COMPOSITED
                return cp;
            }
        }

        private void AnaForm_Load(object sender, EventArgs e)
        {
            ListeDeposu.ListeKayitlariniYukle(); // kartlar "Listende" bilgisini gösterebilsin diye en başta
            ArayuzuGuncelle();
            this.Text = "Etkinlik Uygulaması - Hoşgeldiniz " + (Oturum.GirisYapanKullanıcı != null ? Oturum.GirisYapanKullanıcı.KullaniciAdi : "Misafir");

            // Kategori listesi
            cmbKategori.Items.Add("Tümü");
            foreach (string ad in Enum.GetNames(typeof(Kategori)))
                cmbKategori.Items.Add(ad);
            cmbKategori.SelectedIndex = 0;

            // İlçe listesi
            IlceleriDoldur();

            // Tarih aralığı
            dtpBaslangic.Value = DateTime.Today.AddYears(-1);
            dtpBitis.Value = DateTime.Today.AddYears(1);

            Filtrele();
        }

        // İlçeler etkinliklerden gelir. Admin yeni ilçeli bir etkinlik eklerse tekrar çağrılır.
        private void IlceleriDoldur()
        {
            cmbIlce.Items.Clear();
            cmbIlce.Items.Add("Tümü");
            var ilceler = EtkinlikDeposu.Etkinlikler.Select(x => x.Ilce).Distinct().OrderBy(x => x);
            foreach (string ilce in ilceler)
                cmbIlce.Items.Add(ilce);
            cmbIlce.SelectedIndex = 0;
        }

        private void Filtrele()//filtreleme işlemi
        {
            // Hatalı aralık kontrolü
            if (nudMaxFiyat.Value > 0 && nudMinFiyat.Value > nudMaxFiyat.Value)
            {
                MessageBox.Show("Min fiyat, max fiyattan büyük olamaz.");
                return;
            }
            if (dtpBaslangic.Value.Date > dtpBitis.Value.Date)
            {
                MessageBox.Show("Başlangıç tarihi, bitiş tarihinden sonra olamaz.");
                return;
            }

            var sonuc = EtkinlikDeposu.Etkinlikler.AsEnumerable();

            if (cmbKategori.SelectedIndex > 0)
            {
                Kategori secilen = (Kategori)Enum.Parse(typeof(Kategori), cmbKategori.SelectedItem.ToString());
                sonuc = sonuc.Where(x => x.Kategori == secilen);
            }//kategori filtreleme

            if (cmbIlce.SelectedIndex > 0)
            {
                string ilce = cmbIlce.SelectedItem.ToString();
                sonuc = sonuc.Where(x => x.Ilce == ilce);
            }//ilçe filtreleme

            decimal min = nudMinFiyat.Value;
            decimal max = nudMaxFiyat.Value;
            sonuc = sonuc.Where(x => x.Fiyat >= min);
            if (max > 0)
                sonuc = sonuc.Where(x => x.Fiyat <= max);//fiyat filtreleme

            DateTime bas = dtpBaslangic.Value.Date;
            DateTime bit = dtpBitis.Value.Date;
            sonuc = sonuc.Where(x => x.Tarih.Date >= bas && x.Tarih.Date <= bit);//tarih filtreleme

            KartlarıGöster(sonuc.OrderBy(x => x.Tarih).ToList());//sonuçları tarihe göre sıralı kart olarak gösterme
        }

        private void btnFiltrele_Click(object sender, EventArgs e)
        {
            Filtrele();
        }

        private void btnTemizle_Click(object sender, EventArgs e)
        {
            cmbKategori.SelectedIndex = 0;
            cmbIlce.SelectedIndex = 0;
            nudMinFiyat.Value = 0;
            nudMaxFiyat.Value = 0;
            dtpBaslangic.Value = DateTime.Today.AddYears(-1);
            dtpBitis.Value = DateTime.Today.AddYears(1);
            Filtrele();
        }

        private void KartlarıGöster(List<Etkinlik> liste)
        {
            // 1) Yeni kartları önce bellekte hazırla (ekranda henüz görünmezler)
            List<Control> yeniKartlar = new List<Control>();
            foreach (Etkinlik etkinlik in liste)
                yeniKartlar.Add(KartOluştur(etkinlik));

            // Filtreye uyan etkinlik yoksa boş ekran yerine bilgi yazısı göster
            if (liste.Count == 0)
            {
                Label lblBos = new Label();
                lblBos.Text = "Bu filtrelere uygun etkinlik bulunamadı.";
                lblBos.Font = new Font("Segoe UI", 11);
                lblBos.ForeColor = Color.Gray;
                lblBos.AutoSize = true;
                yeniKartlar.Add(lblBos);
            }

            // 2) Titremeyi önlemek için: panel, işlem bitene kadar yerleşimi yeniden hesaplamasın.
            //    Eskiden her kart eklenince panel baştan diziliyordu, kartlar tek tek zıplıyordu.
            List<Control> eskiKartlar = flpEtkinlikler.Controls.Cast<Control>().ToList();
            flpEtkinlikler.SuspendLayout();
            flpEtkinlikler.Controls.Clear();
            flpEtkinlikler.Controls.AddRange(yeniKartlar.ToArray()); // hepsini tek seferde ekle
            flpEtkinlikler.ResumeLayout();

            // 3) Eski kartları bellekten temizle
            foreach (Control eski in eskiKartlar)
                eski.Dispose();
        }

        private Panel KartOluştur(Etkinlik etkinlik)
        {
            // Kart panelini oluştur
            Panel kart = new Panel();
            kart.BorderStyle = BorderStyle.FixedSingle;
            kart.BackColor = Color.White;
            kart.Width = 380;
            kart.Height = 290;
            kart.Margin = new Padding(10);

            // Kartın üstünde kategori renginde ince bir şerit
            Panel serit = new Panel();
            serit.BackColor = Tema.KategoriRengi(etkinlik.Kategori);
            serit.Location = new Point(0, 0);
            serit.Size = new Size(380, 8);

            // Kartın içeriğini oluştur
            Label lblKategori = new Label();
            lblKategori.Text = etkinlik.Kategori.ToString();
            lblKategori.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            lblKategori.ForeColor = Tema.KategoriRengi(etkinlik.Kategori);
            lblKategori.Location = new Point(10, 18);
            lblKategori.AutoSize = true;

            Label lblAd = new Label();
            lblAd.Text = etkinlik.Ad;
            lblAd.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            lblAd.Location = new Point(10, 42);
            lblAd.AutoSize = true;

            Label lblTarih = new Label();
            lblTarih.Text = etkinlik.Tarih.ToString("dd.MM.yyyy");
            if (etkinlik.Tarih.Date < DateTime.Today)
                lblTarih.Text += "  (sona erdi)";  // geçmiş etkinlik
            lblTarih.ForeColor = Color.Gray;
            lblTarih.Location = new Point(10, 78);
            lblTarih.AutoSize = true;

            Label lblMekan = new Label();
            lblMekan.Text = etkinlik.Mekan + " - " + etkinlik.Ilce;
            lblMekan.ForeColor = Color.Gray;
            lblMekan.Location = new Point(10, 102);
            lblMekan.AutoSize = true;

            Label lblAciklama = new Label();
            lblAciklama.Text = etkinlik.Aciklama;
            lblAciklama.Location = new Point(10, 130);
            lblAciklama.MaximumSize = new Size(360, 45);   // en fazla 2 satır
            lblAciklama.AutoSize = true;

            Label lblFiyat = new Label();
            lblFiyat.Text = etkinlik.Fiyat.ToString("C");
            lblFiyat.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            lblFiyat.ForeColor = Tema.Ana;
            lblFiyat.Location = new Point(10, 185);
            lblFiyat.AutoSize = true;

            // Ortalama puan (Değerlendirmelerim bölümünden gelir)
            double? ortalamaPuan = DegerlendirmeDeposu.OrtalamaPuan(etkinlik.Id);
            int degerlendirmeSayisi = DegerlendirmeDeposu.EtkinliginDegerlendirmeleri(etkinlik.Id).Count;
            Label lblPuan = new Label();
            lblPuan.Text = ortalamaPuan == null
                ? "Henüz değerlendirilmedi"
                : $"★ {ortalamaPuan:0.0}  ({degerlendirmeSayisi} değerlendirme)";
            lblPuan.ForeColor = ortalamaPuan == null ? Color.Gray : Color.Goldenrod;
            lblPuan.Location = new Point(200, 190);
            lblPuan.AutoSize = true;

            Button btnListemeEkle = new Button();
            btnListemeEkle.Location = new Point(10, 230);
            btnListemeEkle.Size = new Size(358, 40);
            Tema.AnaButon(btnListemeEkle);

            // Etkinlik zaten listedeyse buton bunu gösterir
            bool listedeMi = Oturum.GirisYapanKullanıcı != null &&
                             ListeDeposu.ListeKaydiVarMi(Oturum.GirisYapanKullanıcı.Id, etkinlik.Id);
            btnListemeEkle.Text = listedeMi ? "✓ Listende" : "Listeme Ekle";

            btnListemeEkle.Click += (s, e) => //butonun click eventi için lambda ifadesi kullanıldı
            {
                if (Oturum.GirisYapanKullanıcı == null)
                {
                    MessageBox.Show("Lütfen önce giriş yapın.");
                    return;
                }
                bool eklendiMi = ListeDeposu.ListeKaydiVarMi(Oturum.GirisYapanKullanıcı.Id, etkinlik.Id);
                if (eklendiMi)
                {
                    MessageBox.Show("Bu etkinlik zaten listenizde mevcut.");
                }
                else
                {
                    ListeDeposu.ListeKaydiEkle(new ListeKaydi
                    {
                        KullaniciId = Oturum.GirisYapanKullanıcı.Id,
                        EtkinlikId = etkinlik.Id
                    });
                    btnListemeEkle.Text = "✓ Listende";
                    MessageBox.Show("Etkinlik listenize eklendi.");
                }
            };

            kart.Controls.Add(serit);
            kart.Controls.Add(lblKategori);
            kart.Controls.Add(lblAd);
            kart.Controls.Add(lblTarih);
            kart.Controls.Add(lblMekan);
            kart.Controls.Add(lblAciklama);
            kart.Controls.Add(lblFiyat);
            kart.Controls.Add(lblPuan);
            kart.Controls.Add(btnListemeEkle);

            // Konumlar %100 ekrana göre yazıldı. Ekran %150 / %200 ölçekliyse kartı da o oranda büyüt,
            // yoksa yazılar büyür ama konumlar küçük kalır ve yazılar üst üste biner.
            float oran = DeviceDpi / 96f;
            kart.Scale(new SizeF(oran, oran));
            return kart;
        }

        private void btnProfilim_Click(object sender, EventArgs e)
        {
            if (Oturum.GirisYapanKullanıcı == null)
            {
                MessageBox.Show("Lütfen önce giriş yapın.");
                return;
            }
            ProfilimForm profilimForm = new ProfilimForm();
            profilimForm.ShowDialog();
            Filtrele(); // kartlardaki ortalama puanlar güncellensin
        }

        // Giriş yapmış kullanıcı için "Çıkış Yap", misafir için "Giriş Yap":
        // ikisi de oturumu kapatıp giriş ekranına döner.
        private void btnCikis_Click(object sender, EventArgs e)
        {
            Oturum.GirisYapanKullanıcı = null;
            CikisYapildi = true;
            Close();
        }

        public void btnYönetici_Click(object sender, EventArgs e)
        {
            using (var f = new YöneticiForm())
            {
                f.ShowDialog();
            }
            // Yönetici formunda yapılan değişikliklerden sonra ilçeleri ve kartları güncelle
            IlceleriDoldur();
            Filtrele();
        }

        private void ArayuzuGuncelle()
        {
            btnYönetici.Visible = Oturum.AdminMi;
            btnCikis.Text = Oturum.GirisYapmışMı ? "Çıkış Yap" : "Giriş Yap";
        }

        private void btnListem_Click(object sender, EventArgs e)
        {
            if (Oturum.GirisYapanKullanıcı == null)
            {
                MessageBox.Show("Lütfen önce giriş yapın.");
                return;
            }
            ListemForm listemForm = new ListemForm();
            listemForm.ShowDialog();
            Filtrele(); // listeden çıkarılan etkinliğin butonu tekrar "Listeme Ekle" olsun
        }

        private void btnDegerlendirmelerim_Click(object sender, EventArgs e)
        {
            if (Oturum.GirisYapanKullanıcı == null)
            {
                MessageBox.Show("Değerlendirme yapmak için lütfen önce giriş yapın.");
                return;
            }
            using (var degerlendirmeForm = new DegerlendirmeForm())
            {
                degerlendirmeForm.ShowDialog();
            }
            Filtrele(); // kartlardaki ortalama puanlar güncellensin
        }
    }
}
