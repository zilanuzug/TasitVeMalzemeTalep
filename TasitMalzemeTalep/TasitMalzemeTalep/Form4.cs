using System;
using System.Data.SQLite;
using System.Drawing;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace TasitMalzemeTalep
{
    public partial class Form4 : Form
    {
        private TextBox txtTalepNo, txtTalepTarihi, txtPersonelBilgi, txtBirimBilgi;
        private ComboBox cmbTasitTuru;
        private DateTimePicker dtpKullanimTarihi, dtpBaslangicSaati, dtpBitisSaati;
        private Label lblMusaitAracDurumu;

        public Form4()
        {
            InitializeComponent();

            foreach (Control c in this.Controls)
                if (c is Label) c.Visible = false;

            btnTasitTalepOlustur.Visible = false;

            TableLayoutPanel grid = new TableLayoutPanel();
            grid.Dock = DockStyle.Fill;
            grid.Padding = new Padding(35, 85, 35, 25);
            grid.ColumnCount = 2;
            grid.RowCount = 6;
            grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            grid.RowStyles.Add(new RowStyle(SizeType.Absolute, 68F));
            grid.RowStyles.Add(new RowStyle(SizeType.Absolute, 68F));
            grid.RowStyles.Add(new RowStyle(SizeType.Absolute, 78F));
            grid.RowStyles.Add(new RowStyle(SizeType.Absolute, 68F));
            grid.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            grid.RowStyles.Add(new RowStyle(SizeType.Absolute, 58F));

            // SATIR 1: Talep No & Talep Tarihi
            txtTalepNo = new TextBox() { Text = "Otomatik Oluşturulur", ReadOnly = true, BackColor = Color.FromArgb(241, 245, 249), Dock = DockStyle.Fill };
            grid.Controls.Add(AlanKapsayici("Talep No:", txtTalepNo, new Padding(0, 0, 15, 0)), 0, 0);

            txtTalepTarihi = new TextBox() { Text = DateTime.Now.ToString("yyyy-MM-dd"), ReadOnly = true, BackColor = Color.FromArgb(241, 245, 249), Dock = DockStyle.Fill };
            grid.Controls.Add(AlanKapsayici("Talep Tarihi:", txtTalepTarihi, new Padding(15, 0, 0, 0)), 1, 0);

            // SATIR 2: Personel & Birim
            string aktifAd = string.IsNullOrEmpty(VeritabaniYardimcisi.AktifAdSoyad) ? "Zilan Uzuğ" : VeritabaniYardimcisi.AktifAdSoyad;
            string aktifBirim = string.IsNullOrEmpty(VeritabaniYardimcisi.AktifBirim) ? "Yönetim / Müdürlük" : VeritabaniYardimcisi.AktifBirim;

            txtPersonelBilgi = new TextBox() { Text = aktifAd, ReadOnly = true, BackColor = Color.FromArgb(241, 245, 249), Dock = DockStyle.Fill };
            grid.Controls.Add(AlanKapsayici("Talep Eden Personel:", txtPersonelBilgi, new Padding(0, 0, 15, 0)), 0, 1);

            txtBirimBilgi = new TextBox() { Text = aktifBirim, ReadOnly = true, BackColor = Color.FromArgb(241, 245, 249), Dock = DockStyle.Fill };
            grid.Controls.Add(AlanKapsayici("Birimi:", txtBirimBilgi, new Padding(15, 0, 0, 0)), 1, 1);

            // SATIR 3: Dinamik Taşıt Türü + Canlı Müsaitlik & Tarih/Saat
            Panel pnlTasit = new Panel() { Dock = DockStyle.Fill, Margin = new Padding(0, 0, 15, 0) };
            Label lblTasit = new Label() { Text = "Taşıt Türü:", Dock = DockStyle.Top, Height = 24, Font = new Font("Segoe UI", 9.5F, FontStyle.Bold), ForeColor = Color.FromArgb(30, 41, 59) };
            lblMusaitAracDurumu = new Label() { Text = "Müsaitlik için taşıt türü ve saat seçiniz", Dock = DockStyle.Bottom, Height = 20, Font = new Font("Segoe UI", 9F, FontStyle.Bold), ForeColor = Color.FromArgb(100, 116, 139) };

            cmbTasitTuru = new ComboBox() { DropDownStyle = ComboBoxStyle.DropDownList, Dock = DockStyle.Fill };
            cmbTasitTuru.SelectedIndexChanged += (s, e) => MusaitlikDurumunuGuncelle();

            pnlTasit.Controls.Add(cmbTasitTuru);
            pnlTasit.Controls.Add(lblTasit);
            pnlTasit.Controls.Add(lblMusaitAracDurumu);
            cmbTasitTuru.BringToFront();
            grid.Controls.Add(pnlTasit, 0, 2);

            TableLayoutPanel tarihSaatGrid = new TableLayoutPanel() { Dock = DockStyle.Fill, Margin = new Padding(15, 0, 0, 0), ColumnCount = 3, RowCount = 1 };
            tarihSaatGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 44F));
            tarihSaatGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 28F));
            tarihSaatGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 28F));

            dtpKullanimTarihi = new DateTimePicker() { Format = DateTimePickerFormat.Custom, CustomFormat = "yyyy-MM-dd", MinDate = DateTime.Today, Dock = DockStyle.Fill };
            dtpKullanimTarihi.ValueChanged += (s, e) => MusaitlikDurumunuGuncelle();
            tarihSaatGrid.Controls.Add(AlanKapsayici("Görev Tarihi:", dtpKullanimTarihi, new Padding(0, 0, 6, 0)), 0, 0);

            dtpBaslangicSaati = new DateTimePicker() { Format = DateTimePickerFormat.Custom, CustomFormat = "HH:mm", ShowUpDown = true, Value = DateTime.Now, Dock = DockStyle.Fill };
            dtpBaslangicSaati.ValueChanged += (s, e) => MusaitlikDurumunuGuncelle();
            tarihSaatGrid.Controls.Add(AlanKapsayici("Başlangıç Saati:", dtpBaslangicSaati, new Padding(4, 0, 4, 0)), 1, 0);

            dtpBitisSaati = new DateTimePicker() { Format = DateTimePickerFormat.Custom, CustomFormat = "HH:mm", ShowUpDown = true, Value = DateTime.Now.AddHours(2), Dock = DockStyle.Fill };
            dtpBitisSaati.ValueChanged += (s, e) => MusaitlikDurumunuGuncelle();
            tarihSaatGrid.Controls.Add(AlanKapsayici("Dönüş (Bitiş) Saati:", dtpBitisSaati, new Padding(6, 0, 0, 0)), 2, 0);

            grid.Controls.Add(tarihSaatGrid, 1, 2);

            // SATIR 4: Gidilecek Yer (Sadece yazı/metin, sayı yasak) & Yolcu Sayısı (Sadece rakam)
            txtGidilecekYer.Dock = DockStyle.Fill;
            txtGidilecekYer.Clear();
            txtGidilecekYer.KeyPress += txtGidilecekYer_KeyPress;
            txtGidilecekYer.TextChanged += txtGidilecekYer_TextChanged;
            grid.Controls.Add(AlanKapsayici("Gidilecek Yer / Güzergah:", txtGidilecekYer, new Padding(0, 0, 15, 0)), 0, 3);

            txtYolcuSayisi.Dock = DockStyle.Fill;
            txtYolcuSayisi.Clear();
            txtYolcuSayisi.KeyPress += txtYolcuSayisi_KeyPress;
            txtYolcuSayisi.TextChanged += txtYolcuSayisi_TextChanged;
            grid.Controls.Add(AlanKapsayici("Yolcu Sayısı:", txtYolcuSayisi, new Padding(15, 0, 0, 0)), 1, 3);

            // SATIR 5: Görev Amacı / Açıklama
            txtGidisAmaci.Multiline = true;
            txtGidisAmaci.Dock = DockStyle.Fill;
            txtGidisAmaci.Clear();
            Panel pnlAmac = AlanKapsayici("Görev Amacı / Açıklama:", txtGidisAmaci, new Padding(0, 5, 0, 10));
            grid.Controls.Add(pnlAmac, 0, 4);
            grid.SetColumnSpan(pnlAmac, 2);

            // SATIR 6: Butonlar
            FlowLayoutPanel pnlButonlar = new FlowLayoutPanel() { Dock = DockStyle.Fill, FlowDirection = FlowDirection.RightToLeft, Padding = new Padding(0, 8, 0, 0) };

            Button btnKaydetYeni = new Button() { Size = new Size(210, 44), Text = "Taşıt Talebini Kaydet", Margin = new Padding(12, 0, 0, 0) };
            btnKaydetYeni.Click += btnTasitTalepOlustur_Click;

            Button btnTemizle = new Button() { Text = "Temizle", Size = new Size(140, 44) };
            btnTemizle.Click += (s, e) => FormuSifirla();

            pnlButonlar.Controls.Add(btnKaydetYeni);
            pnlButonlar.Controls.Add(btnTemizle);

            grid.Controls.Add(pnlButonlar, 0, 5);
            grid.SetColumnSpan(pnlButonlar, 2);

            this.Controls.Add(grid);

            this.Text = "Taşıt Talep Formu - TMTYS";
            TemaYardimcisi.IcSayfaTasarimiUygula(this, "TAŞIT TALEP FORMU — Kurum İçi Görev Aracı Talep Sistemi");
            StilleriAltKontrollereUygula(grid);
            btnTemizle.BackColor = Color.FromArgb(108, 117, 125);

            VeritabaniYardimcisi.SuresiDolanAraclariMusaitYap();
            TasitTurleriniDinamikYukle();
        }

        // Gidilecek Yer / Güzergah: Rakam girilmesini engeller
        private void txtGidilecekYer_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        // Gidilecek Yer / Güzergah: Yapıştırılan metindeki rakamları temizler
        private void txtGidilecekYer_TextChanged(object sender, EventArgs e)
        {
            string temiz = Regex.Replace(txtGidilecekYer.Text, @"\d", "");
            if (txtGidilecekYer.Text != temiz)
            {
                int pos = txtGidilecekYer.SelectionStart;
                txtGidilecekYer.Text = temiz;
                txtGidilecekYer.SelectionStart = Math.Max(0, Math.Min(pos, txtGidilecekYer.Text.Length));
            }
        }

        // Yolcu Sayısı: Sadece rakam girilmesine izin verir
        private void txtYolcuSayisi_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        // Yolcu Sayısı: Yapıştırılan metindeki harf ve sembolleri temizler
        private void txtYolcuSayisi_TextChanged(object sender, EventArgs e)
        {
            string temiz = Regex.Replace(txtYolcuSayisi.Text, @"[^\d]", "");
            if (txtYolcuSayisi.Text != temiz)
            {
                int pos = txtYolcuSayisi.SelectionStart;
                txtYolcuSayisi.Text = temiz;
                txtYolcuSayisi.SelectionStart = Math.Max(0, Math.Min(pos, txtYolcuSayisi.Text.Length));
            }
        }

        private void TasitTurleriniDinamikYukle()
        {
            cmbTasitTuru.Items.Clear();
            using (var baglanti = VeritabaniYardimcisi.YeniBaglantiAc())
            {
                try
                {
                    using (var cmd = new SQLiteCommand("SELECT DISTINCT AracTuru FROM Araclar ORDER BY AracTuru ASC", baglanti))
                    using (var rdr = cmd.ExecuteReader())
                    {
                        while (rdr.Read())
                            cmbTasitTuru.Items.Add(rdr["AracTuru"].ToString());
                    }
                }
                catch { }
            }
        }

        private int UygunAracSayisiniHesapla(SQLiteConnection baglanti, string secilenTur, string tarihStr, TimeSpan basSaat, TimeSpan bitSaat)
        {
            int toplamAktifArac = 0;
            using (var cmd = new SQLiteCommand("SELECT COUNT(*) FROM Araclar WHERE AracTuru = @tur AND Durum != 'Bakımda'", baglanti))
            {
                cmd.Parameters.AddWithValue("@tur", secilenTur);
                toplamAktifArac = Convert.ToInt32(cmd.ExecuteScalar());
            }

            if (toplamAktifArac == 0) return 0;

            int cakisanTalep = 0;
            using (var cmd = new SQLiteCommand("SELECT KullanimTarihi FROM TasitTalepleri WHERE TasitTuru = @tur AND Durum IN ('Onaylandı', 'Beklemede') AND KullanimTarihi LIKE @tarihPrefix", baglanti))
            {
                cmd.Parameters.AddWithValue("@tur", secilenTur);
                cmd.Parameters.AddWithValue("@tarihPrefix", tarihStr + "%");
                using (var rdr = cmd.ExecuteReader())
                {
                    while (rdr.Read())
                    {
                        string kayit = rdr["KullanimTarihi"].ToString();
                        int p1 = kayit.IndexOf('(');
                        int p2 = kayit.IndexOf(')');
                        if (p1 != -1 && p2 > p1)
                        {
                            string[] saatler = kayit.Substring(p1 + 1, p2 - p1 - 1).Split('-');
                            if (saatler.Length == 2 &&
                                TimeSpan.TryParse(saatler[0].Trim(), out TimeSpan mevcutBas) &&
                                TimeSpan.TryParse(saatler[1].Trim(), out TimeSpan mevcutBit))
                            {
                                if (basSaat < mevcutBit && bitSaat > mevcutBas)
                                    cakisanTalep++;
                            }
                        }
                    }
                }
            }

            return Math.Max(0, toplamAktifArac - cakisanTalep);
        }

        private void MusaitlikDurumunuGuncelle()
        {
            if (cmbTasitTuru.SelectedIndex == -1) return;

            using (var baglanti = VeritabaniYardimcisi.YeniBaglantiAc())
            {
                try
                {
                    int uygun = UygunAracSayisiniHesapla(
                        baglanti,
                        cmbTasitTuru.Text,
                        dtpKullanimTarihi.Value.ToString("yyyy-MM-dd"),
                        dtpBaslangicSaati.Value.TimeOfDay,
                        dtpBitisSaati.Value.TimeOfDay);

                    if (uygun > 0)
                    {
                        lblMusaitAracDurumu.Text = $"🚗 Seçilen saat aralığında {uygun} adet '{cmbTasitTuru.Text}' müsait";
                        lblMusaitAracDurumu.ForeColor = Color.FromArgb(22, 163, 74);
                    }
                    else
                    {
                        lblMusaitAracDurumu.Text = $"⛔ Seçilen saat aralığında müsait '{cmbTasitTuru.Text}' yok!";
                        lblMusaitAracDurumu.ForeColor = Color.FromArgb(220, 38, 38);
                    }
                }
                catch { }
            }
        }

        private Panel AlanKapsayici(string etiketMetni, Control kontrol, Padding kenarBosluk)
        {
            Panel p = new Panel() { Dock = DockStyle.Fill, Margin = kenarBosluk };
            Label lbl = new Label() { Text = etiketMetni, Dock = DockStyle.Top, Height = 24, Font = new Font("Segoe UI", 9.5F, FontStyle.Bold), ForeColor = Color.FromArgb(30, 41, 59) };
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
                else if (c is TextBox txt) { txt.Font = new Font("Segoe UI", 10.5F); txt.BorderStyle = BorderStyle.FixedSingle; }
                else if (c is ComboBox cmb) { cmb.Font = new Font("Segoe UI", 10.5F); }
                else if (c is DateTimePicker dtp) { dtp.Font = new Font("Segoe UI", 10F); }
                if (c.HasChildren) StilleriAltKontrollereUygula(c);
            }
        }

        private void FormuSifirla()
        {
            cmbTasitTuru.SelectedIndex = -1;
            dtpKullanimTarihi.Value = DateTime.Now;
            dtpBaslangicSaati.Value = DateTime.Now;
            dtpBitisSaati.Value = DateTime.Now.AddHours(2);
            txtGidilecekYer.Clear();
            txtYolcuSayisi.Clear();
            txtGidisAmaci.Clear();
            lblMusaitAracDurumu.Text = "Müsaitlik için taşıt türü ve saat seçiniz";
            lblMusaitAracDurumu.ForeColor = Color.FromArgb(100, 116, 139);
        }

        private void btnTasitTalepOlustur_Click(object sender, EventArgs e)
        {
            if (cmbTasitTuru.SelectedIndex == -1 || string.IsNullOrWhiteSpace(txtGidilecekYer.Text) || string.IsNullOrWhiteSpace(txtYolcuSayisi.Text))
            {
                MessageBox.Show("Lütfen taşıt türü, gidilecek yer ve yolcu sayısı alanlarını eksiksiz doldurunuz!", "Eksik Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(txtYolcuSayisi.Text, out int yolcuSayisi) || yolcuSayisi <= 0)
            {
                MessageBox.Show("Yolcu sayısı alanına geçerli bir sayı giriniz!", "Hatalı Giriş", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (dtpBitisSaati.Value.TimeOfDay <= dtpBaslangicSaati.Value.TimeOfDay)
            {
                MessageBox.Show("Dönüş (Bitiş) saati, başlangıç saatinden sonra olmalıdır!", "Saat Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string aktifKisi = string.IsNullOrEmpty(VeritabaniYardimcisi.AktifKullaniciAdi) ? "zilan" : VeritabaniYardimcisi.AktifKullaniciAdi;
            string secilenTur = cmbTasitTuru.Text;
            string tarihStr = dtpKullanimTarihi.Value.ToString("yyyy-MM-dd");
            string saatAraligi = $"{dtpBaslangicSaati.Value:HH:mm} - {dtpBitisSaati.Value:HH:mm}";
            string bitisTamZaman = $"{tarihStr} {dtpBitisSaati.Value:HH:mm}";

            using (var baglanti = VeritabaniYardimcisi.YeniBaglantiAc())
            {
                try
                {
                    int uygunArac = UygunAracSayisiniHesapla(baglanti, secilenTur, tarihStr, dtpBaslangicSaati.Value.TimeOfDay, dtpBitisSaati.Value.TimeOfDay);
                    if (uygunArac <= 0)
                    {
                        MessageBox.Show($"'{secilenTur}' kategorisinde {tarihStr} ({saatAraligi}) saat aralığında müsait araç bulunmamaktadır! Lütfen farklı bir saat veya araç türü seçiniz.", "Tarih / Saat Çakışması", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    string sql = @"INSERT INTO TasitTalepleri 
                        (KullaniciAdi, PersonelAdi, Birim, TasitTuru, KullanimTarihi, BitisSaati, GidilecekYer, GidisAmaci, YolcuSayisi, Durum, YoneticiNotu, Tarih) 
                        VALUES (@kadi, @personel, @birim, @tur, @ktarih, @bitis, @yer, @amac, @yolcu, 'Beklemede', '', @tarih)";

                    using (var komut = new SQLiteCommand(sql, baglanti))
                    {
                        komut.Parameters.AddWithValue("@kadi", aktifKisi);
                        komut.Parameters.AddWithValue("@personel", txtPersonelBilgi.Text);
                        komut.Parameters.AddWithValue("@birim", txtBirimBilgi.Text);
                        komut.Parameters.AddWithValue("@tur", secilenTur);
                        komut.Parameters.AddWithValue("@ktarih", $"{tarihStr} ({saatAraligi})");
                        komut.Parameters.AddWithValue("@bitis", bitisTamZaman);
                        komut.Parameters.AddWithValue("@yer", txtGidilecekYer.Text.Trim());
                        komut.Parameters.AddWithValue("@amac", txtGidisAmaci.Text.Trim());
                        komut.Parameters.AddWithValue("@yolcu", yolcuSayisi);
                        komut.Parameters.AddWithValue("@tarih", txtTalepTarihi.Text);
                        komut.ExecuteNonQuery();
                    }

                    VeritabaniYardimcisi.LogKaydet($"Taşıt talebi oluşturuldu ({secilenTur}, {saatAraligi})");
                    MessageBox.Show($"Taşıt talebiniz oluşturuldu!\nOnaylandığında araç {dtpBitisSaati.Value:HH:mm} saatine kadar görevlendirilecek, bu saatten sonra otomatik olarak tekrar 'Müsait' olacaktır.", "Talep Gönderildi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    FormuSifirla();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Kayıt hatası: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}