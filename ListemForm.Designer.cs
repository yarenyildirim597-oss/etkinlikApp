namespace etkinlikApp
{
    partial class ListemForm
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
            dgvListem = new DataGridView();
            BTNlİSTEDENcİKAR = new Button();
            cmbKategori = new ComboBox();
            cmbIlce = new ComboBox();
            nudMinFiyat = new NumericUpDown();
            nudMaxFiyat = new NumericUpDown();
            btnFiltrele = new Button();
            btnTemizle = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvListem).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudMinFiyat).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudMaxFiyat).BeginInit();
            SuspendLayout();
            // 
            // dgvListem
            // 
            dgvListem.BackgroundColor = Color.Lavender;
            dgvListem.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvListem.Location = new Point(32, 108);
            dgvListem.Name = "dgvListem";
            dgvListem.RowHeadersWidth = 51;
            dgvListem.Size = new Size(745, 388);
            dgvListem.TabIndex = 0;
            dgvListem.CellContentClick += dataGridView1_CellContentClick;
            // 
            // BTNlİSTEDENcİKAR
            // 
            BTNlİSTEDENcİKAR.Location = new Point(628, 73);
            BTNlİSTEDENcİKAR.Name = "BTNlİSTEDENcİKAR";
            BTNlİSTEDENcİKAR.Size = new Size(149, 29);
            BTNlİSTEDENcİKAR.TabIndex = 1;
            BTNlİSTEDENcİKAR.Text = "LİSTEDEN ÇIKAR";
            BTNlİSTEDENcİKAR.UseVisualStyleBackColor = true;
            BTNlİSTEDENcİKAR.Click += BTNlİSTEDENcİKAR_Click;
            // 
            // cmbKategori
            // 
            cmbKategori.FormattingEnabled = true;
            cmbKategori.Location = new Point(32, 74);
            cmbKategori.Name = "cmbKategori";
            cmbKategori.Size = new Size(91, 28);
            cmbKategori.TabIndex = 2;
            // 
            // cmbIlce
            // 
            cmbIlce.FormattingEnabled = true;
            cmbIlce.Location = new Point(129, 74);
            cmbIlce.Name = "cmbIlce";
            cmbIlce.Size = new Size(71, 28);
            cmbIlce.TabIndex = 3;
            // 
            // nudMinFiyat
            // 
            nudMinFiyat.Location = new Point(215, 75);
            nudMinFiyat.Name = "nudMinFiyat";
            nudMinFiyat.Size = new Size(87, 27);
            nudMinFiyat.TabIndex = 4;
            // 
            // nudMaxFiyat
            // 
            nudMaxFiyat.Location = new Point(308, 75);
            nudMaxFiyat.Name = "nudMaxFiyat";
            nudMaxFiyat.Size = new Size(87, 27);
            nudMaxFiyat.TabIndex = 5;
            // 
            // btnFiltrele
            // 
            btnFiltrele.Location = new Point(415, 75);
            btnFiltrele.Name = "btnFiltrele";
            btnFiltrele.Size = new Size(94, 29);
            btnFiltrele.TabIndex = 6;
            btnFiltrele.Text = "Filtrele";
            btnFiltrele.UseVisualStyleBackColor = true;
            btnFiltrele.Click += btnFiltrele_Click;
            // 
            // btnTemizle
            // 
            btnTemizle.Location = new Point(528, 73);
            btnTemizle.Name = "btnTemizle";
            btnTemizle.Size = new Size(94, 29);
            btnTemizle.TabIndex = 7;
            btnTemizle.Text = "Temizle";
            btnTemizle.UseVisualStyleBackColor = true;
            btnTemizle.Click += btnTemizle_Click;
            // 
            // ListemForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.LavenderBlush;
            ClientSize = new Size(1062, 568);
            Controls.Add(btnTemizle);
            Controls.Add(btnFiltrele);
            Controls.Add(nudMaxFiyat);
            Controls.Add(nudMinFiyat);
            Controls.Add(cmbIlce);
            Controls.Add(cmbKategori);
            Controls.Add(BTNlİSTEDENcİKAR);
            Controls.Add(dgvListem);
            Name = "ListemForm";
            Text = "ListemForm";
            Load += ListemForm_Load;
            ((System.ComponentModel.ISupportInitialize)dgvListem).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudMinFiyat).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudMaxFiyat).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dgvListem;
        private Button BTNlİSTEDENcİKAR;
        private ComboBox cmbKategori;
        private ComboBox cmbIlce;
        private NumericUpDown nudMinFiyat;
        private NumericUpDown nudMaxFiyat;
        private Button btnFiltrele;
        private Button btnTemizle;
    }
}