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
            Tema.Uygula(this);
            AcceptButton = btnKayıt;
            lblSifre.Text = "Şifre";
            lblSifreTekrar.Text = "Şifre Tekrarı";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Kayıt Ol";
        }

        private void btnKayıt_Click(object sender, EventArgs e)
        {
            string ad = txtKullaniciAdi.Text.Trim();
            string sifre = txtSifre.Text;
            string sifreTekrar = txtSifreTekrar.Text;
            if (ad.Length < 3)
            {
                lblHata.Text = "Kullanıcı adı en az 3 karakter olmalı.";
                return;
            }
            if (string.IsNullOrWhiteSpace(sifre) || sifre.Length < 4)
            {
                lblHata.Text = "Şifre en az 4 karakter olmalı.";
                return;
            }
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
            KayitOlanKullaniciAdi = ad; // Giriş ekranı bunu kullanıcı adı kutusuna yazar
            // Form hemen kapandığı için etikete yazılan mesaj görünmüyordu; mesaj kutusuyla gösterilir.
            MessageBox.Show("Kayıt başarılı! Giriş yapabilirsiniz.", "Kayıt",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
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
