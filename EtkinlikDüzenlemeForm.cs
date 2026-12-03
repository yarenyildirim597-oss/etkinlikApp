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
    public partial class EtkinlikDüzenlemeForm : Form
    {
        private int _seciliId = 0;   // 0 = hiçbir şey seçili değil
        public EtkinlikDüzenlemeForm()
        {
            InitializeComponent();

            cmbKategori.DataSource = Enum.GetValues(typeof(Models.Kategori));
            // İlçeler mevcut etkinliklerden gelir; listede olmayan yeni bir ilçe de yazılabilir.
            // (Sabit liste kullanılınca listede olmayan ilçeli bir etkinlik güncellenirken ilçesi yanlışlıkla değişiyordu.)
            cmbİlce.DropDownStyle = ComboBoxStyle.DropDown;
            Tema.Uygula(this); // tablo stili de buradan gelir
            Tema.TehlikeButon(btnSil);
            Tema.IkincilButon(btnTemizle);
            StartPosition = FormStartPosition.CenterParent;
            Text = "Etkinlik Düzenle";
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

        private bool duzenlemeAcik = false;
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
            SeciliEtkinligiFormaYukle();
        }
        private void dgvEtkinlikler_SelectionChanged(object sender, EventArgs e)
        {
            SeciliEtkinligiFormaYukle();
        }

        private void SeciliEtkinligiFormaYukle()
        {
            var ev = dgvEtkinlikler.CurrentRow?.DataBoundItem as Models.Etkinlik;
            if (ev == null) return;

            _seciliId = ev.Id;
            txtbaslik.Text = ev.Ad;
            txtmekan.Text = ev.Mekan;
            txtAçıklama.Text = ev.Aciklama;
            numFiyat.Value = Math.Min(Math.Max(ev.Fiyat, numFiyat.Minimum), numFiyat.Maximum);
            dtpTarih.Value = ev.Tarih;
            cmbKategori.SelectedItem = ev.Kategori;
            cmbİlce.Text = ev.Ilce; // listede olmasa bile etkinliğin kendi ilçesi görünür
        }

        private void IlceleriYenile()
        {
            cmbİlce.DataSource = EtkinlikDeposu.Etkinlikler
                .Select(x => x.Ilce)
                .Where(x => !string.IsNullOrWhiteSpace(x))
                .Distinct()
                .OrderBy(x => x)
                .ToList();
        }
        private void ListeyiYenile()
        {
            IlceleriYenile(); // yeni eklenen ilçe de listeye girsin
            dgvEtkinlikler.DataSource = null;
            dgvEtkinlikler.DataSource = EtkinlikDeposu.Hepsi();
            Tema.EtkinlikSutunlari(dgvEtkinlikler);
            dgvEtkinlikler.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells; // her sütun içeriğine göre genişler
        }

        private void FormuTemizle()
        {
            _seciliId = 0;
            txtbaslik.Clear(); txtmekan.Clear(); txtAçıklama.Clear();
            numFiyat.Value = 0;
            dtpTarih.Value = DateTime.Now;
            cmbKategori.SelectedIndex = 0;
            cmbİlce.SelectedIndex = -1;
            cmbİlce.Text = "";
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
            if (string.IsNullOrWhiteSpace(cmbİlce.Text))
            {
                MessageBox.Show("İlçe boş olamaz.");
                return null;
            }
            return new Models.Etkinlik
            {
                Id = _seciliId,
                Ad = txtbaslik.Text.Trim(),
                Kategori = (Models.Kategori)cmbKategori.SelectedItem,
                Ilce = cmbİlce.Text.Trim(),
                Fiyat = numFiyat.Value,
                Tarih = dtpTarih.Value,
                Mekan = txtmekan.Text,
                Aciklama = txtAçıklama.Text
            };
        }
    }
}

