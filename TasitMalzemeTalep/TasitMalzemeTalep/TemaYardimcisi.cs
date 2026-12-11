using System;
using System.Drawing;
using System.Windows.Forms;

namespace TasitMalzemeTalep
{
    public static class TemaYardimcisi
    {
        // Kurumsal Lacivert - Mavi - Beyaz Renk Paleti
        public static Color DisArkaPlan = Color.FromArgb(241, 245, 249);
        public static Color KartBeyaz = Color.White;
        public static Color KoyuLacivert = Color.FromArgb(15, 23, 42);
        public static Color OrtaLacivert = Color.FromArgb(30, 41, 59);
        public static Color TmtysMavi = Color.FromArgb(2, 132, 199);
        public static Color AcikMavi = Color.FromArgb(224, 242, 254);
        public static Color KoyuYazi = Color.FromArgb(30, 41, 59);
        public static Color GriYazi = Color.FromArgb(100, 116, 139);
        public static Color SinirCizgisi = Color.FromArgb(226, 232, 240);

        // Görev Bazlı Buton ve Durum Renkleri
        public static Color YesilOnay = Color.FromArgb(22, 163, 74);
        public static Color TuruncuBekleyen = Color.FromArgb(217, 119, 6);
        public static Color KirmiziRed = Color.FromArgb(220, 38, 38);
        public static Color MorKismi = Color.FromArgb(124, 58, 237);

        // Standart Yazı Tipleri
        public static Font FontBaslik = new Font("Segoe UI", 13F, FontStyle.Bold);
        public static Font FontAltBaslik = new Font("Segoe UI", 10F, FontStyle.Bold);
        public static Font FontNormal = new Font("Segoe UI", 9.5F, FontStyle.Regular);
        public static Font FontKucuk = new Font("Segoe UI", 8.5F, FontStyle.Regular);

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
            lblLogo.Size = new Size(kartGenislik, 55);
            lblLogo.Location = new Point(0, 28);
            lblLogo.TextAlign = ContentAlignment.MiddleCenter;

            Label lblAltBaslik = new Label();
            lblAltBaslik.Text = altBaslikMetni;
            lblAltBaslik.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            lblAltBaslik.ForeColor = GriYazi;
            lblAltBaslik.AutoSize = false;
            lblAltBaslik.Size = new Size(kartGenislik, 25);
            lblAltBaslik.Location = new Point(0, 85);
            lblAltBaslik.TextAlign = ContentAlignment.MiddleCenter;

            kartPanel.Controls.Add(lblLogo);
            kartPanel.Controls.Add(lblAltBaslik);

            while (form.Controls.Count > 0)
            {
                Control c = form.Controls[0];
                form.Controls.Remove(c);
                kartPanel.Controls.Add(c);
            }

            form.Controls.Add(kartPanel);
            form.Resize += (s, e) =>
            {
                kartPanel.Location = new Point(
                    Math.Max(0, (form.ClientSize.Width - kartPanel.Width) / 2),
                    Math.Max(0, (form.ClientSize.Height - kartPanel.Height) / 2));
            };
        }

        public static void DataGridViewModernlestir(DataGridView dgv)
        {
            dgv.BackgroundColor = KartBeyaz;
            dgv.BorderStyle = BorderStyle.None;
            dgv.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgv.GridColor = SinirCizgisi;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.MultiSelect = false;
            dgv.ReadOnly = true;
            dgv.AllowUserToAddRows = false;
            dgv.RowHeadersVisible = false;
            dgv.EnableHeadersVisualStyles = false;
            dgv.ColumnHeadersHeight = 36;
            dgv.RowTemplate.Height = 32;

            dgv.ColumnHeadersDefaultCellStyle.BackColor = KoyuLacivert;
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dgv.ColumnHeadersDefaultCellStyle.Padding = new Padding(6, 0, 6, 0);

            dgv.DefaultCellStyle.Font = new Font("Segoe UI", 9F);
            dgv.DefaultCellStyle.ForeColor = KoyuYazi;
            dgv.DefaultCellStyle.SelectionBackColor = AcikMavi;
            dgv.DefaultCellStyle.SelectionForeColor = KoyuLacivert;
            dgv.DefaultCellStyle.Padding = new Padding(6, 0, 6, 0);
            dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252);
        }
    }
}