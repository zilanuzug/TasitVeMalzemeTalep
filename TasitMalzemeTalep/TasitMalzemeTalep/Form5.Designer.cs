namespace TasitMalzemeTalep
{
    partial class Form5
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            btnMalzemeListele = new Button();
            btnTasitListele = new Button();
            dgvTalepler = new DataGridView();
            btnOnayla = new Button();
            btnReddet = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvTalepler).BeginInit();
            SuspendLayout();
            // 
            // btnMalzemeListele
            // 
            btnMalzemeListele.Location = new Point(29, 27);
            btnMalzemeListele.Margin = new Padding(3, 4, 3, 4);
            btnMalzemeListele.Name = "btnMalzemeListele";
            btnMalzemeListele.Size = new Size(251, 53);
            btnMalzemeListele.TabIndex = 0;
            btnMalzemeListele.Text = "📦 Malzeme Taleplerini Getir";
            btnMalzemeListele.UseVisualStyleBackColor = true;
            btnMalzemeListele.Click += btnMalzemeListele_Click;
            // 
            // btnTasitListele
            // 
            btnTasitListele.Location = new Point(303, 27);
            btnTasitListele.Margin = new Padding(3, 4, 3, 4);
            btnTasitListele.Name = "btnTasitListele";
            btnTasitListele.Size = new Size(251, 53);
            btnTasitListele.TabIndex = 1;
            btnTasitListele.Text = "🚗 Taşıt Taleplerini Getir";
            btnTasitListele.UseVisualStyleBackColor = true;
            btnTasitListele.Click += btnTasitListele_Click;
            // 
            // dgvTalepler
            // 
            dgvTalepler.AllowUserToAddRows = false;
            dgvTalepler.AllowUserToDeleteRows = false;
            dgvTalepler.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvTalepler.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvTalepler.Location = new Point(29, 103);
            dgvTalepler.Margin = new Padding(3, 4, 3, 4);
            dgvTalepler.MultiSelect = false;
            dgvTalepler.Name = "dgvTalepler";
            dgvTalepler.ReadOnly = true;
            dgvTalepler.RowHeadersWidth = 51;
            dgvTalepler.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvTalepler.Size = new Size(840, 413);
            dgvTalepler.TabIndex = 2;
            // 
            // btnOnayla
            // 
            btnOnayla.Location = new Point(29, 540);
            btnOnayla.Margin = new Padding(3, 4, 3, 4);
            btnOnayla.Name = "btnOnayla";
            btnOnayla.Size = new Size(251, 60);
            btnOnayla.TabIndex = 3;
            btnOnayla.Text = "✅ Seçili Talebi Onayla";
            btnOnayla.UseVisualStyleBackColor = true;
            btnOnayla.Click += btnOnayla_Click;
            // 
            // btnReddet
            // 
            btnReddet.Location = new Point(303, 540);
            btnReddet.Margin = new Padding(3, 4, 3, 4);
            btnReddet.Name = "btnReddet";
            btnReddet.Size = new Size(251, 60);
            btnReddet.TabIndex = 4;
            btnReddet.Text = "❌ Seçili Talebi Reddet";
            btnReddet.UseVisualStyleBackColor = true;
            btnReddet.Click += btnReddet_Click;
            // 
            // Form5
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(897, 627);
            Controls.Add(btnReddet);
            Controls.Add(btnOnayla);
            Controls.Add(dgvTalepler);
            Controls.Add(btnTasitListele);
            Controls.Add(btnMalzemeListele);
            Margin = new Padding(3, 4, 3, 4);
            Name = "Form5";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Talep Listesi ve Yönetim Ekranı";
            Load += Form5_Load;
            ((System.ComponentModel.ISupportInitialize)dgvTalepler).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Button btnMalzemeListele;
        private System.Windows.Forms.Button btnTasitListele;
        private System.Windows.Forms.DataGridView dgvTalepler;
        private System.Windows.Forms.Button btnOnayla;
        private System.Windows.Forms.Button btnReddet;
    }
}