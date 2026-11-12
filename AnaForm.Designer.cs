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
            dgvEtkinlikler = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)nudMaxFiyat).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudMinFiyat).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvEtkinlikler).BeginInit();
            SuspendLayout();
            // 
            // lblKategori
            // 
            lblKategori.AutoSize = true;
            lblKategori.Location = new Point(100, 74);
            lblKategori.Name = "lblKategori";
            lblKategori.Size = new Size(103, 32);
            lblKategori.TabIndex = 0;
            lblKategori.Text = "Kategori";
            // 
            // lblIlce
            // 
            lblIlce.AutoSize = true;
            lblIlce.Location = new Point(402, 74);
            lblIlce.Name = "lblIlce";
            lblIlce.Size = new Size(50, 32);
            lblIlce.TabIndex = 1;
            lblIlce.Text = "İlçe";
            // 
            // lblMinFiyat
            // 
            lblMinFiyat.AutoSize = true;
            lblMinFiyat.Location = new Point(665, 74);
            lblMinFiyat.Name = "lblMinFiyat";
            lblMinFiyat.Size = new Size(113, 32);
            lblMinFiyat.TabIndex = 2;
            lblMinFiyat.Text = "Min Fiyat";
            // 
            // lblMaxFiyat
            // 
            lblMaxFiyat.AutoSize = true;
            lblMaxFiyat.Location = new Point(996, 74);
            lblMaxFiyat.Name = "lblMaxFiyat";
            lblMaxFiyat.Size = new Size(116, 32);
            lblMaxFiyat.TabIndex = 3;
            lblMaxFiyat.Text = "Max Fiyat";
            // 
            // lblBaşlangıç
            // 
            lblBaşlangıç.AutoSize = true;
            lblBaşlangıç.Location = new Point(1357, 74);
            lblBaşlangıç.Name = "lblBaşlangıç";
            lblBaşlangıç.Size = new Size(113, 32);
            lblBaşlangıç.TabIndex = 4;
            lblBaşlangıç.Text = "Başlangıç";
            // 
            // lblBitiş
            // 
            lblBitiş.AutoSize = true;
            lblBitiş.Location = new Point(1706, 74);
            lblBitiş.Name = "lblBitiş";
            lblBitiş.Size = new Size(58, 32);
            lblBitiş.TabIndex = 5;
            lblBitiş.Text = "Bitiş";
            // 
            // cmbKategori
            // 
            cmbKategori.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbKategori.FormattingEnabled = true;
            cmbKategori.Location = new Point(27, 149);
            cmbKategori.Name = "cmbKategori";
            cmbKategori.Size = new Size(242, 40);
            cmbKategori.TabIndex = 6;
            // 
            // cmbIlce
            // 
            cmbIlce.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbIlce.FormattingEnabled = true;
            cmbIlce.Location = new Point(340, 149);
            cmbIlce.Name = "cmbIlce";
            cmbIlce.Size = new Size(242, 40);
            cmbIlce.TabIndex = 7;
            // 
            // nudMaxFiyat
            // 
            nudMaxFiyat.Location = new Point(924, 149);
            nudMaxFiyat.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            nudMaxFiyat.Name = "nudMaxFiyat";
            nudMaxFiyat.Size = new Size(240, 39);
            nudMaxFiyat.TabIndex = 8;
            // 
            // nudMinFiyat
            // 
            nudMinFiyat.Location = new Point(632, 150);
            nudMinFiyat.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            nudMinFiyat.Name = "nudMinFiyat";
            nudMinFiyat.Size = new Size(240, 39);
            nudMinFiyat.TabIndex = 9;
            // 
            // dtpBaslangic
            // 
            dtpBaslangic.Location = new Point(1220, 149);
            dtpBaslangic.Name = "dtpBaslangic";
            dtpBaslangic.Size = new Size(400, 39);
            dtpBaslangic.TabIndex = 10;
            // 
            // dtpBitis
            // 
            dtpBitis.Location = new Point(1669, 150);
            dtpBitis.Name = "dtpBitis";
            dtpBitis.Size = new Size(400, 39);
            dtpBitis.TabIndex = 11;
            
            // 
            // btnFiltrele
            // 
            btnFiltrele.Location = new Point(1846, 214);
            btnFiltrele.Name = "btnFiltrele";
            btnFiltrele.Size = new Size(150, 46);
            btnFiltrele.TabIndex = 12;
            btnFiltrele.Text = "Filtrele";
            btnFiltrele.UseVisualStyleBackColor = true;
            // 
            // btnTemizle
            // 
            btnTemizle.Location = new Point(1846, 271);
            btnTemizle.Name = "btnTemizle";
            btnTemizle.Size = new Size(150, 46);
            btnTemizle.TabIndex = 13;
            btnTemizle.Text = "Temizle";
            btnTemizle.UseVisualStyleBackColor = true;
            // 
            // dgvEtkinlikler
            // 
            dgvEtkinlikler.AllowUserToAddRows = false;
            dgvEtkinlikler.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvEtkinlikler.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvEtkinlikler.Location = new Point(27, 226);
            dgvEtkinlikler.Name = "dgvEtkinlikler";
            dgvEtkinlikler.ReadOnly = true;
            dgvEtkinlikler.RowHeadersWidth = 82;
            dgvEtkinlikler.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvEtkinlikler.Size = new Size(1573, 620);
            dgvEtkinlikler.TabIndex = 14;
            // 
            // AnaForm
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(2099, 901);
            Controls.Add(dgvEtkinlikler);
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
            ((System.ComponentModel.ISupportInitialize)dgvEtkinlikler).EndInit();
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
        private DataGridView dgvEtkinlikler;
    }
}