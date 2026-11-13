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
        }

        private void btnGiris_Click(object sender, EventArgs e)
        {
            string ad = txtKullaniciAdi.Text.Trim();//kullanıcı adının başındaki ve sonundaki boşlukları temizler    
            string sifre = txtSifre.Text;

            var kullanici = KullaniciDeposu.Kullanicilar.FirstOrDefault(k => k.KullaniciAdi == ad && k.Sifre == sifre);

            if (kullanici != null)
            {
                Oturum.GirişYapanKullanıcı = kullanici; // Giriş yapan kullanıcıyı oturum değişkenine ata
                AnaForm anaForm = new AnaForm();
                anaForm.Show();
                this.Hide();
            }

            else
            {
                lblHata.Show();
                lblHata.Text = "Kullanıcı adı veya şifre hatalı.";
            }
        }

        private void btnMisafir_Click(object sender, EventArgs e)
        {
            Oturum.GirişYapanKullanıcı = null; // Misafir olarak giriş yapıldığında kullanıcıyı null olarak ayarla
            AnaForm anaForm = new AnaForm();
            anaForm.Show();
            this.Hide();

        }


        private void btnKayıt_Click(object sender, EventArgs e)
        {
            KayitForm kayitForm = new KayitForm();
            kayitForm.ShowDialog(); // Kayıt formunu modal olarak aç

        }




        private void GirisForm_Load(object sender, EventArgs e)
        {

        }

        private void lblHata_Click(object sender, EventArgs e)
        {

        }

        private void txtSifre_TextChanged(object sender, EventArgs e)
        {

        }

        private void lblKullaniciAdi_Click(object sender, EventArgs e)
        {

        }
    }
}
