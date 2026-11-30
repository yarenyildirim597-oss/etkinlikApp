
namespace etkinlikApp
{
    partial class KullanicilarForm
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
            dgvKullanicilarForm = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvKullanicilarForm).BeginInit();
            SuspendLayout();
            // 
            // dgvKullanicilarForm
            // 
            dgvKullanicilarForm.AllowUserToAddRows = false;
            dgvKullanicilarForm.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvKullanicilarForm.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvKullanicilarForm.BackgroundColor = Color.LavenderBlush;
            dgvKullanicilarForm.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvKullanicilarForm.GridColor = Color.LavenderBlush;
            dgvKullanicilarForm.Location = new Point(0, 0);
            dgvKullanicilarForm.Name = "dgvKullanicilarForm";
            dgvKullanicilarForm.ReadOnly = true;
            dgvKullanicilarForm.RowHeadersWidth = 82;
            dgvKullanicilarForm.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvKullanicilarForm.Size = new Size(1120, 677);
            dgvKullanicilarForm.TabIndex = 0;
            // 
            // KullanicilarForm
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.LavenderBlush;
            ClientSize = new Size(1120, 677);
            Controls.Add(dgvKullanicilarForm);
            Name = "KullanicilarForm";
            Text = "Kullanicilar";
            Load += KullanicilarForm_Load;
            ((System.ComponentModel.ISupportInitialize)dgvKullanicilarForm).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dgvKullanicilarForm;
    }
}