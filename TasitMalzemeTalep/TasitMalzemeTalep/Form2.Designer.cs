namespace TasitMalzemeTalep
{
    partial class Form2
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
            btnMalzemeTalep = new Button();
            btnTasitTalep = new Button();
            SuspendLayout();
            // 
            // btnMalzemeTalep
            // 
            btnMalzemeTalep.Location = new Point(433, 58);
            btnMalzemeTalep.Name = "btnMalzemeTalep";
            btnMalzemeTalep.Size = new Size(286, 29);
            btnMalzemeTalep.TabIndex = 0;
            btnMalzemeTalep.Text = "Malzeme Talebi Oluştur";
            btnMalzemeTalep.UseVisualStyleBackColor = true;
            btnMalzemeTalep.Click += btnMalzemeTalep_Click;
            // 
            // btnTasitTalep
            // 
            btnTasitTalep.Location = new Point(438, 126);
            btnTasitTalep.Name = "btnTasitTalep";
            btnTasitTalep.Size = new Size(281, 29);
            btnTasitTalep.TabIndex = 1;
            btnTasitTalep.Text = "Taşıt Talebi Oluştur";
            btnTasitTalep.UseVisualStyleBackColor = true;
            btnTasitTalep.Click += btnTasitTalep_Click;
            // 
            // Form2
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnTasitTalep);
            Controls.Add(btnMalzemeTalep);
            Name = "Form2";
            Text = "Form2";
            ResumeLayout(false);
        }

        #endregion

        private Button btnMalzemeTalep;
        private Button btnTasitTalep;
    }
}