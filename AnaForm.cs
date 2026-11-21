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
        public AnaForm()
        {
            InitializeComponent();
            this.Load += AnaForm_Load;
            btnFiltrele.Click += btnFiltrele_Click;
            btnTemizle.Click += btnTemizle_Click;

        }




        private void AnaForm_Load(object sender, EventArgs e)
        {

            this.Text = "Etkinlik Uygulaması - Hoşgeldiniz " + (Oturum.GirişYapanKullanıcı != null ? Oturum.GirişYapanKullanıcı.KullaniciAdi : "Misafir");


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
            dtpBaslangic.Value = DateTime.Today;
            dtpBitis.Value = DateTime.Today.AddMonths(3);

            dgvEtkinlikler.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;


            Filtrele();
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

            dgvEtkinlikler.DataSource = sonuc.ToList();//sonuçları datagridview'e aktarma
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
            dtpBaslangic.Value = DateTime.Today;
            dtpBitis.Value = DateTime.Today.AddMonths(3);
            Filtrele();
        }

        private void btnListemeEkleTiklandi_Click(object sender, EventArgs e)
        {
            if (Oturum.GirişYapanKullanıcı == null)
            {
                MessageBox.Show("Lütfen önce giriş yapın.");
                return;
            }

            if (dgvEtkinlikler.CurrentRow == null)
            {
                MessageBox.Show("Lütfen bir etkinlik seçin.");
                return;
            }

            Etkinlik secilenEtkinlik = (Etkinlik)dgvEtkinlikler.CurrentRow.DataBoundItem;

            bool eklendiMi = ListeDeposu.ListeKaydiVarMi(Oturum.GirişYapanKullanıcı.Id, secilenEtkinlik.Id);

            if (eklendiMi)
            {
                MessageBox.Show("Bu etkinlik zaten listenizde mevcut.");
            }
            else
            {
                ListeDeposu.ListeKaydiEkle(new ListeKaydi
                {
                    KullaniciId = Oturum.GirişYapanKullanıcı.Id,
                    EtkinlikId = secilenEtkinlik.Id
                });
                MessageBox.Show("Etkinlik listenize eklendi.");
            }

        }

        private void KartlarıGöster(List<Etkinlik> liste)
        {
            flpEtkinlikler.Controls.Clear();

            foreach (Etkinlik etkinlik in liste)
            {
                Panel kart = KartOluştur(etkinlik);
                flpEtkinlikler.Controls.Add(kart);
            }

        private void btnListemeEkleTiklandi_Click(object sender, EventArgs e)
        {
            if (Oturum.GirişYapanKullanıcı == null)
            {
                MessageBox.Show("Lütfen önce giriş yapın.");
                return;
            }

            if (dgvEtkinlikler.CurrentRow == null)
            {
                MessageBox.Show("Lütfen bir etkinlik seçin.");
                return;
            }

            Etkinlik secilenEtkinlik = (Etkinlik)dgvEtkinlikler.CurrentRow.DataBoundItem;

            bool eklendiMi = ListeDeposu.ListeKaydiVarMi(Oturum.GirişYapanKullanıcı.Id, secilenEtkinlik.Id);

            if (eklendiMi)
            {
                MessageBox.Show("Bu etkinlik zaten listenizde mevcut.");
            }
            else
            {
                ListeDeposu.ListeKaydiEkle(new ListeKaydi
                {
                    KullaniciId = Oturum.GirişYapanKullanıcı.Id,
                    EtkinlikId = secilenEtkinlik.Id
                });
                MessageBox.Show("Etkinlik listenize eklendi.");
            }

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


            // Kartın listeme ekle butonunu oluştur
            Button btnListemeEkle = new Button();
            btnListemeEkle.Text = "Listeme Ekle";
            btnListemeEkle.Location = new Point(10, 240);
            btnListemeEkle.AutoSize = true;
            btnListemeEkle.Click += btnListemeEkleTiklandi_Click;

            kart.Controls.Add(lblAd);
            kart.Controls.Add(lblTarih);
            kart.Controls.Add(lblFiyat);
            kart.Controls.Add(lblMekan);
            //kart.Controls.Add(pbResim);
            kart.Controls.Add(btnListemeEkle);
            kart.Controls.Add(lblKategori);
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
            if (Oturum.GirişYapanKullanıcı == null)
            {
                MessageBox.Show("Lütfen önce giriş yapın.");
                return;
            }
            ProfilimForm profilimForm = new ProfilimForm();
            profilimForm.ShowDialog();
        }
    }
}



        
