namespace etkinlikApp
{
    partial class AnaForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AnaForm));
            lblKategori = new Label();
            lblIlce = new Label();
            lblMinFiyat = new Label();
            lblMaxFiyat = new Label();
            lblBaşlangıç = new Label();
            lblBitiş = new Label();
            cmbKategori = new ComboBox();
            cmbIlce = new ComboBox();
            nudMaxFiyat = new NumericUpDown();
            nudMinFiyat = new NumericUpDown();
            dtpBaslangic = new DateTimePicker();
            dtpBitis = new DateTimePicker();
            btnFiltrele = new Button();
            btnTemizle = new Button();
            pictureBox1 = new PictureBox();
            label1 = new Label();
            flpEtkinlikler = new FlowLayoutPanel();
            pnlAlt = new Panel();
            btnYönetici = new Button();
            btnCikis = new Button();
            btnProfilim = new Button();
            btnEtkinlikler = new Button();
            btnListem = new Button();
            btnDegerlendirmelerim = new Button();
            ((System.ComponentModel.ISupportInitialize)nudMaxFiyat).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudMinFiyat).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            pnlAlt.SuspendLayout();
            SuspendLayout();
            // 
            // lblKategori
            // 
            lblKategori.AutoSize = true;
            lblKategori.Location = new Point(83, 106);
            lblKategori.Name = "lblKategori";
            lblKategori.Size = new Size(103, 32);
            lblKategori.TabIndex = 0;
            lblKategori.Text = "Kategori";
            // 
            // lblIlce
            // 
            lblIlce.AutoSize = true;
            lblIlce.Location = new Point(106, 157);
            lblIlce.Name = "lblIlce";
            lblIlce.Size = new Size(50, 32);
            lblIlce.TabIndex = 1;
            lblIlce.Text = "İlçe";
            // 
            // lblMinFiyat
            // 
            lblMinFiyat.AutoSize = true;
            lblMinFiyat.Location = new Point(484, 106);
            lblMinFiyat.Name = "lblMinFiyat";
            lblMinFiyat.Size = new Size(113, 32);
            lblMinFiyat.TabIndex = 2;
            lblMinFiyat.Text = "Min Fiyat";
            // 
            // lblMaxFiyat
            // 
            lblMaxFiyat.AutoSize = true;
            lblMaxFiyat.Location = new Point(481, 157);
            lblMaxFiyat.Name = "lblMaxFiyat";
            lblMaxFiyat.Size = new Size(116, 32);
            lblMaxFiyat.TabIndex = 3;
            lblMaxFiyat.Text = "Max Fiyat";
            // 
            // lblBaşlangıç
            // 
            lblBaşlangıç.AutoSize = true;
            lblBaşlangıç.Location = new Point(889, 106);
            lblBaşlangıç.Name = "lblBaşlangıç";
            lblBaşlangıç.Size = new Size(113, 32);
            lblBaşlangıç.TabIndex = 4;
            lblBaşlangıç.Text = "Başlangıç";
            // 
            // lblBitiş
            // 
            lblBitiş.AutoSize = true;
            lblBitiş.Location = new Point(908, 158);
            lblBitiş.Name = "lblBitiş";
            lblBitiş.Size = new Size(58, 32);
            lblBitiş.TabIndex = 5;
            lblBitiş.Text = "Bitiş";
            // 
            // cmbKategori
            // 
            cmbKategori.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbKategori.FormattingEnabled = true;
            cmbKategori.Location = new Point(192, 98);
            cmbKategori.Name = "cmbKategori";
            cmbKategori.Size = new Size(241, 40);
            cmbKategori.TabIndex = 6;
            // 
            // cmbIlce
            // 
            cmbIlce.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbIlce.FormattingEnabled = true;
            cmbIlce.Location = new Point(192, 149);
            cmbIlce.Name = "cmbIlce";
            cmbIlce.Size = new Size(241, 40);
            cmbIlce.TabIndex = 7;
            // 
            // nudMaxFiyat
            // 
            nudMaxFiyat.Location = new Point(613, 149);
            nudMaxFiyat.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            nudMaxFiyat.Name = "nudMaxFiyat";
            nudMaxFiyat.Size = new Size(240, 39);
            nudMaxFiyat.TabIndex = 8;
            // 
            // nudMinFiyat
            // 
            nudMinFiyat.Location = new Point(613, 98);
            nudMinFiyat.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            nudMinFiyat.Name = "nudMinFiyat";
            nudMinFiyat.Size = new Size(240, 39);
            nudMinFiyat.TabIndex = 9;
            // 
            // dtpBaslangic
            // 
            dtpBaslangic.Location = new Point(1008, 98);
            dtpBaslangic.Name = "dtpBaslangic";
            dtpBaslangic.Size = new Size(400, 39);
            dtpBaslangic.TabIndex = 10;
            // 
            // dtpBitis
            // 
            dtpBitis.Location = new Point(1008, 149);
            dtpBitis.Name = "dtpBitis";
            dtpBitis.Size = new Size(400, 39);
            dtpBitis.TabIndex = 11;
            // 
            // btnFiltrele
            // 
            btnFiltrele.Location = new Point(1461, 90);
            btnFiltrele.Name = "btnFiltrele";
            btnFiltrele.Size = new Size(162, 46);
            btnFiltrele.TabIndex = 12;
            btnFiltrele.Text = "Filtrele";
            btnFiltrele.UseVisualStyleBackColor = true;
            // 
            // btnTemizle
            // 
            btnTemizle.Location = new Point(1461, 149);
            btnTemizle.Name = "btnTemizle";
            btnTemizle.Size = new Size(162, 46);
            btnTemizle.TabIndex = 13;
            btnTemizle.Text = "Temizle";
            btnTemizle.UseVisualStyleBackColor = true;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(214, 13);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(60, 59);
            pictureBox1.TabIndex = 16;
            pictureBox1.TabStop = false;
            // 
            // label1
            // 
            label1.Font = new Font("Microsoft Sans Serif", 15F, FontStyle.Bold);
            label1.ForeColor = Color.Indigo;
            label1.Location = new Point(255, 13);
            label1.Name = "label1";
            label1.Size = new Size(276, 59);
            label1.TabIndex = 17;
            label1.Text = "Etkinlikler";
            // 
            // flpEtkinlikler
            // 
            flpEtkinlikler.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            flpEtkinlikler.AutoScroll = true;
            flpEtkinlikler.BackColor = Color.LavenderBlush;
            flpEtkinlikler.Location = new Point(83, 251);
            flpEtkinlikler.Name = "flpEtkinlikler";
            flpEtkinlikler.Size = new Size(1605, 866);
            flpEtkinlikler.TabIndex = 18;
            // 
            // pnlAlt
            // 
            pnlAlt.BackColor = Color.Lavender;
            pnlAlt.Controls.Add(btnYönetici);
            pnlAlt.Controls.Add(btnCikis);
            pnlAlt.Controls.Add(btnProfilim);
            pnlAlt.Controls.Add(btnEtkinlikler);
            pnlAlt.Controls.Add(btnListem);
            pnlAlt.Controls.Add(btnDegerlendirmelerim);
            pnlAlt.Location = new Point(-18, 894);
            pnlAlt.Name = "pnlAlt";
            pnlAlt.Size = new Size(2298, 128);
            pnlAlt.TabIndex = 19;
            pnlAlt.Paint += panel1_Paint;
            // 
            // btnYönetici
            // 
            btnYönetici.Location = new Point(1610, 29);
            btnYönetici.Name = "btnYönetici";
            btnYönetici.Size = new Size(276, 46);
            btnYönetici.TabIndex = 3;
            btnYönetici.Text = "Yönetici (sadece admin)";
            btnYönetici.UseVisualStyleBackColor = true;
            btnYönetici.Click += btnYönetici_Click;
            // 
            // btnCikis
            // 
            btnCikis.Location = new Point(60, 29);
            btnCikis.Name = "btnCikis";
            btnCikis.Size = new Size(180, 46);
            btnCikis.TabIndex = 5;
            btnCikis.Text = "Çıkış Yap";
            btnCikis.UseVisualStyleBackColor = true;
            btnCikis.Click += btnCikis_Click;
            // 
            // btnProfilim
            // 
            btnProfilim.Location = new Point(1219, 29);
            btnProfilim.Name = "btnProfilim";
            btnProfilim.Size = new Size(150, 46);
            btnProfilim.TabIndex = 2;
            btnProfilim.Text = "Profilim";
            btnProfilim.UseVisualStyleBackColor = true;
            btnProfilim.Click += btnProfilim_Click;
            // 
            // btnEtkinlikler
            // 
            btnEtkinlikler.Location = new Point(384, 29);
            btnEtkinlikler.Name = "btnEtkinlikler";
            btnEtkinlikler.Size = new Size(150, 46);
            btnEtkinlikler.TabIndex = 0;
            btnEtkinlikler.Text = "Etkinlikler";
            btnEtkinlikler.UseVisualStyleBackColor = true;
            btnEtkinlikler.Click += btnEtkinlikler_Click;
            // 
            // btnListem
            // 
            btnListem.Location = new Point(821, 29);
            btnListem.Name = "btnListem";
            btnListem.Size = new Size(150, 46);
            btnListem.TabIndex = 1;
            btnListem.Text = "Listem";
            btnListem.UseVisualStyleBackColor = true;
            btnListem.Click += btnListem_Click;
            // 
            // btnDegerlendirmelerim
            // 
            btnDegerlendirmelerim.Location = new Point(977, 29);
            btnDegerlendirmelerim.Name = "btnDegerlendirmelerim";
            btnDegerlendirmelerim.Size = new Size(236, 46);
            btnDegerlendirmelerim.TabIndex = 4;
            btnDegerlendirmelerim.Text = "Değerlendirmelerim";
            btnDegerlendirmelerim.UseVisualStyleBackColor = true;
            btnDegerlendirmelerim.Click += btnDegerlendirmelerim_Click;
            // 
            // AnaForm
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.LavenderBlush;
            ClientSize = new Size(1989, 1005);
            Controls.Add(pnlAlt);
            Controls.Add(flpEtkinlikler);
            Controls.Add(label1);
            Controls.Add(pictureBox1);
            Controls.Add(btnTemizle);
            Controls.Add(btnFiltrele);
            Controls.Add(dtpBitis);
            Controls.Add(dtpBaslangic);
            Controls.Add(nudMinFiyat);
            Controls.Add(nudMaxFiyat);
            Controls.Add(cmbIlce);
            Controls.Add(cmbKategori);
            Controls.Add(lblBitiş);
            Controls.Add(lblBaşlangıç);
            Controls.Add(lblMaxFiyat);
            Controls.Add(lblMinFiyat);
            Controls.Add(lblIlce);
            Controls.Add(lblKategori);
            Name = "AnaForm";
            Text = "AnaForm";
            ((System.ComponentModel.ISupportInitialize)nudMaxFiyat).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudMinFiyat).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            pnlAlt.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblKategori;
        private Label lblIlce;
        private Label lblMinFiyat;
        private Label lblMaxFiyat;
        private Label lblBaşlangıç;
        private Label lblBitiş;
        private ComboBox cmbKategori;
        private ComboBox cmbIlce;
        private NumericUpDown nudMaxFiyat;
        private NumericUpDown nudMinFiyat;
        private DateTimePicker dtpBaslangic;
        private DateTimePicker dtpBitis;
        private Button btnFiltrele;
        private Button btnTemizle;
        private PictureBox pictureBox1;
        private Label label1;
        private FlowLayoutPanel flpEtkinlikler;
        private Panel pnlAlt;
        private Button btnCikis;
        private Button btnProfilim;
        private Button btnListem;
        private Button btnEtkinlikler;
        private Button btnYönetici;
        private Button btnDegerlendirmelerim;
    }
}