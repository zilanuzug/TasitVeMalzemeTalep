using System;
using System.Drawing;
using System.Windows.Forms;

namespace TasitMalzemeTalep
{
    public static class TemaYardimcisi
    {
        public static Color DisArkaPlan = Color.FromArgb(241, 245, 249);
        public static Color KartBeyaz = Color.White;
        public static Color KoyuLacivert = Color.FromArgb(15, 23, 42);
        public static Color TmtysMavi = Color.FromArgb(2, 132, 199);
        public static Color KoyuYazi = Color.FromArgb(30, 41, 59);

        // Form1 (Giriş Ekranı) için
        public static void KartTasarimiUygula(Form form, string altBaslikMetni, int kartGenislik = 420, int kartYukseklik = 400)
        {
            form.BackColor = DisArkaPlan;
            form.WindowState = FormWindowState.Maximized;

            Panel kartPanel = new Panel();
            kartPanel.Size = new Size(kartGenislik, kartYukseklik);
            kartPanel.BackColor = KartBeyaz;

            Label lblLogo = new Label();
            lblLogo.Text = "TMTYS";
            lblLogo.Font = new Font("Segoe UI", 28F, FontStyle.Bold);
            lblLogo.ForeColor = TmtysMavi;
            lblLogo.AutoSize = false;
            lblLogo.Size = new Size(kartGenislik, 48);
            lblLogo.Location = new Point(0, 22);
            lblLogo.TextAlign = ContentAlignment.MiddleCenter;

            Label lblAltBaslik = new Label();
            lblAltBaslik.Text = altBaslikMetni;
            lblAltBaslik.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblAltBaslik.ForeColor = KoyuYazi;
            lblAltBaslik.AutoSize = false;
            lblAltBaslik.Size = new Size(kartGenislik, 28);
            lblAltBaslik.Location = new Point(0, 72);
            lblAltBaslik.TextAlign = ContentAlignment.MiddleCenter;

            kartPanel.Controls.Add(lblLogo);
            kartPanel.Controls.Add(lblAltBaslik);

            KontrolleriStillendirVeTasi(form, kartPanel);

            void KartiOrtala()
            {
                kartPanel.Location = new Point(
                    Math.Max(10, (form.ClientSize.Width - kartPanel.Width) / 2),
                    Math.Max(10, (form.ClientSize.Height - kartPanel.Height) / 2)
                );
            }

            form.Resize += (s, e) => KartiOrtala();
            form.Load += (s, e) => KartiOrtala();
            form.Controls.Add(kartPanel);
            KartiOrtala();
        }

        // Dashboard iç sayfaları (Form3, Form4) için TAM SAYFA YAYILAN tasarım
        public static void IcSayfaTasarimiUygula(Form form, string baslik, int kartGenislik = 0, int kartYukseklik = 0)
        {
            form.BackColor = DisArkaPlan;
            form.FormBorderStyle = FormBorderStyle.None;
            form.Padding = new Padding(25); // Kenarlardan şık 25px çerçeve boşluğu

            Panel kartPanel = new Panel();
            kartPanel.Dock = DockStyle.Fill; // Tüm sağ alanı tam kapla!
            kartPanel.BackColor = KartBeyaz;

            // Üst Koyu Lacivert Banner Şeridi
            Panel ustBanner = new Panel();
            ustBanner.Dock = DockStyle.Top;
            ustBanner.Height = 64;
            ustBanner.BackColor = KoyuLacivert;

            Label lblBaslik = new Label();
            lblBaslik.Text = baslik;
            lblBaslik.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblBaslik.ForeColor = Color.White;
            lblBaslik.AutoSize = false;
            lblBaslik.Dock = DockStyle.Fill;
            lblBaslik.Padding = new Padding(25, 0, 0, 0);
            lblBaslik.TextAlign = ContentAlignment.MiddleLeft;
            ustBanner.Controls.Add(lblBaslik);

            KontrolleriStillendirVeTasi(form, kartPanel);
            kartPanel.Controls.Add(ustBanner);
            form.Controls.Add(kartPanel);
        }

        private static void KontrolleriStillendirVeTasi(Form form, Panel hedefPanel)
        {
            Control[] mevcutKontroller = new Control[form.Controls.Count];
            form.Controls.CopyTo(mevcutKontroller, 0);

            foreach (Control c in mevcutKontroller)
            {
                if (c == hedefPanel) continue;
                form.Controls.Remove(c);
                hedefPanel.Controls.Add(c);

                if (c is Button btn)
                {
                    btn.FlatStyle = FlatStyle.Flat;
                    btn.FlatAppearance.BorderSize = 0;
                    if (btn.BackColor != Color.FromArgb(108, 117, 125))
                        btn.BackColor = TmtysMavi;
                    btn.ForeColor = Color.White;
                    btn.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
                    btn.Cursor = Cursors.Hand;
                }
                else if (c is Label lbl)
                {
                    lbl.ForeColor = KoyuYazi;
                    lbl.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
                }
                else if (c is TextBox txt)
                {
                    txt.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular);
                    txt.BorderStyle = BorderStyle.FixedSingle;
                }
                else if (c is ComboBox cmb)
                {
                    cmb.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular);
                }
                else if (c is DateTimePicker dtp)
                {
                    dtp.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular);
                }
                else if (c is LinkLabel lnk)
                {
                    lnk.LinkColor = TmtysMavi;
                    lnk.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
                }
            }
        }
    }
}