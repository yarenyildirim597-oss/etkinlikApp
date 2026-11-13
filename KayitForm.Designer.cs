namespace etkinlikApp
{
    partial class KayitForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(KayitForm));
            txtKullaniciAdi = new TextBox();
            txtSifre = new TextBox();
            txtSifreTekrar = new TextBox();
            lblKullaniciAdı = new Label();
            lblSifre = new Label();
            lblSifreTekrar = new Label();
            btnKayıt = new Button();
            lblHata = new Label();
            pbLogo = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)pbLogo).BeginInit();
            SuspendLayout();
            // 
            // txtKullaniciAdi
            // 
            txtKullaniciAdi.Location = new Point(961, 328);
            txtKullaniciAdi.Name = "txtKullaniciAdi";
            txtKullaniciAdi.Size = new Size(588, 39);
            txtKullaniciAdi.TabIndex = 0;
            // 
            // txtSifre
            // 
            txtSifre.Location = new Point(961, 599);
            txtSifre.Name = "txtSifre";
            txtSifre.Size = new Size(590, 39);
            txtSifre.TabIndex = 1;
            txtSifre.TextChanged += txtSifre_TextChanged;
            // 
            // txtSifreTekrar
            // 
            txtSifreTekrar.Location = new Point(961, 467);
            txtSifreTekrar.Name = "txtSifreTekrar";
            txtSifreTekrar.Size = new Size(588, 39);
            txtSifreTekrar.TabIndex = 2;
            txtSifreTekrar.TextChanged += txtSifreTekrar_TextChanged;
            // 
            // lblKullaniciAdı
            // 
            lblKullaniciAdı.AutoSize = true;
            lblKullaniciAdı.Font = new Font("Vladimir Script", 19.875F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblKullaniciAdı.ForeColor = Color.Indigo;
            lblKullaniciAdı.Location = new Point(961, 251);
            lblKullaniciAdı.Name = "lblKullaniciAdı";
            lblKullaniciAdı.Size = new Size(299, 65);
            lblKullaniciAdı.TabIndex = 3;
            lblKullaniciAdı.Text = "Kullanıcı Adı";
            // 
            // lblSifre
            // 
            lblSifre.AutoSize = true;
            lblSifre.Font = new Font("Vladimir Script", 19.875F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSifre.ForeColor = Color.Indigo;
            lblSifre.Location = new Point(961, 387);
            lblSifre.Name = "lblSifre";
            lblSifre.Size = new Size(128, 65);
            lblSifre.TabIndex = 4;
            lblSifre.Text = "Sifre";
            // 
            // lblSifreTekrar
            // 
            lblSifreTekrar.AutoSize = true;
            lblSifreTekrar.Font = new Font("Vladimir Script", 19.875F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSifreTekrar.ForeColor = Color.Indigo;
            lblSifreTekrar.Location = new Point(961, 522);
            lblSifreTekrar.Name = "lblSifreTekrar";
            lblSifreTekrar.Size = new Size(284, 65);
            lblSifreTekrar.TabIndex = 5;
            lblSifreTekrar.Text = "Sifre Tekrarı";
            // 
            // btnKayıt
            // 
            btnKayıt.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 162);
            btnKayıt.ForeColor = Color.Indigo;
            btnKayıt.Location = new Point(1170, 704);
            btnKayıt.Name = "btnKayıt";
            btnKayıt.Size = new Size(165, 55);
            btnKayıt.TabIndex = 6;
            btnKayıt.Text = "Kayıt Ol";
            btnKayıt.UseVisualStyleBackColor = true;
            btnKayıt.Click += btnKayıt_Click;
            // 
            // lblHata
            // 
            lblHata.AutoSize = true;
            lblHata.ForeColor = Color.Firebrick;
            lblHata.Location = new Point(1021, 656);
            lblHata.Name = "lblHata";
            lblHata.Size = new Size(112, 32);
            lblHata.TabIndex = 7;
            lblHata.Text = "";
            // 
            // pbLogo
            // 
            pbLogo.BackColor = Color.LavenderBlush;
            pbLogo.Image = (Image)resources.GetObject("pbLogo.Image");
            pbLogo.Location = new Point(788, -333);
            pbLogo.Name = "pbLogo";
            pbLogo.Size = new Size(639, 540);
            pbLogo.TabIndex = 9;
            pbLogo.TabStop = false;
            // 
            // KayitForm
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.LavenderBlush;
            ClientSize = new Size(2754, 957);
            Controls.Add(pbLogo);
            Controls.Add(lblHata);
            Controls.Add(btnKayıt);
            Controls.Add(lblSifreTekrar);
            Controls.Add(lblSifre);
            Controls.Add(lblKullaniciAdı);
            Controls.Add(txtSifreTekrar);
            Controls.Add(txtSifre);
            Controls.Add(txtKullaniciAdi);
            Name = "KayitForm";
            Text = "KayitForm";
            ((System.ComponentModel.ISupportInitialize)pbLogo).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtKullaniciAdi;
        private TextBox txtSifre;
        private TextBox txtSifreTekrar;
        private Label lblKullaniciAdı;
        private Label lblSifre;
        private Label lblSifreTekrar;
        private Button btnKayıt;
        private Label lblHata;
        private PictureBox pbLogo;
    }
}