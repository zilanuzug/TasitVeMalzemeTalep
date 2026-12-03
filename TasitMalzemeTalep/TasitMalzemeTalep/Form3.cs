using System;
using System.Data.SQLite;
using System.Drawing;
using System.Windows.Forms;

namespace TasitMalzemeTalep
{
    public partial class Form3 : Form
    {
        private string baglantiCumlesi = "Data Source=TalepSistemi.db;Version=3;";
        private TextBox txtTalepNo, txtTalepTarihi, txtPersonelBilgi, txtBirimBilgi;
        private ComboBox cmbMalzemeSec, cmbOlcuBirimi;
        private Label lblStokDurumu;
        private int seciliMalzemeStok = -1;

        public Form3()
        {
            InitializeComponent();

            foreach (Control c in this.Controls)
                if (c is Label) c.Visible = false;

            txtMalzemeAdi.Visible = false;
            btnTalepOlustur.Visible = false;

            TableLayoutPanel grid = new TableLayoutPanel();
            grid.Dock = DockStyle.Fill;
            grid.Padding = new Padding(35, 85, 35, 25);
            grid.ColumnCount = 2;
            grid.RowCount = 5;
            grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            grid.RowStyles.Add(new RowStyle(SizeType.Absolute, 72F));
            grid.RowStyles.Add(new RowStyle(SizeType.Absolute, 72F));
            grid.RowStyles.Add(new RowStyle(SizeType.Absolute, 78F));
            grid.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            grid.RowStyles.Add(new RowStyle(SizeType.Absolute, 58F));

            // SATIR 1: Talep No & Talep Tarihi
            txtTalepNo = new TextBox() { Text = "Otomatik Oluşturulur", ReadOnly = true, BackColor = Color.FromArgb(241, 245, 249), Dock = DockStyle.Fill };
            grid.Controls.Add(AlanKapsayici("Talep No:", txtTalepNo, new Padding(0, 0, 15, 0)), 0, 0);

            txtTalepTarihi = new TextBox() { Text = DateTime.Now.ToString("yyyy-MM-dd"), ReadOnly = true, BackColor = Color.FromArgb(241, 245, 249), Dock = DockStyle.Fill };
            grid.Controls.Add(AlanKapsayici("Talep Tarihi:", txtTalepTarihi, new Padding(15, 0, 0, 0)), 1, 0);

            // SATIR 2: Oturum Açan Personel & Birimi
            string aktifAd = string.IsNullOrEmpty(VeritabaniYardimcisi.AktifAdSoyad) ? "Zilan Uzuğ" : VeritabaniYardimcisi.AktifAdSoyad;
            string aktifBirim = string.IsNullOrEmpty(VeritabaniYardimcisi.AktifBirim) ? "Bilgi İşlem Şube Md." : VeritabaniYardimcisi.AktifBirim;

            txtPersonelBilgi = new TextBox() { Text = aktifAd, ReadOnly = true, BackColor = Color.FromArgb(241, 245, 249), Dock = DockStyle.Fill };
            grid.Controls.Add(AlanKapsayici("Talep Eden Personel:", txtPersonelBilgi, new Padding(0, 0, 15, 0)), 0, 1);

            txtBirimBilgi = new TextBox() { Text = aktifBirim, ReadOnly = true, BackColor = Color.FromArgb(241, 245, 249), Dock = DockStyle.Fill };
            grid.Controls.Add(AlanKapsayici("Birimi:", txtBirimBilgi, new Padding(15, 0, 0, 0)), 1, 1);

            // SATIR 3: Malzeme Adı + Canlı Stok Göstergesi | Miktar + Birim
            Panel pnlMalzeme = new Panel() { Dock = DockStyle.Fill, Margin = new Padding(0, 0, 15, 0) };
            Label lblMalzeme = new Label() { Text = "Malzeme Adı:", Dock = DockStyle.Top, Height = 24, Font = new Font("Segoe UI", 10F, FontStyle.Bold), ForeColor = Color.FromArgb(30, 41, 59) };
            lblStokDurumu = new Label() { Text = "Stok bilgisi için malzeme seçiniz", Dock = DockStyle.Bottom, Height = 20, Font = new Font("Segoe UI", 9F, FontStyle.Bold), ForeColor = Color.FromArgb(100, 116, 139) };

            cmbMalzemeSec = new ComboBox() { DropDownStyle = ComboBoxStyle.DropDown, Dock = DockStyle.Fill };
            cmbMalzemeSec.SelectedIndexChanged += CmbMalzemeSec_SelectedIndexChanged;

            pnlMalzeme.Controls.Add(cmbMalzemeSec);
            pnlMalzeme.Controls.Add(lblMalzeme);
            pnlMalzeme.Controls.Add(lblStokDurumu);
            cmbMalzemeSec.BringToFront();
            grid.Controls.Add(pnlMalzeme, 0, 2);

            TableLayoutPanel sagAltGrid = new TableLayoutPanel();
            sagAltGrid.Dock = DockStyle.Fill;
            sagAltGrid.Margin = new Padding(15, 0, 0, 0);
            sagAltGrid.ColumnCount = 2;
            sagAltGrid.RowCount = 1;
            sagAltGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            sagAltGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));

            txtMiktar.Dock = DockStyle.Fill;
            txtMiktar.Clear();
            sagAltGrid.Controls.Add(AlanKapsayici("Miktar:", txtMiktar, new Padding(0, 0, 8, 0)), 0, 0);

            cmbOlcuBirimi = new ComboBox() { DropDownStyle = ComboBoxStyle.DropDownList, Dock = DockStyle.Fill };
            cmbOlcuBirimi.Items.AddRange(new string[] { "Adet", "Paket", "Kutu", "Metre", "Litre", "Set" });
            cmbOlcuBirimi.SelectedIndex = -1;
            sagAltGrid.Controls.Add(AlanKapsayici("Ölçü Birimi:", cmbOlcuBirimi, new Padding(8, 0, 0, 0)), 1, 0);

            grid.Controls.Add(sagAltGrid, 1, 2);

            // SATIR 4: Talep Açıklaması
            txtAciklama.Multiline = true;
            txtAciklama.Dock = DockStyle.Fill;
            txtAciklama.Clear();
            Panel pnlAciklama = AlanKapsayici("Talep Açıklaması / Gerekçesi:", txtAciklama, new Padding(0, 5, 0, 10));
            grid.Controls.Add(pnlAciklama, 0, 3);
            grid.SetColumnSpan(pnlAciklama, 2);

            // SATIR 5: Butonlar
            FlowLayoutPanel pnlButonlar = new FlowLayoutPanel();
            pnlButonlar.Dock = DockStyle.Fill;
            pnlButonlar.FlowDirection = FlowDirection.RightToLeft;
            pnlButonlar.Padding = new Padding(0, 8, 0, 0);

            Button btnKaydetYeni = new Button();
            btnKaydetYeni.Size = new Size(210, 44);
            btnKaydetYeni.Text = "Talebi Kaydet";
            btnKaydetYeni.Margin = new Padding(12, 0, 0, 0);
            btnKaydetYeni.Click += btnTalepOlustur_Click;

            Button btnTemizle = new Button();
            btnTemizle.Text = "Temizle";
            btnTemizle.Size = new Size(140, 44);
            btnTemizle.Click += (s, e) => FormuSifirla();

            pnlButonlar.Controls.Add(btnKaydetYeni);
            pnlButonlar.Controls.Add(btnTemizle);

            grid.Controls.Add(pnlButonlar, 0, 4);
            grid.SetColumnSpan(pnlButonlar, 2);

            this.Controls.Add(grid);

            this.Text = "Malzeme Talep Formu - TMTYS";
            TemaYardimcisi.IcSayfaTasarimiUygula(this, "MALZEME TALEP FORMU — Kurum İçi Malzeme Talep Sistemi");
            StilleriAltKontrollereUygula(grid);
            btnTemizle.BackColor = Color.FromArgb(108, 117, 125);

            StokluMalzemeleriYukle();
        }

        private void StokluMalzemeleriYukle()
        {
            cmbMalzemeSec.Items.Clear();
            using (var baglanti = new SQLiteConnection(baglantiCumlesi))
            {
                try
                {
                    baglanti.Open();
                    using (var cmd = new SQLiteCommand("SELECT MalzemeAdi FROM Malzemeler ORDER BY MalzemeAdi ASC", baglanti))
                    using (var rdr = cmd.ExecuteReader())
                    {
                        while (rdr.Read())
                            cmbMalzemeSec.Items.Add(rdr["MalzemeAdi"].ToString());
                    }
                }
                catch { }
            }
        }

        private void CmbMalzemeSec_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbMalzemeSec.SelectedIndex == -1) return;

            using (var baglanti = new SQLiteConnection(baglantiCumlesi))
            {
                try
                {
                    baglanti.Open();
                    using (var cmd = new SQLiteCommand("SELECT StokMiktari, Birim FROM Malzemeler WHERE MalzemeAdi = @ad", baglanti))
                    {
                        cmd.Parameters.AddWithValue("@ad", cmbMalzemeSec.Text);
                        using (var rdr = cmd.ExecuteReader())
                        {
                            if (rdr.Read())
                            {
                                seciliMalzemeStok = Convert.ToInt32(rdr["StokMiktari"]);
                                string birim = rdr["Birim"].ToString();
                                lblStokDurumu.Text = $"📦 Depo Mevcut Stok: {seciliMalzemeStok} {birim}";
                                lblStokDurumu.ForeColor = seciliMalzemeStok > 5 ? Color.FromArgb(22, 163, 74) : Color.FromArgb(220, 38, 38);

                                int idx = cmbOlcuBirimi.FindStringExact(birim);
                                if (idx != -1) cmbOlcuBirimi.SelectedIndex = idx;
                            }
                        }
                    }
                }
                catch { }
            }
        }

        private Panel AlanKapsayici(string etiketMetni, Control kontrol, Padding kenarBosluk)
        {
            Panel p = new Panel() { Dock = DockStyle.Fill, Margin = kenarBosluk };
            Label lbl = new Label() { Text = etiketMetni, Dock = DockStyle.Top, Height = 24, Font = new Font("Segoe UI", 10F, FontStyle.Bold), ForeColor = Color.FromArgb(30, 41, 59) };
            p.Controls.Add(kontrol);
            p.Controls.Add(lbl);
            kontrol.BringToFront();
            return p;
        }

        private void StilleriAltKontrollereUygula(Control anaKontrol)
        {
            foreach (Control c in anaKontrol.Controls)
            {
                if (c is Button btn)
                {
                    btn.FlatStyle = FlatStyle.Flat;
                    btn.FlatAppearance.BorderSize = 0;
                    btn.BackColor = TemaYardimcisi.TmtysMavi;
                    btn.ForeColor = Color.White;
                    btn.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
                    btn.Cursor = Cursors.Hand;
                }
                else if (c is TextBox txt)
                {
                    txt.Font = new Font("Segoe UI", 10.5F);
                    txt.BorderStyle = BorderStyle.FixedSingle;
                }
                else if (c is ComboBox cmb)
                {
                    cmb.Font = new Font("Segoe UI", 10.5F);
                }
                if (c.HasChildren) StilleriAltKontrollereUygula(c);
            }
        }

        private void FormuSifirla()
        {
            cmbMalzemeSec.SelectedIndex = -1;
            cmbMalzemeSec.Text = "";
            txtMiktar.Clear();
            cmbOlcuBirimi.SelectedIndex = -1;
            txtAciklama.Clear();
            seciliMalzemeStok = -1;
            lblStokDurumu.Text = "Stok bilgisi için malzeme seçiniz";
            lblStokDurumu.ForeColor = Color.FromArgb(100, 116, 139);
        }

        private void btnTalepOlustur_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(cmbMalzemeSec.Text) || string.IsNullOrWhiteSpace(txtMiktar.Text) || cmbOlcuBirimi.SelectedIndex == -1)
            {
                MessageBox.Show("Lütfen malzeme adı, miktar ve ölçü birimi alanlarını eksiksiz doldurunuz!", "Eksik Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(txtMiktar.Text.Trim(), out int istenenMiktar) || istenenMiktar <= 0)
            {
                MessageBox.Show("Miktar alanına 0'dan büyük geçerli bir sayı giriniz!", "Hatalı Giriş", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (seciliMalzemeStok != -1 && istenenMiktar > seciliMalzemeStok)
            {
                MessageBox.Show($"Depoda yeterli stok bulunmamaktadır! (Mevcut Stok: {seciliMalzemeStok})", "Yetersiz Stok", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string aktifKisi = string.IsNullOrEmpty(VeritabaniYardimcisi.AktifKullaniciAdi) ? "zilan" : VeritabaniYardimcisi.AktifKullaniciAdi;
            string miktarTam = $"{istenenMiktar} {cmbOlcuBirimi.SelectedItem}";

            using (var baglanti = new SQLiteConnection(baglantiCumlesi))
            {
                try
                {
                    baglanti.Open();
                    string sql = @"INSERT INTO MalzemeTalepleri 
                        (KullaniciAdi, PersonelAdi, Birim, MalzemeAdi, Miktar, Aciklama, Durum, YoneticiNotu, Tarih) 
                        VALUES (@kadi, @personel, @birim, @malzeme, @miktar, @aciklama, 'Beklemede', '', @tarih)";

                    using (var komut = new SQLiteCommand(sql, baglanti))
                    {
                        komut.Parameters.AddWithValue("@kadi", aktifKisi);
                        komut.Parameters.AddWithValue("@personel", txtPersonelBilgi.Text);
                        komut.Parameters.AddWithValue("@birim", txtBirimBilgi.Text);
                        komut.Parameters.AddWithValue("@malzeme", cmbMalzemeSec.Text.Trim());
                        komut.Parameters.AddWithValue("@miktar", miktarTam);
                        komut.Parameters.AddWithValue("@aciklama", txtAciklama.Text.Trim());
                        komut.Parameters.AddWithValue("@tarih", txtTalepTarihi.Text);

                        komut.ExecuteNonQuery();
                        VeritabaniYardimcisi.LogKaydet($"Malzeme talebi oluşturuldu: {cmbMalzemeSec.Text} ({miktarTam})");
                        MessageBox.Show("Malzeme talebiniz başarıyla oluşturuldu ve onay sürecine iletildi!", "Talep Gönderildi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        FormuSifirla();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Kayıt hatası: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}