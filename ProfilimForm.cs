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

            Yenile();
        }

        private void Yenile()
        {
            var kullanici = Oturum.GirisYapanKullanıcı;

            var kayitlar = ListeDeposu.KullaniciyaAitListeKayitlariniGetir(kullanici.Id);
            var benimDegerlendirmelerim = DegerlendirmeDeposu.Hepsi
                .Where(d => d.KullaniciId == kullanici.Id)
                .OrderByDescending(d => d.Tarih)
                .ToList();

            lblListeSayisi.Text = kayitlar.Count.ToString();
            lblDegerlendirmeSayisi.Text = benimDegerlendirmelerim.Count.ToString();

            dgvDegerlendirmelerim.DataSource = benimDegerlendirmelerim;
            dgvDegerlendirmelerim.Columns["Id"].Visible = false;
            dgvDegerlendirmelerim.Columns["KullaniciId"].Visible = false;
            dgvDegerlendirmelerim.Columns["EtkinlikId"].Visible = false;
            dgvDegerlendirmelerim.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void btnKapat_Click(object sender, EventArgs e)
        {
            Close();

        }

        private void btnDegerlendirmeSil_Click(object sender, EventArgs e)
        {
            if (dgvDegerlendirmelerim.CurrentRow == null)
            {
                MessageBox.Show("Önce tablodan silmek istediğin değerlendirmeyi seç.");
                return;
            }

            int degerlendirmeId = (int)dgvDegerlendirmelerim.CurrentRow.Cells["Id"].Value;

            DialogResult cevap = MessageBox.Show(
                "Seçili değerlendirme silinsin mi?", "Onay", MessageBoxButtons.YesNo);

            if (cevap == DialogResult.Yes)
            {
                DegerlendirmeDeposu.Sil(degerlendirmeId);
                Yenile();
            }
        }
    }
}
