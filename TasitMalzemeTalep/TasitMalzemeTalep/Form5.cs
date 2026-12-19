using System;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.Windows.Forms;

namespace TasitMalzemeTalep
{
    public partial class Form5 : Form
    {
        private string aktifTablo = "MalzemeTalepleri";
        private DataGridView dgvYeni;
        private Button btnMalzemeGetirYeni, btnTasitGetirYeni, btnOnaylaYeni, btnReddetYeni, btnSilYeni, btnDuzenleYeni;
        private ComboBox cmbDurumFiltre;
        private TextBox txtYoneticiNotu, txtArama;

        public Form5()
        {
            InitializeComponent();
            this.Controls.Clear();

            this.BackColor = TemaYardimcisi.DisArkaPlan;
            this.FormBorderStyle = FormBorderStyle.None;
            this.Padding = new Padding(25);

            VeritabaniYardimcisi.SuresiDolanAraclariMusaitYap();
            BildirimTablosunuHazirla();

            string rol = VeritabaniYardimcisi.AktifRol;
            bool yetkiliMi = (rol == "Admin" || rol == "BirimSorumlusu");

            Panel kartPanel = new Panel() { Dock = DockStyle.Fill, BackColor = Color.White };
            this.Controls.Add(kartPanel);

            // Üst Banner
            Panel ustBanner = new Panel() { Dock = DockStyle.Top, Height = 64, BackColor = TemaYardimcisi.KoyuLacivert };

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
            Panel aracCubugu = new Panel()
            {
                Dock = DockStyle.Top,
                Height = 68,
                BackColor = Color.FromArgb(248, 250, 252),
                Padding = new Padding(25, 14, 25, 14)
            };

            btnMalzemeGetirYeni = ButonOlustur("📦  Malzeme Talepleri", TemaYardimcisi.TmtysMavi, 25, 14, 185);
            btnMalzemeGetirYeni.Click += (s, e) =>
            {
                btnMalzemeGetirYeni.BackColor = TemaYardimcisi.TmtysMavi;
                btnTasitGetirYeni.BackColor = Color.FromArgb(100, 116, 139);
                VerileriGetir("MalzemeTalepleri");
            };

            btnTasitGetirYeni = ButonOlustur("🚗  Taşıt Talepleri", Color.FromArgb(100, 116, 139), 218, 14, 175);
            btnTasitGetirYeni.Click += (s, e) =>
            {
                btnTasitGetirYeni.BackColor = TemaYardimcisi.TmtysMavi;
                btnMalzemeGetirYeni.BackColor = Color.FromArgb(100, 116, 139);
                VerileriGetir("TasitTalepleri");
            };

            cmbDurumFiltre = new ComboBox()
            {
                Location = new Point(405, 17),
                Width = 135,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 9.5F)
            };
            cmbDurumFiltre.Items.AddRange(new object[] { "Tümü",
    "Birim Onayı Bekliyor",
    "Yönetici Onayı Bekliyor",
    "Onaylandı",
    "Reddedildi" });
            cmbDurumFiltre.SelectedIndex = 0;
            cmbDurumFiltre.SelectedIndexChanged += (s, e) => VerileriGetir(aktifTablo);

            txtArama = new TextBox()
            {
                Location = new Point(548, 17),
                Width = 155,
                Font = new Font("Segoe UI", 9.5F),
                PlaceholderText = "🔍 Personel / İçerik ara..."
            };
            txtArama.TextChanged += (s, e) => VerileriGetir(aktifTablo);

            aracCubugu.Controls.Add(btnMalzemeGetirYeni);
            aracCubugu.Controls.Add(btnTasitGetirYeni);
            aracCubugu.Controls.Add(cmbDurumFiltre);
            aracCubugu.Controls.Add(txtArama);

            // Sağ Butonlar
            btnSilYeni = SagButonOlustur("🗑  İptal Et / Sil", Color.FromArgb(71, 85, 105), 140);
            btnSilYeni.Click += (s, e) => SeciliTalebiSil();
            aracCubugu.Controls.Add(btnSilYeni);

            if (!yetkiliMi)
            {
                aracCubugu.Controls.Add(new Panel() { Dock = DockStyle.Right, Width = 10 });
                btnDuzenleYeni = SagButonOlustur("✏  Bekleyen Talebi Düzenle", Color.FromArgb(2, 132, 199), 215);
                btnDuzenleYeni.Click += (s, e) => BekleyenTalebiDuzenle();
                aracCubugu.Controls.Add(btnDuzenleYeni);
            }
            else
            {
                aracCubugu.Controls.Add(new Panel() { Dock = DockStyle.Right, Width = 10 });
                btnReddetYeni = SagButonOlustur("✖  Reddet / İade", Color.FromArgb(220, 38, 38), 145);
                btnReddetYeni.Click += (s, e) => DurumGuncelle("Reddedildi");
                aracCubugu.Controls.Add(btnReddetYeni);

                aracCubugu.Controls.Add(new Panel() { Dock = DockStyle.Right, Width = 10 });
                btnOnaylaYeni = SagButonOlustur("✔  Onayla", Color.FromArgb(22, 163, 74), 120);
                // btnOnaylaYeni.Click içinde:
                btnOnaylaYeni.Click += (s, e) =>
                {
                    string hedefDurum = VeritabaniYardimcisi.AktifRol == "BirimSorumlusu"
                        ? "Yönetici Onayı Bekliyor"
                        : "Onaylandı";
                    DurumGuncelle(hedefDurum);
                };
                aracCubugu.Controls.Add(btnOnaylaYeni);
            }

            // Alt Açıklama ve İade Notu Çubuğu
            if (yetkiliMi)
            {
                Panel notPaneli = new Panel()
                {
                    Dock = DockStyle.Bottom,
                    Height = 62,
                    BackColor = Color.FromArgb(248, 250, 252),
                    Padding = new Padding(25, 12, 25, 12)
                };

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
                    PlaceholderText = "Onay açıklaması veya red/iade gerekçesi yazınız..."
                };

                notPaneli.Controls.Add(txtYoneticiNotu);
                notPaneli.Controls.Add(lblNot);
                kartPanel.Controls.Add(notPaneli);
            }

            // Tablo Alanı
            Panel tabloAlani = new Panel() { Dock = DockStyle.Fill, Padding = new Padding(25, 15, 25, 15) };

            dgvYeni = new DataGridView()
            {
                Dock = DockStyle.Fill,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                ReadOnly = true,
                AllowUserToAddRows = false,
                RowHeadersVisible = false,
                RowTemplate = { Height = 36 },
                EnableHeadersVisualStyles = false
            };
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

        private void BildirimTablosunuHazirla()
        {
            using (var baglanti = VeritabaniYardimcisi.YeniBaglantiAc())
            using (var cmd = new SQLiteCommand(@"CREATE TABLE IF NOT EXISTS KullaniciBildirimleri (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                HedefKullanici TEXT NOT NULL,
                TalepTuru TEXT NOT NULL,
                TalepDetay TEXT NOT NULL,
                SonucDurum TEXT NOT NULL,
                YoneticiNotu TEXT,
                TarihSaat TEXT NOT NULL,
                OkunduMu INTEGER DEFAULT 0)", baglanti))
            {
                cmd.ExecuteNonQuery();
            }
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
            string durumSecimi = cmbDurumFiltre?.SelectedItem?.ToString() ?? "Tümü";
            string aramaMetni = txtArama?.Text.Trim() ?? "";

            using (var baglanti = VeritabaniYardimcisi.YeniBaglantiAc())
            {
                try
                {
                    string sql;
                    if (tabloAdi == "MalzemeTalepleri")
                    {
                        sql = @"SELECT t.*, IFNULL(m.StokMiktari, 0) AS DepoStok 
                                FROM MalzemeTalepleri t 
                                LEFT JOIN Malzemeler m ON t.MalzemeAdi = m.MalzemeAdi 
                                WHERE 1=1";
                    }
                    else
                    {
                        sql = "SELECT * FROM TasitTalepleri t WHERE 1=1";
                    }

                    if (rol == "BirimSorumlusu")
                        sql += " AND t.Birim = @birim";
                    else if (rol == "Admin")
                        // Birim sorumlusundan onay almayan ('Birim Onayı Bekliyor') talepler Admin ekranına ASLA düşmesin
                        sql += " AND t.Durum IN ('Yönetici Onayı Bekliyor', 'Onaylandı', 'Reddedildi')";
                    else
                        sql += " AND t.KullaniciAdi = @kadi";
                    if (durumSecimi != "Tümü")
                        sql += " AND t.Durum = @durum";

                    if (!string.IsNullOrEmpty(aramaMetni))
                    {
                        if (tabloAdi == "MalzemeTalepleri")
                            sql += " AND (t.PersonelAdi LIKE @ara OR t.MalzemeAdi LIKE @ara OR t.Birim LIKE @ara)";
                        else
                            sql += " AND (t.PersonelAdi LIKE @ara OR t.TasitTuru LIKE @ara OR t.GidilecekYer LIKE @ara OR t.Birim LIKE @ara)";
                    }

                    sql += " ORDER BY t.Id DESC";

                    using (var adaptor = new SQLiteDataAdapter(sql, baglanti))
                    {
                        if (rol == "BirimSorumlusu")
                            adaptor.SelectCommand.Parameters.AddWithValue("@birim", VeritabaniYardimcisi.AktifBirim);
                        else if (rol != "Admin")
                            adaptor.SelectCommand.Parameters.AddWithValue("@kadi", VeritabaniYardimcisi.AktifKullaniciAdi);

                        if (durumSecimi != "Tümü")
                            adaptor.SelectCommand.Parameters.AddWithValue("@durum", durumSecimi);

                        if (!string.IsNullOrEmpty(aramaMetni))
                            adaptor.SelectCommand.Parameters.AddWithValue("@ara", $"%{aramaMetni}%");

                        DataTable tablo = new DataTable();
                        adaptor.Fill(tablo);

                        if (dgvYeni.Columns.Contains("TalepSirasi"))
                            dgvYeni.Columns.Remove("TalepSirasi");
                        if (dgvYeni.Columns.Contains("StokKarar"))
                            dgvYeni.Columns.Remove("StokKarar");

                        dgvYeni.DataSource = tablo;

                        if (dgvYeni.Columns["Id"] != null) dgvYeni.Columns["Id"].Visible = false;
                        if (dgvYeni.Columns["KullaniciAdi"] != null) dgvYeni.Columns["KullaniciAdi"].Visible = false;
                        if (dgvYeni.Columns["BitisSaati"] != null) dgvYeni.Columns["BitisSaati"].Visible = false;
                        if (dgvYeni.Columns["DepoStok"] != null) dgvYeni.Columns["DepoStok"].Visible = false;

                        DataGridViewTextBoxColumn siraSutunu = new DataGridViewTextBoxColumn()
                        {
                            Name = "TalepSirasi",
                            HeaderText = "Sıra",
                            Width = 50,
                            AutoSizeMode = DataGridViewAutoSizeColumnMode.None,
                            DefaultCellStyle = { Alignment = DataGridViewContentAlignment.MiddleCenter }
                        };
                        dgvYeni.Columns.Insert(0, siraSutunu);

                        if (tabloAdi == "MalzemeTalepleri")
                        {
                            DataGridViewTextBoxColumn kararSutunu = new DataGridViewTextBoxColumn()
                            {
                                Name = "StokKarar",
                                HeaderText = "Otomatik Stok Durumu",
                                Width = 210,
                                AutoSizeMode = DataGridViewAutoSizeColumnMode.None
                            };
                            dgvYeni.Columns.Insert(5, kararSutunu);
                        }

                        for (int i = 0; i < dgvYeni.Rows.Count; i++)
                        {
                            dgvYeni.Rows[i].Cells["TalepSirasi"].Value = (i + 1).ToString();
                            string d = dgvYeni.Rows[i].Cells["Durum"].Value?.ToString() ?? "";

                            if (d == "Onaylandı") dgvYeni.Rows[i].Cells["Durum"].Style.ForeColor = Color.FromArgb(22, 163, 74);
                            else if (d == "Reddedildi") dgvYeni.Rows[i].Cells["Durum"].Style.ForeColor = Color.FromArgb(220, 38, 38);
                            else dgvYeni.Rows[i].Cells["Durum"].Style.ForeColor = Color.FromArgb(217, 119, 6);

                            if (tabloAdi == "MalzemeTalepleri")
                            {
                                int depoStok = Convert.ToInt32(dgvYeni.Rows[i].Cells["DepoStok"].Value);
                                string miktarStr = dgvYeni.Rows[i].Cells["Miktar"].Value?.ToString() ?? "0";
                                int istenen = int.TryParse(miktarStr.Split(' ')[0], out int m) ? m : 0;

                                if (d == "Onaylandı")
                                {
                                    dgvYeni.Rows[i].Cells["StokKarar"].Value = depoStok < 60
                                        ? $"⚠ Teslim Edildi (Kritik Stok: {depoStok})"
                                        : $"✔ Teslim Edildi (Kalan: {depoStok})";
                                    dgvYeni.Rows[i].Cells["StokKarar"].Style.ForeColor = depoStok < 60 ? Color.FromArgb(217, 119, 6) : Color.FromArgb(22, 163, 74);
                                }
                                else if (depoStok == 0)
                                {
                                    dgvYeni.Rows[i].Cells["StokKarar"].Value = "🚨 Stok Tükendi (0)";
                                    dgvYeni.Rows[i].Cells["StokKarar"].Style.ForeColor = Color.FromArgb(220, 38, 38);
                                    dgvYeni.Rows[i].Cells["StokKarar"].Style.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
                                }
                                else if (depoStok < istenen)
                                {
                                    dgvYeni.Rows[i].Cells["StokKarar"].Value = $"⚠ Stok Yetersiz (Mevcut: {depoStok})";
                                    dgvYeni.Rows[i].Cells["StokKarar"].Style.ForeColor = Color.FromArgb(220, 38, 38);
                                    dgvYeni.Rows[i].Cells["StokKarar"].Style.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
                                }
                                else
                                {
                                    dgvYeni.Rows[i].Cells["StokKarar"].Value = depoStok < 60
                                        ? $"⚠ Onay Verilsin mi? (Düşük Stok: {depoStok})"
                                        : $"✅ Onay Verilsin mi? (Stok: {depoStok})";
                                    dgvYeni.Rows[i].Cells["StokKarar"].Style.ForeColor = depoStok < 60 ? Color.FromArgb(217, 119, 6) : Color.FromArgb(2, 132, 199);
                                    dgvYeni.Rows[i].Cells["StokKarar"].Style.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
                                }
                            }
                        }

                        if (dgvYeni.Columns["PersonelAdi"] != null) dgvYeni.Columns["PersonelAdi"].HeaderText = "Personel Adı";
                        if (dgvYeni.Columns["Birim"] != null) dgvYeni.Columns["Birim"].HeaderText = "Birim";
                        if (dgvYeni.Columns["MalzemeAdi"] != null) dgvYeni.Columns["MalzemeAdi"].HeaderText = "Malzeme Adı";
                        if (dgvYeni.Columns["Miktar"] != null) dgvYeni.Columns["Miktar"].HeaderText = "Miktar";
                        if (dgvYeni.Columns["TasitTuru"] != null) dgvYeni.Columns["TasitTuru"].HeaderText = "Taşıt Türü";
                        if (dgvYeni.Columns["KullanimTarihi"] != null) dgvYeni.Columns["KullanimTarihi"].HeaderText = "Görev Tarihi & Saati";
                        if (dgvYeni.Columns["GidilecekYer"] != null) dgvYeni.Columns["GidilecekYer"].HeaderText = "Gidilecek Yer";
                        if (dgvYeni.Columns["GidisAmaci"] != null) dgvYeni.Columns["GidisAmaci"].HeaderText = "Görev Amacı";
                        if (dgvYeni.Columns["YolcuSayisi"] != null) dgvYeni.Columns["YolcuSayisi"].HeaderText = "Yolcu";
                        if (dgvYeni.Columns["AtananPlaka"] != null) dgvYeni.Columns["AtananPlaka"].HeaderText = "Tahsis Edilen Plaka";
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
                using (var baglanti = VeritabaniYardimcisi.YeniBaglantiAc())
                using (var cmd = new SQLiteCommand($"UPDATE {aktifTablo} SET {sutun} = @a WHERE Id = @id", baglanti))
                {
                    cmd.Parameters.AddWithValue("@a", txtYeniAciklama.Text.Trim());
                    cmd.Parameters.AddWithValue("@id", seciliId);
                    cmd.ExecuteNonQuery();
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

            using (var baglanti = VeritabaniYardimcisi.YeniBaglantiAc())
            using (var komut = new SQLiteCommand($"DELETE FROM {aktifTablo} WHERE Id = @id", baglanti))
            {
                komut.Parameters.AddWithValue("@id", seciliId);
                komut.ExecuteNonQuery();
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
            string talepSahibiKadi = dgvYeni.SelectedRows[0].Cells["KullaniciAdi"].Value?.ToString() ?? "";
            string notMetni = txtYoneticiNotu != null ? txtYoneticiNotu.Text.Trim() : "";

            if (eskiDurum == yeniDurum)
            {
                MessageBox.Show($"Bu talep zaten '{yeniDurum}' durumunda.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (yeniDurum == "Reddedildi" && string.IsNullOrWhiteSpace(notMetni))
            {
                MessageBox.Show("Talebi reddetmek için alt kutuya red/iade gerekçesi yazmalısınız!", "Gerekçe Zorunlu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtYoneticiNotu?.Focus();
                return;
            }

            using (var baglanti = VeritabaniYardimcisi.YeniBaglantiAc())
            {
                try
                {
                    // 1. MALZEME TALEBİ ONAYLANIRKEN CANLI STOK KONTROLÜ, DÜŞÜMÜ VE 60 ALTI UYARISI
                    if (aktifTablo == "MalzemeTalepleri" && yeniDurum == "Onaylandı" && eskiDurum != "Onaylandı")
                    {
                        string malzemeAdi = dgvYeni.SelectedRows[0].Cells["MalzemeAdi"].Value?.ToString() ?? "";
                        string miktarMetin = dgvYeni.SelectedRows[0].Cells["Miktar"].Value?.ToString() ?? "0";
                        int dusulecekAdet = int.TryParse(miktarMetin.Split(' ')[0], out int m) ? m : 0;

                        int mevcutStok = 0;
                        using (var sCmd = new SQLiteCommand("SELECT StokMiktari FROM Malzemeler WHERE MalzemeAdi = @ad", baglanti))
                        {
                            sCmd.Parameters.AddWithValue("@ad", malzemeAdi);
                            object sObj = sCmd.ExecuteScalar();
                            if (sObj != null) mevcutStok = Convert.ToInt32(sObj);
                        }

                        if (mevcutStok == 0)
                        {
                            MessageBox.Show($"STOK TÜKENDİ!\n\n'{malzemeAdi}' depoda kalmadığı için (Mevcut: 0) bu talep onaylanamaz. Önce stok girişi yapılmalıdır.", "Stok Tükendi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }

                        if (dusulecekAdet > mevcutStok)
                        {
                            MessageBox.Show($"YETERSİZ STOK!\n\nTalep Edilen: {dusulecekAdet}\nDepo Mevcut Stoğu: {mevcutStok}\n\nStok tamamlanmadan onay verilemez.", "Stok Yetersiz", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }

                        int kalanStok = mevcutStok - dusulecekAdet;

                        using (var stokCmd = new SQLiteCommand("UPDATE Malzemeler SET StokMiktari = @kalan WHERE MalzemeAdi = @ad", baglanti))
                        {
                            stokCmd.Parameters.AddWithValue("@kalan", kalanStok);
                            stokCmd.Parameters.AddWithValue("@ad", malzemeAdi);
                            stokCmd.ExecuteNonQuery();
                        }

                        // Stok 0 ise veya 60'ın altına düştüyse yöneticiye uyarı ver ve duyuruya kaydet
                        if (kalanStok == 0)
                        {
                            using (var duyuruCmd = new SQLiteCommand("INSERT INTO Duyurular (Baslik, Icerik, Tarih) VALUES (@b, @i, @t)", baglanti))
                            {
                                duyuruCmd.Parameters.AddWithValue("@b", $"🚨 STOK TÜKENDİ: {malzemeAdi}");
                                duyuruCmd.Parameters.AddWithValue("@i", $"'{malzemeAdi}' malzemesi son taleple birlikte depoda tamamen tükenmiştir (Stok: 0).");
                                duyuruCmd.Parameters.AddWithValue("@t", DateTime.Now.ToString("yyyy-MM-dd"));
                                duyuruCmd.ExecuteNonQuery();
                            }
                            MessageBox.Show($"🚨 KRİTİK STOK UYARISI:\n\n'{malzemeAdi}' stoğu bu onayla birlikte tamamen TÜKENDİ (Kalan Stok: 0)!", "Stok Tükendi Uyarısı", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                        else if (kalanStok < 60)
                        {
                            using (var duyuruCmd = new SQLiteCommand("INSERT INTO Duyurular (Baslik, Icerik, Tarih) VALUES (@b, @i, @t)", baglanti))
                            {
                                duyuruCmd.Parameters.AddWithValue("@b", $"⚠ DÜŞÜK STOK UYARISI (<60): {malzemeAdi}");
                                duyuruCmd.Parameters.AddWithValue("@i", $"'{malzemeAdi}' stoğu 60 kritik eşiğinin altına düştü! Güncel kalan stok: {kalanStok}.");
                                duyuruCmd.Parameters.AddWithValue("@t", DateTime.Now.ToString("yyyy-MM-dd"));
                                duyuruCmd.ExecuteNonQuery();
                            }
                            MessageBox.Show($"⚠ YÖNETİCİ STOK UYARISI:\n\n'{malzemeAdi}' malzemesinin stoğu 60'ın altına düştü!\nGüncel Kalan Stok: {kalanStok}", "Kritik Stok Eşiği (<60)", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                    }

                    // 1B. DAHA ÖNCE ONAYLANAN MALZEME TALEBİ SONRADAN REDDEDİLİRSE STOĞU İADE ET
                    if (aktifTablo == "MalzemeTalepleri" && yeniDurum == "Reddedildi" && eskiDurum == "Onaylandı")
                    {
                        string malzemeAdi = dgvYeni.SelectedRows[0].Cells["MalzemeAdi"].Value?.ToString() ?? "";
                        string miktarMetin = dgvYeni.SelectedRows[0].Cells["Miktar"].Value?.ToString() ?? "0";
                        int iadeAdet = int.TryParse(miktarMetin.Split(' ')[0], out int m) ? m : 0;

                        if (iadeAdet > 0)
                        {
                            using (var iadeCmd = new SQLiteCommand("UPDATE Malzemeler SET StokMiktari = StokMiktari + @adet WHERE MalzemeAdi = @ad", baglanti))
                            {
                                iadeCmd.Parameters.AddWithValue("@adet", iadeAdet);
                                iadeCmd.Parameters.AddWithValue("@ad", malzemeAdi);
                                iadeCmd.ExecuteNonQuery();
                            }
                        }
                    }

                    // 2. TAŞIT TALEBİ ONAYLANIRKEN MÜSAİT PLAKA TAHSİSİ
                    string atananPlaka = "";
                    string atananPlakaBilgisi = "";
                    if (aktifTablo == "TasitTalepleri" && yeniDurum == "Onaylandı" && eskiDurum != "Onaylandı")
                    {
                        string tasitTuru = dgvYeni.SelectedRows[0].Cells["TasitTuru"].Value?.ToString() ?? "";
                        string bitisZamani = dgvYeni.SelectedRows[0].Cells["BitisSaati"]?.Value?.ToString() ?? "";

                        using (var bulCmd = new SQLiteCommand("SELECT Plaka FROM Araclar WHERE AracTuru = @tur AND Durum = 'Müsait' LIMIT 1", baglanti))
                        {
                            bulCmd.Parameters.AddWithValue("@tur", tasitTuru);
                            object res = bulCmd.ExecuteScalar();
                            if (res == null)
                            {
                                MessageBox.Show($"Onay işlemi durduruldu! Şu anda '{tasitTuru}' kategorisinde müsait araç kalmamıştır.", "Müsait Araç Yok", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                return;
                            }
                            atananPlaka = res.ToString();
                        }

                        using (var aracCmd = new SQLiteCommand("UPDATE Araclar SET Durum = 'Görevde', GorevBitisZamani = @bitis WHERE Plaka = @p", baglanti))
                        {
                            aracCmd.Parameters.AddWithValue("@bitis", bitisZamani);
                            aracCmd.Parameters.AddWithValue("@p", atananPlaka);
                            aracCmd.ExecuteNonQuery();
                        }
                        atananPlakaBilgisi = $"\n({atananPlaka} plakalı '{tasitTuru}' tahsis edildi. Bitiş: {bitisZamani})";
                    }

                    // 3. DAHA ÖNCE ONAYLANAN TAŞIT TALEBİ SONRADAN REDDEDİLİRSE TAHSİS EDİLEN PLAKAYI BOŞA ÇIKAR
                    if (aktifTablo == "TasitTalepleri" && yeniDurum == "Reddedildi" && eskiDurum == "Onaylandı")
                    {
                        string mevcutPlaka = dgvYeni.Columns.Contains("AtananPlaka")
                            ? (dgvYeni.SelectedRows[0].Cells["AtananPlaka"].Value?.ToString() ?? "")
                            : "";

                        if (!string.IsNullOrEmpty(mevcutPlaka))
                        {
                            using (var aracCmd = new SQLiteCommand("UPDATE Araclar SET Durum = 'Müsait', GorevBitisZamani = NULL WHERE Plaka = @p", baglanti))
                            {
                                aracCmd.Parameters.AddWithValue("@p", mevcutPlaka);
                                aracCmd.ExecuteNonQuery();
                            }
                        }
                    }

                    string sql = aktifTablo == "TasitTalepleri"
                        ? "UPDATE TasitTalepleri SET Durum = @durum, YoneticiNotu = @not, AtananPlaka = CASE WHEN @plaka != '' THEN @plaka ELSE NULL END WHERE Id = @id"
                        : "UPDATE MalzemeTalepleri SET Durum = @durum, YoneticiNotu = @not WHERE Id = @id";

                    using (var komut = new SQLiteCommand(sql, baglanti))
                    {
                        komut.Parameters.AddWithValue("@durum", yeniDurum);
                        komut.Parameters.AddWithValue("@not", notMetni);
                        if (aktifTablo == "TasitTalepleri")
                            komut.Parameters.AddWithValue("@plaka", yeniDurum == "Onaylandı" ? atananPlaka : "");
                        komut.Parameters.AddWithValue("@id", seciliId);
                        komut.ExecuteNonQuery();
                    }

                    // 4. TALEP SAHİBİNİN KULLANICI EKRANINA OTOMATİK ONAY/RED BİLDİRİMİ DÜŞÜR
                    if (yeniDurum == "Onaylandı" || yeniDurum == "Reddedildi")
                    {
                        // ... mevcut bildirim INSERT kodu burada kalsın
                    }
                    string talepTuruAd = aktifTablo == "MalzemeTalepleri" ? "Malzeme Talebi" : "Taşıt Talebi";
                    string detayMetni = aktifTablo == "MalzemeTalepleri"
                        ? $"{dgvYeni.SelectedRows[0].Cells["MalzemeAdi"].Value} ({dgvYeni.SelectedRows[0].Cells["Miktar"].Value})"
                        : $"{dgvYeni.SelectedRows[0].Cells["TasitTuru"].Value} - {dgvYeni.SelectedRows[0].Cells["GidilecekYer"].Value}" +
                          (yeniDurum == "Onaylandı" && !string.IsNullOrEmpty(atananPlaka) ? $" [Plaka: {atananPlaka}]" : "");

                    using (var bildirimCmd = new SQLiteCommand(@"INSERT INTO KullaniciBildirimleri 
                        (HedefKullanici, TalepTuru, TalepDetay, SonucDurum, YoneticiNotu, TarihSaat, OkunduMu) 
                        VALUES (@hedef, @tur, @detay, @durum, @not, @ts, 0)", baglanti))
                    {
                        bildirimCmd.Parameters.AddWithValue("@hedef", talepSahibiKadi);
                        bildirimCmd.Parameters.AddWithValue("@tur", talepTuruAd);
                        bildirimCmd.Parameters.AddWithValue("@detay", detayMetni);
                        bildirimCmd.Parameters.AddWithValue("@durum", yeniDurum);
                        bildirimCmd.Parameters.AddWithValue("@not", string.IsNullOrEmpty(notMetni) ? "-" : notMetni);
                        bildirimCmd.Parameters.AddWithValue("@ts", DateTime.Now.ToString("yyyy-MM-dd HH:mm"));
                        bildirimCmd.ExecuteNonQuery();
                    }

                    if (txtYoneticiNotu != null) txtYoneticiNotu.Clear();
                    VeritabaniYardimcisi.LogKaydet($"Talep '{yeniDurum}' olarak güncellendi. {atananPlakaBilgisi.Trim()}");
                    MessageBox.Show($"Talep '{yeniDurum}' olarak güncellendi ve talep sahibinin ekranına bildirimi iletildi!{atananPlakaBilgisi}", "İşlem Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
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