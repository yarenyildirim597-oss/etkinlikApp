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
    public partial class YöneticiForm : Form
    {
        private int _seciliId = 0;   // 0 = hiçbir şey seçili değil
        public YöneticiForm()
        {
            InitializeComponent();

            cmbKategori.DataSource = Enum.GetValues(typeof(Models.Kategori));
            cmbİlce.DataSource = new List<string> { "Konak", "Karşıyaka", "Bornova", "Alsancak", "Buca", "Bayraklı", "Çankaya", "Bostanlı", "Şişli" };
            GridiGuzellestir();
        }

        private void YöneticiForm_Load(object sender, EventArgs e)
        {
            if (!Oturum.AdminMi)
            {
                MessageBox.Show("Bu alana erişim yetkiniz yok.");
                Close();
                return;
            }
            ListeyiYenile();

        }

        private void btnTemizle_Click(object sender, EventArgs e)
        {
            FormuTemizle();
        }
        private void btneEkle_Click(object sender, EventArgs e)
        {
            var ev = FormdanOku();
            if (ev == null) return;
            EtkinlikDeposu.Ekle(ev);
            ListeyiYenile();
            FormuTemizle();
        }

        private void btnGüncelle_Click(object sender, EventArgs e)
        {
            if (_seciliId == 0) { MessageBox.Show("Önce listeden bir etkinlik seçin."); return; }
            var ev = FormdanOku();
            if (ev == null) return;
            EtkinlikDeposu.Guncelle(ev);
            ListeyiYenile();
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (_seciliId == 0) { MessageBox.Show("Önce listeden bir etkinlik seçin."); return; }
            if (MessageBox.Show("Bu etkinlik silinsin mi?", "Onay",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;

            EtkinlikDeposu.Sil(_seciliId);
            ListeyiYenile();
            FormuTemizle();
        }

        private void dgvEtkinlikler_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            var ev = dgvEtkinlikler.CurrentRow?.DataBoundItem as Models.Etkinlik;
            if (ev == null) return;

            _seciliId = ev.Id;
            txtbaslik.Text = ev.Ad;
            txtmekan.Text = ev.Mekan;
            txtAçıklama.Text = ev.Aciklama;
            numFiyat.Value = ev.Fiyat;
            dtpTarih.Value = ev.Tarih;
            cmbKategori.SelectedItem = ev.Kategori;
            cmbİlce.SelectedItem = ev.Ilce;

        }
        private void dgvEtkinlikler_SelectionChanged(object sender, EventArgs e)
        {
            var ev = dgvEtkinlikler.CurrentRow?.DataBoundItem as Models.Etkinlik;
            if (ev == null) return;

            _seciliId = ev.Id;
            txtbaslik.Text = ev.Ad;
            txtmekan.Text = ev.Mekan;
            txtAçıklama.Text = ev.Aciklama;
            numFiyat.Value = ev.Fiyat;
            dtpTarih.Value = ev.Tarih;
            cmbKategori.SelectedItem = ev.Kategori;
            cmbİlce.SelectedItem = ev.Ilce;
        }
        private void GridiGuzellestir()
        {
            var g = dgvEtkinlikler;

            g.BorderStyle = BorderStyle.None;
            g.BackgroundColor = Color.White;
            g.EnableHeadersVisualStyles = false;       // başlık renklerinin çalışması için şart
            g.RowHeadersVisible = false;               // soldaki boş sütunu kaldırır
            g.AllowUserToResizeRows = false;
            g.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;   // sadece yatay çizgiler
            g.GridColor = Color.Gainsboro;

            // Başlık satırı
            g.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            g.ColumnHeadersHeight = 50;
            g.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(44, 62, 80);
            g.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            g.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            g.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(44, 62, 80);

            // Satırlar
            g.RowTemplate.Height = 45;
            g.DefaultCellStyle.Font = new Font("Segoe UI", 9);
            g.DefaultCellStyle.Padding = new Padding(4, 0, 4, 0);
            g.DefaultCellStyle.SelectionBackColor = Color.FromArgb(52, 152, 219);
            g.DefaultCellStyle.SelectionForeColor = Color.White;
            g.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(245, 248, 250);   // zebra çizgisi

            // Sütunlar tabloyu doldursun
            g.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;   // her sütun içeriğine göre genişler
        }
        private void ListeyiYenile()
        {
            dgvEtkinlikler.DataSource = null;
            dgvEtkinlikler.DataSource = EtkinlikDeposu.Hepsi();
            dgvEtkinlikler.Columns["Id"].Visible = false;
            dgvEtkinlikler.Columns["Ad"].HeaderText = "Başlık";
            dgvEtkinlikler.Columns["Ilce"].HeaderText = "İlçe";
        }

        private void FormuTemizle()
        {
            _seciliId = 0;
            txtbaslik.Clear(); txtmekan.Clear(); txtAçıklama.Clear();
            numFiyat.Value = 0;
            dtpTarih.Value = DateTime.Now;
            cmbKategori.SelectedIndex = 0;
            cmbİlce.SelectedIndex = 0;
            dgvEtkinlikler.ClearSelection();
        }

        private Models.Etkinlik FormdanOku()
        {
            if (string.IsNullOrWhiteSpace(txtbaslik.Text))
            {
                MessageBox.Show("Başlık boş olamaz.");
                return null;
            }
            if (string.IsNullOrWhiteSpace(txtmekan.Text))
            {
                MessageBox.Show("Mekan boş olamaz.");
                return null;
            }
            return new Models.Etkinlik
            {
                Id = _seciliId,
                Ad = txtbaslik.Text,
                Kategori = (Models.Kategori)cmbKategori.SelectedItem,
                Ilce = cmbİlce.SelectedItem.ToString(),
                Fiyat = numFiyat.Value,
                Tarih = dtpTarih.Value,
                Mekan = txtmekan.Text,
                Aciklama = txtAçıklama.Text
            };
        }

        private void txtAçıklama_TextChanged(object sender, EventArgs e)
        {

        }
    }
}

