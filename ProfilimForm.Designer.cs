namespace etkinlikApp
{
    partial class ProfilimForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ProfilimForm));
            pbProfilLogosu = new PictureBox();
            lblKullaniciAdi = new Label();
            lblRol = new Label();
            lblDegerlendirmeSayisi = new Label();
            panel1 = new Panel();
            label2 = new Label();
            lblListeSayisi = new Label();
            panel2 = new Panel();
            label1 = new Label();
            dgvDegerlendirmelerim = new DataGridView();
            btnKapat = new Button();
            btnDegerlendirmeSil = new Button();
            ((System.ComponentModel.ISupportInitialize)pbProfilLogosu).BeginInit();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDegerlendirmelerim).BeginInit();
            SuspendLayout();
            // 
            // pbProfilLogosu
            // 
            pbProfilLogosu.BackColor = Color.LavenderBlush;
            pbProfilLogosu.Image = (Image)resources.GetObject("pbProfilLogosu.Image");
            pbProfilLogosu.Location = new Point(-96, -20);
            pbProfilLogosu.Name = "pbProfilLogosu";
            pbProfilLogosu.Size = new Size(292, 286);
            pbProfilLogosu.TabIndex = 0;
            pbProfilLogosu.TabStop = false;
            // 
            // lblKullaniciAdi
            // 
            lblKullaniciAdi.AutoSize = true;
            lblKullaniciAdi.Location = new Point(173, 112);
            lblKullaniciAdi.Name = "lblKullaniciAdi";
            lblKullaniciAdi.Size = new Size(78, 32);
            lblKullaniciAdi.TabIndex = 1;
            lblKullaniciAdi.Text = "label1";
            // 
            // lblRol
            // 
            lblRol.AutoSize = true;
            lblRol.Location = new Point(173, 168);
            lblRol.Name = "lblRol";
            lblRol.Size = new Size(78, 32);
            lblRol.TabIndex = 3;
            lblRol.Text = "label2";
            // 
            // lblDegerlendirmeSayisi
            // 
            lblDegerlendirmeSayisi.AutoSize = true;
            lblDegerlendirmeSayisi.Font = new Font("Rockwell", 12F, FontStyle.Bold);
            lblDegerlendirmeSayisi.Location = new Point(3, 79);
            lblDegerlendirmeSayisi.Name = "lblDegerlendirmeSayisi";
            lblDegerlendirmeSayisi.Size = new Size(392, 39);
            lblDegerlendirmeSayisi.TabIndex = 5;
            lblDegerlendirmeSayisi.Text = "lblDegerlendirmeSayisi";
            // 
            // panel1
            // 
            panel1.BackColor = Color.Lavender;
            panel1.Controls.Add(label2);
            panel1.Controls.Add(lblListeSayisi);
            panel1.ForeColor = SystemColors.ControlText;
            panel1.Location = new Point(828, 56);
            panel1.Name = "panel1";
            panel1.Size = new Size(303, 144);
            panel1.TabIndex = 6;
            // 
            // label2
            // 
            label2.Location = new Point(3, 32);
            label2.Name = "label2";
            label2.Size = new Size(297, 32);
            label2.TabIndex = 6;
            label2.Text = "Listemdeki Etkinlik Sayısı";
            // 
            // lblListeSayisi
            // 
            lblListeSayisi.Font = new Font("Rockwell", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblListeSayisi.Location = new Point(27, 76);
            lblListeSayisi.Name = "lblListeSayisi";
            lblListeSayisi.Size = new Size(234, 42);
            lblListeSayisi.TabIndex = 6;
            lblListeSayisi.Text = "lblListeSayisi";
            // 
            // panel2
            // 
            panel2.BackColor = Color.Lavender;
            panel2.Controls.Add(label1);
            panel2.Controls.Add(lblDegerlendirmeSayisi);
            panel2.Location = new Point(1170, 56);
            panel2.Name = "panel2";
            panel2.Size = new Size(403, 144);
            panel2.TabIndex = 7;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(3, 32);
            label1.Name = "label1";
            label1.Size = new Size(350, 32);
            label1.TabIndex = 6;
            label1.Text = "Değerlendirdiğim Etkinlik Sayısı";
            // 
            // dgvDegerlendirmelerim
            // 
            dgvDegerlendirmelerim.BackgroundColor = Color.LavenderBlush;
            dgvDegerlendirmelerim.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDegerlendirmelerim.Location = new Point(58, 326);
            dgvDegerlendirmelerim.Name = "dgvDegerlendirmelerim";
            dgvDegerlendirmelerim.RowHeadersWidth = 82;
            dgvDegerlendirmelerim.Size = new Size(1515, 525);
            dgvDegerlendirmelerim.TabIndex = 8;
            // 
            // btnKapat
            // 
            btnKapat.Location = new Point(58, 887);
            btnKapat.Name = "btnKapat";
            btnKapat.Size = new Size(150, 46);
            btnKapat.TabIndex = 9;
            btnKapat.Text = "Kapat";
            btnKapat.UseVisualStyleBackColor = true;
            btnKapat.Click += btnKapat_Click;
            // 
            // btnDegerlendirmeSil
            // 
            btnDegerlendirmeSil.Location = new Point(485, 887);
            btnDegerlendirmeSil.Name = "btnDegerlendirmeSil";
            btnDegerlendirmeSil.Size = new Size(271, 46);
            btnDegerlendirmeSil.TabIndex = 10;
            btnDegerlendirmeSil.Text = "Değerlendirmemi Sil";
            btnDegerlendirmeSil.UseVisualStyleBackColor = true;
            btnDegerlendirmeSil.Click += btnDegerlendirmeSil_Click;
            // 
            // ProfilimForm
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.LavenderBlush;
            ClientSize = new Size(1585, 965);
            Controls.Add(btnDegerlendirmeSil);
            Controls.Add(btnKapat);
            Controls.Add(dgvDegerlendirmelerim);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Controls.Add(lblRol);
            Controls.Add(lblKullaniciAdi);
            Controls.Add(pbProfilLogosu);
            Name = "ProfilimForm";
            Text = "ProfilimForm";
            ((System.ComponentModel.ISupportInitialize)pbProfilLogosu).EndInit();
            panel1.ResumeLayout(false);
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDegerlendirmelerim).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pbProfilLogosu;
        private Label lblKullaniciAdi;
        private Label lblRol;
        private Label lblListeSayisi;
        private Label lblDegerlendirmeSayisi;
        private Panel panel1;
        private Panel panel2;
        private DataGridView dgvDegerlendirmelerim;
        private Button btnKapat;
        private Label label2;
        private Label label1;
        private Button btnDegerlendirmeSil;
    }
}