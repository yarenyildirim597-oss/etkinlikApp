using System;
using System.Linq;
using System.Windows.Forms;
using etkinlikApp.Data;

namespace etkinlikApp
{
    public partial class KullanicilarForm : Form
    {
        public KullanicilarForm()
        {
            InitializeComponent();
            Tema.Uygula(this);
            StartPosition = FormStartPosition.CenterParent;
        }

        private void KullanicilarForm_Load(object sender, EventArgs e)
        {
            if (!Oturum.AdminMi)
            {
                MessageBox.Show("Bu sayfa için admin yetkisi gerekli.", "Yetkisiz",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                Close();
                return;
            }

            dgvKullanicilarForm.DataSource = KullaniciDeposu.Kullanicilar
                .Select(k => new
                {
                    k.Id,
                    k.KullaniciAdi,
                    Rol = k.AdminMi ? "Admin" : "Kullanıcı"
                })
                .ToList();

            dgvKullanicilarForm.DataSource = KullaniciDeposu.Kullanicilar
                .Select(k => new
                {
                    k.Id,
                    k.KullaniciAdi,
                    Rol = k.AdminMi ? "Admin" : "Kullanıcı",
                    k.SonGiris
                })
                .ToList();

            dgvKullanicilarForm.Columns["Id"].HeaderText = "Id";
            dgvKullanicilarForm.Columns["KullaniciAdi"].HeaderText = "Kullanıcı Adı";
            dgvKullanicilarForm.Columns["Rol"].HeaderText = "Rol";
            dgvKullanicilarForm.Columns["SonGiris"].HeaderText = "Son Giriş Tarihi ve Saati";
            dgvKullanicilarForm.Columns["SonGiris"].DefaultCellStyle.Format = "dd.MM.yyyy HH:mm:ss";
        }
    }
}
