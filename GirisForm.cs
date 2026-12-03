using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Linq;
using etkinlikApp.Data;

namespace etkinlikApp
{
    public partial class GirisForm : Form
    {
        public GirisForm()
        {
            InitializeComponent();
            Tema.Uygula(this);
            Tema.IkincilButon(btnKayıt);
            Tema.IkincilButon(btnMisafir);
            AcceptButton = btnGiris;               // Enter ile giriş
            lblSifre.Text = "Şifre";
            Text = "Etkinlik Uygulaması - Giriş";
        }

        private void btnGiris_Click(object sender, EventArgs e)
        {
            string ad = txtKullaniciAdi.Text.Trim();//kullanıcı adının başındaki ve sonundaki boşlukları temizler    
            string sifre = txtSifre.Text;

            var kullanici = KullaniciDeposu.Kullanicilar.FirstOrDefault(k => k.KullaniciAdi == ad && k.Sifre == sifre);

            if (kullanici != null)
            {
                kullanici.SonGiris = DateTime.Now;
                KullaniciDeposu.Kaydet();
                Oturum.GirisYapanKullanıcı = kullanici; // Giriş yapan kullanıcıyı oturum değişkenine ata
                AnaFormuAc();
            }

            else
            {
                lblHata.Show();
                lblHata.Text = "Kullanıcı adı veya şifre hatalı.";
            }
        }

        private void btnMisafir_Click(object sender, EventArgs e)
        {
            Oturum.GirisYapanKullanıcı = null; // Misafir olarak giriş yapıldığında kullanıcıyı null olarak ayarla
            AnaFormuAc();
        }

        // Ana sayfayı açar, giriş ekranını gizler. Ana sayfa kapanınca:
        // "Çıkış Yap" ile kapandıysa giriş ekranı geri gelir, ✕ ile kapandıysa uygulama kapanır.
        // (Giriş ekranı gizli kalırsa uygulama arka planda çalışmaya devam ediyordu.)
        private void AnaFormuAc()
        {
            AnaForm anaForm = new AnaForm();
            anaForm.FormClosed += (s, e) =>
            {
                if (anaForm.CikisYapildi)
                {
                    txtSifre.Clear();
                    lblHata.Hide();
                    this.Show();
                }
                else
                {
                    this.Close(); // giriş ekranı ana pencere olduğu için uygulama kapanır
                }
            };
            anaForm.Show();
            this.Hide();
        }


        private void btnKayıt_Click(object sender, EventArgs e)
        {
            using (KayitForm kayitForm = new KayitForm())
            {
                kayitForm.ShowDialog(); // Kayıt formunu modal olarak aç

                // Kayıt başarılıysa kullanıcı adı hazır gelsin, sadece şifre yazılsın.
                if (!string.IsNullOrEmpty(kayitForm.KayitOlanKullaniciAdi))
                {
                    txtKullaniciAdi.Text = kayitForm.KayitOlanKullaniciAdi;
                    txtSifre.Clear();
                    txtSifre.Focus();
                }
            }
        }

        
    }
}
