namespace etkinlikApp
{
    partial class EtkinlikListesiForm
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
            btnEtkinlikDuzenle = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvEtkinlikler).BeginInit();
            SuspendLayout();
            // 
            // dgvEtkinlikler
            // 
            dgvEtkinlikler.AllowUserToAddRows = false;
            dgvEtkinlikler.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvEtkinlikler.BackgroundColor = Color.LavenderBlush;
            dgvEtkinlikler.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvEtkinlikler.Location = new Point(6, 12);
            dgvEtkinlikler.Name = "dgvEtkinlikler";
            dgvEtkinlikler.ReadOnly = true;
            dgvEtkinlikler.RowHeadersWidth = 82;
            dgvEtkinlikler.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvEtkinlikler.Size = new Size(1389, 831);
            dgvEtkinlikler.TabIndex = 0;
            // 
            // btnEtkinlikDuzenle
            // 
            btnEtkinlikDuzenle.Location = new Point(12, 849);
            btnEtkinlikDuzenle.Name = "btnEtkinlikDuzenle";
            btnEtkinlikDuzenle.Size = new Size(288, 46);
            btnEtkinlikDuzenle.TabIndex = 1;
            btnEtkinlikDuzenle.Text = "Etkinlik Düzenle";
            btnEtkinlikDuzenle.UseVisualStyleBackColor = true;
            btnEtkinlikDuzenle.Click += btnEtkinlikDuzenle_Click;
            // 
            // EtkinlikListesiForm
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.LavenderBlush;
            ClientSize = new Size(1407, 907);
            Controls.Add(btnEtkinlikDuzenle);
            Controls.Add(dgvEtkinlikler);
            Name = "EtkinlikListesiForm";
            Text = "EtkinliğiDüzenle";
            Load += EtkinlikListesiForm_Load;
            ((System.ComponentModel.ISupportInitialize)dgvEtkinlikler).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dgvEtkinlikler;
        private Button btnEtkinlikDuzenle;
    }
}