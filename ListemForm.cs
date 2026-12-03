using etkinlikApp.Data;
using etkinlikApp.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace etkinlikApp
{
    public partial class ListemForm : Form
    {
        public ListemForm()
        {
            InitializeComponent();
            Tema.Uygula(this);
            Tema.IkincilButon(btnTemizle);
            Tema.TehlikeButon(BTNlİSTEDENcİKAR);
            StartPosition = FormStartPosition.CenterParent;
            Text = "Listem";
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void ListemForm_Load(object sender, EventArgs e)
        {
            ListeDeposu.ListeKayitlariniYukle();

            cmbKategori.Items.Add("Tümü");
            foreach (var k in Enum.GetValues(typeof(Models.Kategori)))
                cmbKategori.Items.Add(k.ToString());
            cmbKategori.SelectedIndex = 0;

            cmbIlce.Items.Add("Tümü");
            foreach (var ilce in EtkinlikDeposu.Etkinlikler.Select(x => x.Ilce).Distinct())
                cmbIlce.Items.Add(ilce);
            cmbIlce.SelectedIndex = 0;

            ListeyiYenile();
        }

        private void btnListedenCikar_Click(object sender, EventArgs e)
        {

        }

        private void BTNlİSTEDENcİKAR_Click(object sender, EventArgs e)
        {
            if (dgvListem.CurrentRow?.DataBoundItem is not Etkinlik secilen)
            {
                MessageBox.Show("Lütfen çıkarmak için bir etkinlik seçin.");
                return;
            }

            ListeDeposu.ListeKaydiSil(Oturum.GirisYapanKullanıcı.Id, secilen.Id);
            ListeyiYenile();
        }

        private void ListeyiYenile()
        {
            var idler = ListeDeposu.ListeKayitlari
                .Where(k => k.KullaniciId == Oturum.GirisYapanKullanıcı.Id)
                .Select(k => k.EtkinlikId)
                .ToList();

            var sonuc = EtkinlikDeposu.Etkinlikler.Where(x => idler.Contains(x.Id));

            if (cmbKategori.SelectedIndex > 0)
                sonuc = sonuc.Where(x => x.Kategori.ToString() == cmbKategori.SelectedItem.ToString());
            if (cmbIlce.SelectedIndex > 0)
                sonuc = sonuc.Where(x => x.Ilce == cmbIlce.SelectedItem.ToString());
            if (nudMinFiyat.Value > 0)
                sonuc = sonuc.Where(x => (decimal)x.Fiyat >= nudMinFiyat.Value);
            if (nudMaxFiyat.Value > 0)
                sonuc = sonuc.Where(x => (decimal)x.Fiyat <= nudMaxFiyat.Value);

            dgvListem.DataSource = sonuc.OrderBy(x => x.Tarih).ToList();
            Tema.EtkinlikSutunlari(dgvListem);
        }

        private void btnFiltrele_Click(object sender, EventArgs e)
        {
            // Max fiyat 0 ise üst sınır yok demektir
            if (nudMaxFiyat.Value > 0 && nudMinFiyat.Value > nudMaxFiyat.Value)
            {
                MessageBox.Show("Min fiyat, max fiyattan büyük olamaz.");
                return;
            }

            ListeyiYenile();
        }

        private void btnTemizle_Click(object sender, EventArgs e)
        {
            cmbKategori.SelectedIndex = 0;
            cmbIlce.SelectedIndex = 0;
            nudMinFiyat.Value = 0;
            nudMaxFiyat.Value = 0;
            ListeyiYenile();
        }
    }
}
