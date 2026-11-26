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
    public partial class KayitForm : Form
    {
        public string KayitOlanKullaniciAdi { get; private set; } // Kayıt olan kullanıcı adını saklamak için bir özellik   
        public KayitForm()
        {
            InitializeComponent();
        }

        private void btnKayıt_Click(object sender, EventArgs e)
        {
            string ad = txtKullaniciAdi.Text.Trim();
            string sifre = txtSifre.Text;
            string sifreTekrar = txtSifreTekrar.Text;
            if (sifre != sifreTekrar)
            {
                lblHata.Text = "Şifreler eşleşmiyor. Lütfen tekrar deneyin.";
                return;
            }

            bool kullaniciVarMi = KullaniciDeposu.Kullanicilar.Any(k => k.KullaniciAdi.Equals(ad, StringComparison.OrdinalIgnoreCase));
            if (kullaniciVarMi)
            {
                lblHata.Text = "Bu kullanıcı adı zaten kullanılıyor. Lütfen başka bir kullanıcı adı seçin.";
                return;
            }

            int yeniId = KullaniciDeposu.Kullanicilar.Any() ? KullaniciDeposu.Kullanicilar.Max(k => k.Id) + 1 : 1;// Yeni kullanıcı için benzersiz bir ID oluştur

            var kullanici = new Kullanici
            {
                Id = yeniId,
                KullaniciAdi = ad,
                Sifre = sifre
            };
            KullaniciDeposu.Kullanicilar.Add(kullanici);
            KullaniciDeposu.Kaydet(); // Kullanıcıyı kaydet
            lblHata.Text = "Kayıt başarılı! Giriş yapabilirsiniz.";
            KayitOlanKullaniciAdi = ad; // Kayıt olan kullanıcı adını sakla
            this.Close(); // Kayıt formunu kapat
        }

        private void txtSifreTekrar_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtSifre_TextChanged(object sender, EventArgs e)
        {

        }
    }

}
