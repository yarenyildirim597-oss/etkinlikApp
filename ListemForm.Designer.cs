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
            ((System.ComponentModel.ISupportInitialize)dgvListem).BeginInit();
            SuspendLayout();
            // 
            // dgvListem
            // 
            dgvListem.BackgroundColor = Color.Lavender;
            dgvListem.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvListem.Location = new Point(52, 84);
            dgvListem.Margin = new Padding(5);
            dgvListem.Name = "dgvListem";
            dgvListem.RowHeadersWidth = 51;
            dgvListem.Size = new Size(1210, 710);
            dgvListem.TabIndex = 0;
            dgvListem.CellContentClick += dataGridView1_CellContentClick;
            // 
            // ListemForm
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.LavenderBlush;
            ClientSize = new Size(1725, 909);
            Controls.Add(dgvListem);
            Margin = new Padding(5);
            Name = "ListemForm";
            Text = "ListemForm";
            Load += ListemForm_Load;
            ((System.ComponentModel.ISupportInitialize)dgvListem).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dgvListem;
    }
}