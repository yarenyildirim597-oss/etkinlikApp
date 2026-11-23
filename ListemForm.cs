using etkinlikApp.Data;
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
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void ListemForm_Load(object sender, EventArgs e)
        {
            ListeDeposu.ListeKayitlariniYukle();

            var etkinlikIdleri = ListeDeposu.ListeKayitlari
                .Where(k => k.KullaniciId == Oturum.GirişYapanKullanıcı.Id)
                .Select(k => k.EtkinlikId)
                .ToList();

            dgvListem.DataSource = EtkinlikDeposu.Etkinlikler
                .Where(et => etkinlikIdleri.Contains(et.Id))
                .OrderBy(et => et.Tarih)
                .ToList();
        }
    }
}
