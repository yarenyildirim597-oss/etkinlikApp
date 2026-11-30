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
using System.Drawing;
using System.IO;

namespace etkinlikApp
{
    public partial class AnaForm : Form
    {
        private Etkinlik seciliEtkinlik;

        // Form "Çıkış Yap" ile mi kapandı, yoksa ✕ ile mi? GirisForm buna bakarak
        // giriş ekranına döner ya da uygulamayı kapatır.
        public bool CikisYapildi { get; private set; }

        public AnaForm()
        {
            InitializeComponent();
            this.Load += AnaForm_Load;
            btnFiltrele.Click += btnFiltrele_Click;
            btnTemizle.Click += btnTemizle_Click;

        }




        private void AnaForm_Load(object sender, EventArgs e)
        {
            btnEtkinlikler.Visible = Oturum.AdminMi;
            ArayuzuGuncelle();
            this.Text = "Etkinlik Uygulaması - Hoşgeldiniz " + (Oturum.GirisYapanKullanıcı != null ? Oturum.GirisYapanKullanıcı.KullaniciAdi : "Misafir");

            // Kategori listesi
            cmbKategori.Items.Add("Tümü");
            foreach (string ad in Enum.GetNames(typeof(Kategori)))
                cmbKategori.Items.Add(ad);
            cmbKategori.SelectedIndex = 0;

            // İlçe listesi
            cmbIlce.Items.Add("Tümü");
            var ilceler = EtkinlikDeposu.Etkinlikler.Select(x => x.Ilce).Distinct().OrderBy(x => x);
            foreach (string ilce in ilceler)
                cmbIlce.Items.Add(ilce);
            cmbIlce.SelectedIndex = 0;

            // Tarih aralığı
            dtpBaslangic.Value = DateTime.Today.AddYears(-1);
            dtpBitis.Value = DateTime.Today.AddYears(1);


            Filtrele();
            ListeDeposu.ListeKayitlariniYukle();
        }

        private void Filtrele()//filtreleme işlemi
        {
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

            KartlarıGöster(sonuc.ToList());//sonuçları kart olarak gösterme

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
            flpEtkinlikler.Controls.Clear();

            foreach (Etkinlik etkinlik in liste)
            {
                Panel kart = KartOluştur(etkinlik);
                flpEtkinlikler.Controls.Add(kart);
            }

        }

        private Panel KartOluştur(Etkinlik etkinlik)
        {
            // Kart panelini oluştur
            Panel kart = new Panel();
            kart.BorderStyle = BorderStyle.FixedSingle;
            kart.Width = 380;
            kart.Height = 300;

            // Kartın resmini oluştur
            /*PictureBox pbResim = new PictureBox();
            pbResim.Location = new Point(10, 10);
            pbResim.Size = new Size(180, 120);
            pbResim.SizeMode = PictureBoxSizeMode.StretchImage;
            string resimYolu = Path.Combine(Application.StartupPath, "Images", etkinlik.Kategori + ".png");
            pbResim.Image = Image.FromFile(resimYolu);*/

            // Kartın içeriğini oluştur
            Label lblAd = new Label();
            lblAd.Text = etkinlik.Ad;
            lblAd.Font = new Font("Arial", 12, FontStyle.Bold);
            lblAd.Location = new Point(10, 40);
            lblAd.AutoSize = true;

            // Ortalama puan (Değerlendirmelerim bölümünden gelir)
            double? ortalamaPuan = DegerlendirmeDeposu.OrtalamaPuan(etkinlik.Id);
            int degerlendirmeSayisi = DegerlendirmeDeposu.EtkinliginDegerlendirmeleri(etkinlik.Id).Count;
            Label lblPuan = new Label();
            lblPuan.Text = ortalamaPuan == null
                ? "Henüz değerlendirilmedi"
                : $"★ {ortalamaPuan:0.0}  ({degerlendirmeSayisi} değerlendirme)";
            lblPuan.ForeColor = ortalamaPuan == null ? Color.Gray : Color.Goldenrod;
            lblPuan.Location = new Point(10, 8);
            lblPuan.AutoSize = true;

            Label lblKategori = new Label();
            lblKategori.Text = etkinlik.Kategori.ToString();
            lblKategori.Location = new Point(10, 80);
            lblKategori.AutoSize = true;
            Label lblTarih = new Label();
            lblTarih.Text = etkinlik.Tarih.ToString("dd.MM.yyyy");
            lblTarih.Location = new Point(10, 120);
            lblTarih.AutoSize = true;
            Label lblMekan = new Label();
            lblMekan.Text = etkinlik.Mekan;
            lblMekan.Location = new Point(10, 160);
            lblMekan.AutoSize = true;
            Label lblFiyat = new Label();
            lblFiyat.Text = etkinlik.Fiyat.ToString("C");
            lblFiyat.Location = new Point(10, 200);
            lblFiyat.AutoSize = true;

            Label lblAciklama = new Label();
            lblAciklama.Text = etkinlik.Aciklama;
            lblAciklama.Location = new Point(10, 160);
            lblAciklama.MaximumSize = new Size(360, 60);
            lblAciklama.AutoSize = true;

            Button btnListemeEkle = new Button();
            btnListemeEkle.Text = "Listeme Ekle";
            btnListemeEkle.Location = new Point(10, 240);
            btnListemeEkle.AutoSize = true;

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
                    MessageBox.Show("Etkinlik listenize eklendi.");
                }
            };


            kart.Controls.Add(lblAd);
            kart.Controls.Add(lblPuan);
            kart.Controls.Add(lblTarih);
            kart.Controls.Add(lblFiyat);
            kart.Controls.Add(lblMekan);
            //kart.Controls.Add(pbResim);
            kart.Controls.Add(lblAciklama);
            kart.Controls.Add(btnListemeEkle);
            kart.Controls.Add(lblKategori);
            kart.Controls.Add(btnListemeEkle);
            return kart;
        }

        private void dgvEtkinlikler_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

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
            KartlarıGöster(EtkinlikDeposu.Hepsi());// Yönetici formunda yapılan değişikliklerden sonra kartları güncellemek için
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

        private void btnEtkinlikler_Click(object sender, EventArgs e)
        {
            if (!Oturum.AdminMi)
            {
                MessageBox.Show("Bu işlem için admin yetkisi gerekli.", "Yetkisiz",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            EtkinlikListesiForm frm = new EtkinlikListesiForm();
            frm.Show();
        }
        private void btnDuzenle_Click(object sender, EventArgs e)
        {

            if (!Oturum.AdminMi)
            {
                MessageBox.Show("Bu işlem için admin yetkisi gerekli.", "Yetkisiz",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            EtkinlikDüzenlemeForm frm = new EtkinlikDüzenlemeForm();
            frm.Show();
        }
    }
}



        
