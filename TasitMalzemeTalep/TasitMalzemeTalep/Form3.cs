using System;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace TasitMalzemeTalep
{
    public partial class Form3 : Form
    {
        private TextBox txtTalepNo, txtTalepTarihi, txtPersonelBilgi, txtBirimBilgi, txtOlcuBirimi;
        private ComboBox cmbMalzemeSec;
        private Label lblStokDurumu;
        private DataGridView dgvSepet;
        private DataTable dtSepet;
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
            grid.Padding = new Padding(35, 80, 35, 20);
            grid.ColumnCount = 2;
            grid.RowCount = 6;
            grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            grid.RowStyles.Add(new RowStyle(SizeType.Absolute, 64F));  // Satır 1: Talep No & Tarih
            grid.RowStyles.Add(new RowStyle(SizeType.Absolute, 64F));  // Satır 2: Personel & Birim
            grid.RowStyles.Add(new RowStyle(SizeType.Absolute, 82F));  // Satır 3: Malzeme + Miktar + Listeye Ekle
            grid.RowStyles.Add(new RowStyle(SizeType.Percent, 58F));   // Satır 4: Talep Sepeti Tablosu
            grid.RowStyles.Add(new RowStyle(SizeType.Percent, 42F));   // Satır 5: Ortak Açıklama
            grid.RowStyles.Add(new RowStyle(SizeType.Absolute, 54F));  // Satır 6: Alt Butonlar

            // SATIR 1: Talep No & Talep Tarihi
            txtTalepNo = new TextBox() { Text = "Otomatik Oluşturulur", ReadOnly = true, BackColor = Color.FromArgb(241, 245, 249), Dock = DockStyle.Fill };
            grid.Controls.Add(AlanKapsayici("Talep No:", txtTalepNo, new Padding(0, 0, 15, 0)), 0, 0);

            txtTalepTarihi = new TextBox() { Text = DateTime.Now.ToString("yyyy-MM-dd"), ReadOnly = true, BackColor = Color.FromArgb(241, 245, 249), Dock = DockStyle.Fill };
            grid.Controls.Add(AlanKapsayici("Talep Tarihi:", txtTalepTarihi, new Padding(15, 0, 0, 0)), 1, 0);

            // SATIR 2: Personel & Birim
            string aktifAd = string.IsNullOrEmpty(VeritabaniYardimcisi.AktifAdSoyad) ? "Zilan Uzuğ" : VeritabaniYardimcisi.AktifAdSoyad;
            string aktifBirim = string.IsNullOrEmpty(VeritabaniYardimcisi.AktifBirim) ? "Bilgi İşlem Şube Md." : VeritabaniYardimcisi.AktifBirim;

            txtPersonelBilgi = new TextBox() { Text = aktifAd, ReadOnly = true, BackColor = Color.FromArgb(241, 245, 249), Dock = DockStyle.Fill };
            grid.Controls.Add(AlanKapsayici("Talep Eden Personel:", txtPersonelBilgi, new Padding(0, 0, 15, 0)), 0, 1);

            txtBirimBilgi = new TextBox() { Text = aktifBirim, ReadOnly = true, BackColor = Color.FromArgb(241, 245, 249), Dock = DockStyle.Fill };
            grid.Controls.Add(AlanKapsayici("Birimi:", txtBirimBilgi, new Padding(15, 0, 0, 0)), 1, 1);

            // SATIR 3 (SOL): Malzeme Seçimi ve Canlı Stok
            Panel pnlMalzeme = new Panel() { Dock = DockStyle.Fill, Margin = new Padding(0, 0, 15, 0) };
            Label lblMalzeme = new Label() { Text = "Malzeme Adı:", Dock = DockStyle.Top, Height = 22, Font = new Font("Segoe UI", 9.5F, FontStyle.Bold), ForeColor = Color.FromArgb(30, 41, 59) };
            lblStokDurumu = new Label() { Text = "Stok bilgisi için malzeme seçiniz", Dock = DockStyle.Bottom, Height = 20, Font = new Font("Segoe UI", 8.5F, FontStyle.Bold), ForeColor = Color.FromArgb(100, 116, 139) };

            cmbMalzemeSec = new ComboBox() { DropDownStyle = ComboBoxStyle.DropDownList, Dock = DockStyle.Fill };
            cmbMalzemeSec.SelectedIndexChanged += CmbMalzemeSec_SelectedIndexChanged;

            pnlMalzeme.Controls.Add(cmbMalzemeSec);
            pnlMalzeme.Controls.Add(lblMalzeme);
            pnlMalzeme.Controls.Add(lblStokDurumu);
            cmbMalzemeSec.BringToFront();
            grid.Controls.Add(pnlMalzeme, 0, 2);

            // SATIR 3 (SAĞ): Miktar (Sadece Sayı) + Dinamik Ölçü Birimi + (+ Listeye Ekle) Butonu
            TableLayoutPanel sagAltGrid = new TableLayoutPanel();
            sagAltGrid.Dock = DockStyle.Fill;
            sagAltGrid.Margin = new Padding(15, 0, 0, 0);
            sagAltGrid.ColumnCount = 3;
            sagAltGrid.RowCount = 1;
            sagAltGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30F));
            sagAltGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 32F));
            sagAltGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 38F));

            txtMiktar.Dock = DockStyle.Fill;
            txtMiktar.Clear();
            txtMiktar.MaxLength = 6;
            // Klavyeden harf, noktalama veya boşluk girişini anında engelle (sadece rakam ve Backspace)
            txtMiktar.KeyPress += (s, e) =>
            {
                if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
                    e.Handled = true;
            };
            // Sağ tık veya Ctrl+V ile harf yapıştırılırsa da rakam dışındakileri temizle
            txtMiktar.TextChanged += (s, e) =>
            {
                string sadeceRakam = new string(txtMiktar.Text.Where(char.IsDigit).ToArray());
                if (txtMiktar.Text != sadeceRakam)
                {
                    txtMiktar.Text = sadeceRakam;
                    txtMiktar.SelectionStart = txtMiktar.Text.Length;
                }
            };
            txtMiktar.TextChanged += (s, e) =>
            {
                if (cmbMalzemeSec.SelectedIndex != -1)
                {
                    int talepMiktari = 0;
                    int.TryParse(txtMiktar.Text, out talepMiktari);

                    int sepettekiMiktar = 0;

                    foreach (DataRow row in dtSepet.Rows)
                    {
                        if (row["Malzeme Adı"].ToString() == cmbMalzemeSec.Text)
                        {
                            sepettekiMiktar += Convert.ToInt32(row["Miktar"]);
                        }
                    }

                    int kalanStok = seciliMalzemeStok - sepettekiMiktar - talepMiktari;

                    lblStokDurumu.Text = $"Depo: {seciliMalzemeStok} | Tahmini kalan: {kalanStok} {txtOlcuBirimi.Text}";

                    if (kalanStok < 50)
                    {
                        lblStokDurumu.ForeColor = Color.DarkRed;
                        lblStokDurumu.BackColor = Color.FromArgb(255, 220, 220);
                    }
                    else if (kalanStok <= 100)
                    {
                        lblStokDurumu.ForeColor = Color.DarkGoldenrod;
                        lblStokDurumu.BackColor = Color.FromArgb(255, 245, 190);
                    }
                    else
                    {
                        lblStokDurumu.ForeColor = Color.DarkGreen;
                        lblStokDurumu.BackColor = Color.FromArgb(220, 245, 225);
                    }
                }
            };
            sagAltGrid.Controls.Add(AlanKapsayici("Miktar:", txtMiktar, new Padding(0, 0, 8, 20)), 0, 0);

            txtOlcuBirimi = new TextBox() { ReadOnly = true, BackColor = Color.FromArgb(241, 245, 249), Dock = DockStyle.Fill, Text = "-" };
            sagAltGrid.Controls.Add(AlanKapsayici("Ölçü Birimi:", txtOlcuBirimi, new Padding(4, 0, 8, 20)), 1, 0);

            Panel pnlEkleBtn = new Panel() { Dock = DockStyle.Fill, Margin = new Padding(4, 0, 0, 20) };
            Label lblBos = new Label() { Text = "", Dock = DockStyle.Top, Height = 22 };
            Button btnListeyeEkle = new Button()
            {
                Text = "+ Listeye Ekle",
                Dock = DockStyle.Top,
                Height = 29,
                TextAlign = ContentAlignment.MiddleCenter
            };
            btnListeyeEkle.Click += BtnListeyeEkle_Click;
            pnlEkleBtn.Controls.Add(btnListeyeEkle);
            pnlEkleBtn.Controls.Add(lblBos);
            btnListeyeEkle.BringToFront();
            sagAltGrid.Controls.Add(pnlEkleBtn, 2, 0);

            grid.Controls.Add(sagAltGrid, 1, 2);

            // SATIR 4: TALEP SEPETİ (SEÇİLEN MALZEMELER LİSTESİ)
            Panel pnlSepet = new Panel() { Dock = DockStyle.Fill, Margin = new Padding(0, 6, 0, 6) };
            Panel pnlSepetBaslik = new Panel() { Dock = DockStyle.Top, Height = 36, Padding = new Padding(0, 0, 0, 6) };

            Label lblSepet = new Label()
            {
                Text = "🛒 Talep Sepeti (Seçilen Malzemeler Listesi):",
                Dock = DockStyle.Left,
                AutoSize = true,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 41, 59),
                Padding = new Padding(0, 5, 0, 0)
            };

            Button btnSepettenCikar = new Button()
            {
                Text = "🗑 Seçili Malzemeyi Çıkar",
                Dock = DockStyle.Right,
                Width = 225,
                TextAlign = ContentAlignment.MiddleCenter
            };
            btnSepettenCikar.Click += (s, e) =>
            {
                if (dgvSepet.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Lütfen listeden çıkarmak istediğiniz malzemeyi seçiniz!", "Seçim Yapılmadı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string cikarilanMalzeme =
                    dgvSepet.SelectedRows[0].Cells["Malzeme Adı"].Value.ToString();

                dgvSepet.Rows.RemoveAt(dgvSepet.SelectedRows[0].Index);

                if (cmbMalzemeSec.Text == cikarilanMalzeme)
                {
                    StokBilgisiniGuncelle();
                }
            };

            pnlSepetBaslik.Controls.Add(lblSepet);
            pnlSepetBaslik.Controls.Add(btnSepettenCikar);

            dtSepet = new DataTable();
            dtSepet.Columns.Add("Malzeme Adı");
            dtSepet.Columns.Add("Miktar");
            dtSepet.Columns.Add("Ölçü Birimi");

            dgvSepet = new DataGridView()
            {
                Dock = DockStyle.Fill,
                DataSource = dtSepet,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                ReadOnly = true,
                AllowUserToAddRows = false,
                RowHeadersVisible = false,
                EnableHeadersVisualStyles = false,
                ColumnHeadersHeight = 32
            };
            dgvSepet.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(241, 245, 249);
            dgvSepet.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(30, 41, 59);
            dgvSepet.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);

            pnlSepet.Controls.Add(dgvSepet);
            pnlSepet.Controls.Add(pnlSepetBaslik);
            grid.Controls.Add(pnlSepet, 0, 3);
            grid.SetColumnSpan(pnlSepet, 2);

            // SATIR 5: Ortak Talep Açıklaması
            txtAciklama.Multiline = true;
            txtAciklama.Dock = DockStyle.Fill;
            txtAciklama.Clear();
            Panel pnlAciklama = AlanKapsayici("Talep Açıklaması / Gerekçesi (Tüm liste için ortak açıklama):", txtAciklama, new Padding(0, 2, 0, 6));
            grid.Controls.Add(pnlAciklama, 0, 4);
            grid.SetColumnSpan(pnlAciklama, 2);

            // SATIR 6: Alt Butonlar
            FlowLayoutPanel pnlButonlar = new FlowLayoutPanel() { Dock = DockStyle.Fill, FlowDirection = FlowDirection.RightToLeft, Padding = new Padding(0, 4, 0, 0) };

            Button btnKaydetYeni = new Button() { Size = new Size(210, 42), Text = "Tüm Talebi Kaydet", Margin = new Padding(12, 0, 0, 0) };
            btnKaydetYeni.Click += btnTalepOlustur_Click;

            Button btnTemizle = new Button() { Text = "Temizle", Size = new Size(135, 42) };
            btnTemizle.Click += (s, e) => FormuSifirla();

            pnlButonlar.Controls.Add(btnKaydetYeni);
            pnlButonlar.Controls.Add(btnTemizle);

            grid.Controls.Add(pnlButonlar, 0, 5);
            grid.SetColumnSpan(pnlButonlar, 2);

            this.Controls.Add(grid);

            this.Text = "Malzeme Talep Formu - TMTYS";
            TemaYardimcisi.IcSayfaTasarimiUygula(this, "MALZEME TALEP FORMU — Kurum İçi Malzeme Talep Sistemi");
            StilleriAltKontrollereUygula(grid);

            btnListeyeEkle.BackColor = Color.FromArgb(22, 163, 74);
            btnListeyeEkle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnSepettenCikar.BackColor = Color.FromArgb(220, 38, 38);
            btnSepettenCikar.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnTemizle.BackColor = Color.FromArgb(108, 117, 125);

            StokluMalzemeleriYukle();
        }

        private void StokluMalzemeleriYukle()
        {
            cmbMalzemeSec.Items.Clear();
            using (var baglanti = VeritabaniYardimcisi.YeniBaglantiAc())
            {
                try
                {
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
            if (cmbMalzemeSec.SelectedIndex == -1)
            {
                seciliMalzemeStok = -1;
                return;
            }

            using (var baglanti = VeritabaniYardimcisi.YeniBaglantiAc())
            {
                try
                {
                    using (var cmd = new SQLiteCommand(
                        "SELECT StokMiktari, Birim FROM Malzemeler WHERE MalzemeAdi = @ad",
                        baglanti))
                    {
                        cmd.Parameters.AddWithValue("@ad", cmbMalzemeSec.Text);

                        using (var rdr = cmd.ExecuteReader())
                        {
                            if (rdr.Read())
                            {
                                seciliMalzemeStok = Convert.ToInt32(rdr["StokMiktari"]);
                                txtOlcuBirimi.Text = rdr["Birim"].ToString();

                                StokBilgisiniGuncelle();
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Stok bilgisi alınamadı: " + ex.Message);
                }
            }
        }
        private void StokBilgisiniGuncelle()
        {
            if (cmbMalzemeSec.SelectedIndex == -1 || seciliMalzemeStok < 0)
                return;

            int sepettekiMiktar = 0;

            foreach (DataRow row in dtSepet.Rows)
            {
                if (row["Malzeme Adı"].ToString() == cmbMalzemeSec.Text)
                {
                    sepettekiMiktar += Convert.ToInt32(row["Miktar"]);
                }
            }

            int kalanStok = seciliMalzemeStok - sepettekiMiktar;

            lblStokDurumu.Text =
                $"Depo: {seciliMalzemeStok} | Sepette: {sepettekiMiktar} | Tahmini kalan: {kalanStok} {txtOlcuBirimi.Text}";

            if (kalanStok < 50)
            {
                lblStokDurumu.ForeColor = Color.DarkRed;
                lblStokDurumu.BackColor = Color.FromArgb(255, 220, 220);
            }
            else if (kalanStok <= 100)
            {
                lblStokDurumu.ForeColor = Color.DarkGoldenrod;
                lblStokDurumu.BackColor = Color.FromArgb(255, 245, 190);
            }
            else
            {
                lblStokDurumu.ForeColor = Color.DarkGreen;
                lblStokDurumu.BackColor = Color.FromArgb(220, 245, 225);
            }
        }
        private void BtnListeyeEkle_Click(object sender, EventArgs e)
        {
            if (cmbMalzemeSec.SelectedIndex == -1)
            {
                MessageBox.Show("Lütfen listeden bir malzeme seçiniz!", "Seçim Eksik", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(txtMiktar.Text.Trim(), out int miktar) || miktar <= 0)
            {
                MessageBox.Show("Lütfen 0'dan büyük geçerli bir sayı giriniz!", "Hatalı Miktar", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string malzemeAdi = cmbMalzemeSec.Text;
            string birim = txtOlcuBirimi.Text;

            foreach (DataRow row in dtSepet.Rows)
            {
                if (row["Malzeme Adı"].ToString() == malzemeAdi)
                {
                    int mevcut = Convert.ToInt32(row["Miktar"]);
                    row["Miktar"] = (mevcut + miktar).ToString();
                    txtMiktar.Clear();
                    StokBilgisiniGuncelle();
                    return;
                }
            }

            dtSepet.Rows.Add(malzemeAdi, miktar.ToString(), birim);

            cmbMalzemeSec.SelectedIndex = -1;
            txtMiktar.Clear();
            txtOlcuBirimi.Text = "-";
            lblStokDurumu.Text = "Stok bilgisi için malzeme seçiniz";
            lblStokDurumu.ForeColor = Color.FromArgb(100, 116, 139);
        }

        private Panel AlanKapsayici(string etiketMetni, Control kontrol, Padding kenarBosluk)
        {
            Panel p = new Panel() { Dock = DockStyle.Fill, Margin = kenarBosluk };
            Label lbl = new Label() { Text = etiketMetni, Dock = DockStyle.Top, Height = 22, Font = new Font("Segoe UI", 9.5F, FontStyle.Bold), ForeColor = Color.FromArgb(30, 41, 59) };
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
                    btn.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
                    btn.Cursor = Cursors.Hand;
                }
                else if (c is TextBox txt)
                {
                    txt.Font = new Font("Segoe UI", 10F);
                    txt.BorderStyle = BorderStyle.FixedSingle;
                }
                else if (c is ComboBox cmb)
                {
                    cmb.Font = new Font("Segoe UI", 10F);
                }
                if (c.HasChildren) StilleriAltKontrollereUygula(c);
            }
        }

        private void FormuSifirla()
        {
            cmbMalzemeSec.SelectedIndex = -1;
            txtMiktar.Clear();
            txtOlcuBirimi.Text = "-";
            txtAciklama.Clear();
            dtSepet.Rows.Clear();
            seciliMalzemeStok = -1;
            lblStokDurumu.Text = "Stok bilgisi için malzeme seçiniz";
            lblStokDurumu.ForeColor = Color.FromArgb(100, 116, 139);
        }

        private void btnTalepOlustur_Click(object sender, EventArgs e)
        {
            if (dtSepet.Rows.Count == 0 && cmbMalzemeSec.SelectedIndex != -1 && int.TryParse(txtMiktar.Text.Trim(), out int tekMiktar) && tekMiktar > 0)
            {
                dtSepet.Rows.Add(cmbMalzemeSec.Text, tekMiktar.ToString(), txtOlcuBirimi.Text);
            }

            if (dtSepet.Rows.Count == 0)
            {
                MessageBox.Show("Talep sepetiniz boş! Lütfen en az bir malzeme seçip '+ Listeye Ekle' butonuna basınız.", "Sepet Boş", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string aktifKisi = string.IsNullOrEmpty(VeritabaniYardimcisi.AktifKullaniciAdi) ? "zilan" : VeritabaniYardimcisi.AktifKullaniciAdi;

            using (var baglanti = VeritabaniYardimcisi.YeniBaglantiAc())
            {
                try
                {
                    string sql = @"INSERT INTO MalzemeTalepleri 
                        (KullaniciAdi, PersonelAdi, Birim, MalzemeAdi, Miktar, Aciklama, Durum, YoneticiNotu, Tarih) 
                        VALUES (@kadi, @personel, @birim, @malzeme, @miktar, @aciklama, 'Beklemede', '', @tarih)";

                    foreach (DataRow row in dtSepet.Rows)
                    {
                        string malz = row["Malzeme Adı"].ToString();
                        string miktarTam = $"{row["Miktar"]} {row["Ölçü Birimi"]}";

                        using (var komut = new SQLiteCommand(sql, baglanti))
                        {
                            komut.Parameters.AddWithValue("@kadi", aktifKisi);
                            komut.Parameters.AddWithValue("@personel", txtPersonelBilgi.Text);
                            komut.Parameters.AddWithValue("@birim", txtBirimBilgi.Text);
                            komut.Parameters.AddWithValue("@malzeme", malz);
                            komut.Parameters.AddWithValue("@miktar", miktarTam);
                            komut.Parameters.AddWithValue("@aciklama", txtAciklama.Text.Trim());
                            komut.Parameters.AddWithValue("@tarih", txtTalepTarihi.Text);
                            komut.ExecuteNonQuery();
                        }
                        VeritabaniYardimcisi.LogKaydet($"Toplu malzeme talebi kalemi kaydedildi: {malz} ({miktarTam})");
                    }

                    MessageBox.Show($"Sepetinizdeki {dtSepet.Rows.Count} kalem malzeme talebi tek seferde oluşturuldu ve onay ekranına iletildi!", "Tüm Talepler Kaydedildi", MessageBoxButtons.OK, MessageBoxIcon.Information);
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