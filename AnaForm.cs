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

            // İlçe listesi (veriden otomatik)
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

    }
}



        
