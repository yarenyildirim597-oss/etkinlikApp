namespace etkinlikApp
{
    partial class DegerlendirmeForm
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
            lblKatildiklarim = new Label();
            lstEtkinlikler = new ListBox();
            lblBos = new Label();
            pnlDegerlendirme = new Panel();
            lblEtkinlikAdi = new Label();
            lblOrtalama = new Label();
            lblPuan = new Label();
            flpYildizlar = new FlowLayoutPanel();
            lblYorum = new Label();
            txtYorum = new TextBox();
            btnKaydet = new Button();
            lblYorumlar = new Label();
            lstYorumlar = new ListBox();
            pnlDegerlendirme.SuspendLayout();
            SuspendLayout();
            //
            // lblKatildiklarim
            //
            lblKatildiklarim.AutoSize = true;
            lblKatildiklarim.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblKatildiklarim.Location = new Point(40, 30);
            lblKatildiklarim.Name = "lblKatildiklarim";
            lblKatildiklarim.Size = new Size(320, 41);
            lblKatildiklarim.TabIndex = 0;
            lblKatildiklarim.Text = "Katıldığım Etkinlikler";
            //
            // lstEtkinlikler
            //
            lstEtkinlikler.BackColor = Color.Lavender;
            lstEtkinlikler.FormattingEnabled = true;
            lstEtkinlikler.Location = new Point(40, 90);
            lstEtkinlikler.Name = "lstEtkinlikler";
            lstEtkinlikler.Size = new Size(520, 740);
            lstEtkinlikler.TabIndex = 1;
            lstEtkinlikler.SelectedIndexChanged += lstEtkinlikler_SelectedIndexChanged;
            //
            // lblBos
            //
            lblBos.BackColor = Color.Lavender;
            lblBos.Location = new Point(60, 110);
            lblBos.Name = "lblBos";
            lblBos.Size = new Size(480, 200);
            lblBos.TabIndex = 2;
            lblBos.Text = "Değerlendirebileceğiniz bir etkinlik yok.\r\n\r\nListenize eklediğiniz etkinliklerin tarihi geçince burada görünür.";
            lblBos.Visible = false;
            //
            // pnlDegerlendirme
            //
            pnlDegerlendirme.Controls.Add(lblEtkinlikAdi);
            pnlDegerlendirme.Controls.Add(lblOrtalama);
            pnlDegerlendirme.Controls.Add(lblPuan);
            pnlDegerlendirme.Controls.Add(flpYildizlar);
            pnlDegerlendirme.Controls.Add(lblYorum);
            pnlDegerlendirme.Controls.Add(txtYorum);
            pnlDegerlendirme.Controls.Add(btnKaydet);
            pnlDegerlendirme.Controls.Add(lblYorumlar);
            pnlDegerlendirme.Controls.Add(lstYorumlar);
            pnlDegerlendirme.Location = new Point(600, 20);
            pnlDegerlendirme.Name = "pnlDegerlendirme";
            pnlDegerlendirme.Size = new Size(880, 830);
            pnlDegerlendirme.TabIndex = 3;
            //
            // lblEtkinlikAdi
            //
            lblEtkinlikAdi.AutoSize = true;
            lblEtkinlikAdi.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblEtkinlikAdi.Location = new Point(20, 10);
            lblEtkinlikAdi.Name = "lblEtkinlikAdi";
            lblEtkinlikAdi.Size = new Size(300, 45);
            lblEtkinlikAdi.TabIndex = 0;
            lblEtkinlikAdi.Text = "Bir etkinlik seçin";
            //
            // lblOrtalama
            //
            lblOrtalama.AutoSize = true;
            lblOrtalama.ForeColor = Color.DimGray;
            lblOrtalama.Location = new Point(20, 65);
            lblOrtalama.Name = "lblOrtalama";
            lblOrtalama.Size = new Size(0, 32);
            lblOrtalama.TabIndex = 1;
            //
            // lblPuan
            //
            lblPuan.AutoSize = true;
            lblPuan.Location = new Point(20, 135);
            lblPuan.Name = "lblPuan";
            lblPuan.Size = new Size(120, 32);
            lblPuan.TabIndex = 2;
            lblPuan.Text = "Puanınız:";
            //
            // flpYildizlar
            //
            flpYildizlar.AutoSize = true;
            flpYildizlar.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            flpYildizlar.WrapContents = false;
            flpYildizlar.Location = new Point(160, 115);
            flpYildizlar.Name = "flpYildizlar";
            flpYildizlar.Size = new Size(420, 75);
            flpYildizlar.TabIndex = 3;
            //
            // lblYorum
            //
            lblYorum.AutoSize = true;
            lblYorum.Location = new Point(20, 205);
            lblYorum.Name = "lblYorum";
            lblYorum.Size = new Size(140, 32);
            lblYorum.TabIndex = 4;
            lblYorum.Text = "Yorumunuz:";
            //
            // txtYorum
            //
            txtYorum.Location = new Point(20, 245);
            txtYorum.MaxLength = 500;
            txtYorum.Multiline = true;
            txtYorum.Name = "txtYorum";
            txtYorum.ScrollBars = ScrollBars.Vertical;
            txtYorum.Size = new Size(840, 160);
            txtYorum.TabIndex = 5;
            //
            // btnKaydet
            //
            btnKaydet.Location = new Point(660, 420);
            btnKaydet.Name = "btnKaydet";
            btnKaydet.Size = new Size(200, 50);
            btnKaydet.TabIndex = 6;
            btnKaydet.Text = "Kaydet";
            btnKaydet.UseVisualStyleBackColor = true;
            btnKaydet.Click += btnKaydet_Click;
            //
            // lblYorumlar
            //
            lblYorumlar.AutoSize = true;
            lblYorumlar.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblYorumlar.Location = new Point(20, 490);
            lblYorumlar.Name = "lblYorumlar";
            lblYorumlar.Size = new Size(420, 37);
            lblYorumlar.TabIndex = 7;
            lblYorumlar.Text = "Bu etkinliğe yapılan yorumlar";
            //
            // lstYorumlar
            //
            lstYorumlar.BackColor = Color.Lavender;
            lstYorumlar.FormattingEnabled = true;
            lstYorumlar.HorizontalScrollbar = true;
            lstYorumlar.Location = new Point(20, 535);
            lstYorumlar.Name = "lstYorumlar";
            lstYorumlar.Size = new Size(840, 292);
            lstYorumlar.TabIndex = 8;
            //
            // DegerlendirmeForm
            //
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.LavenderBlush;
            ClientSize = new Size(1500, 880);
            Controls.Add(lblBos);
            Controls.Add(lblKatildiklarim);
            Controls.Add(lstEtkinlikler);
            Controls.Add(pnlDegerlendirme);
            Margin = new Padding(5);
            Name = "DegerlendirmeForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Değerlendirmelerim";
            Load += DegerlendirmeForm_Load;
            pnlDegerlendirme.ResumeLayout(false);
            pnlDegerlendirme.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblKatildiklarim;
        private ListBox lstEtkinlikler;
        private Label lblBos;
        private Panel pnlDegerlendirme;
        private Label lblEtkinlikAdi;
        private Label lblOrtalama;
        private Label lblPuan;
        private FlowLayoutPanel flpYildizlar;
        private Label lblYorum;
        private TextBox txtYorum;
        private Button btnKaydet;
        private Label lblYorumlar;
        private ListBox lstYorumlar;
    }
}
