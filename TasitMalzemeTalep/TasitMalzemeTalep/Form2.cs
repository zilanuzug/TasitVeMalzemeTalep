using System;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace TasitMalzemeTalep
{
    public partial class Form2 : Form
    {
        private Panel pnlSidebar;
        private Panel pnlTopbar;
        private Panel pnlIcerik;
        private Label lblSayfaBaslik;
        private Button aktifMenuButonu;
        private string aktifSayfaKodu = "Ozet";
        private Action aktifTabloYenileAksiyonu = null;

        public Form2()
        {
            InitializeComponent();
            this.Controls.Clear();

            this.Text = "TMTYS - Kurumsal Taşıt ve Malzeme Talep Yönetim Sistemi";
            this.WindowState = FormWindowState.Maximized;
            this.BackColor = TemaYardimcisi.DisArkaPlan;

            ArayuzuOlustur();
            OzetSayfasiniGoster();

            // Her 15 saniyede bir görev zamanı başlayan/biten araçları otomatik senkronize eder
            System.Windows.Forms.Timer aracZamanlayici = new System.Windows.Forms.Timer();
            aracZamanlayici.Interval = 15000;
            aracZamanlayici.Tick += (s, e) =>
            {
                int degisen = VeritabaniYardimcisi.AracDurumlariniSenkronizeEt();
                if (degisen > 0)
                {
                    if (aktifSayfaKodu == "Ozet") OzetSayfasiniGoster();
                    else if (aktifTabloYenileAksiyonu != null) aktifTabloYenileAksiyonu();
                }
            };
            aracZamanlayici.Start();

            this.FormClosed += (s, e) => { Application.Exit(); };
        }

        private void ArayuzuOlustur()
        {
            pnlSidebar = new Panel();
            pnlSidebar.Dock = DockStyle.Left;
            pnlSidebar.Width = 265;
            pnlSidebar.BackColor = TemaYardimcisi.KoyuLacivert;
            pnlSidebar.AutoScroll = true;
            this.Controls.Add(pnlSidebar);

            Label lblLogo = new Label()
            {
                Text = "TMTYS",
                Font = new Font("Segoe UI", 24F, FontStyle.Bold),
                ForeColor = Color.FromArgb(56, 189, 248),
                Size = new Size(265, 48),
                Location = new Point(0, 18),
                TextAlign = ContentAlignment.MiddleCenter
            };
            pnlSidebar.Controls.Add(lblLogo);

            Label lblAltLogo = new Label()
            {
                Text = "KURUMSAL ERP TALEP SİSTEMİ",
                Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(148, 163, 184),
                Size = new Size(265, 20),
                Location = new Point(0, 66),
                TextAlign = ContentAlignment.MiddleCenter
            };
            pnlSidebar.Controls.Add(lblAltLogo);

            int y = 105;
            Button btnOzet = MenuButonuOlustur("🏠   Kontrol Paneli & Özeti", y);
            btnOzet.Click += (s, e) => { ButonAktifYap(btnOzet); OzetSayfasiniGoster(); };
            y += 46;

            Button btnMalzeme = MenuButonuOlustur("📦   Malzeme Talep Formu", y);
            btnMalzeme.Click += (s, e) => { ButonAktifYap(btnMalzeme); FormuIcerigeGom(new Form3(), "Malzeme Talep Oluşturma", "Form3"); };
            y += 46;

            Button btnTasit = MenuButonuOlustur("🚗   Taşıt Talep Formu", y);
            btnTasit.Click += (s, e) => { ButonAktifYap(btnTasit); FormuIcerigeGom(new Form4(), "Taşıt Talep Oluşturma", "Form4"); };
            y += 46;

            string rol = VeritabaniYardimcisi.AktifRol;
            string listeMetni = rol == "Admin" ? "📋   Tüm Talepler (Onay/Red)" :
                                rol == "BirimSorumlusu" ? "📋   Birim Talepleri (Onay/Red)" :
                                "📋   Taleplerimin Durumu";

            Button btnListe = MenuButonuOlustur(listeMetni, y);
            btnListe.Click += (s, e) => { ButonAktifYap(btnListe); FormuIcerigeGom(new Form5(), listeMetni.Trim(), "Form5"); };
            y += 46;

            Button btnProfil = MenuButonuOlustur("👤   Profilim & Güvenlik", y);
            btnProfil.Click += (s, e) => { ButonAktifYap(btnProfil); ProfilSayfasiniGoster(); };
            y += 54;

            if (rol == "Admin")
            {
                Label lblYonetim = new Label()
                {
                    Text = "   YÖNETİCİ KONTROL MERKEZİ",
                    Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                    ForeColor = Color.FromArgb(148, 163, 184),
                    Size = new Size(265, 24),
                    Location = new Point(0, y)
                };
                pnlSidebar.Controls.Add(lblYonetim);
                y += 26;

                Button btnKullanicilar = MenuButonuOlustur("👥   Kullanıcı & Rol Atama", y);
                btnKullanicilar.Click += (s, e) => { ButonAktifYap(btnKullanicilar); KullaniciYonetimiGoster(); };
                y += 46;

                Button btnBirimler = MenuButonuOlustur("🏢   Birim Tanımlama", y);
                btnBirimler.Click += (s, e) => { ButonAktifYap(btnBirimler); BirimYonetimiGoster(); };
                y += 46;

                Button btnStokArac = MenuButonuOlustur("🛠   Stok & Araç Envanteri", y);
                btnStokArac.Click += (s, e) => { ButonAktifYap(btnStokArac); StokVeAracYonetimiGoster(); };
                y += 46;

                Button btnDuyuruRapor = MenuButonuOlustur("📢   Duyuru, Rapor & Log", y);
                btnDuyuruRapor.Click += (s, e) => { ButonAktifYap(btnDuyuruRapor); DuyuruVeRaporGoster(); };
            }

            Button btnCikis = new Button()
            {
                Text = "   🚪   Güvenli Çıkış Yap",
                Dock = DockStyle.Bottom,
                Height = 50,
                FlatStyle = FlatStyle.Flat,
                FlatAppearance = { BorderSize = 0 },
                BackColor = Color.FromArgb(30, 41, 59),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleLeft,
                Cursor = Cursors.Hand
            };
            btnCikis.Click += (s, e) =>
            {
                VeritabaniYardimcisi.LogKaydet("Sistemden güvenli çıkış yapıldı.");
                new Form1().Show();
                this.Hide();
            };
            pnlSidebar.Controls.Add(btnCikis);

            ButonAktifYap(btnOzet);

            pnlTopbar = new Panel() { Dock = DockStyle.Top, Height = 68, BackColor = Color.White };
            this.Controls.Add(pnlTopbar);

            lblSayfaBaslik = new Label()
            {
                Text = "Kontrol Paneli",
                Font = new Font("Segoe UI", 15F, FontStyle.Bold),
                ForeColor = TemaYardimcisi.KoyuYazi,
                AutoSize = true,
                Location = new Point(28, 20)
            };
            pnlTopbar.Controls.Add(lblSayfaBaslik);

            string adSoyad = string.IsNullOrEmpty(VeritabaniYardimcisi.AktifAdSoyad) ? "Zilan Uzuğ" : VeritabaniYardimcisi.AktifAdSoyad;
            Label lblKullaniciBilgi = new Label()
            {
                Text = $"👤  {adSoyad}  •  {VeritabaniYardimcisi.AktifBirim} ({rol})   |   📅 {DateTime.Now:dd.MM.yyyy}   ",
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                ForeColor = TemaYardimcisi.TmtysMavi,
                AutoSize = false,
                Size = new Size(560, 68),
                Dock = DockStyle.Right,
                TextAlign = ContentAlignment.MiddleRight
            };
            pnlTopbar.Controls.Add(lblKullaniciBilgi);

            pnlIcerik = new Panel() { Dock = DockStyle.Fill, BackColor = TemaYardimcisi.DisArkaPlan, AutoScroll = true };
            this.Controls.Add(pnlIcerik);
            pnlIcerik.BringToFront();
        }

        private Button MenuButonuOlustur(string metin, int yKonum)
        {
            Button btn = new Button()
            {
                Text = "   " + metin,
                Size = new Size(265, 44),
                Location = new Point(0, yKonum),
                FlatStyle = FlatStyle.Flat,
                FlatAppearance = { BorderSize = 0 },
                BackColor = TemaYardimcisi.KoyuLacivert,
                ForeColor = Color.FromArgb(203, 213, 225),
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleLeft,
                Cursor = Cursors.Hand
            };
            pnlSidebar.Controls.Add(btn);
            return btn;
        }

        private void ButonAktifYap(Button secilen)
        {
            if (aktifMenuButonu != null)
            {
                aktifMenuButonu.BackColor = TemaYardimcisi.KoyuLacivert;
                aktifMenuButonu.ForeColor = Color.FromArgb(203, 213, 225);
            }
            aktifMenuButonu = secilen;
            aktifMenuButonu.BackColor = TemaYardimcisi.TmtysMavi;
            aktifMenuButonu.ForeColor = Color.White;
        }

        private void FormuIcerigeGom(Form altForm, string baslik, string kod)
        {
            aktifSayfaKodu = kod;
            aktifTabloYenileAksiyonu = null;
            pnlIcerik.Padding = new Padding(0);
            lblSayfaBaslik.Text = baslik;
            pnlIcerik.Controls.Clear();
            altForm.TopLevel = false;
            altForm.FormBorderStyle = FormBorderStyle.None;
            altForm.Dock = DockStyle.Fill;
            pnlIcerik.Controls.Add(altForm);
            altForm.Show();
        }

        // --- 1. AKILLI KONTROL PANELİ (PARAMETRELİ SORGULAR + TAM EKRAN DOCK YERLEŞİMİ) ---
        private void OzetSayfasiniGoster()
        {
            aktifSayfaKodu = "Ozet";
            aktifTabloYenileAksiyonu = null;
            lblSayfaBaslik.Text = "Kontrol Paneli — Canlı Sistem Özeti ve Otomatik Uyarılar";
            pnlIcerik.Controls.Clear();
            pnlIcerik.Padding = new Padding(25, 20, 25, 20);

            string rol = VeritabaniYardimcisi.AktifRol;
            string filtreKosul = rol == "BirimSorumlusu" ? " WHERE Birim = @param" :
                                 rol != "Admin" ? " WHERE KullaniciAdi = @param" : "";
            string paramDeger = rol == "BirimSorumlusu" ? VeritabaniYardimcisi.AktifBirim : VeritabaniYardimcisi.AktifKullaniciAdi;

            int malzemeSayi = SayiGetirParametreli($"SELECT COUNT(*) FROM MalzemeTalepleri{filtreKosul}", paramDeger);
            int tasitSayi = SayiGetirParametreli($"SELECT COUNT(*) FROM TasitTalepleri{filtreKosul}", paramDeger);
            string beklemeKosul = string.IsNullOrEmpty(filtreKosul) ? " WHERE Durum='Beklemede'" : $"{filtreKosul} AND Durum='Beklemede'";
            int bekleyenSayi = SayiGetirParametreli($"SELECT COUNT(*) FROM MalzemeTalepleri{beklemeKosul}", paramDeger) +
                               SayiGetirParametreli($"SELECT COUNT(*) FROM TasitTalepleri{beklemeKosul}", paramDeger);

            int toplamArac = SayiGetirParametreli("SELECT COUNT(*) FROM Araclar", "");
            int musaitArac = SayiGetirParametreli("SELECT COUNT(*) FROM Araclar WHERE Durum='Müsait'", "");
            int kritikStokSayi = SayiGetirParametreli("SELECT COUNT(*) FROM Malzemeler WHERE StokMiktari <= KritikSeviye", "");

            TableLayoutPanel kartGrid = new TableLayoutPanel()
            {
                Dock = DockStyle.Top,
                Height = 135,
                ColumnCount = 4,
                RowCount = 1,
                Margin = new Padding(0)
            };
            for (int i = 0; i < 4; i++) kartGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));

            kartGrid.Controls.Add(IstatistikKartiOlustur(rol == "Admin" ? "📦 Toplam Malzeme Talebi" : "📦 Malzeme Taleplerim", malzemeSayi.ToString(), "Sistem kayıtlı malzeme", Color.FromArgb(2, 132, 199)), 0, 0);
            kartGrid.Controls.Add(IstatistikKartiOlustur(rol == "Admin" ? "🚗 Toplam Taşıt Talebi" : "🚗 Taşıt Taleplerim", tasitSayi.ToString(), "Görev aracı rezervasyonu", Color.FromArgb(16, 185, 129)), 1, 0);
            kartGrid.Controls.Add(IstatistikKartiOlustur("⏳ Onay Bekleyen", bekleyenSayi.ToString(), "İşlem sırası bekleyen", Color.FromArgb(245, 158, 11)), 2, 0);
            kartGrid.Controls.Add(IstatistikKartiOlustur("🚘 Müsait Filo Durumu", $"{musaitArac} / {toplamArac}", toplamArac == 0 ? "Henüz araç tanımlanmadı" : $"%{(musaitArac * 100 / toplamArac)} filo hazır", Color.FromArgb(99, 102, 241)), 3, 0);

            Panel uyariKapsayici = null;
            if (kritikStokSayi > 0 || bekleyenSayi > 0)
            {
                uyariKapsayici = new Panel()
                {
                    Dock = DockStyle.Top,
                    Height = 56,
                    Padding = new Padding(6, 10, 6, 4)
                };

                Panel uyariSeridi = new Panel()
                {
                    Dock = DockStyle.Fill,
                    BackColor = kritikStokSayi > 0 ? Color.FromArgb(254, 226, 226) : Color.FromArgb(254, 243, 199),
                    Padding = new Padding(15, 0, 15, 0)
                };

                string uyariMetin = "";
                if (kritikStokSayi > 0)
                    uyariMetin += $"🚨 OTOMATİK STOK ALARMI: Depoda {kritikStokSayi} kalem malzeme kritik seviyenin altında!   ";
                if (bekleyenSayi > 0)
                    uyariMetin += $"🔔 BİLDİRİM: Değerlendirme bekleyen {bekleyenSayi} adet talep bulunuyor.";

                Label lblUyari = new Label()
                {
                    Text = uyariMetin,
                    Dock = DockStyle.Fill,
                    Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                    ForeColor = kritikStokSayi > 0 ? Color.FromArgb(185, 28, 28) : Color.FromArgb(146, 64, 14),
                    TextAlign = ContentAlignment.MiddleLeft
                };
                uyariSeridi.Controls.Add(lblUyari);
                uyariKapsayici.Controls.Add(uyariSeridi);
            }

            TableLayoutPanel altSplit = new TableLayoutPanel()
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(0, 12, 0, 0),
                ColumnCount = 2,
                RowCount = 1
            };
            altSplit.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            altSplit.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));

            Panel duyuruKart = new Panel() { Dock = DockStyle.Fill, BackColor = Color.White, Margin = new Padding(6), Padding = new Padding(16) };
            duyuruKart.Controls.Add(new Label()
            {
                Text = "📢 Kurum İçi Duyurular & Sistem Uyarıları",
                Font = new Font("Segoe UI", 11.5F, FontStyle.Bold),
                ForeColor = TemaYardimcisi.KoyuYazi,
                Dock = DockStyle.Top,
                Height = 34
            });

            DataGridView dgvDuyuru = YeniTabloOlustur();
            dgvDuyuru.Dock = DockStyle.Fill;
            using (var bag = new SQLiteConnection(VeritabaniYardimcisi.BaglantiCumlesi))
            {
                bag.Open();
                using (var adp = new SQLiteDataAdapter("SELECT Tarih, Baslik AS 'Başlık', Icerik AS 'Detay' FROM Duyurular ORDER BY Id DESC LIMIT 10", bag))
                {
                    DataTable dt = new DataTable(); adp.Fill(dt); dgvDuyuru.DataSource = dt;
                }
            }
            duyuruKart.Controls.Add(dgvDuyuru);
            dgvDuyuru.BringToFront();

            Panel sonTalepKart = new Panel() { Dock = DockStyle.Fill, BackColor = Color.White, Margin = new Padding(6), Padding = new Padding(16) };
            sonTalepKart.Controls.Add(new Label()
            {
                Text = "⚡ Son Talep Hareketleri (Canlı Özet)",
                Font = new Font("Segoe UI", 11.5F, FontStyle.Bold),
                ForeColor = TemaYardimcisi.KoyuYazi,
                Dock = DockStyle.Top,
                Height = 34
            });

            DataGridView dgvSon = YeniTabloOlustur();
            dgvSon.Dock = DockStyle.Fill;
            using (var bag = new SQLiteConnection(VeritabaniYardimcisi.BaglantiCumlesi))
            {
                bag.Open();
                string sonSql = $@"
                    SELECT 'Malzeme' AS Tür, PersonelAdi AS Personel, MalzemeAdi AS Detay, Durum, Tarih FROM MalzemeTalepleri{filtreKosul}
                    UNION ALL
                    SELECT 'Taşıt' AS Tür, PersonelAdi AS Personel, GidilecekYer AS Detay, Durum, Tarih FROM TasitTalepleri{filtreKosul}
                    ORDER BY Tarih DESC LIMIT 10";
                using (var adp = new SQLiteDataAdapter(sonSql, bag))
                {
                    if (!string.IsNullOrEmpty(filtreKosul))
                        adp.SelectCommand.Parameters.AddWithValue("@param", paramDeger);
                    DataTable dt = new DataTable(); adp.Fill(dt); dgvSon.DataSource = dt;
                }
            }
            sonTalepKart.Controls.Add(dgvSon);
            dgvSon.BringToFront();

            altSplit.Controls.Add(duyuruKart, 0, 0);
            altSplit.Controls.Add(sonTalepKart, 1, 0);

            pnlIcerik.Controls.Add(altSplit);
            if (uyariKapsayici != null) pnlIcerik.Controls.Add(uyariKapsayici);
            pnlIcerik.Controls.Add(kartGrid);
        }

        private void ProfilSayfasiniGoster()
        {
            aktifSayfaKodu = "Profil";
            aktifTabloYenileAksiyonu = null;
            pnlIcerik.Padding = new Padding(0);
            lblSayfaBaslik.Text = "Kullanıcı Profil Bilgileri ve Güvenlik Ayarları";
            pnlIcerik.Controls.Clear();

            Panel kart = new Panel() { Location = new Point(40, 35), Size = new Size(560, 420), BackColor = Color.White, Padding = new Padding(30) };
            Label lbl = new Label()
            {
                Text = $"Ad Soyad:  {VeritabaniYardimcisi.AktifAdSoyad}\n\n" +
                       $"Kullanıcı Adı:  {VeritabaniYardimcisi.AktifKullaniciAdi}\n\n" +
                       $"Bağlı Olduğu Birim:  {VeritabaniYardimcisi.AktifBirim}\n\n" +
                       $"Sistem Yetki Rolü:  {VeritabaniYardimcisi.AktifRol}",
                Font = new Font("Segoe UI", 11.5F, FontStyle.Bold),
                ForeColor = TemaYardimcisi.KoyuYazi,
                Location = new Point(30, 25),
                Size = new Size(490, 195)
            };

            Label lblSifreBaslik = new Label()
            {
                Text = "🔐 Parola Güncelleme (SHA-256 Korumalı)",
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                ForeColor = TemaYardimcisi.TmtysMavi,
                Location = new Point(30, 235),
                AutoSize = true
            };

            TextBox txtYeniSifre = new TextBox() { PlaceholderText = "Yeni parolanızı giriniz...", Location = new Point(30, 270), Size = new Size(300, 34), UseSystemPasswordChar = true, Font = new Font("Segoe UI", 10.5F) };
            Button btnSifreDegistir = AksiyonButonu("Parolayı Güncelle", TemaYardimcisi.TmtysMavi, 30, 318, 200);
            btnSifreDegistir.Click += (s, e) =>
            {
                if (txtYeniSifre.Text.Trim().Length < 4)
                {
                    MessageBox.Show("Yeni parola en az 4 karakter olmalıdır!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                using (var bag = new SQLiteConnection(VeritabaniYardimcisi.BaglantiCumlesi))
                {
                    bag.Open();
                    using (var cmd = new SQLiteCommand("UPDATE Kullanicilar SET Sifre = @s WHERE KullaniciAdi = @k", bag))
                    {
                        cmd.Parameters.AddWithValue("@s", VeritabaniYardimcisi.SifreHashle(txtYeniSifre.Text.Trim()));
                        cmd.Parameters.AddWithValue("@k", VeritabaniYardimcisi.AktifKullaniciAdi);
                        cmd.ExecuteNonQuery();
                    }
                }
                VeritabaniYardimcisi.LogKaydet("Kullanıcı kendi parolasını güncelledi (SHA-256).");
                txtYeniSifre.Clear();
                MessageBox.Show("Parolanız SHA-256 şifrelemesiyle başarıyla güncellendi!", "Güvenlik", MessageBoxButtons.OK, MessageBoxIcon.Information);
            };

            kart.Controls.AddRange(new Control[] { lbl, lblSifreBaslik, txtYeniSifre, btnSifreDegistir });
            pnlIcerik.Controls.Add(kart);
        }

        private void KullaniciYonetimiGoster()
        {
            aktifSayfaKodu = "Kullanicilar";
            aktifTabloYenileAksiyonu = null;
            pnlIcerik.Padding = new Padding(0);
            lblSayfaBaslik.Text = "Kullanıcı Yönetimi ve Birim Sorumlusu / Rol Atama";
            pnlIcerik.Controls.Clear();

            Panel ustForm = new Panel() { Dock = DockStyle.Top, Height = 135, BackColor = Color.White, Padding = new Padding(25, 15, 25, 15) };

            TextBox txtAdSoyad = new TextBox() { PlaceholderText = "Ad Soyad", Location = new Point(25, 20), Size = new Size(190, 32), Font = new Font("Segoe UI", 10F) };
            TextBox txtKadi = new TextBox() { PlaceholderText = "Kullanıcı Adı", Location = new Point(225, 20), Size = new Size(150, 32), Font = new Font("Segoe UI", 10F) };
            TextBox txtSifre = new TextBox() { PlaceholderText = "Şifre", Location = new Point(385, 20), Size = new Size(130, 32), Font = new Font("Segoe UI", 10F) };

            ComboBox cmbBirim = new ComboBox() { DropDownStyle = ComboBoxStyle.DropDownList, Location = new Point(525, 20), Size = new Size(210, 32), Font = new Font("Segoe UI", 10F) };
            BirimleriComboyaYukle(cmbBirim);

            ComboBox cmbRol = new ComboBox() { DropDownStyle = ComboBoxStyle.DropDownList, Location = new Point(745, 20), Size = new Size(175, 32), Font = new Font("Segoe UI", 10F) };
            cmbRol.Items.AddRange(new string[] { "Personel", "BirimSorumlusu", "Admin" });
            cmbRol.SelectedIndex = 0;

            Button btnEkle = AksiyonButonu("➕ Kullanıcı Ekle", TemaYardimcisi.TmtysMavi, 25, 70, 175);
            Button btnRolGuncelle = AksiyonButonu("🔄 Rol / Birim Güncelle", Color.FromArgb(22, 163, 74), 212, 70, 220);
            Button btnSifreSifirla = AksiyonButonu("🔑 Şifreyi Güncelle", Color.FromArgb(245, 158, 11), 444, 70, 180);
            Button btnSil = AksiyonButonu("🗑 Kullanıcıyı Sil", Color.FromArgb(220, 38, 38), 636, 70, 165);

            DataGridView dgv = YeniTabloOlustur();
            Panel tabloPanel = new Panel() { Dock = DockStyle.Fill, Padding = new Padding(25) };
            tabloPanel.Controls.Add(dgv);

            Action listele = () =>
            {
                using (var bag = new SQLiteConnection(VeritabaniYardimcisi.BaglantiCumlesi))
                {
                    bag.Open();
                    using (var adp = new SQLiteDataAdapter("SELECT Id, AdSoyad AS 'Ad Soyad', KullaniciAdi AS 'Kullanıcı Adı', Birim, Rol AS 'Yetki Rolü' FROM Kullanicilar", bag))
                    {
                        DataTable dt = new DataTable();
                        adp.Fill(dt);
                        dgv.DataSource = dt;
                        if (dgv.Columns["Id"] != null) dgv.Columns["Id"].Visible = false;
                    }
                }
            };

            btnEkle.Click += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(txtAdSoyad.Text) || string.IsNullOrWhiteSpace(txtKadi.Text) || string.IsNullOrWhiteSpace(txtSifre.Text) || cmbBirim.SelectedIndex == -1)
                {
                    MessageBox.Show("Tüm alanları doldurunuz!"); return;
                }
                try
                {
                    using (var bag = new SQLiteConnection(VeritabaniYardimcisi.BaglantiCumlesi))
                    {
                        bag.Open();
                        using (var cmd = new SQLiteCommand("INSERT INTO Kullanicilar (KullaniciAdi, Sifre, AdSoyad, Birim, Rol) VALUES (@k, @s, @ad, @b, @r)", bag))
                        {
                            cmd.Parameters.AddWithValue("@k", txtKadi.Text.Trim());
                            cmd.Parameters.AddWithValue("@s", VeritabaniYardimcisi.SifreHashle(txtSifre.Text.Trim()));
                            cmd.Parameters.AddWithValue("@ad", txtAdSoyad.Text.Trim());
                            cmd.Parameters.AddWithValue("@b", cmbBirim.Text);
                            cmd.Parameters.AddWithValue("@r", cmbRol.Text);
                            cmd.ExecuteNonQuery();
                        }
                    }
                    VeritabaniYardimcisi.LogKaydet($"Yeni kullanıcı eklendi (SHA-256): {txtKadi.Text} ({cmbRol.Text})");
                    txtAdSoyad.Clear(); txtKadi.Clear(); txtSifre.Clear();
                    listele();
                }
                catch (Exception ex) { MessageBox.Show("Hata: " + ex.Message); }
            };

            btnRolGuncelle.Click += (s, e) =>
            {
                if (dgv.SelectedRows.Count == 0 || cmbBirim.SelectedIndex == -1) { MessageBox.Show("Tablodan kullanıcı ve yukarıdan yeni birim/rol seçiniz!"); return; }
                int id = Convert.ToInt32(dgv.SelectedRows[0].Cells["Id"].Value);
                using (var bag = new SQLiteConnection(VeritabaniYardimcisi.BaglantiCumlesi))
                {
                    bag.Open();
                    using (var cmd = new SQLiteCommand("UPDATE Kullanicilar SET Birim = @b, Rol = @r WHERE Id = @id", bag))
                    {
                        cmd.Parameters.AddWithValue("@b", cmbBirim.Text);
                        cmd.Parameters.AddWithValue("@r", cmbRol.Text);
                        cmd.Parameters.AddWithValue("@id", id);
                        cmd.ExecuteNonQuery();
                    }
                }
                VeritabaniYardimcisi.LogKaydet($"Kullanıcı rol/birim güncellendi (ID: {id} -> {cmbRol.Text})");
                listele();
            };

            btnSifreSifirla.Click += (s, e) =>
            {
                if (dgv.SelectedRows.Count == 0 || string.IsNullOrWhiteSpace(txtSifre.Text))
                {
                    MessageBox.Show("Tablodan kullanıcı seçip yukarıdaki Şifre kutusuna yeni şifreyi yazınız!"); return;
                }
                int id = Convert.ToInt32(dgv.SelectedRows[0].Cells["Id"].Value);
                using (var bag = new SQLiteConnection(VeritabaniYardimcisi.BaglantiCumlesi))
                {
                    bag.Open();
                    using (var cmd = new SQLiteCommand("UPDATE Kullanicilar SET Sifre = @s WHERE Id = @id", bag))
                    {
                        cmd.Parameters.AddWithValue("@s", VeritabaniYardimcisi.SifreHashle(txtSifre.Text.Trim()));
                        cmd.Parameters.AddWithValue("@id", id);
                        cmd.ExecuteNonQuery();
                    }
                }
                VeritabaniYardimcisi.LogKaydet($"Kullanıcı parolası yönetici tarafından sıfırlandı (ID: {id})");
                txtSifre.Clear();
                MessageBox.Show("Kullanıcı parolası SHA-256 olarak güncellendi!");
            };

            btnSil.Click += (s, e) =>
            {
                if (dgv.SelectedRows.Count == 0) return;
                string kadi = dgv.SelectedRows[0].Cells["Kullanıcı Adı"].Value.ToString();
                if (kadi == VeritabaniYardimcisi.AktifKullaniciAdi) { MessageBox.Show("Kendi aktif yönetici hesabınızı silemezsiniz!"); return; }
                int id = Convert.ToInt32(dgv.SelectedRows[0].Cells["Id"].Value);
                using (var bag = new SQLiteConnection(VeritabaniYardimcisi.BaglantiCumlesi))
                {
                    bag.Open();
                    using (var cmd = new SQLiteCommand("DELETE FROM Kullanicilar WHERE Id = @id", bag)) { cmd.Parameters.AddWithValue("@id", id); cmd.ExecuteNonQuery(); }
                }
                VeritabaniYardimcisi.LogKaydet($"Kullanıcı silindi: {kadi}");
                listele();
            };

            ustForm.Controls.AddRange(new Control[] { txtAdSoyad, txtKadi, txtSifre, cmbBirim, cmbRol, btnEkle, btnRolGuncelle, btnSifreSifirla, btnSil });
            pnlIcerik.Controls.Add(tabloPanel);
            pnlIcerik.Controls.Add(ustForm);
            listele();
        }

        private void BirimYonetimiGoster()
        {
            aktifSayfaKodu = "Birimler";
            aktifTabloYenileAksiyonu = null;
            pnlIcerik.Padding = new Padding(0);
            lblSayfaBaslik.Text = "Kurum Birimleri Tanımlama";
            pnlIcerik.Controls.Clear();

            Panel ust = new Panel() { Dock = DockStyle.Top, Height = 80, BackColor = Color.White, Padding = new Padding(25, 20, 25, 20) };
            TextBox txtBirim = new TextBox() { PlaceholderText = "Yeni Birim / Şube Adı...", Location = new Point(25, 22), Size = new Size(320, 32), Font = new Font("Segoe UI", 10.5F) };
            Button btnEkle = AksiyonButonu("➕ Birim Ekle", TemaYardimcisi.TmtysMavi, 360, 20, 150);
            Button btnSil = AksiyonButonu("🗑 Seçili Birimi Sil", Color.FromArgb(220, 38, 38), 525, 20, 170);

            DataGridView dgv = YeniTabloOlustur();
            Panel tabloPanel = new Panel() { Dock = DockStyle.Fill, Padding = new Padding(25) };
            tabloPanel.Controls.Add(dgv);

            Action listele = () =>
            {
                using (var bag = new SQLiteConnection(VeritabaniYardimcisi.BaglantiCumlesi))
                {
                    bag.Open();
                    using (var adp = new SQLiteDataAdapter("SELECT Id, BirimAdi AS 'Tanımlı Birim Adı' FROM Birimler ORDER BY BirimAdi ASC", bag))
                    {
                        DataTable dt = new DataTable(); adp.Fill(dt); dgv.DataSource = dt;
                        if (dgv.Columns["Id"] != null) dgv.Columns["Id"].Visible = false;
                    }
                }
            };

            btnEkle.Click += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(txtBirim.Text)) return;
                using (var bag = new SQLiteConnection(VeritabaniYardimcisi.BaglantiCumlesi))
                {
                    bag.Open();
                    using (var cmd = new SQLiteCommand("INSERT OR IGNORE INTO Birimler (BirimAdi) VALUES (@b)", bag))
                    { cmd.Parameters.AddWithValue("@b", txtBirim.Text.Trim()); cmd.ExecuteNonQuery(); }
                }
                VeritabaniYardimcisi.LogKaydet($"Yeni birim tanımlandı: {txtBirim.Text}");
                txtBirim.Clear(); listele();
            };

            btnSil.Click += (s, e) =>
            {
                if (dgv.SelectedRows.Count == 0) return;
                int id = Convert.ToInt32(dgv.SelectedRows[0].Cells["Id"].Value);
                using (var bag = new SQLiteConnection(VeritabaniYardimcisi.BaglantiCumlesi))
                {
                    bag.Open();
                    using (var cmd = new SQLiteCommand("DELETE FROM Birimler WHERE Id = @id", bag)) { cmd.Parameters.AddWithValue("@id", id); cmd.ExecuteNonQuery(); }
                }
                listele();
            };

            ust.Controls.AddRange(new Control[] { txtBirim, btnEkle, btnSil });
            pnlIcerik.Controls.Add(tabloPanel);
            pnlIcerik.Controls.Add(ust);
            listele();
        }

        // --- 5. ADMIN: MALZEME STOK VE ARAÇ KAPASİTE / BAKIM YÖNETİMİ ---
        private void StokVeAracYonetimiGoster()
        {
            aktifSayfaKodu = "StokArac";
            pnlIcerik.Padding = new Padding(0);
            lblSayfaBaslik.Text = "Malzeme Stok ve Kurum Araç / Kapasite / Bakım Envanteri";
            pnlIcerik.Controls.Clear();

            TableLayoutPanel split = new TableLayoutPanel() { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1, Padding = new Padding(20) };
            split.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 42F));
            split.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 58F));

            // SOL: STOK YÖNETİMİ
            Panel solKart = new Panel() { Dock = DockStyle.Fill, BackColor = Color.White, Margin = new Padding(0, 0, 10, 0), Padding = new Padding(15) };
            Label lblStokBaslik = new Label() { Text = "📦 Malzeme & Kritik Stok Yönetimi", Font = new Font("Segoe UI", 12F, FontStyle.Bold), Dock = DockStyle.Top, Height = 35 };
            Panel stokForm = new Panel() { Dock = DockStyle.Top, Height = 88 };
            TextBox txtMalzeme = new TextBox() { PlaceholderText = "Malzeme Adı", Location = new Point(0, 5), Size = new Size(165, 30) };
            TextBox txtAdet = new TextBox() { PlaceholderText = "Miktar", Location = new Point(172, 5), Size = new Size(70, 30) };
            ComboBox cmbBirim = new ComboBox() { DropDownStyle = ComboBoxStyle.DropDownList, Location = new Point(248, 5), Size = new Size(95, 30) };
            cmbBirim.Items.AddRange(new string[] { "Adet", "Paket", "Kutu", "Metre", "Litre", "Set" }); cmbBirim.SelectedIndex = 0;
            Button btnStokEkle = AksiyonButonu("➕ Kaydet / Stok Artır", TemaYardimcisi.TmtysMavi, 0, 44, 185);
            stokForm.Controls.AddRange(new Control[] { txtMalzeme, txtAdet, cmbBirim, btnStokEkle });

            DataGridView dgvStok = YeniTabloOlustur(); dgvStok.Dock = DockStyle.Fill;
            Action stokListele = () =>
            {
                using (var bag = new SQLiteConnection(VeritabaniYardimcisi.BaglantiCumlesi))
                {
                    bag.Open();
                    using (var adp = new SQLiteDataAdapter("SELECT MalzemeAdi AS 'Malzeme', StokMiktari AS 'Mevcut Stok', KritikSeviye AS 'Kritik Sınır', Birim FROM Malzemeler ORDER BY StokMiktari ASC", bag))
                    { DataTable dt = new DataTable(); adp.Fill(dt); dgvStok.DataSource = dt; }
                }
            };
            btnStokEkle.Click += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(txtMalzeme.Text) || !int.TryParse(txtAdet.Text, out int miktar)) return;
                using (var bag = new SQLiteConnection(VeritabaniYardimcisi.BaglantiCumlesi))
                {
                    bag.Open();
                    using (var cmd = new SQLiteCommand("INSERT INTO Malzemeler (MalzemeAdi, StokMiktari, KritikSeviye, Birim) VALUES (@ad, @m, 5, @b) ON CONFLICT(MalzemeAdi) DO UPDATE SET StokMiktari = StokMiktari + @m", bag))
                    {
                        cmd.Parameters.AddWithValue("@ad", txtMalzeme.Text.Trim());
                        cmd.Parameters.AddWithValue("@m", miktar);
                        cmd.Parameters.AddWithValue("@b", cmbBirim.Text);
                        cmd.ExecuteNonQuery();
                    }
                }
                VeritabaniYardimcisi.LogKaydet($"Stok güncellendi: {txtMalzeme.Text} (+{miktar})");
                txtMalzeme.Clear(); txtAdet.Clear(); stokListele();
            };
            solKart.Controls.Add(dgvStok); solKart.Controls.Add(stokForm); solKart.Controls.Add(lblStokBaslik);

            // SAĞ: ARAÇ, KAPASİTE & BAKIM YÖNETİMİ
            Panel sagKart = new Panel() { Dock = DockStyle.Fill, BackColor = Color.White, Margin = new Padding(10, 0, 0, 0), Padding = new Padding(15) };
            Label lblAracBaslik = new Label() { Text = "🚗 Araç Envanteri, Kapasite & Otomatik Görev Durumu", Font = new Font("Segoe UI", 12F, FontStyle.Bold), Dock = DockStyle.Top, Height = 35 };
            Panel aracForm = new Panel() { Dock = DockStyle.Top, Height = 88 };

            TextBox txtPlaka = new TextBox() { PlaceholderText = "Plaka (65 K 0577)", Location = new Point(0, 5), Size = new Size(120, 30) };
            ComboBox cmbAracTuru = new ComboBox() { DropDownStyle = ComboBoxStyle.DropDownList, Location = new Point(126, 5), Size = new Size(145, 30) };
            cmbAracTuru.Items.AddRange(new string[] { "Binek Araç", "Pick-up / Arazi Aracı", "Minibüs / Servis", "Kamyonet / Panelvan" });
            cmbAracTuru.SelectedIndex = 0;

            TextBox txtModel = new TextBox() { PlaceholderText = "Marka / Model", Location = new Point(277, 5), Size = new Size(135, 30) };
            NumericUpDown numKapasite = new NumericUpDown() { Minimum = 1, Maximum = 50, Value = 4, Location = new Point(418, 5), Size = new Size(55, 30) };

            cmbAracTuru.SelectedIndexChanged += (s, e) =>
            {
                if (cmbAracTuru.Text.Contains("Minibüs")) numKapasite.Value = 14;
                else if (cmbAracTuru.Text.Contains("Kamyonet")) numKapasite.Value = 3;
                else numKapasite.Value = 4;
            };

            Button btnAracEkle = AksiyonButonu("➕ Araç Ekle", Color.FromArgb(22, 163, 74), 0, 44, 115);
            Button btnMusaitYap = AksiyonButonu("🏁 Müsait Yap", TemaYardimcisi.TmtysMavi, 121, 44, 125);
            Button btnBakimaAl = AksiyonButonu("🔧 Bakıma Al", Color.FromArgb(245, 158, 11), 252, 44, 115);
            Button btnAracSil = AksiyonButonu("🗑 Sil", Color.FromArgb(220, 38, 38), 373, 44, 85);

            aracForm.Controls.AddRange(new Control[] { txtPlaka, cmbAracTuru, txtModel, numKapasite, btnAracEkle, btnMusaitYap, btnBakimaAl, btnAracSil });

            DataGridView dgvArac = YeniTabloOlustur(); dgvArac.Dock = DockStyle.Fill;
            Action aracListele = () =>
            {
                VeritabaniYardimcisi.AracDurumlariniSenkronizeEt();
                using (var bag = new SQLiteConnection(VeritabaniYardimcisi.BaglantiCumlesi))
                {
                    bag.Open();
                    using (var fix = new SQLiteCommand("UPDATE Araclar SET AracTuru = 'Binek Araç' WHERE AracTuru = 'Kurum Aracı'", bag))
                        fix.ExecuteNonQuery();

                    using (var adp = new SQLiteDataAdapter("SELECT Plaka, AracTuru AS 'Araç Türü', Model, IFNULL(Kapasite, 4) AS 'Kapasite', Durum, IFNULL(GorevBitisZamani, '-') AS 'Görev Bitiş', SonBakimTarihi AS 'Son Bakım' FROM Araclar", bag))
                    { DataTable dt = new DataTable(); adp.Fill(dt); dgvArac.DataSource = dt; }
                }
            };
            aktifTabloYenileAksiyonu = aracListele;

            btnAracEkle.Click += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(txtPlaka.Text)) return;
                using (var bag = new SQLiteConnection(VeritabaniYardimcisi.BaglantiCumlesi))
                {
                    bag.Open();
                    using (var cmd = new SQLiteCommand("INSERT INTO Araclar (Plaka, AracTuru, Model, Kapasite, Durum, SonBakimTarihi) VALUES (@p, @tur, @m, @kap, 'Müsait', @t) ON CONFLICT(Plaka) DO UPDATE SET AracTuru = @tur, Model = @m, Kapasite = @kap", bag))
                    {
                        cmd.Parameters.AddWithValue("@p", txtPlaka.Text.Trim().ToUpper());
                        cmd.Parameters.AddWithValue("@tur", cmbAracTuru.Text);
                        cmd.Parameters.AddWithValue("@m", txtModel.Text.Trim());
                        cmd.Parameters.AddWithValue("@kap", (int)numKapasite.Value);
                        cmd.Parameters.AddWithValue("@t", DateTime.Now.ToString("yyyy-MM-dd"));
                        cmd.ExecuteNonQuery();
                    }
                }
                VeritabaniYardimcisi.LogKaydet($"Araç envantere kaydedildi: {txtPlaka.Text.Trim().ToUpper()} (Kapasite: {numKapasite.Value})");
                txtPlaka.Clear(); txtModel.Clear(); aracListele();
            };

            btnMusaitYap.Click += (s, e) =>
            {
                if (dgvArac.SelectedRows.Count == 0) return;
                string plaka = dgvArac.SelectedRows[0].Cells["Plaka"].Value.ToString();
                using (var bag = new SQLiteConnection(VeritabaniYardimcisi.BaglantiCumlesi))
                {
                    bag.Open();
                    using (var cmd = new SQLiteCommand("UPDATE Araclar SET Durum = 'Müsait', GorevBitisZamani = NULL WHERE Plaka = @p", bag))
                    { cmd.Parameters.AddWithValue("@p", plaka); cmd.ExecuteNonQuery(); }
                }
                VeritabaniYardimcisi.LogKaydet($"Araç manuel olarak Müsait yapıldı: {plaka}");
                aracListele();
            };

            btnBakimaAl.Click += (s, e) =>
            {
                if (dgvArac.SelectedRows.Count == 0) return;
                string plaka = dgvArac.SelectedRows[0].Cells["Plaka"].Value.ToString();
                using (var bag = new SQLiteConnection(VeritabaniYardimcisi.BaglantiCumlesi))
                {
                    bag.Open();
                    using (var cmd = new SQLiteCommand("UPDATE Araclar SET Durum = 'Bakımda', GorevBitisZamani = NULL, SonBakimTarihi = @t WHERE Plaka = @p", bag))
                    { cmd.Parameters.AddWithValue("@p", plaka); cmd.Parameters.AddWithValue("@t", DateTime.Now.ToString("yyyy-MM-dd")); cmd.ExecuteNonQuery(); }
                }
                VeritabaniYardimcisi.LogKaydet($"Araç bakıma alındı: {plaka}");
                aracListele();
            };

            btnAracSil.Click += (s, e) =>
            {
                if (dgvArac.SelectedRows.Count == 0) return;
                string plaka = dgvArac.SelectedRows[0].Cells["Plaka"].Value.ToString();
                if (MessageBox.Show($"{plaka} plakalı aracı envanterden silmek istediğinize emin misiniz?", "Silme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
                using (var bag = new SQLiteConnection(VeritabaniYardimcisi.BaglantiCumlesi))
                {
                    bag.Open();
                    using (var cmd = new SQLiteCommand("DELETE FROM Araclar WHERE Plaka = @p", bag))
                    { cmd.Parameters.AddWithValue("@p", plaka); cmd.ExecuteNonQuery(); }
                }
                VeritabaniYardimcisi.LogKaydet($"Araç envanterden silindi: {plaka}");
                aracListele();
            };

            sagKart.Controls.Add(dgvArac); sagKart.Controls.Add(aracForm); sagKart.Controls.Add(lblAracBaslik);

            split.Controls.Add(solKart, 0, 0);
            split.Controls.Add(sagKart, 1, 0);
            pnlIcerik.Controls.Add(split);

            stokListele();
            aracListele();
        }

        private void DuyuruVeRaporGoster()
        {
            aktifSayfaKodu = "DuyuruRapor";
            aktifTabloYenileAksiyonu = null;
            pnlIcerik.Padding = new Padding(0);
            lblSayfaBaslik.Text = "Duyuru Yönetimi, Rapor Dışa Aktarma ve Sistem İşlem Geçmişi";
            pnlIcerik.Controls.Clear();

            Panel ust = new Panel() { Dock = DockStyle.Top, Height = 120, BackColor = Color.White, Padding = new Padding(25, 15, 25, 15) };
            TextBox txtBaslik = new TextBox() { PlaceholderText = "Duyuru Başlığı", Location = new Point(25, 18), Size = new Size(260, 32) };
            TextBox txtIcerik = new TextBox() { PlaceholderText = "Duyuru Metni...", Location = new Point(300, 18), Size = new Size(440, 32) };
            Button btnDuyuruYayinla = AksiyonButonu("📢 Duyuru Yayınla", TemaYardimcisi.TmtysMavi, 25, 62, 180);
            Button btnExcelAktar = AksiyonButonu("📥 Tüm Talepleri CSV (Excel) İndir", Color.FromArgb(22, 163, 74), 220, 62, 270);

            btnDuyuruYayinla.Click += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(txtBaslik.Text) || string.IsNullOrWhiteSpace(txtIcerik.Text)) return;
                using (var bag = new SQLiteConnection(VeritabaniYardimcisi.BaglantiCumlesi))
                {
                    bag.Open();
                    using (var cmd = new SQLiteCommand("INSERT INTO Duyurular (Baslik, Icerik, Tarih) VALUES (@b, @i, @t)", bag))
                    {
                        cmd.Parameters.AddWithValue("@b", txtBaslik.Text.Trim());
                        cmd.Parameters.AddWithValue("@i", txtIcerik.Text.Trim());
                        cmd.Parameters.AddWithValue("@t", DateTime.Now.ToString("yyyy-MM-dd"));
                        cmd.ExecuteNonQuery();
                    }
                }
                VeritabaniYardimcisi.LogKaydet($"Duyuru yayınlandı: {txtBaslik.Text}");
                MessageBox.Show("Duyuru yayınlandı!"); txtBaslik.Clear(); txtIcerik.Clear();
            };

            btnExcelAktar.Click += (s, e) =>
            {
                SaveFileDialog sfd = new SaveFileDialog() { Filter = "CSV Dosyası (*.csv)|*.csv", FileName = $"TMTYS_Talep_Raporu_{DateTime.Now:yyyyMMdd}.csv" };
                if (sfd.ShowDialog() != DialogResult.OK) return;

                StringBuilder sb = new StringBuilder();
                sb.AppendLine("Tur;Personel;Birim;Talep Detayi;Miktar/Yolcu;Durum;Tarih");
                using (var bag = new SQLiteConnection(VeritabaniYardimcisi.BaglantiCumlesi))
                {
                    bag.Open();
                    using (var cmd = new SQLiteCommand("SELECT 'Malzeme', PersonelAdi, Birim, MalzemeAdi, Miktar, Durum, Tarih FROM MalzemeTalepleri UNION ALL SELECT 'Tasit', PersonelAdi, Birim, GidilecekYer, YolcuSayisi, Durum, Tarih FROM TasitTalepleri", bag))
                    using (var rdr = cmd.ExecuteReader())
                    {
                        while (rdr.Read())
                            sb.AppendLine($"{rdr[0]};{rdr[1]};{rdr[2]};{rdr[3]};{rdr[4]};{rdr[5]};{rdr[6]}");
                    }
                }
                File.WriteAllText(sfd.FileName, sb.ToString(), Encoding.UTF8);
                VeritabaniYardimcisi.LogKaydet("Sistem talep raporu CSV olarak dışa aktarıldı.");
                MessageBox.Show("Rapor başarıyla kaydedildi!", "Dışa Aktarım Tamamlandı");
            };

            ust.Controls.AddRange(new Control[] { txtBaslik, txtIcerik, btnDuyuruYayinla, btnExcelAktar });

            Panel logPanel = new Panel() { Dock = DockStyle.Fill, Padding = new Padding(25) };
            DataGridView dgvLog = YeniTabloOlustur(); dgvLog.Dock = DockStyle.Fill;
            using (var bag = new SQLiteConnection(VeritabaniYardimcisi.BaglantiCumlesi))
            {
                bag.Open();
                using (var adp = new SQLiteDataAdapter("SELECT TarihSaat AS 'Tarih / Saat', KullaniciAdi AS 'İşlemi Yapan', Islem AS 'Sistem İşlem Kaydı' FROM IslemGecmisi ORDER BY Id DESC", bag))
                { DataTable dt = new DataTable(); adp.Fill(dt); dgvLog.DataSource = dt; }
            }
            logPanel.Controls.Add(dgvLog);

            pnlIcerik.Controls.Add(logPanel);
            pnlIcerik.Controls.Add(ust);
        }

        private void BirimleriComboyaYukle(ComboBox cmb)
        {
            cmb.Items.Clear();
            using (var bag = new SQLiteConnection(VeritabaniYardimcisi.BaglantiCumlesi))
            {
                bag.Open();
                using (var cmd = new SQLiteCommand("SELECT BirimAdi FROM Birimler ORDER BY BirimAdi ASC", bag))
                using (var rdr = cmd.ExecuteReader())
                {
                    while (rdr.Read()) cmb.Items.Add(rdr["BirimAdi"].ToString());
                }
            }
            if (cmb.Items.Count > 0) cmb.SelectedIndex = 0;
        }

        private Button AksiyonButonu(string metin, Color renk, int x, int y, int w)
        {
            return new Button()
            {
                Text = metin,
                Location = new Point(x, y),
                Size = new Size(w, 36),
                FlatStyle = FlatStyle.Flat,
                FlatAppearance = { BorderSize = 0 },
                BackColor = renk,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
        }

        private DataGridView YeniTabloOlustur()
        {
            DataGridView dgv = new DataGridView()
            {
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                ReadOnly = true,
                AllowUserToAddRows = false,
                RowHeadersVisible = false,
                EnableHeadersVisualStyles = false,
                ColumnHeadersHeight = 38
            };
            dgv.ColumnHeadersDefaultCellStyle.BackColor = TemaYardimcisi.KoyuLacivert;
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            dgv.DefaultCellStyle.Font = new Font("Segoe UI", 9.5F);
            dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252);
            return dgv;
        }

        private Panel IstatistikKartiOlustur(string baslik, string deger, string altNot, Color vurguRenk)
        {
            Panel kart = new Panel() { Dock = DockStyle.Fill, Margin = new Padding(6), BackColor = Color.White };
            kart.Controls.Add(new Panel() { Dock = DockStyle.Top, Height = 5, BackColor = vurguRenk });
            kart.Controls.Add(new Label() { Text = baslik, Font = new Font("Segoe UI", 10F, FontStyle.Bold), ForeColor = Color.FromArgb(100, 116, 139), Location = new Point(16, 18), AutoSize = true });
            kart.Controls.Add(new Label() { Text = deger, Font = new Font("Segoe UI", 24F, FontStyle.Bold), ForeColor = TemaYardimcisi.KoyuYazi, Location = new Point(16, 46), AutoSize = true });
            kart.Controls.Add(new Label() { Text = altNot, Font = new Font("Segoe UI", 8.5F), ForeColor = vurguRenk, Location = new Point(18, 96), AutoSize = true });
            return kart;
        }

        private int SayiGetirParametreli(string sql, string paramDeger)
        {
            try
            {
                using (var baglanti = new SQLiteConnection(VeritabaniYardimcisi.BaglantiCumlesi))
                {
                    baglanti.Open();
                    using (var cmd = new SQLiteCommand(sql, baglanti))
                    {
                        if (sql.Contains("@param"))
                            cmd.Parameters.AddWithValue("@param", paramDeger ?? "");
                        return Convert.ToInt32(cmd.ExecuteScalar());
                    }
                }
            }
            catch { return 0; }
        }

        private void btnMalzemeTalep_Click(object sender, EventArgs e) { }
        private void btnTasitTalep_Click(object sender, EventArgs e) { }
    }
}