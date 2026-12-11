using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;

namespace TasitMalzemeTalep
{
    public partial class Form2 : Form
    {
        private Panel pnlSolMenu;
        private Panel pnlUstBar;
        private Panel pnlIcerik;
        private Label lblAktifSayfa;
        private Label lblTarihSaat;
        private Button aktifNavButon;
        private System.Windows.Forms.Timer canliSaatTimer;

        // 8 KPI Kart Değer Etiketleri
        private Label lblKpiToplamMalzeme, lblKpiToplamTasit, lblKpiBekleyen, lblKpiOnaylanan;
        private Label lblKpiReddedilen, lblKpiKismiOnay, lblKpiKritikStok, lblKpiMusaitArac;

        // Uyarı Şeridi ve Alt Paneller
        private Panel pnlKritikUyari;
        private Label lblKritikUyariMetin;
        private DataGridView dgvSonTalepler;
        private ListBox lstDuyurular;

        // 4 Canlı Grafik Veri Koleksiyonları
        private List<(string Ay, int Adet)> aylikMalzemeVerisi = new List<(string, int)>();
        private List<(string Ay, int Adet)> aylikTasitVerisi = new List<(string, int)>();
        private Dictionary<string, int> durumDagilimVerisi = new Dictionary<string, int>();
        private List<(string Malzeme, int Toplam)> topMalzemeVerisi = new List<(string, int)>();

        private PictureBox pbAylikMalzeme, pbAylikTasit, pbDurumDagilim, pbTopMalzeme;

        public Form2()
        {
            InitializeComponent();
            this.Controls.Clear();

            this.Text = "TMTYS — Kurumsal Taşıt ve Malzeme Talep Yönetim Sistemi";
            this.WindowState = FormWindowState.Maximized;
            this.MinimumSize = new Size(1180, 720);
            this.BackColor = TemaYardimcisi.DisArkaPlan;
            this.Font = TemaYardimcisi.FontNormal;

            ArayuzIskeletiniKur();
            KontrolPaneliniYukle();
        }

        private void ArayuzIskeletiniKur()
        {
            string rol = VeritabaniYardimcisi.AktifRol;
            bool yetkiliMi = (rol == "Admin" || rol == "BirimSorumlusu");

            // 1. SOL SABİT NAVİGASYON MENÜSÜ
            pnlSolMenu = new Panel()
            {
                Dock = DockStyle.Left,
                Width = 248,
                BackColor = TemaYardimcisi.KoyuLacivert
            };

            Panel pnlLogo = new Panel()
            {
                Dock = DockStyle.Top,
                Height = 76,
                BackColor = Color.FromArgb(10, 17, 32),
                Padding = new Padding(18, 12, 12, 10)
            };

            Label lblMarka = new Label()
            {
                Text = "🏛  TMTYS ERP",
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                ForeColor = Color.White,
                Dock = DockStyle.Top,
                Height = 30
            };

            Label lblAltMarka = new Label()
            {
                Text = "Taşıt ve Malzeme Talep Sistemi",
                Font = new Font("Segoe UI", 8.5F),
                ForeColor = Color.FromArgb(148, 163, 184),
                Dock = DockStyle.Bottom,
                Height = 20
            };
            pnlLogo.Controls.Add(lblMarka);
            pnlLogo.Controls.Add(lblAltMarka);

            // Alt Çıkış Butonu
            Button btnCikis = new Button()
            {
                Text = "  🚪   Oturumu Kapat",
                Dock = DockStyle.Bottom,
                Height = 48,
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(127, 29, 29),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(16, 0, 0, 0),
                Cursor = Cursors.Hand
            };
            btnCikis.FlatAppearance.BorderSize = 0;
            btnCikis.Click += (s, e) =>
            {
                VeritabaniYardimcisi.LogKaydet("Kullanıcı oturumu kapattı.");
                this.Hide();
                new Form1().Show();
            };

            // Menü Butonları Konteyneri
            Panel pnlMenuItems = new Panel()
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(10, 14, 10, 10)
            };

            Button btnDashboard = MenuButonuOlustur("📊   Kontrol Paneli");
            btnDashboard.Click += (s, e) => { AktifButonuIsaretle(btnDashboard, "KONTROL PANELİ VE YÖNETİM ÖZETİ"); KontrolPaneliniYukle(); };

            Button btnMalzemeTalep = MenuButonuOlustur("📦   Malzeme Talebi Oluştur");
            btnMalzemeTalep.Click += (s, e) => { AktifButonuIsaretle(btnMalzemeTalep, "YENİ MALZEME TALEBİ"); AltFormAc(new Form3()); };

            Button btnTasitTalep = MenuButonuOlustur("🚗   Taşıt Talebi Oluştur");
            btnTasitTalep.Click += (s, e) => { AktifButonuIsaretle(btnTasitTalep, "YENİ TAŞIT GÖREVLENDİRME TALEBİ"); AltFormAc(new Form4()); };

            string talepBaslik = yetkiliMi ? "📋   Talep Onay & Yönetim" : "📋   Taleplerim & Belgeler";
            Button btnTalepler = MenuButonuOlustur(talepBaslik);
            btnTalepler.Click += (s, e) => { AktifButonuIsaretle(btnTalepler, yetkiliMi ? "TALEP ONAY VE FİLO YÖNETİM MERKEZİ" : "TALEPLERİM VE RESMİ BELGE ÇIKTISI"); AltFormAc(new Form5()); };

            pnlMenuItems.Controls.Add(btnTalepler);
            pnlMenuItems.Controls.Add(btnTasitTalep);
            pnlMenuItems.Controls.Add(btnMalzemeTalep);
            pnlMenuItems.Controls.Add(btnDashboard);

            if (yetkiliMi)
            {
                Button btnEnvanter = MenuButonuOlustur("🏭   Stok & Filo Envanteri");
                btnEnvanter.Click += (s, e) => { AktifButonuIsaretle(btnEnvanter, "DEPO STOK VE ARAÇ FİLO ENVANTERİ"); EnvanterEkraniniAc(); };
                pnlMenuItems.Controls.Add(btnEnvanter);
                pnlMenuItems.Controls.SetChildIndex(btnEnvanter, 0);
            }

            if (rol == "Admin")
            {

                Button btnDuyuru = MenuButonuOlustur("📢   Kurum Duyurusu Yayınla");
                btnDuyuru.Click += (s, e) => DuyuruEklePenceresiAc();
                pnlMenuItems.Controls.Add(btnDuyuru);
                pnlMenuItems.Controls.SetChildIndex(btnDuyuru, 0);
            }

            pnlSolMenu.Controls.Add(pnlMenuItems);
            pnlSolMenu.Controls.Add(btnCikis);
            pnlSolMenu.Controls.Add(pnlLogo);

            // 2. ÜST BİLGİ ÇUBUĞU (KULLANICI ADI, ROLÜ VE TARİH)
            pnlUstBar = new Panel()
            {
                Dock = DockStyle.Top,
                Height = 64,
                BackColor = TemaYardimcisi.KartBeyaz,
                Padding = new Padding(22, 0, 22, 0)
            };
            pnlUstBar.Paint += (s, e) =>
            {
                e.Graphics.DrawLine(new Pen(TemaYardimcisi.SinirCizgisi, 1), 0, pnlUstBar.Height - 1, pnlUstBar.Width, pnlUstBar.Height - 1);
            };

            lblAktifSayfa = new Label()
            {
                Text = "KONTROL PANELİ VE YÖNETİM ÖZETİ",
                Font = new Font("Segoe UI", 11.5F, FontStyle.Bold),
                ForeColor = TemaYardimcisi.KoyuLacivert,
                Dock = DockStyle.Left,
                Width = 460,
                TextAlign = ContentAlignment.MiddleLeft
            };

            string rolEtiketi = rol == "Admin" ? "Sistem Yöneticisi" : (rol == "BirimSorumlusu" ? "Birim Sorumlusu" : "Personel");
            Label lblKullaniciBilgi = new Label()
            {
                Text = $"👤 {VeritabaniYardimcisi.AktifAdSoyad}  |  Yetki: {rolEtiketi} ({VeritabaniYardimcisi.AktifBirim})",
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                ForeColor = TemaYardimcisi.TmtysMavi,
                Dock = DockStyle.Right,
                Width = 440,
                TextAlign = ContentAlignment.MiddleRight
            };

            lblTarihSaat = new Label()
            {
                Text = $"📅 {DateTime.Now:dd MMMM yyyy, dddd  HH:mm}",
                Font = new Font("Segoe UI", 9F, FontStyle.Regular),
                ForeColor = TemaYardimcisi.GriYazi,
                Dock = DockStyle.Right,
                Width = 250,
                TextAlign = ContentAlignment.MiddleRight
            };

            pnlUstBar.Controls.Add(lblAktifSayfa);
            pnlUstBar.Controls.Add(lblTarihSaat);
            pnlUstBar.Controls.Add(lblKullaniciBilgi);

            // 3. ANA İÇERİK ALANI
            pnlIcerik = new Panel()
            {
                Dock = DockStyle.Fill,
                BackColor = TemaYardimcisi.DisArkaPlan,
                AutoScroll = true
            };

            this.Controls.Add(pnlIcerik);
            this.Controls.Add(pnlUstBar);
            this.Controls.Add(pnlSolMenu);

            AktifButonuIsaretle(btnDashboard, "KONTROL PANELİ VE YÖNETİM ÖZETİ");

            // Canlı Saat & Otomatik Filo Senkronizasyonu
            canliSaatTimer = new System.Windows.Forms.Timer() { Interval = 30000 };
            canliSaatTimer.Tick += (s, e) =>
            {
                lblTarihSaat.Text = $"📅 {DateTime.Now:dd MMMM yyyy, dddd  HH:mm}";
                VeritabaniYardimcisi.AracDurumlariniSenkronizeEt();
            };
            canliSaatTimer.Start();
        }

        private Button MenuButonuOlustur(string metin)
        {
            Button btn = new Button()
            {
                Text = metin,
                Dock = DockStyle.Top,
                Height = 44,
                FlatStyle = FlatStyle.Flat,
                BackColor = TemaYardimcisi.KoyuLacivert,
                ForeColor = Color.FromArgb(226, 232, 240),
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(14, 0, 0, 0),
                Margin = new Padding(0, 0, 0, 4),
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.MouseEnter += (s, e) => { if (btn != aktifNavButon) btn.BackColor = TemaYardimcisi.OrtaLacivert; };
            btn.MouseLeave += (s, e) => { if (btn != aktifNavButon) btn.BackColor = TemaYardimcisi.KoyuLacivert; };
            return btn;
        }

        private void AktifButonuIsaretle(Button secilen, string baslik)
        {
            if (aktifNavButon != null)
                aktifNavButon.BackColor = TemaYardimcisi.KoyuLacivert;

            aktifNavButon = secilen;
            aktifNavButon.BackColor = TemaYardimcisi.TmtysMavi;
            lblAktifSayfa.Text = baslik;
        }

        private void AltFormAc(Form altForm)
        {
            pnlIcerik.Controls.Clear();
            altForm.TopLevel = false;
            altForm.FormBorderStyle = FormBorderStyle.None;
            altForm.Dock = DockStyle.Fill;
            pnlIcerik.Controls.Add(altForm);
            altForm.Show();
        }

        // --- KONTROL PANELİ (8 KPI KARTI + 4 GRAFİK + SON TALEPLER + DUYURULAR + KRİTİK UYARI) ---
        private void KontrolPaneliniYukle()
        {
            pnlIcerik.Controls.Clear();

            Panel anaKapsayici = new Panel()
            {
                Dock = DockStyle.Top,
                Height = 930,
                Padding = new Padding(18, 14, 18, 18),
                BackColor = TemaYardimcisi.DisArkaPlan
            };

            // A) KRİTİK STOK UYARI ŞERİDİ
            pnlKritikUyari = new Panel()
            {
                Dock = DockStyle.Top,
                Height = 40,
                BackColor = Color.FromArgb(254, 226, 226),
                Padding = new Padding(14, 0, 14, 0),
                Visible = false
            };
            lblKritikUyariMetin = new Label()
            {
                Dock = DockStyle.Fill,
                ForeColor = Color.FromArgb(153, 27, 27),
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleLeft
            };
            pnlKritikUyari.Controls.Add(lblKritikUyariMetin);

            // B) 8 İSTATİSTİK KARTI (2 SATIR x 4 SÜTUN RESPONSIVE GRID)
            TableLayoutPanel tblKpi = new TableLayoutPanel()
            {
                Dock = DockStyle.Top,
                Height = 196,
                ColumnCount = 4,
                RowCount = 2,
                Padding = new Padding(0, 6, 0, 6)
            };
            for (int c = 0; c < 4; c++) tblKpi.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tblKpi.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tblKpi.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));

            tblKpi.Controls.Add(KpiKartiOlustur("📦 Toplam Malzeme Talebi", TemaYardimcisi.TmtysMavi, out lblKpiToplamMalzeme), 0, 0);
            tblKpi.Controls.Add(KpiKartiOlustur("🚗 Toplam Taşıt Talebi", TemaYardimcisi.KoyuLacivert, out lblKpiToplamTasit), 1, 0);
            tblKpi.Controls.Add(KpiKartiOlustur("⏳ Bekleyen Talepler", TemaYardimcisi.TuruncuBekleyen, out lblKpiBekleyen), 2, 0);
            tblKpi.Controls.Add(KpiKartiOlustur("✔ Onaylanan Talepler", TemaYardimcisi.YesilOnay, out lblKpiOnaylanan), 3, 0);

            tblKpi.Controls.Add(KpiKartiOlustur("✖ Reddedilen Talepler", TemaYardimcisi.KirmiziRed, out lblKpiReddedilen), 0, 1);
            tblKpi.Controls.Add(KpiKartiOlustur("🌗 Kısmen Onaylanan", TemaYardimcisi.MorKismi, out lblKpiKismiOnay), 1, 1);
            tblKpi.Controls.Add(KpiKartiOlustur("⚠ Kritik Stok Malzeme", Color.FromArgb(234, 88, 12), out lblKpiKritikStok), 2, 1);
            tblKpi.Controls.Add(KpiKartiOlustur("🚘 Kullanılabilir Araç", Color.FromArgb(13, 148, 136), out lblKpiMusaitArac), 3, 1);

            // C) 4 CANLI GRAFİK ALANI (2x2 GRID)
            TableLayoutPanel tblGrafikler = new TableLayoutPanel()
            {
                Dock = DockStyle.Top,
                Height = 370,
                ColumnCount = 2,
                RowCount = 2,
                Padding = new Padding(0, 4, 0, 6)
            };
            tblGrafikler.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tblGrafikler.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tblGrafikler.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tblGrafikler.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));

            tblGrafikler.Controls.Add(GrafikKartiOlustur("Aylık Malzeme Talep Grafiği (Son 6 Ay)", out pbAylikMalzeme, PbAylikMalzeme_Paint), 0, 0);
            tblGrafikler.Controls.Add(GrafikKartiOlustur("Aylık Taşıt Talep Grafiği (Son 6 Ay)", out pbAylikTasit, PbAylikTasit_Paint), 1, 0);
            tblGrafikler.Controls.Add(GrafikKartiOlustur("Talep Durumlarının Dağılım Grafiği", out pbDurumDagilim, PbDurumDagilim_Paint), 0, 1);
            tblGrafikler.Controls.Add(GrafikKartiOlustur("En Fazla Talep Edilen Malzemeler (Top 5)", out pbTopMalzeme, PbTopMalzeme_Paint), 1, 1);

            // D) ALT BÖLÜM: SON TALEPLER TABLOSU + KURUM İÇİ DUYURULAR
            TableLayoutPanel tblAlt = new TableLayoutPanel()
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                Padding = new Padding(0, 4, 0, 0)
            };
            tblAlt.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 65F));
            tblAlt.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35F));

            // Sol Alt: Son Talepler
            Panel pnlSonTalepler = new Panel() { Dock = DockStyle.Fill, BackColor = Color.White, Margin = new Padding(4), Padding = new Padding(12) };
            Label lblSonBaslik = new Label()
            {
                Text = "🕒  Son Oluşturulan Talepler",
                Font = TemaYardimcisi.FontAltBaslik,
                ForeColor = TemaYardimcisi.KoyuLacivert,
                Dock = DockStyle.Top,
                Height = 28
            };
            dgvSonTalepler = new DataGridView() { Dock = DockStyle.Fill };
            TemaYardimcisi.DataGridViewModernlestir(dgvSonTalepler);
            pnlSonTalepler.Controls.Add(dgvSonTalepler);
            pnlSonTalepler.Controls.Add(lblSonBaslik);

            // Sağ Alt: Kurum İçi Duyurular
            Panel pnlDuyurular = new Panel() { Dock = DockStyle.Fill, BackColor = Color.White, Margin = new Padding(4), Padding = new Padding(12) };
            Label lblDuyuruBaslik = new Label()
            {
                Text = "📢  Kurum İçi Duyurular ve Sistem Bildirimleri",
                Font = TemaYardimcisi.FontAltBaslik,
                ForeColor = TemaYardimcisi.KoyuLacivert,
                Dock = DockStyle.Top,
                Height = 28
            };
            lstDuyurular = new ListBox()
            {
                Dock = DockStyle.Fill,
                BorderStyle = BorderStyle.None,
                Font = new Font("Segoe UI", 9F),
                ForeColor = TemaYardimcisi.KoyuYazi,
                ItemHeight = 24
            };
            pnlDuyurular.Controls.Add(lstDuyurular);
            pnlDuyurular.Controls.Add(lblDuyuruBaslik);

            tblAlt.Controls.Add(pnlSonTalepler, 0, 0);
            tblAlt.Controls.Add(pnlDuyurular, 1, 0);

            anaKapsayici.Controls.Add(tblAlt);
            anaKapsayici.Controls.Add(tblGrafikler);
            anaKapsayici.Controls.Add(tblKpi);
            anaKapsayici.Controls.Add(pnlKritikUyari);

            pnlIcerik.Controls.Add(anaKapsayici);

            GercekVerileriVeritabanindanYukle();
        }

        private Panel KpiKartiOlustur(string baslik, Color seritRenk, out Label lblDeger)
        {
            Panel kart = new Panel()
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Margin = new Padding(5),
                Padding = new Padding(14, 10, 12, 8)
            };

            Panel solSerit = new Panel()
            {
                Dock = DockStyle.Left,
                Width = 5,
                BackColor = seritRenk
            };

            Label lblBaslik = new Label()
            {
                Text = baslik,
                Dock = DockStyle.Top,
                Height = 24,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                ForeColor = TemaYardimcisi.GriYazi
            };

            lblDeger = new Label()
            {
                Text = "0",
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 19F, FontStyle.Bold),
                ForeColor = TemaYardimcisi.KoyuLacivert,
                TextAlign = ContentAlignment.MiddleLeft
            };

            kart.Controls.Add(lblDeger);
            kart.Controls.Add(lblBaslik);
            kart.Controls.Add(solSerit);
            return kart;
        }

        private Panel GrafikKartiOlustur(string baslik, out PictureBox pb, PaintEventHandler paintOlayi)
        {
            Panel kart = new Panel()
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Margin = new Padding(5),
                Padding = new Padding(12, 8, 12, 8)
            };

            Label lbl = new Label()
            {
                Text = baslik,
                Dock = DockStyle.Top,
                Height = 24,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                ForeColor = TemaYardimcisi.KoyuLacivert
            };

            pb = new PictureBox()
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White
            };
            pb.Paint += paintOlayi;
            pb.Resize += (s, e) => ((PictureBox)s).Invalidate();

            kart.Controls.Add(pb);
            kart.Controls.Add(lbl);
            return kart;
        }

        // --- GERÇEK SQLITE VERİLERİNDEN BESLENEN SORGULAR ---
        private void GercekVerileriVeritabanindanYukle()
        {
            string rol = VeritabaniYardimcisi.AktifRol;
            string birim = VeritabaniYardimcisi.AktifBirim;
            string kadi = VeritabaniYardimcisi.AktifKullaniciAdi;

            string filtreSql = rol == "Admin" ? "" :
                               rol == "BirimSorumlusu" ? " WHERE Birim = @param" :
                               " WHERE KullaniciAdi = @param";

            try
            {
                using (var baglanti = VeritabaniYardimcisi.YeniBaglantiAc())
                {
                    // 1 & 2. Toplam Malzeme ve Taşıt Talepleri
                    int topMalzeme = TekilSayiGetir(baglanti, $"SELECT COUNT(*) FROM MalzemeTalepleri{filtreSql}", rol, birim, kadi);
                    int topTasit = TekilSayiGetir(baglanti, $"SELECT COUNT(*) FROM TasitTalepleri{filtreSql}", rol, birim, kadi);
                    lblKpiToplamMalzeme.Text = topMalzeme.ToString();
                    lblKpiToplamTasit.Text = topTasit.ToString();

                    // 3, 4, 5, 6. Durum Bazlı Talep Sayıları (Malzeme + Taşıt Toplamı)
                    int bekleyen = DurumSayisiGetir(baglanti, "Beklemede", rol, birim, kadi);
                    int onaylanan = DurumSayisiGetir(baglanti, "Onaylandı", rol, birim, kadi);
                    int reddedilen = DurumSayisiGetir(baglanti, "Reddedildi", rol, birim, kadi);
                    int kismi = DurumSayisiGetir(baglanti, "Kısmen Onaylandı", rol, birim, kadi);

                    lblKpiBekleyen.Text = bekleyen.ToString();
                    lblKpiOnaylanan.Text = onaylanan.ToString();
                    lblKpiReddedilen.Text = reddedilen.ToString();
                    lblKpiKismiOnay.Text = kismi.ToString();

                    // 7. Kritik Stok Seviyesindeki Malzemeler
                    using (var cmdKritik = new SQLiteCommand("SELECT MalzemeAdi, StokMiktari, Birim FROM Malzemeler WHERE StokMiktari <= IFNULL(KritikSeviye, 5) ORDER BY StokMiktari ASC", baglanti))
                    using (var rdr = cmdKritik.ExecuteReader())
                    {
                        List<string> kritikListesi = new List<string>();
                        while (rdr.Read())
                            kritikListesi.Add($"{rdr["MalzemeAdi"]} ({rdr["StokMiktari"]} {rdr["Birim"]})");

                        lblKpiKritikStok.Text = kritikListesi.Count.ToString();
                        if (kritikListesi.Count > 0)
                        {
                            pnlKritikUyari.Visible = true;
                            lblKritikUyariMetin.Text = "🚨 KRİTİK STOK UYARISI: " + string.Join("  •  ", kritikListesi.Take(5));
                        }
                        else
                        {
                            pnlKritikUyari.Visible = false;
                        }
                    }

                    // 8. Kullanılabilir Araç Sayısı
                    using (var cmdArac = new SQLiteCommand("SELECT COUNT(*) FROM Araclar WHERE Durum = 'Müsait'", baglanti))
                        lblKpiMusaitArac.Text = Convert.ToInt32(cmdArac.ExecuteScalar()).ToString();

                    // Grafik 1 & 2: Son 6 Ayın Aylık Malzeme ve Taşıt Talep Dağılımı
                    aylikMalzemeVerisi = AylikTrendGetir(baglanti, "MalzemeTalepleri", rol, birim, kadi);
                    aylikTasitVerisi = AylikTrendGetir(baglanti, "TasitTalepleri", rol, birim, kadi);

                    // Grafik 3: Durum Dağılımı
                    durumDagilimVerisi = new Dictionary<string, int>
                    {
                        { "Onaylandı", onaylanan },
                        { "Beklemede", bekleyen },
                        { "Reddedildi", reddedilen },
                        { "Kısmen", kismi }
                    };

                    // Grafik 4: En Fazla Talep Edilen Top 5 Malzeme
                    topMalzemeVerisi.Clear();
                    string topSql = $"SELECT MalzemeAdi, COUNT(*) AS Sayi FROM MalzemeTalepleri{filtreSql} GROUP BY MalzemeAdi ORDER BY Sayi DESC LIMIT 5";
                    using (var cmdTop = new SQLiteCommand(topSql, baglanti))
                    {
                        ParametreEkle(cmdTop, rol, birim, kadi);
                        using (var rdr = cmdTop.ExecuteReader())
                        {
                            while (rdr.Read())
                                topMalzemeVerisi.Add((rdr["MalzemeAdi"].ToString(), Convert.ToInt32(rdr["Sayi"])));
                        }
                    }

                    // Son Talepler Tablosu (Malzeme + Taşıt Birleşik Son 8 Kayıt)
                    string sonSql = $@"
                        SELECT 'Malzeme' AS Tür, PersonelAdi AS Personel, Birim, MalzemeAdi || ' (' || Miktar || ')' AS Detay, Durum, Tarih
                        FROM MalzemeTalepleri{filtreSql}
                        UNION ALL
                        SELECT 'Taşıt' AS Tür, PersonelAdi AS Personel, Birim, TasitTuru || ' → ' || GidilecekYer AS Detay, Durum, Tarih
                        FROM TasitTalepleri{filtreSql}
                        ORDER BY Tarih DESC LIMIT 8";

                    using (var da = new SQLiteDataAdapter(sonSql, baglanti))
                    {
                        ParametreEkle(da.SelectCommand, rol, birim, kadi);
                        DataTable dtSon = new DataTable();
                        da.Fill(dtSon);
                        dgvSonTalepler.DataSource = dtSon;
                    }

                    // Kurum İçi Duyurular
                    lstDuyurular.Items.Clear();
                    using (var cmdDuyuru = new SQLiteCommand("SELECT Tarih, Baslik, Icerik FROM Duyurular ORDER BY Id DESC LIMIT 10", baglanti))
                    using (var rdr = cmdDuyuru.ExecuteReader())
                    {
                        while (rdr.Read())
                            lstDuyurular.Items.Add($"[{rdr["Tarih"]}]  {rdr["Baslik"]}: {rdr["Icerik"]}");
                    }
                    if (lstDuyurular.Items.Count == 0)
                        lstDuyurular.Items.Add("Aktif kurum duyurusu bulunmamaktadır.");
                }

                pbAylikMalzeme?.Invalidate();
                pbAylikTasit?.Invalidate();
                pbDurumDagilim?.Invalidate();
                pbTopMalzeme?.Invalidate();
            }
            catch (Exception ex)
            {
                HataYoneticisi.HatayiIsle(ex, "Kontrol paneli verileri yüklenirken hata oluştu.", "Form2.Dashboard");
            }
        }

        private int TekilSayiGetir(SQLiteConnection baglanti, string sql, string rol, string birim, string kadi)
        {
            using (var cmd = new SQLiteCommand(sql, baglanti))
            {
                ParametreEkle(cmd, rol, birim, kadi);
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        private int DurumSayisiGetir(SQLiteConnection baglanti, string durum, string rol, string birim, string kadi)
        {
            string ek = rol == "Admin" ? "" : (rol == "BirimSorumlusu" ? " AND Birim = @param" : " AND KullaniciAdi = @param");
            string sql = $"SELECT (SELECT COUNT(*) FROM MalzemeTalepleri WHERE Durum = @d{ek}) + (SELECT COUNT(*) FROM TasitTalepleri WHERE Durum = @d{ek})";
            using (var cmd = new SQLiteCommand(sql, baglanti))
            {
                cmd.Parameters.AddWithValue("@d", durum);
                ParametreEkle(cmd, rol, birim, kadi);
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        private List<(string Ay, int Adet)> AylikTrendGetir(SQLiteConnection baglanti, string tablo, string rol, string birim, string kadi)
        {
            var sonuc = new List<(string Ay, int Adet)>();
            CultureInfo tr = new CultureInfo("tr-TR");
            string ek = rol == "Admin" ? "" : (rol == "BirimSorumlusu" ? " AND Birim = @param" : " AND KullaniciAdi = @param");

            for (int i = 5; i >= 0; i--)
            {
                DateTime hedefAy = DateTime.Now.AddMonths(-i);
                string ayOnEki = hedefAy.ToString("yyyy-MM");
                string ayEtiketi = hedefAy.ToString("MMM", tr);

                using (var cmd = new SQLiteCommand($"SELECT COUNT(*) FROM {tablo} WHERE Tarih LIKE @ay{ek}", baglanti))
                {
                    cmd.Parameters.AddWithValue("@ay", ayOnEki + "%");
                    ParametreEkle(cmd, rol, birim, kadi);
                    sonuc.Add((ayEtiketi, Convert.ToInt32(cmd.ExecuteScalar())));
                }
            }
            return sonuc;
        }

        private void ParametreEkle(SQLiteCommand cmd, string rol, string birim, string kadi)
        {
            if (rol == "BirimSorumlusu")
                cmd.Parameters.AddWithValue("@param", birim);
            else if (rol != "Admin")
                cmd.Parameters.AddWithValue("@param", kadi);
        }

        // --- GDI+ GRAFİK ÇİZİM METOTLARI ---
        private void PbAylikMalzeme_Paint(object sender, PaintEventArgs e) =>
            DikeySutunGrafigiCiz(e.Graphics, pbAylikMalzeme.ClientRectangle, aylikMalzemeVerisi, TemaYardimcisi.TmtysMavi);

        private void PbAylikTasit_Paint(object sender, PaintEventArgs e) =>
            DikeySutunGrafigiCiz(e.Graphics, pbAylikTasit.ClientRectangle, aylikTasitVerisi, TemaYardimcisi.KoyuLacivert);

        private void DikeySutunGrafigiCiz(Graphics g, Rectangle alan, List<(string Ay, int Adet)> veri, Color renk)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            if (veri == null || veri.Count == 0 || alan.Width < 60 || alan.Height < 50) return;

            int sol = 28, sag = 16, ust = 18, alt = 24;
            int cizimGen = alan.Width - sol - sag;
            int cizimYuk = alan.Height - ust - alt;
            int maxDeger = Math.Max(1, veri.Max(v => v.Adet));

            g.DrawLine(new Pen(TemaYardimcisi.SinirCizgisi, 1), sol, ust + cizimYuk, sol + cizimGen, ust + cizimYuk);

            int sutunAralik = cizimGen / veri.Count;
            int sutunGen = Math.Min(34, sutunAralik - 14);
            Font fEtiket = new Font("Segoe UI", 8F, FontStyle.Bold);

            for (int i = 0; i < veri.Count; i++)
            {
                int barYuk = (int)((veri[i].Adet / (double)maxDeger) * (cizimYuk - 10));
                int x = sol + i * sutunAralik + (sutunAralik - sutunGen) / 2;
                int y = ust + cizimYuk - barYuk;

                using (SolidBrush br = new SolidBrush(renk))
                    g.FillRectangle(br, x, y, sutunGen, Math.Max(2, barYuk));

                g.DrawString(veri[i].Adet.ToString(), fEtiket, Brushes.DimGray, x + sutunGen / 2 - 6, Math.Max(2, y - 15));
                g.DrawString(veri[i].Ay, fEtiket, Brushes.SlateGray, x + sutunGen / 2 - 11, ust + cizimYuk + 4);
            }
        }

        private void PbDurumDagilim_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            Rectangle alan = pbDurumDagilim.ClientRectangle;
            if (alan.Width < 100 || alan.Height < 60) return;

            int toplam = durumDagilimVerisi.Values.Sum();
            int cap = Math.Min(alan.Height - 16, 110);
            Rectangle daireAlan = new Rectangle(24, (alan.Height - cap) / 2, cap, cap);

            Color[] renkler = { TemaYardimcisi.YesilOnay, TemaYardimcisi.TuruncuBekleyen, TemaYardimcisi.KirmiziRed, TemaYardimcisi.MorKismi };
            string[] anahtarlar = { "Onaylandı", "Beklemede", "Reddedildi", "Kısmen" };

            if (toplam == 0)
            {
                g.DrawEllipse(new Pen(TemaYardimcisi.SinirCizgisi, 8), daireAlan);
            }
            else
            {
                float baslangicAci = -90f;
                for (int i = 0; i < anahtarlar.Length; i++)
                {
                    int val = durumDagilimVerisi.ContainsKey(anahtarlar[i]) ? durumDagilimVerisi[anahtarlar[i]] : 0;
                    float aci = (val / (float)toplam) * 360f;
                    if (aci > 0)
                    {
                        using (SolidBrush br = new SolidBrush(renkler[i]))
                            g.FillPie(br, daireAlan, baslangicAci, aci);
                        baslangicAci += aci;
                    }
                }
                using (SolidBrush icBr = new SolidBrush(Color.White))
                    g.FillEllipse(icBr, daireAlan.X + cap / 4, daireAlan.Y + cap / 4, cap / 2, cap / 2);
            }

            // Sağ tarafta açıklama (Legend)
            int lx = daireAlan.Right + 26;
            int ly = 16;
            Font fLeg = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            for (int i = 0; i < anahtarlar.Length; i++)
            {
                int val = durumDagilimVerisi.ContainsKey(anahtarlar[i]) ? durumDagilimVerisi[anahtarlar[i]] : 0;
                using (SolidBrush br = new SolidBrush(renkler[i]))
                    g.FillRectangle(br, lx, ly + 3, 11, 11);
                g.DrawString($"{anahtarlar[i]}: {val}", fLeg, Brushes.DarkSlateGray, lx + 17, ly);
                ly += 24;
            }
        }

        private void PbTopMalzeme_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            Rectangle alan = pbTopMalzeme.ClientRectangle;
            if (alan.Width < 100 || alan.Height < 50) return;

            Font f = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            if (topMalzemeVerisi.Count == 0)
            {
                g.DrawString("Henüz malzeme talep kaydı bulunmuyor.", f, Brushes.Gray, 12, 20);
                return;
            }

            int max = Math.Max(1, topMalzemeVerisi.Max(x => x.Toplam));
            int y = 8;
            int barMaxGen = Math.Max(60, alan.Width - 195);

            foreach (var item in topMalzemeVerisi)
            {
                string kisaAd = item.Malzeme.Length > 20 ? item.Malzeme.Substring(0, 18) + ".." : item.Malzeme;
                g.DrawString(kisaAd, f, Brushes.DarkSlateGray, 6, y);

                int w = (int)((item.Toplam / (double)max) * barMaxGen);
                using (SolidBrush br = new SolidBrush(TemaYardimcisi.TmtysMavi))
                    g.FillRectangle(br, 150, y + 2, Math.Max(6, w), 14);

                g.DrawString(item.Toplam.ToString(), f, Brushes.Navy, 156 + Math.Max(6, w), y);
                y += 23;
            }
        }

        // --- ENVANTER VE DUYURU YARDIMCI PENCERELERİ ---
        private void EnvanterEkraniniAc()
        {
            pnlIcerik.Controls.Clear();
            Panel p = new Panel() { Dock = DockStyle.Fill, Padding = new Padding(22), BackColor = TemaYardimcisi.DisArkaPlan };

            SplitContainer sc = new SplitContainer() { Dock = DockStyle.Fill, Orientation = Orientation.Vertical, SplitterDistance = 540 };

            // Sol: Malzeme Stok Envanteri
            Panel pSol = new Panel() { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(14) };
            Label lMal = new Label() { Text = "📦  Depo Malzeme Stok Listesi", Dock = DockStyle.Top, Height = 32, Font = TemaYardimcisi.FontAltBaslik, ForeColor = TemaYardimcisi.KoyuLacivert };
            DataGridView dgvMal = new DataGridView() { Dock = DockStyle.Fill };
            TemaYardimcisi.DataGridViewModernlestir(dgvMal);
            pSol.Controls.Add(dgvMal);
            pSol.Controls.Add(lMal);

            // Sağ: Araç Filo Envanteri
            Panel pSag = new Panel() { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(14) };
            Label lArac = new Label() { Text = "🚗  Kurum Araç Filo Listesi", Dock = DockStyle.Top, Height = 32, Font = TemaYardimcisi.FontAltBaslik, ForeColor = TemaYardimcisi.KoyuLacivert };
            DataGridView dgvArac = new DataGridView() { Dock = DockStyle.Fill };
            TemaYardimcisi.DataGridViewModernlestir(dgvArac);
            pSag.Controls.Add(dgvArac);
            pSag.Controls.Add(lArac);

            using (var baglanti = VeritabaniYardimcisi.YeniBaglantiAc())
            {
                DataTable dt1 = new DataTable();
                new SQLiteDataAdapter("SELECT MalzemeAdi AS Malzeme, StokMiktari AS Stok, KritikSeviye AS Kritik, Birim FROM Malzemeler ORDER BY MalzemeAdi", baglanti).Fill(dt1);
                dgvMal.DataSource = dt1;

                DataTable dt2 = new DataTable();
                new SQLiteDataAdapter("SELECT Plaka, AracTuru AS Tür, Model, Kapasite, Durum FROM Araclar ORDER BY Plaka", baglanti).Fill(dt2);
                dgvArac.DataSource = dt2;
            }

            sc.Panel1.Controls.Add(pSol);
            sc.Panel2.Controls.Add(pSag);
            p.Controls.Add(sc);
            pnlIcerik.Controls.Add(p);
        }

        private void DuyuruEklePenceresiAc()
        {
            Form frm = new Form()
            {
                Text = "Kurum İçi Duyuru Yayınla",
                Size = new Size(440, 270),
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false,
                BackColor = Color.White
            };

            TextBox txtBaslik = new TextBox() { Location = new Point(20, 24), Size = new Size(380, 28), PlaceholderText = "Duyuru başlığı..." };
            TextBox txtIcerik = new TextBox() { Location = new Point(20, 64), Size = new Size(380, 100), Multiline = true, PlaceholderText = "Duyuru metni..." };
            Button btnYayinla = new Button()
            {
                Text = "Duyuruyu Yayınla",
                Location = new Point(220, 178),
                Size = new Size(180, 36),
                BackColor = TemaYardimcisi.TmtysMavi,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };

            btnYayinla.Click += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(txtBaslik.Text) || string.IsNullOrWhiteSpace(txtIcerik.Text)) return;
                using (var baglanti = VeritabaniYardimcisi.YeniBaglantiAc())
                using (var cmd = new SQLiteCommand("INSERT INTO Duyurular (Baslik, Icerik, Tarih) VALUES (@b, @i, @t)", baglanti))
                {
                    cmd.Parameters.AddWithValue("@b", txtBaslik.Text.Trim());
                    cmd.Parameters.AddWithValue("@i", txtIcerik.Text.Trim());
                    cmd.Parameters.AddWithValue("@t", DateTime.Now.ToString("yyyy-MM-dd"));
                    cmd.ExecuteNonQuery();
                }
                VeritabaniYardimcisi.LogKaydet($"Yeni kurum duyurusu yayınlandı: {txtBaslik.Text.Trim()}");
                frm.Close();
                KontrolPaneliniYukle();
            };

            frm.Controls.AddRange(new Control[] { txtBaslik, txtIcerik, btnYayinla });
            frm.ShowDialog();
        }
        private void btnMalzemeTalep_Click(object sender, EventArgs e) { }
        private void btnTasitTalep_Click(object sender, EventArgs e) { }
        private void KullaniciVeBirimYonetimiAc()
        {
            YetkiKontrolu.YetkiDogrula("Kullanıcı ve Birim Yönetimi Ekranı", "Admin");
            pnlIcerik.Controls.Clear();

            var servis = new KullaniciVeBirimServisi();
            int seciliKullaniciId = 0;
            int seciliBirimId = 0;
            string seciliEskiBirimAdi = "";

            SplitContainer anaSplit = new SplitContainer()
            {
                Dock = DockStyle.Fill,
                Orientation = Orientation.Vertical,
                SplitterDistance = 740,
                Padding = new Padding(16)
            };

            // ================= SOL PANEL: KULLANICI VE ROL YÖNETİMİ =================
            Panel pnlSol = new Panel() { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(14) };
            Label lblKulBaslik = new Label() { Text = "👥  Kullanıcı ve Rol Yönetimi", Dock = DockStyle.Top, Height = 30, Font = TemaYardimcisi.FontAltBaslik, ForeColor = TemaYardimcisi.KoyuLacivert };

            Panel pnlKulForm = new Panel() { Dock = DockStyle.Top, Height = 135, BackColor = Color.FromArgb(248, 250, 252), Padding = new Padding(10) };

            TextBox txtAdSoyad = new TextBox() { Location = new Point(12, 14), Width = 190, PlaceholderText = "Ad Soyad" };
            TextBox txtKadi = new TextBox() { Location = new Point(212, 14), Width = 160, PlaceholderText = "Kullanıcı Adı" };
            TextBox txtParola = new TextBox() { Location = new Point(382, 14), Width = 175, PlaceholderText = "Parola (Güncellemede boş=aynı)", UseSystemPasswordChar = true };

            ComboBox cmbBirim = new ComboBox() { Location = new Point(12, 50), Width = 220, DropDownStyle = ComboBoxStyle.DropDownList };
            ComboBox cmbRol = new ComboBox() { Location = new Point(242, 50), Width = 170, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbRol.Items.AddRange(new object[] { "Sistem Yöneticisi", "Birim Sorumlusu", "Personel" });
            cmbRol.SelectedIndex = 2;

            CheckBox chkAktif = new CheckBox() { Text = "Hesap Aktif", Location = new Point(425, 52), Checked = true, AutoSize = true, Font = new Font("Segoe UI", 9F, FontStyle.Bold) };

            Button btnKulEkle = new Button() { Text = "+ Ekle", Location = new Point(12, 88), Size = new Size(110, 32), BackColor = TemaYardimcisi.YesilOnay, ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            Button btnKulGuncelle = new Button() { Text = "✎ Güncelle", Location = new Point(130, 88), Size = new Size(120, 32), BackColor = TemaYardimcisi.TmtysMavi, ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            Button btnKulSil = new Button() { Text = "🗑 Sil", Location = new Point(258, 88), Size = new Size(100, 32), BackColor = TemaYardimcisi.KirmiziRed, ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            Button btnKulTemizle = new Button() { Text = "Temizle", Location = new Point(366, 88), Size = new Size(95, 32), BackColor = Color.SlateGray, ForeColor = Color.White, FlatStyle = FlatStyle.Flat };

            pnlKulForm.Controls.AddRange(new Control[] { txtAdSoyad, txtKadi, txtParola, cmbBirim, cmbRol, chkAktif, btnKulEkle, btnKulGuncelle, btnKulSil, btnKulTemizle });

            DataGridView dgvKullanicilar = new DataGridView() { Dock = DockStyle.Fill };
            TemaYardimcisi.DataGridViewModernlestir(dgvKullanicilar);

            pnlSol.Controls.Add(dgvKullanicilar);
            pnlSol.Controls.Add(pnlKulForm);
            pnlSol.Controls.Add(lblKulBaslik);

            // ================= SAĞ PANEL: BİRİM YÖNETİMİ =================
            Panel pnlSag = new Panel() { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(14) };
            Label lblBirimBaslik = new Label() { Text = "🏢  Kurum Birimleri Yönetimi", Dock = DockStyle.Top, Height = 30, Font = TemaYardimcisi.FontAltBaslik, ForeColor = TemaYardimcisi.KoyuLacivert };

            Panel pnlBirimForm = new Panel() { Dock = DockStyle.Top, Height = 95, BackColor = Color.FromArgb(248, 250, 252), Padding = new Padding(10) };
            TextBox txtBirimAdi = new TextBox() { Location = new Point(12, 12), Width = 310, PlaceholderText = "Birim adını giriniz..." };
            Button btnBirimEkle = new Button() { Text = "+ Ekle", Location = new Point(12, 48), Size = new Size(95, 32), BackColor = TemaYardimcisi.YesilOnay, ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            Button btnBirimGuncelle = new Button() { Text = "✎ Güncelle", Location = new Point(114, 48), Size = new Size(105, 32), BackColor = TemaYardimcisi.TmtysMavi, ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            Button btnBirimSil = new Button() { Text = "🗑 Sil", Location = new Point(226, 48), Size = new Size(95, 32), BackColor = TemaYardimcisi.KirmiziRed, ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            pnlBirimForm.Controls.AddRange(new Control[] { txtBirimAdi, btnBirimEkle, btnBirimGuncelle, btnBirimSil });

            DataGridView dgvBirimler = new DataGridView() { Dock = DockStyle.Fill };
            TemaYardimcisi.DataGridViewModernlestir(dgvBirimler);

            pnlSag.Controls.Add(dgvBirimler);
            pnlSag.Controls.Add(pnlBirimForm);
            pnlSag.Controls.Add(lblBirimBaslik);

            // --- VERİ YENİLEME VE OLAYLAR ---
            Action listeleriYenile = () =>
            {
                dgvKullanicilar.DataSource = servis.KullanicilariGetir();
                DataTable dtBirim = servis.BirimleriGetir();
                dgvBirimler.DataSource = dtBirim;

                cmbBirim.Items.Clear();
                foreach (DataRow r in dtBirim.Rows)
                    cmbBirim.Items.Add(r["Birim Adı"].ToString());
                if (cmbBirim.Items.Count > 0) cmbBirim.SelectedIndex = 0;
            };

            Func<string, string> rolKodaCevir = (etiket) =>
                etiket == "Sistem Yöneticisi" ? "Admin" : (etiket == "Birim Sorumlusu" ? "BirimSorumlusu" : "Personel");

            dgvKullanicilar.CellClick += (s, e) =>
            {
                if (e.RowIndex < 0) return;
                var row = dgvKullanicilar.Rows[e.RowIndex];
                seciliKullaniciId = Convert.ToInt32(row.Cells["Id"].Value);
                txtAdSoyad.Text = row.Cells["Ad Soyad"].Value.ToString();
                txtKadi.Text = row.Cells["Kullanıcı Adı"].Value.ToString();
                txtParola.Clear();
                cmbBirim.SelectedItem = row.Cells["Birim"].Value.ToString();
                cmbRol.SelectedItem = row.Cells["Rol"].Value.ToString();
                chkAktif.Checked = row.Cells["Durum"].Value.ToString() == "Aktif";
            };

            btnKulTemizle.Click += (s, e) =>
            {
                seciliKullaniciId = 0;
                txtAdSoyad.Clear(); txtKadi.Clear(); txtParola.Clear();
                chkAktif.Checked = true;
            };

            btnKulEkle.Click += (s, e) =>
            {
                var res = servis.KullaniciEkle(txtAdSoyad.Text, txtKadi.Text, txtParola.Text, cmbBirim.Text, rolKodaCevir(cmbRol.Text), chkAktif.Checked);
                MessageBox.Show(res.Mesaj, res.Basarili ? "Başarılı" : "Uyarı", MessageBoxButtons.OK, res.Basarili ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
                if (res.Basarili) { btnKulTemizle.PerformClick(); listeleriYenile(); }
            };

            btnKulGuncelle.Click += (s, e) =>
            {
                if (seciliKullaniciId == 0) { MessageBox.Show("Lütfen tablodan güncellenecek kullanıcıyı seçiniz."); return; }
                var res = servis.KullaniciGuncelle(seciliKullaniciId, txtAdSoyad.Text, txtKadi.Text, txtParola.Text, cmbBirim.Text, rolKodaCevir(cmbRol.Text), chkAktif.Checked);
                MessageBox.Show(res.Mesaj, res.Basarili ? "Başarılı" : "Uyarı", MessageBoxButtons.OK, res.Basarili ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
                if (res.Basarili) listeleriYenile();
            };

            btnKulSil.Click += (s, e) =>
            {
                if (seciliKullaniciId == 0) { MessageBox.Show("Lütfen silinecek kullanıcıyı seçiniz."); return; }
                if (MessageBox.Show($"'{txtKadi.Text}' kullanıcısını silmek istediğinize emin misiniz?", "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    var res = servis.KullaniciSil(seciliKullaniciId, txtKadi.Text);
                    MessageBox.Show(res.Mesaj, res.Basarili ? "Bilgi" : "Engellendi", MessageBoxButtons.OK, res.Basarili ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
                    if (res.Basarili) { btnKulTemizle.PerformClick(); listeleriYenile(); }
                }
            };

            dgvBirimler.CellClick += (s, e) =>
            {
                if (e.RowIndex < 0) return;
                var row = dgvBirimler.Rows[e.RowIndex];
                seciliBirimId = Convert.ToInt32(row.Cells["Id"].Value);
                seciliEskiBirimAdi = row.Cells["Birim Adı"].Value.ToString();
                txtBirimAdi.Text = seciliEskiBirimAdi;
            };

            btnBirimEkle.Click += (s, e) =>
            {
                var res = servis.BirimEkle(txtBirimAdi.Text);
                MessageBox.Show(res.Mesaj, res.Basarili ? "Başarılı" : "Uyarı", MessageBoxButtons.OK, res.Basarili ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
                if (res.Basarili) { txtBirimAdi.Clear(); listeleriYenile(); }
            };

            btnBirimGuncelle.Click += (s, e) =>
            {
                if (seciliBirimId == 0) { MessageBox.Show("Lütfen listeden bir birim seçiniz."); return; }
                var res = servis.BirimGuncelle(seciliBirimId, seciliEskiBirimAdi, txtBirimAdi.Text);
                MessageBox.Show(res.Mesaj, res.Basarili ? "Başarılı" : "Uyarı", MessageBoxButtons.OK, res.Basarili ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
                if (res.Basarili) { seciliBirimId = 0; txtBirimAdi.Clear(); listeleriYenile(); }
            };

            btnBirimSil.Click += (s, e) =>
            {
                if (seciliBirimId == 0) { MessageBox.Show("Lütfen silinecek birimi seçiniz."); return; }
                var res = servis.BirimSil(seciliBirimId, seciliEskiBirimAdi);
                MessageBox.Show(res.Mesaj, res.Basarili ? "Bilgi" : "Silme Engellendi", MessageBoxButtons.OK, res.Basarili ? MessageBoxIcon.Information : MessageBoxIcon.Stop);
                if (res.Basarili) { seciliBirimId = 0; txtBirimAdi.Clear(); listeleriYenile(); }
            };

            anaSplit.Panel1.Controls.Add(pnlSol);
            anaSplit.Panel2.Controls.Add(pnlSag);
            pnlIcerik.Controls.Add(anaSplit);

            listeleriYenile();
        }
    }
}