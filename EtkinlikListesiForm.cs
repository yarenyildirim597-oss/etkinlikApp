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
            Tema.Uygula(this);
            StartPosition = FormStartPosition.CenterParent;
            Text = "Etkinlikler";
        }
        private void EtkinlikListesiForm_Load(object sender, EventArgs e)
        {
            btnEtkinlikDuzenle.Visible = Oturum.AdminMi;
            ListeyiYenile();
        }

        private void btnEtkinlikDuzenle_Click(object sender, EventArgs e)
        {
            if (!Oturum.AdminMi)
            {
                MessageBox.Show("Bu işlem için admin yetkisi gerekli.", "Yetkisiz",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            using (EtkinlikDüzenlemeForm frm = new EtkinlikDüzenlemeForm())
            {
                frm.ShowDialog();
            }

            ListeyiYenile();

        }
        private void ListeyiYenile()
        {
            dgvEtkinlikler.DataSource = null;
            dgvEtkinlikler.DataSource = EtkinlikDeposu.Hepsi();
            Tema.EtkinlikSutunlari(dgvEtkinlikler);
        }
    }
}
