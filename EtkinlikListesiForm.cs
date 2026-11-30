using etkinlikApp.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using etkinlikApp.Data;

namespace etkinlikApp
{
    public partial class EtkinlikListesiForm : Form
    {
        public EtkinlikListesiForm()
        {
            InitializeComponent();
        }
        private void EtkinlikListesiForm_Load(object sender, EventArgs e)
        {
            btnEtkinlikDuzenle.Visible = Oturum.AdminMi;
            dgvEtkinlikler.DataSource = EtkinlikDeposu.Hepsi();
        }

        private void btnEtkinlikDuzenle_Click(object sender, EventArgs e)
        {
            if (!Oturum.AdminMi)
            {
                MessageBox.Show("Bu işlem için admin yetkisi gerekli.", "Yetkisiz",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            EtkinlikDüzenlemeForm frm = new EtkinlikDüzenlemeForm();
            frm.Show();

        }
    }
}
