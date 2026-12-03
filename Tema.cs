using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Windows.Forms;
using etkinlikApp.Models;

namespace etkinlikApp
{
    // Uygulamanın ortak görünümü: renkler, yazı tipleri, buton ve tablo stilleri.
    // Her form, InitializeComponent()'ten hemen sonra Tema.Uygula(this) çağırır.
    public static class Tema
    {
        // ---- Renkler ----
        public static readonly Color Arkaplan = Color.FromArgb(250, 245, 252);
        public static readonly Color PanelRengi = Color.FromArgb(237, 231, 246);
        public static readonly Color Ana = Color.FromArgb(94, 53, 177);        // mor
        public static readonly Color AnaKoyu = Color.FromArgb(69, 39, 160);
        public static readonly Color AnaAcik = Color.FromArgb(126, 87, 194);
        public static readonly Color Tehlike = Color.FromArgb(198, 40, 40);
        public static readonly Color TehlikeAcik = Color.FromArgb(229, 57, 53);
        public static readonly Color Yazi = Color.FromArgb(33, 33, 33);
        public static readonly Color SolukYazi = Color.FromArgb(110, 110, 120);
        public static readonly Color Yildiz = Color.FromArgb(230, 162, 0);

        public const string YaziTipi = "Segoe UI";

        // Projeksiyonda okunması zor ya da her bilgisayarda bulunmayan yazı tipleri Segoe UI ile değiştirilir.
        private static readonly HashSet<string> DegistirilecekYaziTipleri = new(StringComparer.OrdinalIgnoreCase)
        {
            "Vladimir Script", "Rockwell", "Microsoft Sans Serif", "Arial"
        };

        // Kategoriye göre kart rengi
        private static readonly Dictionary<Kategori, Color> KategoriRenkleri = new()
        {
            [Kategori.Konser] = Color.FromArgb(216, 27, 96),
            [Kategori.Tiyatro] = Color.FromArgb(142, 36, 170),
            [Kategori.Sinema] = Color.FromArgb(57, 73, 171),
            [Kategori.Sergi] = Color.FromArgb(0, 137, 123),
            [Kategori.Opera] = Color.FromArgb(173, 20, 87),
            [Kategori.Bale] = Color.FromArgb(240, 98, 146),
            [Kategori.StandUp] = Color.FromArgb(245, 124, 0),
            [Kategori.Workshop] = Color.FromArgb(67, 160, 71),
            [Kategori.Spor] = Color.FromArgb(30, 136, 229),
        };

        public static Color KategoriRengi(Kategori k) =>
            KategoriRenkleri.TryGetValue(k, out var renk) ? renk : Ana;

        // ---- Formun tamamına uygula ----
        public static void Uygula(Form form)
        {
            form.BackColor = Arkaplan;
            KontrolleriGez(form.Controls);
        }

        private static void KontrolleriGez(Control.ControlCollection kontroller)
        {
            foreach (Control c in kontroller)
            {
                YaziTipiniDuzelt(c);

                switch (c)
                {
                    case Button b:
                        AnaButon(b);
                        break;
                    case DataGridView g:
                        Tablo(g);
                        break;
                    case Label l when l.ForeColor == Color.Indigo || l.ForeColor == SystemColors.ControlText:
                        l.ForeColor = l.ForeColor == Color.Indigo ? AnaKoyu : Yazi;
                        break;
                    case TextBox t:
                        t.ForeColor = Yazi;
                        break;
                    case ListBox lb:
                        lb.BackColor = Color.White;
                        lb.BorderStyle = BorderStyle.FixedSingle;
                        break;
                    case FlowLayoutPanel f:
                        f.BackColor = Arkaplan;
                        break;
                    case System.Windows.Forms.Panel p when p.BackColor == Color.Lavender:
                        p.BackColor = PanelRengi;
                        break;
                }

                if (c.BackColor == Color.LavenderBlush)
                    c.BackColor = Arkaplan;

                if (c.HasChildren)
                    KontrolleriGez(c.Controls);
            }
        }

        private static void YaziTipiniDuzelt(Control c)
        {
            if (!DegistirilecekYaziTipleri.Contains(c.Font.Name))
                return;

            // El yazısı (Vladimir Script) çok büyük tanımlanmıştı; Segoe UI'de 12 punto yeterli.
            float boyut = c.Font.Name.Equals("Vladimir Script", StringComparison.OrdinalIgnoreCase) ? 12f : c.Font.Size;
            c.Font = new Font(YaziTipi, boyut, c.Font.Style);
            if (c is Label l)
                l.AutoSize = true;
        }

        // ---- Butonlar ----
        public static void AnaButon(Button b) => ButonBoya(b, Ana, AnaAcik, AnaKoyu, Color.White);

        public static void IkincilButon(Button b)
        {
            ButonBoya(b, Color.White, PanelRengi, Color.FromArgb(209, 196, 233), AnaKoyu);
            b.FlatAppearance.BorderSize = 1;
            b.FlatAppearance.BorderColor = AnaAcik;
        }

        public static void TehlikeButon(Button b) => ButonBoya(b, Tehlike, TehlikeAcik, Color.FromArgb(160, 30, 30), Color.White);

        private static void ButonBoya(Button b, Color zemin, Color uzerinde, Color basili, Color yazi)
        {
            b.FlatStyle = FlatStyle.Flat;
            b.FlatAppearance.BorderSize = 0;
            b.BackColor = zemin;
            b.ForeColor = yazi;
            b.FlatAppearance.MouseOverBackColor = uzerinde;
            b.FlatAppearance.MouseDownBackColor = basili;
            b.UseVisualStyleBackColor = false;
            b.Cursor = Cursors.Hand;
        }

        // ---- Tablolar ----
        public static void Tablo(DataGridView g)
        {
            g.BorderStyle = BorderStyle.None;
            g.BackgroundColor = Color.White;
            g.EnableHeadersVisualStyles = false;       // başlık renklerinin çalışması için şart
            g.RowHeadersVisible = false;               // soldaki boş sütunu kaldırır
            g.AllowUserToResizeRows = false;
            g.AllowUserToAddRows = false;              // en alttaki boş satır görünmesin
            g.AllowUserToDeleteRows = false;
            g.ReadOnly = true;
            g.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            g.MultiSelect = false;
            g.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            g.GridColor = Color.FromArgb(230, 230, 235);

            g.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            g.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            g.ColumnHeadersDefaultCellStyle.BackColor = Ana;
            g.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            g.ColumnHeadersDefaultCellStyle.Font = new Font(YaziTipi, 10, FontStyle.Bold);
            g.ColumnHeadersDefaultCellStyle.SelectionBackColor = Ana;
            g.ColumnHeadersDefaultCellStyle.Padding = new Padding(6);

            g.RowTemplate.Height = (int)(g.Font.Height * 2.2);
            g.DefaultCellStyle.Font = new Font(YaziTipi, 10);
            g.DefaultCellStyle.ForeColor = Yazi;
            g.DefaultCellStyle.Padding = new Padding(4, 0, 4, 0);
            g.DefaultCellStyle.SelectionBackColor = Color.FromArgb(209, 196, 233);
            g.DefaultCellStyle.SelectionForeColor = Yazi;
            g.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 246, 252);
        }

        // Etkinlik listesi gösteren tablolarda sütun başlıklarını Türkçeleştirir.
        public static void EtkinlikSutunlari(DataGridView g)
        {
            void Ayarla(string ad, string baslik, string? bicim = null)
            {
                if (!g.Columns.Contains(ad)) return;
                g.Columns[ad].HeaderText = baslik;
                if (bicim != null) g.Columns[ad].DefaultCellStyle.Format = bicim;
            }

            if (g.Columns.Contains("Id")) g.Columns["Id"].Visible = false;
            Ayarla("Ad", "Etkinlik");
            Ayarla("Kategori", "Kategori");
            Ayarla("Ilce", "İlçe");
            Ayarla("Fiyat", "Fiyat (₺)", "N2");
            Ayarla("Tarih", "Tarih", "dd.MM.yyyy");
            Ayarla("Mekan", "Mekan");
            Ayarla("Aciklama", "Açıklama");
        }

    }
}
