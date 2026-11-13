namespace etkinlikApp
{
    partial class GirisForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(GirisForm));
            lblKullaniciAdi = new Label();
            lblSifre = new Label();
            txtKullaniciAdi = new TextBox();
            txtSifre = new TextBox();
            btnGiris = new Button();
            btnMisafir = new Button();
            lblHata = new Label();
            btnKayıt = new Button();
            pictureBox1 = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // lblKullaniciAdi
            // 
            lblKullaniciAdi.BackColor = Color.Transparent;
            lblKullaniciAdi.Font = new Font("Vladimir Script", 19.875F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblKullaniciAdi.ForeColor = Color.Indigo;
            lblKullaniciAdi.Location = new Point(961, 251);
            lblKullaniciAdi.Name = "lblKullaniciAdi";
            lblKullaniciAdi.Size = new Size(299, 82);
            lblKullaniciAdi.TabIndex = 0;
            lblKullaniciAdi.Text = "Kullanıcı Adı";
            lblKullaniciAdi.Click += lblKullaniciAdi_Click;
            // 
            // lblSifre
            // 
            lblSifre.Font = new Font("Vladimir Script", 19.875F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSifre.ForeColor = Color.Indigo;
            lblSifre.Location = new Point(961, 387);
            lblSifre.Name = "lblSifre";
            lblSifre.Size = new Size(134, 87);
            lblSifre.TabIndex = 1;
            lblSifre.Text = "Sifre";
            // 
            // txtKullaniciAdi
            // 
            txtKullaniciAdi.ForeColor = Color.Indigo;
            txtKullaniciAdi.Location = new Point(961, 328);
            txtKullaniciAdi.Name = "txtKullaniciAdi";
            txtKullaniciAdi.Size = new Size(588, 39);
            txtKullaniciAdi.TabIndex = 2;
            // 
            // txtSifre
            // 
            txtSifre.ForeColor = Color.Indigo;
            txtSifre.Location = new Point(961, 467);
            txtSifre.Name = "txtSifre";
            txtSifre.Size = new Size(588, 39);
            txtSifre.TabIndex = 3;
            txtSifre.TextChanged += txtSifre_TextChanged;
            // 
            // btnGiris
            // 
            btnGiris.Font = new Font("Segoe UI", 12F);
            btnGiris.ForeColor = Color.Indigo;
            btnGiris.Location = new Point(1164, 648);
            btnGiris.Name = "btnGiris";
            btnGiris.Size = new Size(166, 55);
            btnGiris.TabIndex = 4;
            btnGiris.Text = "Giriş";
            btnGiris.UseVisualStyleBackColor = true;
            btnGiris.Click += btnGiris_Click;
            // 
            // btnMisafir
            // 
            btnMisafir.Font = new Font("Segoe UI", 12F);
            btnMisafir.ForeColor = Color.Indigo;
            btnMisafir.Location = new Point(1164, 724);
            btnMisafir.Name = "btnMisafir";
            btnMisafir.Size = new Size(166, 55);
            btnMisafir.TabIndex = 5;
            btnMisafir.Text = "Misafir Ol";
            btnMisafir.UseVisualStyleBackColor = true;
            btnMisafir.Click += btnMisafir_Click;
            // 
            // lblHata
            // 
            lblHata.AutoSize = true;
            lblHata.ForeColor = Color.Firebrick;
            lblHata.Location = new Point(1088, 522);
            lblHata.Name = "lblHata";
            lblHata.Size = new Size(127, 32);
            lblHata.TabIndex = 6;
            lblHata.Text = "";
            lblHata.Click += lblHata_Click;
            // 
            // btnKayıt
            // 
            btnKayıt.Font = new Font("Segoe UI", 12F);
            btnKayıt.ForeColor = Color.Indigo;
            btnKayıt.Location = new Point(1164, 572);
            btnKayıt.Name = "btnKayıt";
            btnKayıt.Size = new Size(166, 55);
            btnKayıt.TabIndex = 7;
            btnKayıt.Text = "Kayıt Ol";
            btnKayıt.UseVisualStyleBackColor = true;
            btnKayıt.Click += btnKayıt_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.ErrorImage = (Image)resources.GetObject("pictureBox1.ErrorImage");
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(788, -333);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(591, 575);
            pictureBox1.TabIndex = 8;
            pictureBox1.TabStop = false;
            // 
            // GirisForm
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.LavenderBlush;
            ClientSize = new Size(2656, 938);
            Controls.Add(pictureBox1);
            Controls.Add(btnKayıt);
            Controls.Add(lblHata);
            Controls.Add(btnMisafir);
            Controls.Add(btnGiris);
            Controls.Add(txtSifre);
            Controls.Add(txtKullaniciAdi);
            Controls.Add(lblSifre);
            Controls.Add(lblKullaniciAdi);
            Name = "GirisForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Giriş";
            Load += GirisForm_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label lblSifre;
        private TextBox txtKullaniciAdi;
        private TextBox txtSifre;
        private Button btnGiris;
        private Button btnMisafir;
        private Label lblHata;
        public Label lblKullaniciAdi;
        private Button btnKayıt;
        private PictureBox pictureBox1;
    }
}