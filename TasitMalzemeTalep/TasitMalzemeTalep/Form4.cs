using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.Windows.Forms;

namespace TasitMalzemeTalep
{
    public partial class Form4 : Form
    {
        private TextBox txtPersonelBilgi, txtBirimBilgi, txtGidilecekYerYeni, txtGidisAmaciYeni;
        private ComboBox cmbTasitTuruYeni;
        private DateTimePicker dtpGorevTarihi, dtpBaslangicSaati, dtpBitisSaati;
        private NumericUpDown numYolcuSayisi;
        private Panel pnlMusaitlikKutusu;
        private Label lblMusaitlikBilgi;
        private DataGridView dgvSonTasitTaleplerim;

        private bool uygunAracVarMi = false;

        public Form4()
        {
            InitializeComponent();
            this.Controls.Clear();

            this.BackColor = TemaYardimcisi.DisArkaPlan;
            this.FormBorderStyle = FormBorderStyle.None;

            ArayuzuOlustur();
            CanliUygunlukKontrolEt();
            KisiselTasitGecmisiniYukle();
        }

        private void ArayuzuOlustur()
        {
            // Üst Başlık Bandı
            Panel ustBanner = new Panel()
            {
                Dock = DockStyle.Top,
                Height = 58,
                BackColor = TemaYardimcisi.KoyuLacivert,
                Padding = new Padding(25, 0, 25, 0)
            };
            ustBanner.Controls.Add(new Label()
            {
                Text = "AKILLI TAŞIT REZERVASYON FORMU — Tarih/Saat Çakışma Kontrolü ve Filo Kapasite Eşleştirme",
                Font = new Font("Segoe UI", 12.5F, FontStyle.Bold),
                ForeColor = Color.White,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft
            });

            // Ana Bölünmüş Alan (Sol: Rezervasyon Formu %62, Sağ: Hızlı Tekrar & Geçmiş %38)
            TableLayoutPanel anaSplit = new TableLayoutPanel()
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(22),
                ColumnCount = 2,
                RowCount = 1
            };
            anaSplit.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 62F));
            anaSplit.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 38F));

            // ================= SOL KART: REZERVASYON FORMU =================
            Panel solKart = new Panel()
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Margin = new Padding(0, 0, 10, 0),
                Padding = new Padding(24)
            };

            TableLayoutPanel formGrid = new TableLayoutPanel()
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 7
            };
            formGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            formGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            formGrid.RowStyles.Add(new RowStyle(SizeType.Absolute, 62F)); // 0: Personel & Birim
            formGrid.RowStyles.Add(new RowStyle(SizeType.Absolute, 62F)); // 1: Taşıt Türü & Yolcu Sayısı
            formGrid.RowStyles.Add(new RowStyle(SizeType.Absolute, 62F)); // 2: Görev Tarihi & Çıkış-Dönüş Saatleri
            formGrid.RowStyles.Add(new RowStyle(SizeType.Absolute, 62F)); // 3: Gidilecek Yer (Tam Genişlik)
            formGrid.RowStyles.Add(new RowStyle(SizeType.Absolute, 54F)); // 4: Canlı Çakışma & Filo Uygunluk Bandı
            formGrid.RowStyles.Add(new RowStyle(SizeType.Percent, 100F)); // 5: Görev Amacı
            formGrid.RowStyles.Add(new RowStyle(SizeType.Absolute, 52F)); // 6: Butonlar

            // Satır 0: Personel & Birim
            string aktifAd = string.IsNullOrEmpty(VeritabaniYardimcisi.AktifAdSoyad) ? "Zilan Uzuğ" : VeritabaniYardimcisi.AktifAdSoyad;
            string aktifBirim = string.IsNullOrEmpty(VeritabaniYardimcisi.AktifBirim) ? "Yönetim / Müdürlük" : VeritabaniYardimcisi.AktifBirim;

            txtPersonelBilgi = SabitKutu(aktifAd);
            formGrid.Controls.Add(AlanKapsayici("Talep Eden Personel:", txtPersonelBilgi, new Padding(0, 0, 12, 0)), 0, 0);

            txtBirimBilgi = SabitKutu(aktifBirim);
            formGrid.Controls.Add(AlanKapsayici("Bağlı Birim / Şube:", txtBirimBilgi, new Padding(12, 0, 0, 0)), 1, 0);

            // Satır 1: Taşıt Türü & Yolcu Sayısı
            cmbTasitTuruYeni = new ComboBox() { DropDownStyle = ComboBoxStyle.DropDownList, Dock = DockStyle.Fill, Font = new Font("Segoe UI", 10F) };
            cmbTasitTuruYeni.Items.AddRange(new string[] { "Binek Araç", "Pick-up / Arazi Aracı", "Minibüs / Servis", "Kamyonet / Panelvan" });
            cmbTasitTuruYeni.SelectedIndex = 0;
            cmbTasitTuruYeni.SelectedIndexChanged += (s, e) => CanliUygunlukKontrolEt();
            formGrid.Controls.Add(AlanKapsayici("Talep Edilen Taşıt Türü:", cmbTasitTuruYeni, new Padding(0, 0, 12, 0)), 0, 1);

            numYolcuSayisi = new NumericUpDown() { Minimum = 1, Maximum = 45, Value = 1, Dock = DockStyle.Fill, Font = new Font("Segoe UI", 10.5F) };
            numYolcuSayisi.ValueChanged += (s, e) => CanliUygunlukKontrolEt();
            formGrid.Controls.Add(AlanKapsayici("Yolcu Sayısı (Şoför Dahil):", numYolcuSayisi, new Padding(12, 0, 0, 0)), 1, 1);

            // Satır 2: Görev Tarihi & Çıkış / Dönüş Saati
            dtpGorevTarihi = new DateTimePicker()
            {
                Format = DateTimePickerFormat.Short,
                MinDate = DateTime.Today,
                Value = DateTime.Today,
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 10F)
            };
            dtpGorevTarihi.ValueChanged += (s, e) => CanliUygunlukKontrolEt();
            formGrid.Controls.Add(AlanKapsayici("Görev Tarihi:", dtpGorevTarihi, new Padding(0, 0, 12, 0)), 0, 2);

            TableLayoutPanel saatGrid = new TableLayoutPanel() { Dock = DockStyle.Fill, Margin = new Padding(12, 0, 0, 0), ColumnCount = 2, RowCount = 1 };
            saatGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            saatGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));

            dtpBaslangicSaati = new DateTimePicker()
            {
                Format = DateTimePickerFormat.Custom,
                CustomFormat = "HH:mm",
                ShowUpDown = true,
                Value = DateTime.Today.AddHours(DateTime.Now.Hour + 1),
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 10F)
            };
            dtpBaslangicSaati.ValueChanged += (s, e) => CanliUygunlukKontrolEt();
            saatGrid.Controls.Add(AlanKapsayici("Çıkış Saati:", dtpBaslangicSaati, new Padding(0, 0, 6, 0)), 0, 0);

            dtpBitisSaati = new DateTimePicker()
            {
                Format = DateTimePickerFormat.Custom,
                CustomFormat = "HH:mm",
                ShowUpDown = true,
                Value = DateTime.Today.AddHours(Math.Min(23, DateTime.Now.Hour + 3)),
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 10F)
            };
            dtpBitisSaati.ValueChanged += (s, e) => CanliUygunlukKontrolEt();
            saatGrid.Controls.Add(AlanKapsayici("Tahmini Dönüş:", dtpBitisSaati, new Padding(6, 0, 0, 0)), 1, 0);

            formGrid.Controls.Add(saatGrid, 1, 2);

            // Satır 3: Gidilecek Yer / Güzergâh
            txtGidilecekYerYeni = new TextBox()
            {
                PlaceholderText = "Örn: Van Bölge Müdürlüğü / İl Özel İdaresi / Şantiye Sahası...",
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 10F),
                BorderStyle = BorderStyle.FixedSingle
            };
            Panel pnlYer = AlanKapsayici("Gidilecek Yer / Görev Güzergâhı:", txtGidilecekYerYeni, new Padding(0, 0, 0, 0));
            formGrid.Controls.Add(pnlYer, 0, 3);
            formGrid.SetColumnSpan(pnlYer, 2);

            // Satır 4: Canlı Çakışma ve Filo Uygunluk Bandı
            pnlMusaitlikKutusu = new Panel()
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(0, 6, 0, 6),
                BackColor = Color.FromArgb(241, 245, 249),
                Padding = new Padding(14, 0, 14, 0)
            };
            lblMusaitlikBilgi = new Label()
            {
                Text = "ℹ️ Tarih, saat ve yolcu sayısına göre uygun filo araçları sorgulanıyor...",
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                ForeColor = TemaYardimcisi.KoyuYazi,
                TextAlign = ContentAlignment.MiddleLeft
            };
            pnlMusaitlikKutusu.Controls.Add(lblMusaitlikBilgi);
            formGrid.Controls.Add(pnlMusaitlikKutusu, 0, 4);
            formGrid.SetColumnSpan(pnlMusaitlikKutusu, 2);

            // Satır 5: Görev Amacı / Açıklama
            txtGidisAmaciYeni = new TextBox()
            {
                Multiline = true,
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 10F),
                BorderStyle = BorderStyle.FixedSingle
            };
            Panel pnlAmac = AlanKapsayici("Görev Amacı ve Detaylı Açıklama:", txtGidisAmaciYeni, new Padding(0, 4, 0, 8));
            formGrid.Controls.Add(pnlAmac, 0, 5);
            formGrid.SetColumnSpan(pnlAmac, 2);

            // Satır 6: Butonlar
            FlowLayoutPanel pnlButonlar = new FlowLayoutPanel() { Dock = DockStyle.Fill, FlowDirection = FlowDirection.RightToLeft, Padding = new Padding(0, 6, 0, 0) };

            Button btnKaydet = new Button()
            {
                Text = "✔  Taşıt Rezervasyon Talebi Gönder",
                Size = new Size(265, 42),
                FlatStyle = FlatStyle.Flat,
                FlatAppearance = { BorderSize = 0 },
                BackColor = TemaYardimcisi.TmtysMavi,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Cursor = Cursors.Hand,
                Margin = new Padding(10, 0, 0, 0)
            };
            btnKaydet.Click += TasitTalebiKaydet;

            Button btnTemizle = new Button()
            {
                Text = "Temizle",
                Size = new Size(125, 42),
                FlatStyle = FlatStyle.Flat,
                FlatAppearance = { BorderSize = 0 },
                BackColor = Color.FromArgb(100, 116, 139),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnTemizle.Click += (s, e) => FormuSifirla();

            pnlButonlar.Controls.Add(btnKaydet);
            pnlButonlar.Controls.Add(btnTemizle);
            formGrid.Controls.Add(pnlButonlar, 0, 6);
            formGrid.SetColumnSpan(pnlButonlar, 2);

            solKart.Controls.Add(formGrid);

            // ================= SAĞ KART: SON TAŞIT TALEPLERİM =================
            Panel sagKart = new Panel()
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Margin = new Padding(10, 0, 0, 0),
                Padding = new Padding(20)
            };

            Label lblSagBaslik = new Label()
            {
                Text = "⚡ Son Taşıt Taleplerim",
                Font = new Font("Segoe UI", 11.5F, FontStyle.Bold),
                ForeColor = TemaYardimcisi.KoyuYazi,
                Dock = DockStyle.Top,
                Height = 32
            };

            Label lblSagAlt = new Label()
            {
                Text = "Sık gidilen bir görevi seçip tek tıkla forma aktarabilirsiniz.",
                Font = new Font("Segoe UI", 8.5F),
                ForeColor = Color.FromArgb(100, 116, 139),
                Dock = DockStyle.Top,
                Height = 24
            };

            Button btnTekrarla = new Button()
            {
                Text = "🔄  Seçili Görevi Forma Aktar (Hızlı Tekrar)",
                Dock = DockStyle.Bottom,
                Height = 42,
                FlatStyle = FlatStyle.Flat,
                FlatAppearance = { BorderSize = 0 },
                BackColor = Color.FromArgb(16, 185, 129),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnTekrarla.Click += SeciliTasitTalebiniAktar;

            dgvSonTasitTaleplerim = new DataGridView()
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
                EnableHeadersVisualStyles = false,
                ColumnHeadersHeight = 36
            };
            dgvSonTasitTaleplerim.ColumnHeadersDefaultCellStyle.BackColor = TemaYardimcisi.KoyuLacivert;
            dgvSonTasitTaleplerim.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvSonTasitTaleplerim.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dgvSonTasitTaleplerim.DefaultCellStyle.Font = new Font("Segoe UI", 9F);

            Panel tabloSarici = new Panel() { Dock = DockStyle.Fill, Padding = new Padding(0, 8, 0, 12) };
            tabloSarici.Controls.Add(dgvSonTasitTaleplerim);

            sagKart.Controls.Add(tabloSarici);
            sagKart.Controls.Add(btnTekrarla);
            sagKart.Controls.Add(lblSagAlt);
            sagKart.Controls.Add(lblSagBaslik);

            anaSplit.Controls.Add(solKart, 0, 0);
            anaSplit.Controls.Add(sagKart, 1, 0);

            this.Controls.Add(anaSplit);
            this.Controls.Add(ustBanner);
        }

        // Tarih-Saat Aralığı Çakışma ve Kapasite Kontrol Motoru
        private void CanliUygunlukKontrolEt()
        {
            uygunAracVarMi = false;
            string secilenTur = cmbTasitTuruYeni.Text;
            int yolcu = (int)numYolcuSayisi.Value;

            DateTime tarih = dtpGorevTarihi.Value.Date;
            DateTime baslangic = tarih.Add(dtpBaslangicSaati.Value.TimeOfDay);
            DateTime bitis = tarih.Add(dtpBitisSaati.Value.TimeOfDay);

            if (bitis <= baslangic)
            {
                pnlMusaitlikKutusu.BackColor = Color.FromArgb(254, 226, 226);
                lblMusaitlikBilgi.ForeColor = Color.FromArgb(185, 28, 28);
                lblMusaitlikBilgi.Text = "✖ GEÇERSİZ SAAT ARALIĞI: Tahmini dönüş saati, çıkış saatinden ileri bir saat olmalıdır!";
                return;
            }

            string basStr = baslangic.ToString("yyyy-MM-dd HH:mm");
            string bitStr = bitis.ToString("yyyy-MM-dd HH:mm");

            List<string> uygunPlakalar = new List<string>();
            int turdekiToplamArac = 0;

            using (var bag = new SQLiteConnection(VeritabaniYardimcisi.BaglantiCumlesi))
            {
                try
                {
                    bag.Open();

                    // 1. Bakımda olmayan ve yolcu kapasitesi yeterli olan araçları getir
                    string aracSql = @"SELECT Plaka, Model, IFNULL(Kapasite, 4) AS Kapasite 
                                       FROM Araclar 
                                       WHERE AracTuru = @tur AND Durum != 'Bakımda'";

                    List<(string Plaka, string Model, int Kapasite)> adayAraclar = new List<(string, string, int)>();
                    using (var cmd = new SQLiteCommand(aracSql, bag))
                    {
                        cmd.Parameters.AddWithValue("@tur", secilenTur);
                        using (var rdr = cmd.ExecuteReader())
                        {
                            while (rdr.Read())
                            {
                                turdekiToplamArac++;
                                int kap = Convert.ToInt32(rdr["Kapasite"]);
                                if (kap >= yolcu)
                                    adayAraclar.Add((rdr["Plaka"].ToString(), rdr["Model"]?.ToString() ?? "", kap));
                            }
                        }
                    }

                    if (turdekiToplamArac == 0)
                    {
                        pnlMusaitlikKutusu.BackColor = Color.FromArgb(254, 243, 199);
                        lblMusaitlikBilgi.ForeColor = Color.FromArgb(146, 64, 14);
                        lblMusaitlikBilgi.Text = $"⚠ FİLO UYARISI: Envanterde aktif '{secilenTur}' bulunmuyor (veya bakımda).";
                        return;
                    }

                    if (adayAraclar.Count == 0)
                    {
                        pnlMusaitlikKutusu.BackColor = Color.FromArgb(254, 226, 226);
                        lblMusaitlikBilgi.ForeColor = Color.FromArgb(185, 28, 28);
                        lblMusaitlikBilgi.Text = $"⚠ KAPASİTE YETERSİZ: '{secilenTur}' araçları {yolcu} yolcu için yetersiz! Daha büyük araç seçiniz.";
                        return;
                    }

                    // 2. Seçilen saat aralığında onaylanmış çakışan görevi olan plakaları ele
                    foreach (var arac in adayAraclar)
                    {
                        string cakismaSql = @"SELECT COUNT(*) FROM TasitTalepleri 
                                              WHERE Durum = 'Onaylandı' 
                                                AND AtananPlaka = @plaka 
                                                AND BaslangicZamani < @bitis 
                                                AND BitisSaati > @baslangic";
                        using (var cCmd = new SQLiteCommand(cakismaSql, bag))
                        {
                            cCmd.Parameters.AddWithValue("@plaka", arac.Plaka);
                            cCmd.Parameters.AddWithValue("@baslangic", basStr);
                            cCmd.Parameters.AddWithValue("@bitis", bitStr);
                            long cakisma = (long)cCmd.ExecuteScalar();
                            if (cakisma == 0)
                                uygunPlakalar.Add($"{arac.Plaka} ({arac.Kapasite} Kişilik)");
                        }
                    }

                    if (uygunPlakalar.Count > 0)
                    {
                        uygunAracVarMi = true;
                        pnlMusaitlikKutusu.BackColor = Color.FromArgb(220, 252, 231);
                        lblMusaitlikBilgi.ForeColor = Color.FromArgb(22, 101, 52);
                        lblMusaitlikBilgi.Text = $"✔ REZERVASYONA UYGUN ({uygunPlakalar.Count} Araç Müsait): {string.Join(", ", uygunPlakalar)}";
                    }
                    else
                    {
                        pnlMusaitlikKutusu.BackColor = Color.FromArgb(254, 243, 199);
                        lblMusaitlikBilgi.ForeColor = Color.FromArgb(146, 64, 14);
                        lblMusaitlikBilgi.Text = $"⏳ SAAT ÇAKIŞMASI: Seçilen saat aralığında tüm '{secilenTur}' araçları başka görevde!";
                    }
                }
                catch { }
            }
        }

        private void KisiselTasitGecmisiniYukle()
        {
            string aktifKisi = string.IsNullOrEmpty(VeritabaniYardimcisi.AktifKullaniciAdi) ? "zilan" : VeritabaniYardimcisi.AktifKullaniciAdi;
            using (var bag = new SQLiteConnection(VeritabaniYardimcisi.BaglantiCumlesi))
            {
                try
                {
                    bag.Open();
                    string sql = "SELECT TasitTuru AS 'Taşıt', GidilecekYer AS 'Güzergâh', YolcuSayisi AS 'Yolcu', Durum FROM TasitTalepleri WHERE KullaniciAdi = @k ORDER BY Id DESC LIMIT 15";
                    using (var adp = new SQLiteDataAdapter(sql, bag))
                    {
                        adp.SelectCommand.Parameters.AddWithValue("@k", aktifKisi);
                        DataTable dt = new DataTable();
                        adp.Fill(dt);
                        dgvSonTasitTaleplerim.DataSource = dt;
                    }
                }
                catch { }
            }
        }

        private void SeciliTasitTalebiniAktar(object sender, EventArgs e)
        {
            if (dgvSonTasitTaleplerim.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen sağdaki tablodan tekrarlamak istediğiniz görevi seçiniz!", "Seçim Yok", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string tur = dgvSonTasitTaleplerim.SelectedRows[0].Cells["Taşıt"].Value?.ToString() ?? "";
            string yer = dgvSonTasitTaleplerim.SelectedRows[0].Cells["Güzergâh"].Value?.ToString() ?? "";
            int yolcu = Convert.ToInt32(dgvSonTasitTaleplerim.SelectedRows[0].Cells["Yolcu"].Value ?? 1);

            int idx = cmbTasitTuruYeni.Items.IndexOf(tur);
            if (idx >= 0) cmbTasitTuruYeni.SelectedIndex = idx;
            txtGidilecekYerYeni.Text = yer;
            numYolcuSayisi.Value = Math.Max(1, Math.Min(45, yolcu));
            txtGidisAmaciYeni.Text = "Planlı kurum görevi (Önceki güzergâh tekrarı).";
        }

        private void TasitTalebiKaydet(object sender, EventArgs e)
        {
            DateTime tarih = dtpGorevTarihi.Value.Date;
            DateTime baslangic = tarih.Add(dtpBaslangicSaati.Value.TimeOfDay);
            DateTime bitis = tarih.Add(dtpBitisSaati.Value.TimeOfDay);

            if (bitis <= baslangic)
            {
                MessageBox.Show("Tahmini dönüş saati, çıkış saatinden sonra olmalıdır!", "Saat Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtGidilecekYerYeni.Text) || string.IsNullOrWhiteSpace(txtGidisAmaciYeni.Text))
            {
                MessageBox.Show("Lütfen gidilecek yer ve görev amacı alanlarını doldurunuz!", "Eksik Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!uygunAracVarMi)
            {
                if (MessageBox.Show("Seçilen saat aralığında veya yolcu kapasitesinde şu an boşta araç görünmüyor. Yine de onay sırasına talep göndermek istiyor musunuz?", "Çakışma / Kapasite Uyarısı", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                    return;
            }

            string baslangicStr = baslangic.ToString("yyyy-MM-dd HH:mm");
            string bitisStr = bitis.ToString("yyyy-MM-dd HH:mm");
            string kullanimGosterim = $"{baslangic:dd.MM.yyyy HH:mm} - {bitis:HH:mm}";
            string aktifKisi = string.IsNullOrEmpty(VeritabaniYardimcisi.AktifKullaniciAdi) ? "zilan" : VeritabaniYardimcisi.AktifKullaniciAdi;

            using (var bag = new SQLiteConnection(VeritabaniYardimcisi.BaglantiCumlesi))
            {
                try
                {
                    bag.Open();
                    string sql = @"INSERT INTO TasitTalepleri 
                        (KullaniciAdi, PersonelAdi, Birim, TasitTuru, KullanimTarihi, BaslangicZamani, BitisSaati, AtananPlaka, GidilecekYer, GidisAmaci, YolcuSayisi, Durum, YoneticiNotu, Tarih) 
                        VALUES (@kadi, @personel, @birim, @tur, @ktarih, @baslangic, @bitis, '', @yer, @amac, @yolcu, 'Beklemede', '', @tarih)";

                    using (var cmd = new SQLiteCommand(sql, bag))
                    {
                        cmd.Parameters.AddWithValue("@kadi", aktifKisi);
                        cmd.Parameters.AddWithValue("@personel", txtPersonelBilgi.Text);
                        cmd.Parameters.AddWithValue("@birim", txtBirimBilgi.Text);
                        cmd.Parameters.AddWithValue("@tur", cmbTasitTuruYeni.Text);
                        cmd.Parameters.AddWithValue("@ktarih", kullanimGosterim);
                        cmd.Parameters.AddWithValue("@baslangic", baslangicStr);
                        cmd.Parameters.AddWithValue("@bitis", bitisStr);
                        cmd.Parameters.AddWithValue("@yer", txtGidilecekYerYeni.Text.Trim());
                        cmd.Parameters.AddWithValue("@amac", txtGidisAmaciYeni.Text.Trim());
                        cmd.Parameters.AddWithValue("@yolcu", (int)numYolcuSayisi.Value);
                        cmd.Parameters.AddWithValue("@tarih", DateTime.Now.ToString("yyyy-MM-dd"));
                        cmd.ExecuteNonQuery();
                    }

                    VeritabaniYardimcisi.LogKaydet($"Taşıt rezervasyon talebi oluşturuldu: {cmbTasitTuruYeni.Text} -> {txtGidilecekYerYeni.Text.Trim()} ({kullanimGosterim})");
                    MessageBox.Show($"Taşıt rezervasyon talebiniz oluşturuldu!\nGörev Zamanı: {kullanimGosterim}\nOnaylandığında müsait plaka otomatik tahsis edilecektir.", "Rezervasyon İletildi", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    FormuSifirla();
                    CanliUygunlukKontrolEt();
                    KisiselTasitGecmisiniYukle();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Kayıt hatası: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void FormuSifirla()
        {
            cmbTasitTuruYeni.SelectedIndex = 0;
            numYolcuSayisi.Value = 1;
            dtpGorevTarihi.Value = DateTime.Today;
            txtGidilecekYerYeni.Clear();
            txtGidisAmaciYeni.Clear();
        }

        private TextBox SabitKutu(string deger)
        {
            return new TextBox()
            {
                Text = deger,
                ReadOnly = true,
                BackColor = Color.FromArgb(241, 245, 249),
                BorderStyle = BorderStyle.FixedSingle,
                Font = new Font("Segoe UI", 10F),
                Dock = DockStyle.Fill
            };
        }

        private Panel AlanKapsayici(string etiket, Control kontrol, Padding margin)
        {
            Panel p = new Panel() { Dock = DockStyle.Fill, Margin = margin };
            Label lbl = new Label()
            {
                Text = etiket,
                Dock = DockStyle.Top,
                Height = 22,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                ForeColor = TemaYardimcisi.KoyuYazi
            };
            p.Controls.Add(kontrol);
            p.Controls.Add(lbl);
            kontrol.BringToFront();
            return p;
        }

        private void Form4_Load(object sender, EventArgs e) { }
        private void btnTasitTalep_Click(object sender, EventArgs e) { }
    }
}