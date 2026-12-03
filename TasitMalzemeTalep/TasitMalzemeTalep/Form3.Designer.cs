namespace TasitMalzemeTalep
{
    partial class Form3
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
            label1 = new Label();
            txtMalzemeAdi = new TextBox();
            label2 = new Label();
            txtMiktar = new TextBox();
            label3 = new Label();
            txtAciklama = new TextBox();
            btnTalepOlustur = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(21, 22);
            label1.Name = "label1";
            label1.Size = new Size(100, 20);
            label1.TabIndex = 0;
            label1.Text = "Malzeme Adı:";
            // 
            // txtMalzemeAdi
            // 
            txtMalzemeAdi.Location = new Point(137, 22);
            txtMalzemeAdi.Name = "txtMalzemeAdi";
            txtMalzemeAdi.Size = new Size(186, 27);
            txtMalzemeAdi.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(21, 98);
            label2.Name = "label2";
            label2.Size = new Size(100, 20);
            label2.TabIndex = 2;
            label2.Text = "Miktar / Adet:";
            // 
            // txtMiktar
            // 
            txtMiktar.Location = new Point(137, 98);
            txtMiktar.Name = "txtMiktar";
            txtMiktar.Size = new Size(186, 27);
            txtMiktar.TabIndex = 3;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(21, 167);
            label3.Name = "label3";
            label3.Size = new Size(140, 20);
            label3.TabIndex = 4;
            label3.Text = "Açıklama / Gerekçe:";
            // 
            // txtAciklama
            // 
            txtAciklama.Location = new Point(179, 160);
            txtAciklama.Multiline = true;
            txtAciklama.Name = "txtAciklama";
            txtAciklama.Size = new Size(144, 34);
            txtAciklama.TabIndex = 5;
            // 
            // btnTalepOlustur
            // 
            btnTalepOlustur.Location = new Point(44, 247);
            btnTalepOlustur.Name = "btnTalepOlustur";
            btnTalepOlustur.Size = new Size(253, 29);
            btnTalepOlustur.TabIndex = 6;
            btnTalepOlustur.Text = "Talebi Kaydet ve Gönder";
            btnTalepOlustur.UseVisualStyleBackColor = true;
            btnTalepOlustur.Click += btnTalepOlustur_Click;
            // 
            // Form3
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnTalepOlustur);
            Controls.Add(txtAciklama);
            Controls.Add(label3);
            Controls.Add(txtMiktar);
            Controls.Add(label2);
            Controls.Add(txtMalzemeAdi);
            Controls.Add(label1);
            Name = "Form3";
            Text = "Form3";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtMalzemeAdi;
        private Label label2;
        private TextBox txtMiktar;
        private Label label3;
        private TextBox txtAciklama;
        private Button btnTalepOlustur;
    }
}