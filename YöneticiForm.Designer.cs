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
            btnEtkinlikler = new Button();
            btnKullanicilar = new Button();
            lblAdminAyarlari = new Label();
            SuspendLayout();
            // 
            // btnEtkinlikler
            // 
            btnEtkinlikler.Location = new Point(60, 106);
            btnEtkinlikler.Name = "btnEtkinlikler";
            btnEtkinlikler.Size = new Size(150, 46);
            btnEtkinlikler.TabIndex = 3;
            btnEtkinlikler.Text = "Etkinlikler";
            btnEtkinlikler.UseVisualStyleBackColor = true;
            btnEtkinlikler.Click += btnEtkinlikler_Click;
            // 
            // btnKullanicilar
            // 
            btnKullanicilar.Location = new Point(60, 191);
            btnKullanicilar.Name = "btnKullanicilar";
            btnKullanicilar.Size = new Size(150, 46);
            btnKullanicilar.TabIndex = 4;
            btnKullanicilar.Text = "Kullanıcılar";
            btnKullanicilar.UseVisualStyleBackColor = true;
            btnKullanicilar.Click += btnKullanicilar_Click;
            // 
            // lblAdminAyarlari
            // 
            lblAdminAyarlari.AutoSize = true;
            lblAdminAyarlari.Location = new Point(60, 33);
            lblAdminAyarlari.Name = "lblAdminAyarlari";
            lblAdminAyarlari.Size = new Size(265, 32);
            lblAdminAyarlari.TabIndex = 5;
            lblAdminAyarlari.Text = "Düzenleme Seçenekleri";
            // 
            // YöneticiForm
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.LavenderBlush;
            ClientSize = new Size(557, 309);
            Controls.Add(lblAdminAyarlari);
            Controls.Add(btnKullanicilar);
            Controls.Add(btnEtkinlikler);
            Name = "YöneticiForm";
            Text = "YöneticiForm";
            Load += YöneticiForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Button btnEtkinlikler;
        private Button btnKullanicilar;
        private Label lblAdminAyarlari;
    }
}