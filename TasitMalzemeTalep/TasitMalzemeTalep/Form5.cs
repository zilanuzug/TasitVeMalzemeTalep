using System;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.Windows.Forms;

namespace TasitMalzemeTalep
{
    public partial class Form5 : Form
    {
        private string baglantiCumlesi = "Data Source=TalepSistemi.db;Version=3;";
        private string aktifTablo = "MalzemeTalepleri";
        private DataGridView dgvYeni;
        private Button btnMalzemeGetirYeni, btnTasitGetirYeni, btnOnaylaYeni, btnReddetYeni, btnSilYeni, btnDuzenleYeni;
        private TextBox txtYoneticiNotu;

        public Form5()
        {
            InitializeComponent();
            this.Controls.Clear();

            this.BackColor = TemaYardimcisi.DisArkaPlan;
            this.FormBorderStyle = FormBorderStyle.None;
            this.Padding = new Padding(25);

            string rol = VeritabaniYardimcisi.AktifRol;
            bool yetkiliMi = (rol == "Admin" || rol == "BirimSorumlusu");

            Panel kartPanel = new Panel();
            kartPanel.Dock = DockStyle.Fill;
            kartPanel.BackColor = Color.White;
            this.Controls.Add(kartPanel);

            // Üst Banner
            Panel ustBanner = new Panel();
            ustBanner.Dock = DockStyle.Top;
            ustBanner.Height = 64;
            ustBanner.BackColor = TemaYardimcisi.KoyuLacivert;

            Label lblBaslik = new Label();
            if (rol == "Admin")
                lblBaslik.Text = "TÜM TALEPLER VE ONAY YÖNETİMİ — Sistem Yöneticisi (Tam Yetki)";
            else if (rol == "BirimSorumlusu")
                lblBaslik.Text = $"BİRİM TALEP DEĞERLENDİRME — {VeritabaniYardimcisi.AktifBirim}";
            else
                lblBaslik.Text = "TALEPLERİM — Kişisel Talep Takip, Düzenleme ve İptal Ekranı";

            lblBaslik.Font = new Font("Segoe UI", 13.5F, FontStyle.Bold);
            lblBaslik.ForeColor = Color.White;
            lblBaslik.Dock = DockStyle.Fill;
            lblBaslik.Padding = new Padding(25, 0, 0, 0);
            lblBaslik.TextAlign = ContentAlignment.MiddleLeft;
            ustBanner.Controls.Add(lblBaslik);

            // Araç Çubuğu
            Panel aracCubugu = new Panel();
            aracCubugu.Dock = DockStyle.Top;
            aracCubugu.Height = 68;
            aracCubugu.BackColor = Color.FromArgb(248, 250, 252);
            aracCubugu.Padding = new Padding(25, 14, 25, 14);

            btnMalzemeGetirYeni = ButonOlustur("📦  Malzeme Talepleri", TemaYardimcisi.TmtysMavi, 25, 14, 210);
            btnMalzemeGetirYeni.Click += (s, e) =>
            {
                btnMalzemeGetirYeni.BackColor = TemaYardimcisi.TmtysMavi;
                btnTasitGetirYeni.BackColor = Color.FromArgb(100, 116, 139);
                VerileriGetir("MalzemeTalepleri");
            };

            btnTasitGetirYeni = ButonOlustur("🚗  Taşıt Talepleri", Color.FromArgb(100, 116, 139), 247, 14, 195);
            btnTasitGetirYeni.Click += (s, e) =>
            {
                btnTasitGetirYeni.BackColor = TemaYardimcisi.TmtysMavi;
                btnMalzemeGetirYeni.BackColor = Color.FromArgb(100, 116, 139);
                VerileriGetir("TasitTalepleri");
            };

            aracCubugu.Controls.Add(btnMalzemeGetirYeni);
            aracCubugu.Controls.Add(btnTasitGetirYeni);

            // Sağ Butonlar
            btnSilYeni = SagButonOlustur("🗑  İptal Et / Sil", Color.FromArgb(71, 85, 105), 165);
            btnSilYeni.Click += (s, e) => SeciliTalebiSil();
            aracCubugu.Controls.Add(btnSilYeni);

            if (!yetkiliMi)
            {
                aracCubugu.Controls.Add(new Panel() { Dock = DockStyle.Right, Width = 10 });
                btnDuzenleYeni = SagButonOlustur("✏  Bekleyen Talebi Düzenle", Color.FromArgb(2, 132, 199), 225);
                btnDuzenleYeni.Click += (s, e) => BekleyenTalebiDuzenle();
                aracCubugu.Controls.Add(btnDuzenleYeni);
            }
            else
            {
                aracCubugu.Controls.Add(new Panel() { Dock = DockStyle.Right, Width = 10 });
                btnReddetYeni = SagButonOlustur("✖  Reddet / İade", Color.FromArgb(220, 38, 38), 165);
                btnReddetYeni.Click += (s, e) => DurumGuncelle("Reddedildi");
                aracCubugu.Controls.Add(btnReddetYeni);

                aracCubugu.Controls.Add(new Panel() { Dock = DockStyle.Right, Width = 10 });
                btnOnaylaYeni = SagButonOlustur("✔  Onayla", Color.FromArgb(22, 163, 74), 140);
                btnOnaylaYeni.Click += (s, e) => DurumGuncelle("Onaylandı");
                aracCubugu.Controls.Add(btnOnaylaYeni);
            }

            // Alt Açıklama ve İade Notu Çubuğu
            if (yetkiliMi)
            {
                Panel notPaneli = new Panel();
                notPaneli.Dock = DockStyle.Bottom;
                notPaneli.Height = 62;
                notPaneli.BackColor = Color.FromArgb(248, 250, 252);
                notPaneli.Padding = new Padding(25, 12, 25, 12);

                Label lblNot = new Label()
                {
                    Text = "Değerlendirme / İade Notu:",
                    Dock = DockStyle.Left,
                    Width = 215,
                    Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                    ForeColor = TemaYardimcisi.KoyuYazi,
                    TextAlign = ContentAlignment.MiddleLeft
                };

                txtYoneticiNotu = new TextBox()
                {
                    Dock = DockStyle.Fill,
                    Font = new Font("Segoe UI", 10.5F),
                    PlaceholderText = "Onay açıklaması veya red/iade gerekçesi yazınız (opsiyonel)..."
                };

                notPaneli.Controls.Add(txtYoneticiNotu);
                notPaneli.Controls.Add(lblNot);
                kartPanel.Controls.Add(notPaneli);
            }

            // Tablo Alanı
            Panel tabloAlani = new Panel();
            tabloAlani.Dock = DockStyle.Fill;
            tabloAlani.Padding = new Padding(25, 15, 25, 15);

            dgvYeni = new DataGridView();
            dgvYeni.Dock = DockStyle.Fill;
            dgvYeni.BackgroundColor = Color.White;
            dgvYeni.BorderStyle = BorderStyle.FixedSingle;
            dgvYeni.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvYeni.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvYeni.MultiSelect = false;
            dgvYeni.ReadOnly = true;
            dgvYeni.AllowUserToAddRows = false;
            dgvYeni.RowHeadersVisible = false;
            dgvYeni.RowTemplate.Height = 36;
            dgvYeni.EnableHeadersVisualStyles = false;
            dgvYeni.ColumnHeadersDefaultCellStyle.BackColor = TemaYardimcisi.KoyuLacivert;
            dgvYeni.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvYeni.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            dgvYeni.ColumnHeadersHeight = 42;
            dgvYeni.DefaultCellStyle.Font = new Font("Segoe UI", 9.5F);
            dgvYeni.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252);

            tabloAlani.Controls.Add(dgvYeni);

            kartPanel.Controls.Add(tabloAlani);
            kartPanel.Controls.Add(aracCubugu);
            kartPanel.Controls.Add(ustBanner);

            VerileriGetir("MalzemeTalepleri");
        }

        private Button ButonOlustur(string metin, Color renk, int x, int y, int genislik)
        {
            return new Button()
            {
                Text = metin,
                Location = new Point(x, y),
                Size = new Size(genislik, 40),
                FlatStyle = FlatStyle.Flat,
                FlatAppearance = { BorderSize = 0 },
                BackColor = renk,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
        }

        private Button SagButonOlustur(string metin, Color renk, int genislik)
        {
            return new Button()
            {
                Text = metin,
                Size = new Size(genislik, 40),
                Dock = DockStyle.Right,
                FlatStyle = FlatStyle.Flat,
                FlatAppearance = { BorderSize = 0 },
                BackColor = renk,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
        }

        private void VerileriGetir(string tabloAdi)
        {
            aktifTablo = tabloAdi;
            string rol = VeritabaniYardimcisi.AktifRol;

            using (var baglanti = new SQLiteConnection(baglantiCumlesi))
            {
                try
                {
                    baglanti.Open();
                    string sql;

                    if (rol == "Admin")
                        sql = $"SELECT * FROM {tabloAdi} ORDER BY Id DESC";
                    else if (rol == "BirimSorumlusu")
                        sql = $"SELECT * FROM {tabloAdi} WHERE Birim = @birim ORDER BY Id DESC";
                    else
                        sql = $"SELECT * FROM {tabloAdi} WHERE KullaniciAdi = @kadi ORDER BY Id DESC";

                    using (var adaptor = new SQLiteDataAdapter(sql, baglanti))
                    {
                        if (rol == "BirimSorumlusu")
                            adaptor.SelectCommand.Parameters.AddWithValue("@birim", VeritabaniYardimcisi.AktifBirim);
                        else if (rol != "Admin")
                            adaptor.SelectCommand.Parameters.AddWithValue("@kadi", VeritabaniYardimcisi.AktifKullaniciAdi);

                        DataTable tablo = new DataTable();
                        adaptor.Fill(tablo);

                        if (dgvYeni.Columns.Contains("TalepSirasi"))
                            dgvYeni.Columns.Remove("TalepSirasi");

                        dgvYeni.DataSource = tablo;

                        // Teknik sütunları tamamen gizle
                        if (dgvYeni.Columns["Id"] != null) dgvYeni.Columns["Id"].Visible = false;
                        if (dgvYeni.Columns["KullaniciAdi"] != null) dgvYeni.Columns["KullaniciAdi"].Visible = false;
                        if (dgvYeni.Columns["BitisSaati"] != null) dgvYeni.Columns["BitisSaati"].Visible = false;

                        // Talep Sırası sütunu ekle
                        DataGridViewTextBoxColumn siraSutunu = new DataGridViewTextBoxColumn();
                        siraSutunu.Name = "TalepSirasi";
                        siraSutunu.HeaderText = "Sıra";
                        siraSutunu.Width = 65;
                        siraSutunu.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
                        siraSutunu.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                        dgvYeni.Columns.Insert(0, siraSutunu);

                        for (int i = 0; i < dgvYeni.Rows.Count; i++)
                            dgvYeni.Rows[i].Cells["TalepSirasi"].Value = (i + 1).ToString();

                        // Başlıkları Türkçeleştir
                        if (dgvYeni.Columns["PersonelAdi"] != null) dgvYeni.Columns["PersonelAdi"].HeaderText = "Personel Adı";
                        if (dgvYeni.Columns["Birim"] != null) dgvYeni.Columns["Birim"].HeaderText = "Birim";
                        if (dgvYeni.Columns["MalzemeAdi"] != null) dgvYeni.Columns["MalzemeAdi"].HeaderText = "Malzeme Adı";
                        if (dgvYeni.Columns["Miktar"] != null) dgvYeni.Columns["Miktar"].HeaderText = "Miktar";
                        if (dgvYeni.Columns["TasitTuru"] != null) dgvYeni.Columns["TasitTuru"].HeaderText = "Taşıt Türü";
                        if (dgvYeni.Columns["KullanimTarihi"] != null) dgvYeni.Columns["KullanimTarihi"].HeaderText = "Görev Tarihi & Saati";
                        if (dgvYeni.Columns["GidilecekYer"] != null) dgvYeni.Columns["GidilecekYer"].HeaderText = "Gidilecek Yer";
                        if (dgvYeni.Columns["GidisAmaci"] != null) dgvYeni.Columns["GidisAmaci"].HeaderText = "Görev Amacı";
                        if (dgvYeni.Columns["YolcuSayisi"] != null) dgvYeni.Columns["YolcuSayisi"].HeaderText = "Yolcu";
                        if (dgvYeni.Columns["Aciklama"] != null) dgvYeni.Columns["Aciklama"].HeaderText = "Talep Açıklaması";
                        if (dgvYeni.Columns["Durum"] != null) dgvYeni.Columns["Durum"].HeaderText = "Durum";
                        if (dgvYeni.Columns["YoneticiNotu"] != null) dgvYeni.Columns["YoneticiNotu"].HeaderText = "Değerlendirme / İade Notu";
                        if (dgvYeni.Columns["Tarih"] != null) dgvYeni.Columns["Tarih"].HeaderText = "Talep Tarihi";
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Veriler listelenirken hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void BekleyenTalebiDuzenle()
        {
            if (dgvYeni.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen düzenlemek istediğiniz talebi tablodan seçiniz!", "Seçim Yapılmadı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string durum = dgvYeni.SelectedRows[0].Cells["Durum"].Value?.ToString() ?? "";
            if (durum != "Beklemede")
            {
                MessageBox.Show("Sadece durumu 'Beklemede' olan talepler düzenlenebilir!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int seciliId = Convert.ToInt32(dgvYeni.SelectedRows[0].Cells["Id"].Value);
            string mevcutAciklama = aktifTablo == "MalzemeTalepleri"
                ? dgvYeni.SelectedRows[0].Cells["Aciklama"].Value?.ToString() ?? ""
                : dgvYeni.SelectedRows[0].Cells["GidisAmaci"].Value?.ToString() ?? "";

            Form duzenleForm = new Form()
            {
                Text = "Talep Açıklamasını Güncelle",
                Size = new Size(440, 230),
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false
            };

            TextBox txtYeniAciklama = new TextBox() { Text = mevcutAciklama, Multiline = true, Location = new Point(20, 20), Size = new Size(380, 100), Font = new Font("Segoe UI", 10F) };
            Button btnKaydet = new Button() { Text = "Değişiklikleri Kaydet", Location = new Point(220, 135), Size = new Size(180, 36), BackColor = TemaYardimcisi.TmtysMavi, ForeColor = Color.White, FlatStyle = FlatStyle.Flat };

            btnKaydet.Click += (s, e) =>
            {
                string sutun = aktifTablo == "MalzemeTalepleri" ? "Aciklama" : "GidisAmaci";
                using (var baglanti = new SQLiteConnection(baglantiCumlesi))
                {
                    baglanti.Open();
                    using (var cmd = new SQLiteCommand($"UPDATE {aktifTablo} SET {sutun} = @a WHERE Id = @id", baglanti))
                    {
                        cmd.Parameters.AddWithValue("@a", txtYeniAciklama.Text.Trim());
                        cmd.Parameters.AddWithValue("@id", seciliId);
                        cmd.ExecuteNonQuery();
                    }
                }
                VeritabaniYardimcisi.LogKaydet($"Bekleyen talep düzenlendi (Tablo: {aktifTablo})");
                duzenleForm.Close();
                VerileriGetir(aktifTablo);
            };

            duzenleForm.Controls.Add(txtYeniAciklama);
            duzenleForm.Controls.Add(btnKaydet);
            duzenleForm.ShowDialog();
        }

        private void SeciliTalebiSil()
        {
            if (dgvYeni.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen silmek istediğiniz talebi tablodan seçiniz!", "Seçim Yapılmadı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string mevcutDurum = dgvYeni.SelectedRows[0].Cells["Durum"].Value?.ToString() ?? "";
            if (VeritabaniYardimcisi.AktifRol != "Admin" && mevcutDurum != "Beklemede")
            {
                MessageBox.Show($"Durumu '{mevcutDurum}' olarak sonuçlanmış talepler silinemez!", "İşlem Engellendi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Seçili talebi kalıcı olarak silmek istediğinize emin misiniz?", "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            int seciliId = Convert.ToInt32(dgvYeni.SelectedRows[0].Cells["Id"].Value);

            using (var baglanti = new SQLiteConnection(baglantiCumlesi))
            {
                baglanti.Open();
                using (var komut = new SQLiteCommand($"DELETE FROM {aktifTablo} WHERE Id = @id", baglanti))
                {
                    komut.Parameters.AddWithValue("@id", seciliId);
                    komut.ExecuteNonQuery();
                }
            }

            VeritabaniYardimcisi.LogKaydet($"Talep silindi (Tablo: {aktifTablo})");
            MessageBox.Show("Talep başarıyla silindi!", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            VerileriGetir(aktifTablo);
        }

        private void DurumGuncelle(string yeniDurum)
        {
            if (dgvYeni.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen değerlendirmek istediğiniz talebi tablodan seçiniz!", "Seçim Yapılmadı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int seciliId = Convert.ToInt32(dgvYeni.SelectedRows[0].Cells["Id"].Value);
            string eskiDurum = dgvYeni.SelectedRows[0].Cells["Durum"].Value?.ToString() ?? "";
            string notMetni = txtYoneticiNotu != null ? txtYoneticiNotu.Text.Trim() : "";

            using (var baglanti = new SQLiteConnection(baglantiCumlesi))
            {
                try
                {
                    baglanti.Open();

                    // 1. MALZEME TALEBİ ONAYLANDIYSA STOK DÜŞ VE BİTİNCE YÖNETİCİYE BİLDİR
                    if (aktifTablo == "MalzemeTalepleri" && yeniDurum == "Onaylandı" && eskiDurum != "Onaylandı")
                    {
                        string malzemeAdi = dgvYeni.SelectedRows[0].Cells["MalzemeAdi"].Value?.ToString() ?? "";
                        string miktarMetin = dgvYeni.SelectedRows[0].Cells["Miktar"].Value?.ToString() ?? "0";
                        int dusulecekAdet = int.TryParse(miktarMetin.Split(' ')[0], out int m) ? m : 0;

                        if (dusulecekAdet > 0)
                        {
                            using (var stokCmd = new SQLiteCommand("UPDATE Malzemeler SET StokMiktari = MAX(0, StokMiktari - @adet) WHERE MalzemeAdi = @ad", baglanti))
                            {
                                stokCmd.Parameters.AddWithValue("@adet", dusulecekAdet);
                                stokCmd.Parameters.AddWithValue("@ad", malzemeAdi);
                                stokCmd.ExecuteNonQuery();
                            }

                            using (var kontrolCmd = new SQLiteCommand("SELECT StokMiktari FROM Malzemeler WHERE MalzemeAdi = @ad", baglanti))
                            {
                                kontrolCmd.Parameters.AddWithValue("@ad", malzemeAdi);
                                object kalanObj = kontrolCmd.ExecuteScalar();
                                if (kalanObj != null && Convert.ToInt32(kalanObj) == 0)
                                {
                                    using (var duyuruCmd = new SQLiteCommand("INSERT INTO Duyurular (Baslik, Icerik, Tarih) VALUES (@b, @i, @t)", baglanti))
                                    {
                                        duyuruCmd.Parameters.AddWithValue("@b", $"🚨 STOK TÜKENDİ: {malzemeAdi}");
                                        duyuruCmd.Parameters.AddWithValue("@i", $"'{malzemeAdi}' malzemesi son taleple birlikte depoda tamamen tükenmiştir (Stok: 0).");
                                        duyuruCmd.Parameters.AddWithValue("@t", DateTime.Now.ToString("yyyy-MM-dd"));
                                        duyuruCmd.ExecuteNonQuery();
                                    }
                                    MessageBox.Show($"DİKKAT YÖNETİCİ BİLDİRİMİ:\n\n'{malzemeAdi}' stoğu bu onayla birlikte tamamen TÜKENDİ!", "Kritik Stok Uyarısı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                }
                            }
                        }
                    }

                    // 2. TAŞIT TALEBİ ONAYLANDIYSA MÜSAİT ARACI BUL, 'GÖREVDE' YAP VE BİTİŞ SAATİNİ KAYDET
                    string atananPlakaBilgisi = "";
                    if (aktifTablo == "TasitTalepleri" && yeniDurum == "Onaylandı" && eskiDurum != "Onaylandı")
                    {
                        string tasitTuru = dgvYeni.SelectedRows[0].Cells["TasitTuru"].Value?.ToString() ?? "";
                        string bitisZamani = dgvYeni.SelectedRows[0].Cells["BitisSaati"]?.Value?.ToString() ?? "";
                        string plaka = "";

                        using (var bulCmd = new SQLiteCommand("SELECT Plaka FROM Araclar WHERE AracTuru = @tur AND Durum = 'Müsait' LIMIT 1", baglanti))
                        {
                            bulCmd.Parameters.AddWithValue("@tur", tasitTuru);
                            object res = bulCmd.ExecuteScalar();
                            if (res == null)
                            {
                                MessageBox.Show($"Onay işlemi durduruldu! Şu anda '{tasitTuru}' kategorisinde müsait araç kalmamıştır.", "Müsait Araç Yok", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                return;
                            }
                            plaka = res.ToString();
                        }

                        using (var aracCmd = new SQLiteCommand("UPDATE Araclar SET Durum = 'Görevde', GorevBitisZamani = @bitis WHERE Plaka = @p", baglanti))
                        {
                            aracCmd.Parameters.AddWithValue("@bitis", bitisZamani);
                            aracCmd.Parameters.AddWithValue("@p", plaka);
                            aracCmd.ExecuteNonQuery();
                        }
                        atananPlakaBilgisi = $"\n({plaka} plakalı '{tasitTuru}' 'Görevde' yapıldı. Bitiş saati: {bitisZamani} — bu saatten sonra otomatik Müsait olacaktır.)";
                    }

                    // 3. DAHA ÖNCE ONAYLANMIŞ TAŞIT TALEBİ SONRADAN REDDEDİLİRSE ARACI TEKRAR MÜSAİT YAP
                    if (aktifTablo == "TasitTalepleri" && yeniDurum == "Reddedildi" && eskiDurum == "Onaylandı")
                    {
                        string tasitTuru = dgvYeni.SelectedRows[0].Cells["TasitTuru"].Value?.ToString() ?? "";
                        using (var aracCmd = new SQLiteCommand("UPDATE Araclar SET Durum = 'Müsait', GorevBitisZamani = NULL WHERE Plaka = (SELECT Plaka FROM Araclar WHERE AracTuru = @tur AND Durum = 'Görevde' LIMIT 1)", baglanti))
                        {
                            aracCmd.Parameters.AddWithValue("@tur", tasitTuru);
                            aracCmd.ExecuteNonQuery();
                        }
                    }

                    string sql = $"UPDATE {aktifTablo} SET Durum = @durum, YoneticiNotu = @not WHERE Id = @id";
                    using (var komut = new SQLiteCommand(sql, baglanti))
                    {
                        komut.Parameters.AddWithValue("@durum", yeniDurum);
                        komut.Parameters.AddWithValue("@not", notMetni);
                        komut.Parameters.AddWithValue("@id", seciliId);
                        komut.ExecuteNonQuery();
                    }

                    if (txtYoneticiNotu != null) txtYoneticiNotu.Clear();
                    VeritabaniYardimcisi.LogKaydet($"Talep '{yeniDurum}' olarak güncellendi. {atananPlakaBilgisi.Trim()}");
                    MessageBox.Show($"Talep '{yeniDurum}' olarak güncellendi!{atananPlakaBilgisi}", "İşlem Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    VerileriGetir(aktifTablo);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Güncelleme hatası: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void Form5_Load(object sender, EventArgs e) { }
        private void btnMalzemeGetir_Click(object sender, EventArgs e) { }
        private void btnTasitGetir_Click(object sender, EventArgs e) { }
        private void btnMalzemeListele_Click(object sender, EventArgs e) { }
        private void btnTasitListele_Click(object sender, EventArgs e) { }
        private void btnOnayla_Click(object sender, EventArgs e) { }
        private void btnReddet_Click(object sender, EventArgs e) { }
    }
}