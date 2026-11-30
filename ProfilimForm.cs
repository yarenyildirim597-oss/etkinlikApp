using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using etkinlikApp.Data;
using etkinlikApp.Models;

namespace etkinlikApp
{
    public partial class ProfilimForm : Form
    {
        public ProfilimForm()
        {
            InitializeComponent();
            this.Load += ProfilimForm_Load;
        }
        public void ProfilimForm_Load(object sender, EventArgs e)
        {
            var kullanici = Oturum.GirisYapanKullanıcı;
            lblKullaniciAdi.Text = kullanici.KullaniciAdi;
            lblRol.Text = kullanici.AdminMi ? "Admin" : "Normal Kullanıcı";

            var kayitlar = ListeDeposu.KullaniciyaAitListeKayitlariniGetir(kullanici.Id);
            var değerlendirme_kayitları = ListeDeposu.KullaniciyaAitListeKayitlariniGetir(kullanici.Id);

            lblListeSayisi.Text = kayitlar.Count.ToString();
            lblDegerlendirmeSayisi.Text = değerlendirme_kayitları.Count.ToString();


        }

        private void btnKapat_Click(object sender, EventArgs e)
        {
            Close();

        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
