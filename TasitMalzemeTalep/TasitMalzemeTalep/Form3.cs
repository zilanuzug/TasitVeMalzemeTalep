using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.Windows.Forms;

namespace TasitMalzemeTalep
{
    public partial class Form3 : Form
    {
        private string baglantiCumlesi = "Data Source=TalepSistemi.db;Version=3;";

        private TextBox txtTalepNo, txtTalepTarihi, txtPersonelBilgi, txtBirimBilgi, txtOzelMalzeme, txtAciklamaYeni;
        private ComboBox cmbMalzemeSecim, cmbAciliyet, cmbBirimSecim;
        private NumericUpDown numMiktar;
        private Panel pnlStokDurumKutusu, pnlOzelMalzeme;
        private Label lblStokCanliBilgi;
        private DataGridView dgvSonTaleplerim;

        private class StokKalemi
        {
            public string Ad { get; set; }
            public int MevcutStok { get; set; }
            public int KritikSeviye { get; set; }
            public string Birim { get; set; }
            public override string ToString() => $"{Ad}  (Depo: {MevcutStok} {Birim})";
        }

        private List<StokKalemi> stokListesi = new List<StokKalemi>();

        public Form3()
        {
            InitializeComponent();
            this.Controls.Clear();

            this.BackColor = TemaYardimcisi.DisArkaPlan;
            this.FormBorderStyle = FormBorderStyle.None;

            ArayuzuOlustur();
            DepoMalzemeleriniYukle();
            KisiselGecmisiYukle();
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
                Text = "AKILLI MALZEME TALEP FORMU — Canlı Depo Stok Kontrolü ve Otomatik Tedarik Entegrasyonu",
                Font = new Font("Segoe UI", 12.5F, FontStyle.Bold),
                ForeColor = Color.White,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft
            });

            // Ana Bölünmüş Alan (Sol: Talep Formu %62, Sağ: Hızlı Tekrar & Geçmiş %38)
            TableLayoutPanel anaSplit = new TableLayoutPanel()
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(22),
                ColumnCount = 2,
                RowCount = 1
            };
            anaSplit.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 62F));
            anaSplit.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 38F));

            // ================= SOL KART: TALEP FORMU =================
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
            formGrid.RowStyles.Add(new RowStyle(SizeType.Absolute, 64F)); // 0: Talep No & Tarih
            formGrid.RowStyles.Add(new RowStyle(SizeType.Absolute, 64F)); // 1: Personel & Birim
            formGrid.RowStyles.Add(new RowStyle(SizeType.Absolute, 64F)); // 2: Malzeme Seçimi & Aciliyet
            formGrid.RowStyles.Add(new RowStyle(SizeType.Absolute, 64F)); // 3: Miktar/Birim & Liste Dışı Malzeme
            formGrid.RowStyles.Add(new RowStyle(SizeType.Absolute, 52F)); // 4: Canlı Stok Durum Bandı
            formGrid.RowStyles.Add(new RowStyle(SizeType.Percent, 100F)); // 5: Açıklama
            formGrid.RowStyles.Add(new RowStyle(SizeType.Absolute, 52F)); // 6: Butonlar

            // Satır 0
            txtTalepNo = SabitKutu("Otomatik Oluşturulur");
            formGrid.Controls.Add(AlanKapsayici("Talep Kayıt No:", txtTalepNo, new Padding(0, 0, 12, 0)), 0, 0);

            txtTalepTarihi = SabitKutu(DateTime.Now.ToString("yyyy-MM-dd"));
            formGrid.Controls.Add(AlanKapsayici("Talep Tarihi:", txtTalepTarihi, new Padding(12, 0, 0, 0)), 1, 0);

            // Satır 1
            string aktifAd = string.IsNullOrEmpty(VeritabaniYardimcisi.AktifAdSoyad) ? "Zilan Uzuğ" : VeritabaniYardimcisi.AktifAdSoyad;
            string aktifBirim = string.IsNullOrEmpty(VeritabaniYardimcisi.AktifBirim) ? "Yönetim / Müdürlük" : VeritabaniYardimcisi.AktifBirim;

            txtPersonelBilgi = SabitKutu(aktifAd);
            formGrid.Controls.Add(AlanKapsayici("Talep Eden Personel:", txtPersonelBilgi, new Padding(0, 0, 12, 0)), 0, 1);

            txtBirimBilgi = SabitKutu(aktifBirim);
            formGrid.Controls.Add(AlanKapsayici("Bağlı Birim / Şube:", txtBirimBilgi, new Padding(12, 0, 0, 0)), 1, 1);

            // Satır 2: Depodan Malzeme Seçimi & Aciliyet Durumu
            cmbMalzemeSecim = new ComboBox() { DropDownStyle = ComboBoxStyle.DropDownList, Dock = DockStyle.Fill, Font = new Font("Segoe UI", 10F) };
            cmbMalzemeSecim.SelectedIndexChanged += (s, e) => CanliStokHesapla();
            formGrid.Controls.Add(AlanKapsayici("Depo Malzemesi Seçiniz:", cmbMalzemeSecim, new Padding(0, 0, 12, 0)), 0, 2);

            cmbAciliyet = new ComboBox() { DropDownStyle = ComboBoxStyle.DropDownList, Dock = DockStyle.Fill, Font = new Font("Segoe UI", 10F) };
            cmbAciliyet.Items.AddRange(new string[] { "Normal (Standart Süreç)", "Acil (Öncelikli İşlem)", "Çok Acil (Kritik Görev)" });
            cmbAciliyet.SelectedIndex = 0;
            formGrid.Controls.Add(AlanKapsayici("Öncelik / Aciliyet Durumu:", cmbAciliyet, new Padding(12, 0, 0, 0)), 1, 2);

            // Satır 3: Miktar + Birim & Liste Dışı Malzeme Adı
            TableLayoutPanel miktarGrid = new TableLayoutPanel() { Dock = DockStyle.Fill, Margin = new Padding(0, 0, 12, 0), ColumnCount = 2, RowCount = 1 };
            miktarGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55F));
            miktarGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45F));

            numMiktar = new NumericUpDown() { Minimum = 1, Maximum = 5000, Value = 1, Dock = DockStyle.Fill, Font = new Font("Segoe UI", 10.5F) };
            numMiktar.ValueChanged += (s, e) => CanliStokHesapla();
            miktarGrid.Controls.Add(AlanKapsayici("Talep Miktarı:", numMiktar, new Padding(0, 0, 6, 0)), 0, 0);

            cmbBirimSecim = new ComboBox() { DropDownStyle = ComboBoxStyle.DropDownList, Dock = DockStyle.Fill, Font = new Font("Segoe UI", 10F) };
            cmbBirimSecim.Items.AddRange(new string[] { "Adet", "Paket", "Kutu", "Metre", "Litre", "Set" });
            cmbBirimSecim.SelectedIndex = 0;
            miktarGrid.Controls.Add(AlanKapsayici("Ölçü Birimi:", cmbBirimSecim, new Padding(6, 0, 0, 0)), 1, 0);

            formGrid.Controls.Add(miktarGrid, 0, 3);

            txtOzelMalzeme = new TextBox() { PlaceholderText = "Depo listesinde yoksa malzeme adını yazın...", Dock = DockStyle.Fill, Font = new Font("Segoe UI", 10F), BorderStyle = BorderStyle.FixedSingle };
            pnlOzelMalzeme = AlanKapsayici("Yeni / Liste Dışı Malzeme Adı:", txtOzelMalzeme, new Padding(12, 0, 0, 0));
            pnlOzelMalzeme.Enabled = false;
            formGrid.Controls.Add(pnlOzelMalzeme, 1, 3);

            // Satır 4: Canlı Stok Simülasyon Bandı
            pnlStokDurumKutusu = new Panel()
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(0, 6, 0, 6),
                BackColor = Color.FromArgb(241, 245, 249),
                Padding = new Padding(14, 0, 14, 0)
            };
            lblStokCanliBilgi = new Label()
            {
                Text = "ℹ️ Malzeme seçildiğinde depo stok durumu ve talep sonrası bakiye otomatik hesaplanır.",
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                ForeColor = TemaYardimcisi.KoyuYazi,
                TextAlign = ContentAlignment.MiddleLeft
            };
            pnlStokDurumKutusu.Controls.Add(lblStokCanliBilgi);
            formGrid.Controls.Add(pnlStokDurumKutusu, 0, 4);
            formGrid.SetColumnSpan(pnlStokDurumKutusu, 2);

            // Satır 5: Açıklama / Kullanım Gerekçesi
            txtAciklamaYeni = new TextBox() { Multiline = true, Dock = DockStyle.Fill, Font = new Font("Segoe UI", 10F), BorderStyle = BorderStyle.FixedSingle };
            Panel pnlAciklama = AlanKapsayici("Kullanım Amacı / Talep Gerekçesi:", txtAciklamaYeni, new Padding(0, 4, 0, 8));
            formGrid.Controls.Add(pnlAciklama, 0, 5);
            formGrid.SetColumnSpan(pnlAciklama, 2);

            // Satır 6: Butonlar
            FlowLayoutPanel pnlButonlar = new FlowLayoutPanel() { Dock = DockStyle.Fill, FlowDirection = FlowDirection.RightToLeft, Padding = new Padding(0, 6, 0, 0) };

            Button btnKaydet = new Button()
            {
                Text = "✔  Malzeme Talebini Gönder",
                Size = new Size(235, 42),
                FlatStyle = FlatStyle.Flat,
                FlatAppearance = { BorderSize = 0 },
                BackColor = TemaYardimcisi.TmtysMavi,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Cursor = Cursors.Hand,
                Margin = new Padding(10, 0, 0, 0)
            };
            btnKaydet.Click += TalebiKaydet;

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

            // ================= SAĞ KART: AKILLI HIZLI TEKRAR & SON TALEPLERİM =================
            Panel sagKart = new Panel()
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Margin = new Padding(10, 0, 0, 0),
                Padding = new Padding(20)
            };

            Label lblSagBaslik = new Label()
            {
                Text = "⚡ Son Malzeme Taleplerim",
                Font = new Font("Segoe UI", 11.5F, FontStyle.Bold),
                ForeColor = TemaYardimcisi.KoyuYazi,
                Dock = DockStyle.Top,
                Height = 32
            };

            Label lblSagAlt = new Label()
            {
                Text = "Önceki bir talebi seçip tek tıkla forma aktarabilirsiniz.",
                Font = new Font("Segoe UI", 8.5F),
                ForeColor = Color.FromArgb(100, 116, 139),
                Dock = DockStyle.Top,
                Height = 24
            };

            Button btnTekrarla = new Button()
            {
                Text = "🔄  Seçili Talebi Forma Aktar (Hızlı Tekrar)",
                Dock = DockStyle.Bottom,
                Height = 42,
                FlatStyle = FlatStyle.Flat,
                FlatAppearance = { BorderSize = 0 },
                BackColor = Color.FromArgb(16, 185, 129),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnTekrarla.Click += SeciliTalebiFormaAktar;

            dgvSonTaleplerim = new DataGridView()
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
            dgvSonTaleplerim.ColumnHeadersDefaultCellStyle.BackColor = TemaYardimcisi.KoyuLacivert;
            dgvSonTaleplerim.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvSonTaleplerim.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dgvSonTaleplerim.DefaultCellStyle.Font = new Font("Segoe UI", 9F);

            Panel tabloSarici = new Panel() { Dock = DockStyle.Fill, Padding = new Padding(0, 8, 0, 12) };
            tabloSarici.Controls.Add(dgvSonTaleplerim);

            sagKart.Controls.Add(tabloSarici);
            sagKart.Controls.Add(btnTekrarla);
            sagKart.Controls.Add(lblSagAlt);
            sagKart.Controls.Add(lblSagBaslik);

            anaSplit.Controls.Add(solKart, 0, 0);
            anaSplit.Controls.Add(sagKart, 1, 0);

            this.Controls.Add(anaSplit);
            this.Controls.Add(ustBanner);
        }

        private void DepoMalzemeleriniYukle()
        {
            stokListesi.Clear();
            cmbMalzemeSecim.Items.Clear();

            using (var bag = new SQLiteConnection(baglantiCumlesi))
            {
                try
                {
                    bag.Open();
                    using (var cmd = new SQLiteCommand("SELECT MalzemeAdi, StokMiktari, IFNULL(KritikSeviye, 5) AS Kritik, Birim FROM Malzemeler ORDER BY MalzemeAdi ASC", bag))
                    using (var rdr = cmd.ExecuteReader())
                    {
                        while (rdr.Read())
                        {
                            var item = new StokKalemi()
                            {
                                Ad = rdr["MalzemeAdi"].ToString(),
                                MevcutStok = Convert.ToInt32(rdr["StokMiktari"]),
                                KritikSeviye = Convert.ToInt32(rdr["Kritik"]),
                                Birim = rdr["Birim"].ToString()
                            };
                            stokListesi.Add(item);
                            cmbMalzemeSecim.Items.Add(item);
                        }
                    }
                }
                catch { }
            }

            cmbMalzemeSecim.Items.Add("➕ Liste Dışı Yeni Malzeme Talep Et...");
            if (cmbMalzemeSecim.Items.Count > 0)
                cmbMalzemeSecim.SelectedIndex = 0;
        }

        private void CanliStokHesapla()
        {
            if (cmbMalzemeSecim.SelectedItem is StokKalemi secili)
            {
                pnlOzelMalzeme.Enabled = false;
                txtOzelMalzeme.Clear();

                int birimIdx = cmbBirimSecim.Items.IndexOf(secili.Birim);
                if (birimIdx >= 0) cmbBirimSecim.SelectedIndex = birimIdx;

                int istenen = (int)numMiktar.Value;
                int kalan = secili.MevcutStok - istenen;

                if (secili.MevcutStok == 0)
                {
                    pnlStokDurumKutusu.BackColor = Color.FromArgb(254, 226, 226);
                    lblStokCanliBilgi.ForeColor = Color.FromArgb(185, 28, 28);
                    lblStokCanliBilgi.Text = $"🚨 STOK TÜKENMİŞ: Depoda şu an 0 {secili.Birim} var. Talep onaylanırsa otomatik tedarik bildirimi açılır.";
                }
                else if (kalan < 0)
                {
                    pnlStokDurumKutusu.BackColor = Color.FromArgb(254, 243, 199);
                    lblStokCanliBilgi.ForeColor = Color.FromArgb(146, 64, 14);
                    lblStokCanliBilgi.Text = $"⚠ YETERSİZ STOK: Depoda {secili.MevcutStok} {secili.Birim} var ({Math.Abs(kalan)} {secili.Birim} eksik — tedarik gerekecek).";
                }
                else if (kalan <= secili.KritikSeviye)
                {
                    pnlStokDurumKutusu.BackColor = Color.FromArgb(254, 243, 199);
                    lblStokCanliBilgi.ForeColor = Color.FromArgb(146, 64, 14);
                    lblStokCanliBilgi.Text = $"⚡ KRİTİK SINIR UYARISI: Depoda {secili.MevcutStok} {secili.Birim} mevcut — Onay sonrası kalan: {kalan} {secili.Birim}.";
                }
                else
                {
                    pnlStokDurumKutusu.BackColor = Color.FromArgb(220, 252, 231);
                    lblStokCanliBilgi.ForeColor = Color.FromArgb(22, 101, 52);
                    lblStokCanliBilgi.Text = $"✔ STOK UYGUN: Depoda {secili.MevcutStok} {secili.Birim} mevcut — Onay sonrası kalan bakiye: {kalan} {secili.Birim}.";
                }
            }
            else
            {
                pnlOzelMalzeme.Enabled = true;
                txtOzelMalzeme.Focus();
                pnlStokDurumKutusu.BackColor = Color.FromArgb(224, 242, 254);
                lblStokCanliBilgi.ForeColor = TemaYardimcisi.TmtysMavi;
                lblStokCanliBilgi.Text = "🆕 Liste dışı yeni malzeme talebi: Onaylandığında sistem envanterine otomatik olarak eklenecektir.";
            }
        }

        private void KisiselGecmisiYukle()
        {
            string aktifKisi = string.IsNullOrEmpty(VeritabaniYardimcisi.AktifKullaniciAdi) ? "zilan" : VeritabaniYardimcisi.AktifKullaniciAdi;
            using (var bag = new SQLiteConnection(baglantiCumlesi))
            {
                try
                {
                    bag.Open();
                    using (var adp = new SQLiteDataAdapter("SELECT MalzemeAdi AS 'Malzeme', Miktar, Durum, Tarih FROM MalzemeTalepleri WHERE KullaniciAdi = @k ORDER BY Id DESC LIMIT 15", bag))
                    {
                        adp.SelectCommand.Parameters.AddWithValue("@k", aktifKisi);
                        DataTable dt = new DataTable();
                        adp.Fill(dt);
                        dgvSonTaleplerim.DataSource = dt;
                    }
                }
                catch { }
            }
        }

        private void SeciliTalebiFormaAktar(object sender, EventArgs e)
        {
            if (dgvSonTaleplerim.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen sağdaki tablodan tekrarlamak istediğiniz talebi seçiniz!", "Seçim Yok", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string malzeme = dgvSonTaleplerim.SelectedRows[0].Cells["Malzeme"].Value?.ToString() ?? "";
            string miktarStr = dgvSonTaleplerim.SelectedRows[0].Cells["Miktar"].Value?.ToString() ?? "1 Adet";

            int bulunanIdx = stokListesi.FindIndex(x => x.Ad.Equals(malzeme, StringComparison.OrdinalIgnoreCase));
            if (bulunanIdx >= 0)
            {
                cmbMalzemeSecim.SelectedIndex = bulunanIdx;
            }
            else
            {
                cmbMalzemeSecim.SelectedIndex = cmbMalzemeSecim.Items.Count - 1;
                txtOzelMalzeme.Text = malzeme;
            }

            if (int.TryParse(miktarStr.Split(' ')[0], out int adet) && adet > 0)
                numMiktar.Value = adet;

            txtAciklamaYeni.Text = "Önceki talebin tekrarı.";
        }

        private void TalebiKaydet(object sender, EventArgs e)
        {
            string malzemeAdi = "";
            if (cmbMalzemeSecim.SelectedItem is StokKalemi secili)
            {
                malzemeAdi = secili.Ad;
            }
            else
            {
                malzemeAdi = txtOzelMalzeme.Text.Trim();
                if (string.IsNullOrWhiteSpace(malzemeAdi))
                {
                    MessageBox.Show("Lütfen talep etmek istediğiniz yeni malzemenin adını yazınız!", "Eksik Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }

            string miktarMetni = $"{numMiktar.Value} {cmbBirimSecim.Text}";
            string aciliyetEtiketi = cmbAciliyet.SelectedIndex > 0 ? $"[{cmbAciliyet.Text.Split(' ')[0].ToUpper()}] " : "";
            string aciklamaTam = aciliyetEtiketi + txtAciklamaYeni.Text.Trim();
            string aktifKisi = string.IsNullOrEmpty(VeritabaniYardimcisi.AktifKullaniciAdi) ? "zilan" : VeritabaniYardimcisi.AktifKullaniciAdi;

            using (var bag = new SQLiteConnection(baglantiCumlesi))
            {
                try
                {
                    bag.Open();

                    // Liste dışı yeni malzeme ise depoya 0 stokla ön tanımını aç
                    using (var envCmd = new SQLiteCommand("INSERT OR IGNORE INTO Malzemeler (MalzemeAdi, StokMiktari, KritikSeviye, Birim) VALUES (@ad, 0, 5, @b)", bag))
                    {
                        envCmd.Parameters.AddWithValue("@ad", malzemeAdi);
                        envCmd.Parameters.AddWithValue("@b", cmbBirimSecim.Text);
                        envCmd.ExecuteNonQuery();
                    }

                    string sql = @"INSERT INTO MalzemeTalepleri 
                        (KullaniciAdi, PersonelAdi, Birim, MalzemeAdi, Miktar, Aciklama, Durum, YoneticiNotu, Tarih) 
                        VALUES (@kadi, @personel, @birim, @malzeme, @miktar, @aciklama, 'Beklemede', '', @tarih)";

                    using (var cmd = new SQLiteCommand(sql, bag))
                    {
                        cmd.Parameters.AddWithValue("@kadi", aktifKisi);
                        cmd.Parameters.AddWithValue("@personel", txtPersonelBilgi.Text);
                        cmd.Parameters.AddWithValue("@birim", txtBirimBilgi.Text);
                        cmd.Parameters.AddWithValue("@malzeme", malzemeAdi);
                        cmd.Parameters.AddWithValue("@miktar", miktarMetni);
                        cmd.Parameters.AddWithValue("@aciklama", aciklamaTam);
                        cmd.Parameters.AddWithValue("@tarih", txtTalepTarihi.Text);
                        cmd.ExecuteNonQuery();
                    }

                    VeritabaniYardimcisi.LogKaydet($"Malzeme talebi oluşturuldu: {malzemeAdi} ({miktarMetni})");
                    MessageBox.Show($"Malzeme talebiniz ({malzemeAdi} - {miktarMetni}) başarıyla oluşturuldu!\nOnaylandığında depo stoğundan otomatik düşülecektir.", "Talep Gönderildi", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    FormuSifirla();
                    DepoMalzemeleriniYukle();
                    KisiselGecmisiYukle();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Kayıt hatası: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void FormuSifirla()
        {
            if (cmbMalzemeSecim.Items.Count > 0) cmbMalzemeSecim.SelectedIndex = 0;
            cmbAciliyet.SelectedIndex = 0;
            numMiktar.Value = 1;
            txtOzelMalzeme.Clear();
            txtAciklamaYeni.Clear();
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

        private void Form3_Load(object sender, EventArgs e) { }
        private void btnTalepOlustur_Click(object sender, EventArgs e) { }
    }
}