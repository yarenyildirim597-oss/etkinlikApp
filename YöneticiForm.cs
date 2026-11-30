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
            new EtkinlikListesiForm().Show();
        }

        private void btnKullanicilar_Click(object sender, EventArgs e)
        {
            new KullanicilarForm().Show();
        }
    }
}
