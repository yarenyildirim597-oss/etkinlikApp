using etkinlikApp.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Linq;

namespace etkinlikApp
{
    public partial class YöneticiForm : Form
    {
        public YöneticiForm()
        {
            InitializeComponent();
        }

        private void YöneticiForm_Load(object sender, EventArgs e)
        {
            if (!Oturum.AdminMi)
            {
                MessageBox.Show("Bu sayfa için admin yetkisi gerekli.", "Yetkisiz",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                Close();
                return;
            }

            lblKullaniciAdi.Text = "Kullanıcı adı: " + Oturum.KullaniciAdi;
            lblGirisZamani.Text = "Giriş: " + Oturum.GirisYapanKullanıcı?.SonGiris?.ToString("dd.MM.yyyy HH:mm");
            dgvGirisler.DataSource = KullaniciDeposu.Kullanicilar
                .Where(k => k.KullaniciAdi != Oturum.KullaniciAdi)
                .OrderByDescending(k => k.SonGiris)
                .Select(k => new { KullaniciAdi = k.KullaniciAdi, SonGiris = k.SonGiris })
                .ToList();

            dgvGirisler.Columns["KullaniciAdi"].HeaderText = "Kullanıcı Adı";
            dgvGirisler.Columns["SonGiris"].HeaderText = "Son Giriş Tarihi ve Saati";
            dgvGirisler.Columns["SonGiris"].DefaultCellStyle.Format = "dd.MM.yyyy HH:mm:ss";
        }

        private void btnEtkinlikler_Click(object sender, EventArgs e)
        {
            new EtkinlikListesiForm().Show();
        }
    }
}
