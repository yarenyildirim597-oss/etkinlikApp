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
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvListem).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudMinFiyat).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudMaxFiyat).BeginInit();
            SuspendLayout();
            // 
            // dgvListem
            // 
            dgvListem.BackgroundColor = Color.Lavender;
            dgvListem.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvListem.Location = new Point(52, 173);
            dgvListem.Margin = new Padding(5);
            dgvListem.Name = "dgvListem";
            dgvListem.RowHeadersWidth = 51;
            dgvListem.Size = new Size(1211, 519);
            dgvListem.TabIndex = 0;
            dgvListem.CellContentClick += dataGridView1_CellContentClick;
            // 
            // BTNlİSTEDENcİKAR
            // 
            BTNlİSTEDENcİKAR.Location = new Point(52, 753);
            BTNlİSTEDENcİKAR.Margin = new Padding(5);
            BTNlİSTEDENcİKAR.Name = "BTNlİSTEDENcİKAR";
            BTNlİSTEDENcİKAR.Size = new Size(242, 46);
            BTNlİSTEDENcİKAR.TabIndex = 1;
            BTNlİSTEDENcİKAR.Text = "Listeden Çıkar";
            BTNlİSTEDENcİKAR.UseVisualStyleBackColor = true;
            BTNlİSTEDENcİKAR.Click += BTNlİSTEDENcİKAR_Click;
            // 
            // cmbKategori
            // 
            cmbKategori.FormattingEnabled = true;
            cmbKategori.Location = new Point(52, 118);
            cmbKategori.Margin = new Padding(5);
            cmbKategori.Name = "cmbKategori";
            cmbKategori.Size = new Size(174, 40);
            cmbKategori.TabIndex = 2;
            // 
            // cmbIlce
            // 
            cmbIlce.FormattingEnabled = true;
            cmbIlce.Location = new Point(294, 119);
            cmbIlce.Margin = new Padding(5);
            cmbIlce.Name = "cmbIlce";
            cmbIlce.Size = new Size(168, 40);
            cmbIlce.TabIndex = 3;
            // 
            // nudMinFiyat
            // 
            nudMinFiyat.Location = new Point(534, 119);
            nudMinFiyat.Margin = new Padding(5);
            nudMinFiyat.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            nudMinFiyat.Name = "nudMinFiyat";
            nudMinFiyat.Size = new Size(141, 39);
            nudMinFiyat.TabIndex = 4;
            // 
            // nudMaxFiyat
            // 
            nudMaxFiyat.Location = new Point(708, 119);
            nudMaxFiyat.Margin = new Padding(5);
            nudMaxFiyat.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            nudMaxFiyat.Name = "nudMaxFiyat";
            nudMaxFiyat.Size = new Size(141, 39);
            nudMaxFiyat.TabIndex = 5;
            // 
            // btnFiltrele
            // 
            btnFiltrele.Location = new Point(924, 115);
            btnFiltrele.Margin = new Padding(5);
            btnFiltrele.Name = "btnFiltrele";
            btnFiltrele.Size = new Size(153, 46);
            btnFiltrele.TabIndex = 6;
            btnFiltrele.Text = "Filtrele";
            btnFiltrele.UseVisualStyleBackColor = true;
            btnFiltrele.Click += btnFiltrele_Click;
            // 
            // btnTemizle
            // 
            btnTemizle.Location = new Point(1110, 115);
            btnTemizle.Margin = new Padding(5);
            btnTemizle.Name = "btnTemizle";
            btnTemizle.Size = new Size(153, 46);
            btnTemizle.TabIndex = 7;
            btnTemizle.Text = "Temizle";
            btnTemizle.UseVisualStyleBackColor = true;
            btnTemizle.Click += btnTemizle_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(708, 73);
            label1.Name = "label1";
            label1.Size = new Size(116, 32);
            label1.TabIndex = 8;
            label1.Text = "Max Fiyat";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(534, 73);
            label2.Name = "label2";
            label2.Size = new Size(113, 32);
            label2.TabIndex = 9;
            label2.Text = "Min Fiyat";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(294, 73);
            label3.Name = "label3";
            label3.Size = new Size(50, 32);
            label3.TabIndex = 10;
            label3.Text = "İlçe";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(52, 73);
            label4.Name = "label4";
            label4.Size = new Size(103, 32);
            label4.TabIndex = 11;
            label4.Text = "Kategori";
            // 
            // ListemForm
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.LavenderBlush;
            ClientSize = new Size(1726, 909);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(btnTemizle);
            Controls.Add(btnFiltrele);
            Controls.Add(nudMaxFiyat);
            Controls.Add(nudMinFiyat);
            Controls.Add(cmbIlce);
            Controls.Add(cmbKategori);
            Controls.Add(BTNlİSTEDENcİKAR);
            Controls.Add(dgvListem);
            Margin = new Padding(5);
            Name = "ListemForm";
            Text = "ListemForm";
            Load += ListemForm_Load;
            ((System.ComponentModel.ISupportInitialize)dgvListem).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudMinFiyat).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudMaxFiyat).EndInit();
            ResumeLayout(false);
            PerformLayout();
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
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
    }
}