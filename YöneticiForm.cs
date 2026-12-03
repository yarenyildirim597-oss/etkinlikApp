using etkinlikApp.Data;

using System;
using System.Windows.Forms;
using etkinlikApp.Data;

namespace etkinlikApp
{
    public partial class YöneticiForm : Form
    {
        public YöneticiForm()
        {
            InitializeComponent();
            Tema.Uygula(this);
            StartPosition = FormStartPosition.CenterParent;
        }

        private void YöneticiForm_Load(object sender, EventArgs e)
        {
            if (!Oturum.AdminMi)
            {
                MessageBox.Show("Bu sayfa için admin yetkisi gerekli.", "Yetkisiz",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                Close();
            }
        }

        private void btnEtkinlikler_Click(object sender, EventArgs e)
        {
            // ShowDialog: pencere kapanmadan geri dönülmez, böylece ana sayfa kartları değişikliklerden sonra yenilenir.
            using (var f = new EtkinlikListesiForm()) f.ShowDialog(this);
        }

        private void btnKullanicilar_Click(object sender, EventArgs e)
        {
            using (var f = new KullanicilarForm()) f.ShowDialog(this);
        }
    }
}
