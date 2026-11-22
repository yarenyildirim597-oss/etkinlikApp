namespace etkinlikApp
{
    partial class YöneticiForm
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
            dgvEtkinlikler = new DataGridView();
            txtbaslik = new TextBox();
            txtmekan = new TextBox();
            BAŞLIK = new Label();
            txtAçıklama = new TextBox();
            cmbKategori = new ComboBox();
            cmbİlce = new ComboBox();
            numFiyat = new NumericUpDown();
            dtpTarih = new DateTimePicker();
            btneEkle = new Button();
            btnGüncelle = new Button();
            btnSil = new Button();
            btnTemizle = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            Açıklama = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvEtkinlikler).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numFiyat).BeginInit();
            SuspendLayout();
            // 
            // dgvEtkinlikler
            // 
            dgvEtkinlikler.AllowUserToAddRows = false;
            dgvEtkinlikler.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            dgvEtkinlikler.BackgroundColor = Color.LavenderBlush;
            dgvEtkinlikler.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvEtkinlikler.Location = new Point(12, 12);
            dgvEtkinlikler.Name = "dgvEtkinlikler";
            dgvEtkinlikler.ReadOnly = true;
            dgvEtkinlikler.RowHeadersWidth = 82;
            dgvEtkinlikler.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvEtkinlikler.Size = new Size(960, 280);
            dgvEtkinlikler.TabIndex = 0;
            dgvEtkinlikler.CellContentClick += dgvEtkinlikler_CellContentClick;
            dgvEtkinlikler.SelectionChanged += dgvEtkinlikler_SelectionChanged;
            // 
            // txtbaslik
            // 
            txtbaslik.Location = new Point(125, 305);
            txtbaslik.Name = "txtbaslik";
            txtbaslik.Size = new Size(273, 39);
            txtbaslik.TabIndex = 1;
            // 
            // txtmekan
            // 
            txtmekan.Location = new Point(125, 346);
            txtmekan.Name = "txtmekan";
            txtmekan.Size = new Size(273, 39);
            txtmekan.TabIndex = 2;
            // 
            // BAŞLIK
            // 
            BAŞLIK.AutoSize = true;
            BAŞLIK.Location = new Point(12, 312);
            BAŞLIK.Name = "BAŞLIK";
            BAŞLIK.Size = new Size(74, 32);
            BAŞLIK.TabIndex = 3;
            BAŞLIK.Text = "Başlık";
            // 
            // txtAçıklama
            // 
            txtAçıklama.Location = new Point(125, 432);
            txtAçıklama.Multiline = true;
            txtAçıklama.Name = "txtAçıklama";
            txtAçıklama.Size = new Size(662, 80);
            txtAçıklama.TabIndex = 4;
            txtAçıklama.TextChanged += txtAçıklama_TextChanged;
            // 
            // cmbKategori
            // 
            cmbKategori.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbKategori.FormattingEnabled = true;
            cmbKategori.Location = new Point(509, 308);
            cmbKategori.Name = "cmbKategori";
            cmbKategori.Size = new Size(278, 40);
            cmbKategori.TabIndex = 5;
            // 
            // cmbİlce
            // 
            cmbİlce.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbİlce.FormattingEnabled = true;
            cmbİlce.Location = new Point(509, 348);
            cmbİlce.Name = "cmbİlce";
            cmbİlce.Size = new Size(278, 40);
            cmbİlce.TabIndex = 6;
            // 
            // numFiyat
            // 
            numFiyat.DecimalPlaces = 2;
            numFiyat.Location = new Point(125, 387);
            numFiyat.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            numFiyat.Name = "numFiyat";
            numFiyat.Size = new Size(273, 39);
            numFiyat.TabIndex = 7;
            // 
            // dtpTarih
            // 
            dtpTarih.CustomFormat = "dd.MM.yyyy  HH:mm";
            dtpTarih.Format = DateTimePickerFormat.Custom;
            dtpTarih.Location = new Point(509, 388);
            dtpTarih.Name = "dtpTarih";
            dtpTarih.Size = new Size(278, 39);
            dtpTarih.TabIndex = 8;
            // 
            // btneEkle
            // 
            btneEkle.Location = new Point(125, 530);
            btneEkle.Name = "btneEkle";
            btneEkle.Size = new Size(161, 40);
            btneEkle.TabIndex = 9;
            btneEkle.Text = "EKLE";
            btneEkle.UseVisualStyleBackColor = true;
            btneEkle.Click += btneEkle_Click;
            // 
            // btnGüncelle
            // 
            btnGüncelle.Location = new Point(289, 530);
            btnGüncelle.Name = "btnGüncelle";
            btnGüncelle.Size = new Size(161, 40);
            btnGüncelle.TabIndex = 10;
            btnGüncelle.Text = "GÜNCELLE";
            btnGüncelle.UseVisualStyleBackColor = true;
            btnGüncelle.Click += btnGüncelle_Click;
            // 
            // btnSil
            // 
            btnSil.Location = new Point(456, 530);
            btnSil.Name = "btnSil";
            btnSil.Size = new Size(161, 40);
            btnSil.TabIndex = 11;
            btnSil.Text = "SİL";
            btnSil.UseVisualStyleBackColor = true;
            btnSil.Click += btnSil_Click;
            // 
            // btnTemizle
            // 
            btnTemizle.Location = new Point(626, 530);
            btnTemizle.Name = "btnTemizle";
            btnTemizle.Size = new Size(161, 40);
            btnTemizle.TabIndex = 12;
            btnTemizle.Text = "TEMİZLE";
            btnTemizle.UseVisualStyleBackColor = true;
            btnTemizle.Click += btnTemizle_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(400, 312);
            label1.Name = "label1";
            label1.Size = new Size(103, 32);
            label1.TabIndex = 13;
            label1.Text = "Kategori";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 352);
            label2.Name = "label2";
            label2.Size = new Size(87, 32);
            label2.TabIndex = 14;
            label2.Text = "Mekan";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(400, 352);
            label3.Name = "label3";
            label3.Size = new Size(50, 32);
            label3.TabIndex = 15;
            label3.Text = "İlçe";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(12, 392);
            label4.Name = "label4";
            label4.Size = new Size(64, 32);
            label4.TabIndex = 16;
            label4.Text = "Fiyat";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(400, 392);
            label5.Name = "label5";
            label5.Size = new Size(64, 32);
            label5.TabIndex = 17;
            label5.Text = "Tarih";
            // 
            // Açıklama
            // 
            Açıklama.AutoSize = true;
            Açıklama.Location = new Point(12, 432);
            Açıklama.Name = "Açıklama";
            Açıklama.Size = new Size(109, 32);
            Açıklama.TabIndex = 18;
            Açıklama.Text = "Açıklama";
            // 
            // YöneticiForm
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.LavenderBlush;
            ClientSize = new Size(974, 618);
            Controls.Add(Açıklama);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(btnTemizle);
            Controls.Add(btnSil);
            Controls.Add(btnGüncelle);
            Controls.Add(btneEkle);
            Controls.Add(dtpTarih);
            Controls.Add(numFiyat);
            Controls.Add(cmbİlce);
            Controls.Add(cmbKategori);
            Controls.Add(txtAçıklama);
            Controls.Add(BAŞLIK);
            Controls.Add(txtmekan);
            Controls.Add(txtbaslik);
            Controls.Add(dgvEtkinlikler);
            Name = "YöneticiForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "YöneticiForm";
            Load += YöneticiForm_Load;
            ((System.ComponentModel.ISupportInitialize)dgvEtkinlikler).EndInit();
            ((System.ComponentModel.ISupportInitialize)numFiyat).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvEtkinlikler;
        private TextBox txtbaslik;
        private TextBox txtmekan;
        private Label BAŞLIK;
        private TextBox txtAçıklama;
        private ComboBox cmbKategori;
        private ComboBox cmbİlce;
        private NumericUpDown numFiyat;
        private DateTimePicker dtpTarih;
        private Button btneEkle;
        private Button btnGüncelle;
        private Button btnSil;
        private Button btnTemizle;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label Açıklama;
    }
}