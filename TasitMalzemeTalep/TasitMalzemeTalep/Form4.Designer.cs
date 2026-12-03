namespace TasitMalzemeTalep
{
    partial class Form4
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
            txtGidilecekYer = new TextBox();
            label2 = new Label();
            txtGidisAmaci = new TextBox();
            label3 = new Label();
            txtYolcuSayisi = new TextBox();
            btnTasitTalepOlustur = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(24, 13);
            label1.Name = "label1";
            label1.Size = new Size(174, 20);
            label1.TabIndex = 0;
            label1.Text = "Gidilecek Yer / Güzergah:";
            // 
            // txtGidilecekYer
            // 
            txtGidilecekYer.Location = new Point(235, 14);
            txtGidilecekYer.Name = "txtGidilecekYer";
            txtGidilecekYer.Size = new Size(125, 27);
            txtGidilecekYer.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(35, 59);
            label2.Name = "label2";
            label2.Size = new Size(91, 20);
            label2.TabIndex = 2;
            label2.Text = "Gidiş Amacı:";
            // 
            // txtGidisAmaci
            // 
            txtGidisAmaci.Location = new Point(235, 59);
            txtGidisAmaci.Multiline = true;
            txtGidisAmaci.Name = "txtGidisAmaci";
            txtGidisAmaci.Size = new Size(125, 34);
            txtGidisAmaci.TabIndex = 3;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(35, 119);
            label3.Name = "label3";
            label3.Size = new Size(88, 20);
            label3.TabIndex = 4;
            label3.Text = "Yolcu Sayısı:";
            // 
            // txtYolcuSayisi
            // 
            txtYolcuSayisi.Location = new Point(235, 112);
            txtYolcuSayisi.Name = "txtYolcuSayisi";
            txtYolcuSayisi.Size = new Size(125, 27);
            txtYolcuSayisi.TabIndex = 5;
            // 
            // btnTasitTalepOlustur
            // 
            btnTasitTalepOlustur.Location = new Point(58, 190);
            btnTasitTalepOlustur.Name = "btnTasitTalepOlustur";
            btnTasitTalepOlustur.Size = new Size(269, 29);
            btnTasitTalepOlustur.TabIndex = 6;
            btnTasitTalepOlustur.Text = "Taşıt Talebi Gönder";
            btnTasitTalepOlustur.UseVisualStyleBackColor = true;
            // 
            // Form4
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnTasitTalepOlustur);
            Controls.Add(txtYolcuSayisi);
            Controls.Add(label3);
            Controls.Add(txtGidisAmaci);
            Controls.Add(label2);
            Controls.Add(txtGidilecekYer);
            Controls.Add(label1);
            Name = "Form4";
            Text = "Form4";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtGidilecekYer;
        private Label label2;
        private TextBox txtGidisAmaci;
        private Label label3;
        private TextBox txtYolcuSayisi;
        private Button btnTasitTalepOlustur;
    }
}