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
            lblKullaniciAdi = new Label();
            lblGirisZamani = new Label();
            dgvGirisler = new DataGridView();
            btnEtkinlikler = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvGirisler).BeginInit();
            SuspendLayout();
            // 
            // lblKullaniciAdi
            // 
            lblKullaniciAdi.AutoSize = true;
            lblKullaniciAdi.Location = new Point(810, 228);
            lblKullaniciAdi.Name = "lblKullaniciAdi";
            lblKullaniciAdi.Size = new Size(145, 32);
            lblKullaniciAdi.TabIndex = 0;
            lblKullaniciAdi.Text = "Kullanıcı Adı";
            // 
            // lblGirisZamani
            // 
            lblGirisZamani.AutoSize = true;
            lblGirisZamani.Location = new Point(706, 316);
            lblGirisZamani.Name = "lblGirisZamani";
            lblGirisZamani.Size = new Size(60, 32);
            lblGirisZamani.TabIndex = 1;
            lblGirisZamani.Text = "Giriş";
            // 
            // dgvGirisler
            // 
            dgvGirisler.AllowUserToAddRows = false;
            dgvGirisler.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvGirisler.Location = new Point(265, 112);
            dgvGirisler.Name = "dgvGirisler";
            dgvGirisler.ReadOnly = true;
            dgvGirisler.RowHeadersWidth = 82;
            dgvGirisler.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvGirisler.Size = new Size(480, 300);
            dgvGirisler.TabIndex = 2;
            // 
            // btnEtkinlikler
            // 
            btnEtkinlikler.Location = new Point(203, 366);
            btnEtkinlikler.Name = "btnEtkinlikler";
            btnEtkinlikler.Size = new Size(150, 46);
            btnEtkinlikler.TabIndex = 3;
            btnEtkinlikler.Text = "Etkinlikler";
            btnEtkinlikler.UseVisualStyleBackColor = true;
            btnEtkinlikler.Click += btnEtkinlikler_Click;
            // 
            // YöneticiForm
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(2795, 919);
            Controls.Add(btnEtkinlikler);
            Controls.Add(dgvGirisler);
            Controls.Add(lblGirisZamani);
            Controls.Add(lblKullaniciAdi);
            Name = "YöneticiForm";
            Text = "YöneticiForm";
            Load += YöneticiForm_Load;
            ((System.ComponentModel.ISupportInitialize)dgvGirisler).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblKullaniciAdi;
        private Label lblGirisZamani;
        private DataGridView dgvGirisler;
        private Button btnEtkinlikler;
    }
}