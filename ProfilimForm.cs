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
            Tema.Uygula(this);
            Tema.IkincilButon(btnKapat);
            Tema.TehlikeButon(btnDegerlendirmeSil);
            StartPosition = FormStartPosition.CenterParent;
            Text = "Profilim";
            lblKullaniciAdi.Font = new Font(Tema.YaziTipi, 14f, FontStyle.Bold);
            lblKullaniciAdi.ForeColor = Tema.AnaKoyu;
            lblRol.ForeColor = Tema.SolukYazi;
            // İsim ve rol yazısı soldan kırpılıyordu: etiketler yazıya göre boyutlansın, sola hizalansın
            foreach (Label l in new[] { lblKullaniciAdi, lblRol })
            {
                l.AutoSize = true;
                l.TextAlign = ContentAlignment.MiddleLeft;
                l.Left = pbProfilLogosu.Right + 16 * DeviceDpi / 96; // profil resminin kutusu yazının üstüne taşıyordu
                l.BringToFront();
            }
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

            // Tabloda hangi etkinliğe ait olduğu da görünsün (eskiden sadece puan/yorum vardı).
            dgvDegerlendirmelerim.DataSource = benimDegerlendirmelerim
                .Select(d => new
                {
                    d.Id,
                    Etkinlik = EtkinlikDeposu.Etkinlikler.FirstOrDefault(x => x.Id == d.EtkinlikId)?.Ad ?? "(silinmiş etkinlik)",
                    Puan = d.Yildizlar,
                    d.Yorum,
                    d.Tarih
                })
                .ToList();
            dgvDegerlendirmelerim.Columns["Id"].Visible = false;
            dgvDegerlendirmelerim.Columns["Tarih"].DefaultCellStyle.Format = "dd.MM.yyyy";
            dgvDegerlendirmelerim.Columns["Puan"].DefaultCellStyle.ForeColor = Tema.Yildiz;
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
