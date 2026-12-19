using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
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
        private bool bildirimKontrolEdiliyor = false;

        public Form2()
        {
            InitializeComponent();
            this.Controls.Clear();

            this.Text = "TMTYS - Kurumsal Taşıt ve Malzeme Talep Yönetim Sistemi";
            this.WindowState = FormWindowState.Maximized;
            this.BackColor = TemaYardimcisi.DisArkaPlan;

            BildirimTablosunuGarantile();
            ArayuzuOlustur();
            OzetSayfasiniGoster();

            // Açılışta yönetici hariç herkes için okunmamış onay/red bildirimlerini hemen kontrol et
            this.Shown += (s, e) => { KullaniciOnayRedBildirimleriniKontrolEt(); };

            // Her 5 saniyede bir görev saati dolan araçları kontrol et + yönetici hariç kullanıcılara yeni onay/red bildirimi düştüyse göster
            System.Windows.Forms.Timer canliTakipZamanlayici = new System.Windows.Forms.Timer();
            canliTakipZamanlayici.Interval = 5000;
            canliTakipZamanlayici.Tick += (s, e) =>
            {
                VeritabaniYardimcisi.SuresiDolanAraclariMusaitYap();
                KullaniciOnayRedBildirimleriniKontrolEt();
            };
            canliTakipZamanlayici.Start();

            this.FormClosed += (s, e) => { Application.Exit(); };
        }

        private void BildirimTablosunuGarantile()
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

        // Yönetici (Admin) hariç herkesin sayfasına onay/red sonucu otomatik düşer
        private void KullaniciOnayRedBildirimleriniKontrolEt()
        {
            if (VeritabaniYardimcisi.AktifRol == "Admin") return;
            if (bildirimKontrolEdiliyor) return;

            bildirimKontrolEdiliyor = true;
            try
            {
                List<int> okunanIdler = new List<int>();
                StringBuilder mesaj = new StringBuilder();

                using (var baglanti = VeritabaniYardimcisi.YeniBaglantiAc())
                {
                    using (var cmd = new SQLiteCommand("SELECT Id, TalepTuru, TalepDetay, SonucDurum, YoneticiNotu, TarihSaat FROM KullaniciBildirimleri WHERE HedefKullanici = @k AND OkunduMu = 0 ORDER BY Id ASC", baglanti))
                    {
                        cmd.Parameters.AddWithValue("@k", VeritabaniYardimcisi.AktifKullaniciAdi);
                        using (var rdr = cmd.ExecuteReader())
                        {
                            while (rdr.Read())
                            {
                                okunanIdler.Add(Convert.ToInt32(rdr["Id"]));
                                string durum = rdr["SonucDurum"].ToString();
                                string ikon = durum == "Onaylandı" ? "✅" : "❌";
                                mesaj.AppendLine($"{ikon} [{rdr["TalepTuru"]}] {rdr["TalepDetay"]}");
                                mesaj.AppendLine($"   Sonuç: {durum.ToUpper()}  |  Not: {rdr["YoneticiNotu"]}  ({rdr["TarihSaat"]})");
                                mesaj.AppendLine();
                            }
                        }
                    }

                    if (okunanIdler.Count > 0)
                    {
                        foreach (int id in okunanIdler)
                        {
                            using (var upd = new SQLiteCommand("UPDATE KullaniciBildirimleri SET OkunduMu = 1 WHERE Id = @id", baglanti))
                            {
                                upd.Parameters.AddWithValue("@id", id);
                                upd.ExecuteNonQuery();
                            }
                        }
                    }
                }

                if (okunanIdler.Count > 0)
                {
                    // Kontrol Paneli açıksa tabloyu anında yenile
                    if (lblSayfaBaslik.Text.StartsWith("Kontrol Paneli"))
                        OzetSayfasiniGoster();

                    MessageBox.Show(
                        "Talebinizle ilgili yeni değerlendirme sonucu ekranınıza düştü:\n\n" + mesaj.ToString(),
                        "🔔 Talep Onay / Red Bildirimi",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
            }
            catch { }
            finally
            {
                bildirimKontrolEdiliyor = false;
            }
        }

        private void ArayuzuOlustur()
        {
            // 1. SOL MENÜ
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
                Text = "KURUMSAL TALEP SİSTEMİ",
                Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(148, 163, 184),
                Size = new Size(265, 20),
                Location = new Point(0, 66),
                TextAlign = ContentAlignment.MiddleCenter
            };
            pnlSidebar.Controls.Add(lblAltLogo);

            int y = 105;
            Button btnOzet = MenuButonuOlustur("🏠   Kontrol Paneli & Duyurular", y);
            btnOzet.Click += (s, e) => { ButonAktifYap(btnOzet); OzetSayfasiniGoster(); };
            y += 46;

            Button btnMalzeme = MenuButonuOlustur("📦   Malzeme Talep Formu", y);
            btnMalzeme.Click += (s, e) => { ButonAktifYap(btnMalzeme); FormuIcerigeGom(new Form3(), "Malzeme Talep Oluşturma"); };
            y += 46;

            Button btnTasit = MenuButonuOlustur("🚗   Taşıt Talep Formu", y);
            btnTasit.Click += (s, e) => { ButonAktifYap(btnTasit); FormuIcerigeGom(new Form4(), "Taşıt Talep Oluşturma"); };
            y += 46;

            string rol = VeritabaniYardimcisi.AktifRol;
            string listeMetni = rol == "Admin" ? "📋   Tüm Talepler (Onay/Red)" :
                                rol == "BirimSorumlusu" ? "📋   Birim Talepleri (Onay/Red)" :
                                "📋   Taleplerimin Durumu";

            Button btnListe = MenuButonuOlustur(listeMetni, y);
            btnListe.Click += (s, e) => { ButonAktifYap(btnListe); FormuIcerigeGom(new Form5(), listeMetni.Trim()); };
            y += 46;

            Button btnProfil = MenuButonuOlustur("👤   Profilim", y);
            btnProfil.Click += (s, e) => { ButonAktifYap(btnProfil); ProfilSayfasiniGoster(); };
            y += 54;

            if (rol == "Admin")
            {
                Label lblYonetim = new Label()
                {
                    Text = "   YÖNETİCİ İŞLEMLERİ",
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

                Button btnStok = MenuButonuOlustur("📦   Malzeme Stok Yönetimi", y);
                btnStok.Click += (s, e) => { ButonAktifYap(btnStok); StokYonetimiGoster(); };
                y += 46;

                Button btnArac = MenuButonuOlustur("🚘   Araç Envanteri", y);
                btnArac.Click += (s, e) => { ButonAktifYap(btnArac); AracEnvanteriGoster(); };
                y += 46;
                

                Button btnDuyuruRapor = MenuButonuOlustur("📢   Duyuru, Rapor & Log", y);
                btnDuyuruRapor.Click += (s, e) => { ButonAktifYap(btnDuyuruRapor); DuyuruVeRaporGoster(); };
            }

            Button btnCikis = new Button()
            {
                Text = "   🚪   Oturumu Kapat",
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
            btnCikis.Click += (s, e) => { new Form1().Show(); this.Hide(); };
            pnlSidebar.Controls.Add(btnCikis);

            ButonAktifYap(btnOzet);

            // 2. ÜST BAR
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
                Text = $"👤  {adSoyad} ({rol})   |   📅 {DateTime.Now:dd.MM.yyyy}   ",
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = TemaYardimcisi.TmtysMavi,
                AutoSize = false,
                Size = new Size(460, 68),
                Dock = DockStyle.Right,
                TextAlign = ContentAlignment.MiddleRight
            };
            pnlTopbar.Controls.Add(lblKullaniciBilgi);

            // 3. ANA İÇERİK ALANI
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

        private void FormuIcerigeGom(Form altForm, string baslik)
        {
            lblSayfaBaslik.Text = baslik;
            pnlIcerik.Controls.Clear();
            altForm.TopLevel = false;
            altForm.FormBorderStyle = FormBorderStyle.None;
            altForm.Dock = DockStyle.Fill;
            pnlIcerik.Controls.Add(altForm);
            altForm.Show();
        }

        private void OzetSayfasiniGoster()
        {
            lblSayfaBaslik.Text = "Kontrol Paneli — Genel Durum ve Duyurular";
            pnlIcerik.Controls.Clear();

            VeritabaniYardimcisi.SuresiDolanAraclariMusaitYap();

            string rol = VeritabaniYardimcisi.AktifRol;
            string filtreKosul = rol == "BirimSorumlusu" ? $" WHERE Birim = '{VeritabaniYardimcisi.AktifBirim.Replace("'", "''")}'" :
                                 rol != "Admin" ? $" WHERE KullaniciAdi = '{VeritabaniYardimcisi.AktifKullaniciAdi.Replace("'", "''")}'" : "";

            string bekleyenKosul = string.IsNullOrEmpty(filtreKosul)
                ? " WHERE Durum='Beklemede'"
                : filtreKosul + " AND Durum='Beklemede'";

            int malzemeSayi = SayiGetir("SELECT COUNT(*) FROM MalzemeTalepleri" + filtreKosul);
            int tasitSayi = SayiGetir("SELECT COUNT(*) FROM TasitTalepleri" + filtreKosul);
            int bekleyenSayi = SayiGetir("SELECT COUNT(*) FROM MalzemeTalepleri" + bekleyenKosul) +
                               SayiGetir("SELECT COUNT(*) FROM TasitTalepleri" + bekleyenKosul);
            int musaitAracSayi = SayiGetir("SELECT COUNT(*) FROM Araclar WHERE Durum='Müsait'");

            pnlIcerik.Controls.Add(IstatistikKartiOlustur(rol == "Personel" ? "📦 Malzeme Taleplerim" : "📦 Toplam Malzeme Talebi", malzemeSayi.ToString(), Color.FromArgb(2, 132, 199), 40, 25, 240));
            pnlIcerik.Controls.Add(IstatistikKartiOlustur(rol == "Personel" ? "🚗 Taşıt Taleplerim" : "🚗 Toplam Taşıt Talebi", tasitSayi.ToString(), Color.FromArgb(16, 185, 129), 300, 25, 240));
            pnlIcerik.Controls.Add(IstatistikKartiOlustur("⏳ Onay Bekleyen Talepler", bekleyenSayi.ToString(), Color.FromArgb(245, 158, 11), 560, 25, 240));
            pnlIcerik.Controls.Add(IstatistikKartiOlustur("🚘 Anlık Müsait Araç", musaitAracSayi.ToString(), Color.FromArgb(99, 102, 241), 820, 25, 240));

            int yKonum = 180;

            // YÖNETİCİ HARİÇ HERKES İÇİN: TALEPLERİME GELEN ONAY / RED SONUÇLARI KARTI
            if (rol != "Admin")
            {
                Panel sonucKart = new Panel()
                {
                    Location = new Point(40, yKonum),
                    Size = new Size(Math.Max(1020, pnlIcerik.ClientSize.Width - 80), 215),
                    Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                    BackColor = Color.White,
                    Padding = new Padding(25, 18, 25, 18)
                };

                Label lblSonucBaslik = new Label()
                {
                    Text = "🔔 Taleplerime Gelen Onay / Red Sonuçları (Otomatik Güncellenir)",
                    Font = new Font("Segoe UI", 13F, FontStyle.Bold),
                    ForeColor = TemaYardimcisi.TmtysMavi,
                    Dock = DockStyle.Top,
                    Height = 34
                };
                sonucKart.Controls.Add(lblSonucBaslik);

                DataGridView dgvSonuc = YeniTabloOlustur();
                dgvSonuc.Dock = DockStyle.Fill;
                using (var bag = VeritabaniYardimcisi.YeniBaglantiAc())
                using (var adp = new SQLiteDataAdapter("SELECT TarihSaat AS 'Tarih / Saat', TalepTuru AS 'Talep Türü', TalepDetay AS 'Talep Detayı', SonucDurum AS 'Sonuç', YoneticiNotu AS 'Yönetici Açıklaması' FROM KullaniciBildirimleri WHERE HedefKullanici = @k ORDER BY Id DESC", bag))
                {
                    adp.SelectCommand.Parameters.AddWithValue("@k", VeritabaniYardimcisi.AktifKullaniciAdi);
                    DataTable dt = new DataTable();
                    adp.Fill(dt);
                    dgvSonuc.DataSource = dt;
                }
                sonucKart.Controls.Add(dgvSonuc);
                dgvSonuc.BringToFront();

                pnlIcerik.Controls.Add(sonucKart);
                yKonum += 235;
            }

            // KURUM İÇİ DUYURULAR VE KRİTİK STOK UYARILARI
            Panel duyuruKart = new Panel()
            {
                Location = new Point(40, yKonum),
                Size = new Size(Math.Max(1020, pnlIcerik.ClientSize.Width - 80), rol == "Admin" ? 340 : 230),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                BackColor = Color.White,
                Padding = new Padding(25, 18, 25, 18)
            };

            Label lblDuyuruBaslik = new Label()
            {
                Text = rol == "Admin"
                    ? "📢 Kurum İçi Duyurular ve Kritik Stok Uyarıları (<60 Eşiği)"
                    : "📢 Kurum İçi Güncel Duyurular",
                Font = new Font("Segoe UI", 13F, FontStyle.Bold),
                ForeColor = TemaYardimcisi.KoyuYazi,
                Dock = DockStyle.Top,
                Height = 34
            };
            duyuruKart.Controls.Add(lblDuyuruBaslik);

            DataGridView dgvDuyuru = YeniTabloOlustur();
            dgvDuyuru.Dock = DockStyle.Fill;
            using (var bag = VeritabaniYardimcisi.YeniBaglantiAc())
            using (var adp = new SQLiteDataAdapter("SELECT Tarih, Baslik AS 'Duyuru Başlığı', Icerik AS 'Açıklama' FROM Duyurular ORDER BY Id DESC", bag))
            {
                DataTable dt = new DataTable();
                adp.Fill(dt);
                dgvDuyuru.DataSource = dt;
            }
            duyuruKart.Controls.Add(dgvDuyuru);
            dgvDuyuru.BringToFront();

            pnlIcerik.Controls.Add(duyuruKart);
        }

        private void ProfilSayfasiniGoster()
        {
            lblSayfaBaslik.Text = "Kullanıcı Profil Bilgileri";
            pnlIcerik.Controls.Clear();

            string adSoyad = string.IsNullOrEmpty(VeritabaniYardimcisi.AktifAdSoyad) ? "Zilan Uzuğ" : VeritabaniYardimcisi.AktifAdSoyad;
            string kullaniciAdi = string.IsNullOrEmpty(VeritabaniYardimcisi.AktifKullaniciAdi) ? "-" : VeritabaniYardimcisi.AktifKullaniciAdi;
            string birim = string.IsNullOrEmpty(VeritabaniYardimcisi.AktifBirim) ? "-" : VeritabaniYardimcisi.AktifBirim;
            string rol = string.IsNullOrEmpty(VeritabaniYardimcisi.AktifRol) ? "-" : VeritabaniYardimcisi.AktifRol;

            // Baş harf rozeti için initials
            string[] parcalar = adSoyad.Trim().Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            string basHarfler = parcalar.Length >= 2
                ? $"{char.ToUpper(parcalar[0][0])}{char.ToUpper(parcalar[parcalar.Length - 1][0])}"
                : (adSoyad.Length > 0 ? char.ToUpper(adSoyad[0]).ToString() : "U");

            int kartGenislik = Math.Max(720, pnlIcerik.ClientSize.Width - 64);

            // Ana Profil Kartı (Genişliği pencereye göre esner)
            Panel anaKart = new Panel()
            {
                Location = new Point(32, 28),
                Size = new Size(kartGenislik, 430),
                BackColor = Color.White,
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            };

            // Üst Kurumsal Bant
            Panel ustBant = new Panel()
            {
                Dock = DockStyle.Top,
                Height = 112,
                BackColor = TemaYardimcisi.KoyuLacivert,
                Padding = new Padding(28, 18, 28, 18)
            };

            Label lblAvatar = new Label()
            {
                Text = basHarfler,
                Size = new Size(72, 72),
                Location = new Point(28, 20),
                BackColor = TemaYardimcisi.TmtysMavi,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 20F, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter
            };

            Label lblTamAd = new Label()
            {
                Text = adSoyad,
                Location = new Point(118, 24),
                AutoSize = true,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 16F, FontStyle.Bold)
            };

            Label lblRolRozet = new Label()
            {
                Text = $"  {rol.ToUpper()}  •  {birim}  ",
                Location = new Point(120, 60),
                AutoSize = true,
                BackColor = Color.FromArgb(30, 41, 59),
                ForeColor = Color.FromArgb(125, 211, 252),
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                Padding = new Padding(4, 4, 4, 4)
            };

            ustBant.Controls.Add(lblAvatar);
            ustBant.Controls.Add(lblTamAd);
            ustBant.Controls.Add(lblRolRozet);

            // Alt Bilgi Grid Alanı (2x2 Düzenli Kartlar)
            TableLayoutPanel bilgiGrid = new TableLayoutPanel()
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(28, 24, 28, 24),
                ColumnCount = 2,
                RowCount = 2,
                BackColor = Color.White
            };
            bilgiGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            bilgiGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            bilgiGrid.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            bilgiGrid.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));

            bilgiGrid.Controls.Add(ProfilBilgiKutusu("AD SOYAD", adSoyad, new Padding(0, 0, 12, 12)), 0, 0);
            bilgiGrid.Controls.Add(ProfilBilgiKutusu("KULLANICI ADI", kullaniciAdi, new Padding(12, 0, 0, 12)), 1, 0);
            bilgiGrid.Controls.Add(ProfilBilgiKutusu("BAĞLI OLDUĞU BİRİM", birim, new Padding(0, 12, 12, 0)), 0, 1);
            bilgiGrid.Controls.Add(ProfilBilgiKutusu("SİSTEM YETKİ ROLÜ", rol, new Padding(12, 12, 0, 0)), 1, 1);

            anaKart.Controls.Add(bilgiGrid);
            anaKart.Controls.Add(ustBant);
            pnlIcerik.Controls.Add(anaKart);

            // Pencere boyutu değiştiğinde kart genişliğini koru
            pnlIcerik.Resize -= ProfilIcerik_Resize;
            pnlIcerik.Resize += ProfilIcerik_Resize;
        }

        private void ProfilIcerik_Resize(object sender, EventArgs e)
        {
            if (lblSayfaBaslik.Text == "Kullanıcı Profil Bilgileri" && pnlIcerik.Controls.Count > 0)
            {
                pnlIcerik.Controls[0].Width = Math.Max(720, pnlIcerik.ClientSize.Width - 64);
            }
        }

        private Panel ProfilBilgiKutusu(string baslik, string deger, Padding margin)
        {
            Panel kutu = new Panel()
            {
                Dock = DockStyle.Fill,
                Margin = margin,
                Padding = new Padding(18, 14, 18, 14),
                BackColor = Color.FromArgb(248, 250, 252)
            };

            Label lblBaslik = new Label()
            {
                Text = baslik,
                Dock = DockStyle.Top,
                Height = 22,
                ForeColor = Color.FromArgb(100, 116, 139),
                Font = new Font("Segoe UI", 8.5F, FontStyle.Bold)
            };

            Label lblDeger = new Label()
            {
                Text = deger,
                Dock = DockStyle.Fill,
                ForeColor = TemaYardimcisi.KoyuYazi,
                Font = new Font("Segoe UI", 12.5F, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleLeft
            };

            kutu.Controls.Add(lblDeger);
            kutu.Controls.Add(lblBaslik);
            return kutu;
        }

        private void KullaniciYonetimiGoster()
        {
            lblSayfaBaslik.Text = "Kullanıcı Yönetimi ve Birim Sorumlusu / Rol Atama";
            pnlIcerik.Controls.Clear();

            int icGenislik = Math.Max(820, pnlIcerik.ClientSize.Width - 56);

            // ÜST KART: Yeni Kullanıcı Ekleme & Rol/Birim Güncelleme Alanı
            Panel ustForm = new Panel()
            {
                Location = new Point(28, 22),
                Size = new Size(icGenislik, 148),
                BackColor = Color.White,
                Padding = new Padding(22, 16, 22, 16),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            };

            Label lblFormBaslik = new Label()
            {
                Text = "👤  Kullanıcı Hesabı Oluştur / Yetki ve Birim Güncelle",
                Location = new Point(22, 12),
                AutoSize = true,
                Font = new Font("Segoe UI", 10.5F, FontStyle.Bold),
                ForeColor = TemaYardimcisi.KoyuYazi
            };

            TextBox txtAdSoyad = new TextBox()
            {
                PlaceholderText = "Ad Soyad",
                Location = new Point(22, 42),
                Size = new Size(195, 34),
                Font = new Font("Segoe UI", 10F),
                BorderStyle = BorderStyle.FixedSingle
            };

            TextBox txtKadi = new TextBox()
            {
                PlaceholderText = "Kullanıcı Adı",
                Location = new Point(227, 42),
                Size = new Size(155, 34),
                Font = new Font("Segoe UI", 10F),
                BorderStyle = BorderStyle.FixedSingle
            };

            TextBox txtSifre = new TextBox()
            {
                PlaceholderText = "Şifre",
                Location = new Point(392, 42),
                Size = new Size(135, 34),
                Font = new Font("Segoe UI", 10F),
                BorderStyle = BorderStyle.FixedSingle
            };
            // 1. AD SOYAD: Sadece harf ve boşluk (sayı ve sembol engelli)
            txtAdSoyad.KeyPress += (s, e) =>
            {
                if (!char.IsControl(e.KeyChar) && !char.IsLetter(e.KeyChar) && e.KeyChar != ' ')
                    e.Handled = true;
            };
            txtAdSoyad.TextChanged += (s, e) =>
            {
                string temiz = System.Text.RegularExpressions.Regex.Replace(txtAdSoyad.Text, @"[^a-zA-ZçğıöşüÇĞİÖŞÜ\s]", "");
                if (txtAdSoyad.Text != temiz)
                {
                    int pos = txtAdSoyad.SelectionStart;
                    txtAdSoyad.Text = temiz;
                    txtAdSoyad.SelectionStart = Math.Max(0, Math.Min(pos, txtAdSoyad.Text.Length));
                }
            };

            // 2. KULLANICI ADI: Sadece harf (sayı, boşluk ve sembol engelli)
            txtKadi.KeyPress += (s, e) =>
            {
                if (!char.IsControl(e.KeyChar) && !char.IsLetter(e.KeyChar))
                    e.Handled = true;
            };
            txtKadi.TextChanged += (s, e) =>
            {
                string temiz = System.Text.RegularExpressions.Regex.Replace(txtKadi.Text, @"[^a-zA-ZçğıöşüÇĞİÖŞÜ]", "");
                if (txtKadi.Text != temiz)
                {
                    int pos = txtKadi.SelectionStart;
                    txtKadi.Text = temiz;
                    txtKadi.SelectionStart = Math.Max(0, Math.Min(pos, txtKadi.Text.Length));
                }
            };

            // 3. ŞİFRE: Sadece rakam (harf ve sembol engelli)
            txtSifre.KeyPress += (s, e) =>
            {
                if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
                    e.Handled = true;
            };
            txtSifre.TextChanged += (s, e) =>
            {
                string temiz = System.Text.RegularExpressions.Regex.Replace(txtSifre.Text, @"[^\d]", "");
                if (txtSifre.Text != temiz)
                {
                    int pos = txtSifre.SelectionStart;
                    txtSifre.Text = temiz;
                    txtSifre.SelectionStart = Math.Max(0, Math.Min(pos, txtSifre.Text.Length));
                }
            };

            ComboBox cmbBirim = new ComboBox()
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                Location = new Point(537, 42),
                Size = new Size(215, 34),
                Font = new Font("Segoe UI", 10F)
            };
            BirimleriComboyaYukle(cmbBirim);

            ComboBox cmbRol = new ComboBox()
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                Location = new Point(762, 42),
                Size = new Size(165, 34),
                Font = new Font("Segoe UI", 10F)
            };
            cmbRol.Items.AddRange(new string[] { "Personel", "BirimSorumlusu", "Admin" });
            cmbRol.SelectedIndex = 0;

            Button btnEkle = AksiyonButonu("➕ Kullanıcı Ekle", TemaYardimcisi.TmtysMavi, 22, 90, 175);
            Button btnRolGuncelle = AksiyonButonu("🔄 Seçili Kullanıcının Rol/Birimini Güncelle", Color.FromArgb(22, 163, 74), 209, 90, 315);
            Button btnSil = AksiyonButonu("🗑 Kullanıcıyı Sil", Color.FromArgb(220, 38, 38), 536, 90, 165);

            // ALT KART: Tam Genişlikte Kullanıcı Listesi Tablosu
            Panel tabloKart = new Panel()
            {
                Location = new Point(28, 188),
                Size = new Size(icGenislik, Math.Max(360, pnlIcerik.ClientSize.Height - 216)),
                BackColor = Color.White,
                Padding = new Padding(22, 16, 22, 18),
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right
            };

            Label lblTabloBaslik = new Label()
            {
                Text = "📋  Kayıtlı Sistem Kullanıcıları",
                Dock = DockStyle.Top,
                Height = 32,
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                ForeColor = TemaYardimcisi.KoyuYazi
            };

            DataGridView dgv = YeniTabloOlustur();
            dgv.Dock = DockStyle.Fill;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.MultiSelect = false;
            dgv.ReadOnly = true;
            dgv.RowHeadersVisible = false;
            dgv.RowTemplate.Height = 36;
            dgv.ColumnHeadersHeight = 40;
            dgv.ColumnHeadersDefaultCellStyle.BackColor = TemaYardimcisi.KoyuLacivert;
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            dgv.EnableHeadersVisualStyles = false;

            dgv.SelectionChanged += (s, e) =>
            {
                if (dgv.SelectedRows.Count == 0) return;
                var row = dgv.SelectedRows[0];
                if (row.Cells["Birim"]?.Value != null)
                    cmbBirim.SelectedItem = row.Cells["Birim"].Value.ToString();
                if (row.Cells["Yetki Rolü"]?.Value != null)
                    cmbRol.SelectedItem = row.Cells["Yetki Rolü"].Value.ToString();
            };

            Action listele = () =>
            {
                using (var bag = VeritabaniYardimcisi.YeniBaglantiAc())
                using (var adp = new SQLiteDataAdapter("SELECT Id, AdSoyad AS 'Ad Soyad', KullaniciAdi AS 'Kullanıcı Adı', Birim, Rol AS 'Yetki Rolü' FROM Kullanicilar ORDER BY Id ASC", bag))
                {
                    DataTable dt = new DataTable();
                    adp.Fill(dt);
                    dgv.DataSource = dt;
                    if (dgv.Columns["Id"] != null) dgv.Columns["Id"].Visible = false;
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
                    using (var bag = VeritabaniYardimcisi.YeniBaglantiAc())
                    using (var cmd = new SQLiteCommand("INSERT INTO Kullanicilar (KullaniciAdi, Sifre, AdSoyad, Birim, Rol) VALUES (@k, @s, @ad, @b, @r)", bag))
                    {
                        cmd.Parameters.AddWithValue("@k", txtKadi.Text.Trim());
                        cmd.Parameters.AddWithValue("@s", txtSifre.Text.Trim());
                        cmd.Parameters.AddWithValue("@ad", txtAdSoyad.Text.Trim());
                        cmd.Parameters.AddWithValue("@b", cmbBirim.Text);
                        cmd.Parameters.AddWithValue("@r", cmbRol.Text);
                        cmd.ExecuteNonQuery();
                    }
                    VeritabaniYardimcisi.LogKaydet($"Yeni kullanıcı eklendi: {txtKadi.Text} ({cmbRol.Text})");
                    txtAdSoyad.Clear(); txtKadi.Clear(); txtSifre.Clear();
                    listele();
                }
                catch (Exception ex) { MessageBox.Show("Hata: " + ex.Message); }
            };

            btnRolGuncelle.Click += (s, e) =>
            {
                if (dgv.SelectedRows.Count == 0 || cmbBirim.SelectedIndex == -1) { MessageBox.Show("Tablodan kullanıcı ve yukarıdan yeni birim/rol seçiniz!"); return; }
                int id = Convert.ToInt32(dgv.SelectedRows[0].Cells["Id"].Value);
                using (var bag = VeritabaniYardimcisi.YeniBaglantiAc())
                using (var cmd = new SQLiteCommand("UPDATE Kullanicilar SET Birim = @b, Rol = @r WHERE Id = @id", bag))
                {
                    cmd.Parameters.AddWithValue("@b", cmbBirim.Text);
                    cmd.Parameters.AddWithValue("@r", cmbRol.Text);
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }
                VeritabaniYardimcisi.LogKaydet($"Kullanıcı rol/birim güncellendi (ID: {id} -> {cmbRol.Text})");
                listele();
            };

            btnSil.Click += (s, e) =>
            {
                if (dgv.SelectedRows.Count == 0) return;
                string kadi = dgv.SelectedRows[0].Cells["Kullanıcı Adı"].Value.ToString();
                if (kadi == VeritabaniYardimcisi.AktifKullaniciAdi) { MessageBox.Show("Kendi aktif yönetici hesabınızı silemezsiniz!"); return; }
                int id = Convert.ToInt32(dgv.SelectedRows[0].Cells["Id"].Value);
                using (var bag = VeritabaniYardimcisi.YeniBaglantiAc())
                using (var cmd = new SQLiteCommand("DELETE FROM Kullanicilar WHERE Id = @id", bag)) { cmd.Parameters.AddWithValue("@id", id); cmd.ExecuteNonQuery(); }
                VeritabaniYardimcisi.LogKaydet($"Kullanıcı silindi: {kadi}");
                listele();
            };

            ustForm.Controls.AddRange(new Control[] { lblFormBaslik, txtAdSoyad, txtKadi, txtSifre, cmbBirim, cmbRol, btnEkle, btnRolGuncelle, btnSil });
            tabloKart.Controls.Add(dgv);
            tabloKart.Controls.Add(lblTabloBaslik);
            dgv.BringToFront();

            pnlIcerik.Controls.Add(tabloKart);
            pnlIcerik.Controls.Add(ustForm);
            listele();
        }

        private void BirimYonetimiGoster()
        {
            lblSayfaBaslik.Text = "Kurum Birimleri Tanımlama";
            pnlIcerik.Controls.Clear();

            int icGenislik = Math.Max(820, pnlIcerik.ClientSize.Width - 56);

            // ÜST KART: Yeni Birim Ekleme ve Silme Alanı
            Panel ustKart = new Panel()
            {
                Location = new Point(28, 22),
                Size = new Size(icGenislik, 106),
                BackColor = Color.White,
                Padding = new Padding(22, 16, 22, 16),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            };

            Label lblFormBaslik = new Label()
            {
                Text = "🏢  Yeni Birim / Şube Tanımla veya Mevcut Birimi Kaldır",
                Location = new Point(22, 12),
                AutoSize = true,
                Font = new Font("Segoe UI", 10.5F, FontStyle.Bold),
                ForeColor = TemaYardimcisi.KoyuYazi
            };

            TextBox txtBirim = new TextBox()
            {
                PlaceholderText = "Yeni Birim / Şube Adı ",
                Location = new Point(22, 46),
                Size = new Size(380, 36),
                Font = new Font("Segoe UI", 10.5F),
                BorderStyle = BorderStyle.FixedSingle
            };

            // Yeni Birim / Şube Adı: Sadece harf ve boşluk (sayılar yazılmaz)
            txtBirim.KeyPress += (s, e) =>
            {
                if (!char.IsControl(e.KeyChar) && !char.IsLetter(e.KeyChar) && e.KeyChar != ' ')
                    e.Handled = true;
            };
            txtBirim.TextChanged += (s, e) =>
            {
                string temiz = Regex.Replace(txtBirim.Text, @"[^a-zA-ZçğıöşüÇĞİÖŞÜ\s]", "");
                if (txtBirim.Text != temiz)
                {
                    int pos = txtBirim.SelectionStart;
                    txtBirim.Text = temiz;
                    txtBirim.SelectionStart = Math.Max(0, Math.Min(pos, txtBirim.Text.Length));
                }
            };

            Button btnEkle = AksiyonButonu("➕ Birim Ekle", TemaYardimcisi.TmtysMavi, 416, 45, 160);
            Button btnSil = AksiyonButonu("🗑 Seçili Birimi Sil", Color.FromArgb(220, 38, 38), 588, 45, 180);

            // ALT KART: Tam Genişlikte Birim Listesi Tablosu
            Panel tabloKart = new Panel()
            {
                Location = new Point(28, 146),
                Size = new Size(icGenislik, Math.Max(380, pnlIcerik.ClientSize.Height - 174)),
                BackColor = Color.White,
                Padding = new Padding(22, 16, 22, 18),
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right
            };

            Label lblTabloBaslik = new Label()
            {
                Text = "📋  Tanımlı Kurum Birimleri",
                Dock = DockStyle.Top,
                Height = 32,
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                ForeColor = TemaYardimcisi.KoyuYazi
            };

            DataGridView dgv = YeniTabloOlustur();
            dgv.Dock = DockStyle.Fill;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.MultiSelect = false;
            dgv.ReadOnly = true;
            dgv.RowHeadersVisible = false;
            dgv.RowTemplate.Height = 36;
            dgv.ColumnHeadersHeight = 40;
            dgv.ColumnHeadersDefaultCellStyle.BackColor = TemaYardimcisi.KoyuLacivert;
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            dgv.EnableHeadersVisualStyles = false;

            Action listele = () =>
            {
                using (var bag = VeritabaniYardimcisi.YeniBaglantiAc())
                using (var adp = new SQLiteDataAdapter("SELECT Id, BirimAdi AS 'Tanımlı Birim Adı' FROM Birimler ORDER BY BirimAdi ASC", bag))
                {
                    DataTable dt = new DataTable();
                    adp.Fill(dt);
                    dgv.DataSource = dt;
                    if (dgv.Columns["Id"] != null) dgv.Columns["Id"].Visible = false;
                }
            };

            btnEkle.Click += (s, e) =>
            {
                string temizBirim = Regex.Replace(txtBirim.Text.Trim(), @"[^a-zA-ZçğıöşüÇĞİÖŞÜ\s]", "").Trim();
                if (string.IsNullOrWhiteSpace(temizBirim)) return;

                using (var bag = VeritabaniYardimcisi.YeniBaglantiAc())
                using (var cmd = new SQLiteCommand("INSERT OR IGNORE INTO Birimler (BirimAdi) VALUES (@b)", bag))
                {
                    cmd.Parameters.AddWithValue("@b", temizBirim);
                    cmd.ExecuteNonQuery();
                }
                VeritabaniYardimcisi.LogKaydet($"Yeni birim tanımlandı: {temizBirim}");
                txtBirim.Clear();
                listele();
            };

            btnSil.Click += (s, e) =>
            {
                if (dgv.SelectedRows.Count == 0) return;
                int id = Convert.ToInt32(dgv.SelectedRows[0].Cells["Id"].Value);
                string silinenBirim = dgv.SelectedRows[0].Cells["Tanımlı Birim Adı"].Value?.ToString() ?? "";
                using (var bag = VeritabaniYardimcisi.YeniBaglantiAc())
                using (var cmd = new SQLiteCommand("DELETE FROM Birimler WHERE Id = @id", bag))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }
                VeritabaniYardimcisi.LogKaydet($"Birim silindi: {silinenBirim}");
                listele();
            };

            ustKart.Controls.AddRange(new Control[] { lblFormBaslik, txtBirim, btnEkle, btnSil });
            tabloKart.Controls.Add(dgv);
            tabloKart.Controls.Add(lblTabloBaslik);
            dgv.BringToFront();

            pnlIcerik.Controls.Add(tabloKart);
            pnlIcerik.Controls.Add(ustKart);
            listele();
        }

        private void StokYonetimiGoster()
        {
            lblSayfaBaslik.Text = "Malzeme Stok Yönetimi";
            pnlIcerik.Controls.Clear();

            int icGenislik = Math.Max(820, pnlIcerik.ClientSize.Width - 56);

            Panel ustKart = new Panel()
            {
                Location = new Point(28, 22),
                Size = new Size(icGenislik, 118),
                BackColor = Color.White,
                Padding = new Padding(22, 16, 22, 16),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            };

            Label lblFormBaslik = new Label()
            {
                Text = "📦  Malzeme Stok Yönetimi (Kritik Eşik: <60)",
                Location = new Point(22, 12),
                AutoSize = true,
                Font = new Font("Segoe UI", 10.5F, FontStyle.Bold),
                ForeColor = TemaYardimcisi.KoyuYazi
            };

            TextBox txtMalzeme = new TextBox()
            {
                PlaceholderText = "Malzeme Adı",
                Location = new Point(22, 46),
                Size = new Size(240, 34),
                Font = new Font("Segoe UI", 10F),
                BorderStyle = BorderStyle.FixedSingle
            };

            TextBox txtAdet = new TextBox()
            {
                PlaceholderText = "Miktar",
                Location = new Point(274, 46),
                Size = new Size(100, 34),
                Font = new Font("Segoe UI", 10F),
                BorderStyle = BorderStyle.FixedSingle
            };
            // Malzeme Adı: Sadece harf ve boşluk (sayılar yazılmaz)
            txtMalzeme.KeyPress += (s, e) =>
            {
                if (!char.IsControl(e.KeyChar) && !char.IsLetter(e.KeyChar) && e.KeyChar != ' ')
                    e.Handled = true;
            };
            txtMalzeme.TextChanged += (s, e) =>
            {
                string temiz = Regex.Replace(txtMalzeme.Text, @"[^a-zA-ZçğıöşüÇĞİÖŞÜ\s]", "");
                if (txtMalzeme.Text != temiz)
                {
                    int pos = txtMalzeme.SelectionStart;
                    txtMalzeme.Text = temiz;
                    txtMalzeme.SelectionStart = Math.Max(0, Math.Min(pos, txtMalzeme.Text.Length));
                }
            };

            // Miktar: Sadece sayılar (harfler ve semboller yazılmaz)
            txtAdet.KeyPress += (s, e) =>
            {
                if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
                    e.Handled = true;
            };
            txtAdet.TextChanged += (s, e) =>
            {
                string temiz = Regex.Replace(txtAdet.Text, @"[^\d]", "");
                if (txtAdet.Text != temiz)
                {
                    int pos = txtAdet.SelectionStart;
                    txtAdet.Text = temiz;
                    txtAdet.SelectionStart = Math.Max(0, Math.Min(pos, txtAdet.Text.Length));
                }
            };

            ComboBox cmbBirim = new ComboBox()
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                Location = new Point(386, 46),
                Size = new Size(125, 34),
                Font = new Font("Segoe UI", 10F)
            };
            cmbBirim.Items.AddRange(new string[] { "Adet", "Paket", "Kutu", "Metre", "Litre", "Set" });
            cmbBirim.SelectedIndex = 0;

            Button btnStokEkle = AksiyonButonu("➕ Kaydet / Stok Artır", TemaYardimcisi.TmtysMavi, 526, 45, 200);
            Button btnStokSil = AksiyonButonu("🗑 Sil", Color.FromArgb(220, 38, 38), 738, 45, 110);

            Panel tabloKart = new Panel()
            {
                Location = new Point(28, 158),
                Size = new Size(icGenislik, Math.Max(380, pnlIcerik.ClientSize.Height - 186)),
                BackColor = Color.White,
                Padding = new Padding(22, 16, 22, 18),
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right
            };

            Label lblTabloBaslik = new Label()
            {
                Text = "📋  Depo Stok Listesi",
                Dock = DockStyle.Top,
                Height = 32,
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                ForeColor = TemaYardimcisi.KoyuYazi
            };

            DataGridView dgvStok = YeniTabloOlustur();
            dgvStok.Dock = DockStyle.Fill;
            dgvStok.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvStok.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvStok.MultiSelect = false;
            dgvStok.ReadOnly = true;
            dgvStok.RowHeadersVisible = false;
            dgvStok.RowTemplate.Height = 36;
            dgvStok.ColumnHeadersHeight = 40;
            dgvStok.ColumnHeadersDefaultCellStyle.BackColor = TemaYardimcisi.KoyuLacivert;
            dgvStok.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvStok.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            dgvStok.EnableHeadersVisualStyles = false;

            Action stokListele = () =>
            {
                using (var bag = VeritabaniYardimcisi.YeniBaglantiAc())
                using (var adp = new SQLiteDataAdapter("SELECT MalzemeAdi AS 'Malzeme', StokMiktari AS 'Mevcut Stok', Birim, CASE WHEN StokMiktari = 0 THEN '🚨 Tükendi' WHEN StokMiktari < 60 THEN '⚠ Kritik (<60)' ELSE '✔ Yeterli' END AS 'Durum' FROM Malzemeler ORDER BY StokMiktari ASC", bag))
                {
                    DataTable dt = new DataTable();
                    adp.Fill(dt);
                    dgvStok.DataSource = dt;
                }
            };

            btnStokEkle.Click += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(txtMalzeme.Text) || !int.TryParse(txtAdet.Text, out int miktar)) return;
                using (var bag = VeritabaniYardimcisi.YeniBaglantiAc())
                using (var cmd = new SQLiteCommand("INSERT INTO Malzemeler (MalzemeAdi, StokMiktari, Birim) VALUES (@ad, @m, @b) ON CONFLICT(MalzemeAdi) DO UPDATE SET StokMiktari = StokMiktari + @m", bag))
                {
                    cmd.Parameters.AddWithValue("@ad", txtMalzeme.Text.Trim());
                    cmd.Parameters.AddWithValue("@m", miktar);
                    cmd.Parameters.AddWithValue("@b", cmbBirim.Text);
                    cmd.ExecuteNonQuery();
                }
                VeritabaniYardimcisi.LogKaydet($"Stok güncellendi: {txtMalzeme.Text} (+{miktar})");
                txtMalzeme.Clear();
                txtAdet.Clear();
                stokListele();
            };

            btnStokSil.Click += (s, e) =>
            {
                if (dgvStok.SelectedRows.Count == 0) return;
                string ad = dgvStok.SelectedRows[0].Cells["Malzeme"].Value.ToString();
                using (var bag = VeritabaniYardimcisi.YeniBaglantiAc())
                using (var cmd = new SQLiteCommand("DELETE FROM Malzemeler WHERE MalzemeAdi = @ad", bag))
                {
                    cmd.Parameters.AddWithValue("@ad", ad);
                    cmd.ExecuteNonQuery();
                }
                VeritabaniYardimcisi.LogKaydet($"Malzeme silindi: {ad}");
                stokListele();
            };

            ustKart.Controls.AddRange(new Control[] { lblFormBaslik, txtMalzeme, txtAdet, cmbBirim, btnStokEkle, btnStokSil });
            tabloKart.Controls.Add(dgvStok);
            tabloKart.Controls.Add(lblTabloBaslik);
            dgvStok.BringToFront();

            pnlIcerik.Controls.Add(tabloKart);
            pnlIcerik.Controls.Add(ustKart);
            stokListele();
        }
        private void AracEnvanteriGoster()
        {
            lblSayfaBaslik.Text = "Araç Envanteri ve Otomatik Görev Durumu";
            pnlIcerik.Controls.Clear();

            VeritabaniYardimcisi.SuresiDolanAraclariMusaitYap();

            int icGenislik = Math.Max(820, pnlIcerik.ClientSize.Width - 56);

            Panel ustKart = new Panel()
            {
                Location = new Point(28, 22),
                Size = new Size(icGenislik, 152),
                BackColor = Color.White,
                Padding = new Padding(22, 16, 22, 16),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            };

            Label lblFormBaslik = new Label()
            {
                Text = "🚘  Araç Envanteri — Otomatik Görev Durumu",
                Location = new Point(22, 12),
                AutoSize = true,
                Font = new Font("Segoe UI", 10.5F, FontStyle.Bold),
                ForeColor = TemaYardimcisi.KoyuYazi
            };

            TextBox txtPlaka = new TextBox()
            {
                PlaceholderText = "Plaka (Örn: 65 K 0577)",
                Location = new Point(22, 44),
                Size = new Size(190, 34),
                Font = new Font("Segoe UI", 10F),
                BorderStyle = BorderStyle.FixedSingle
            };

            ComboBox cmbAracTuru = new ComboBox()
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                Location = new Point(224, 44),
                Size = new Size(185, 34),
                Font = new Font("Segoe UI", 10F)
            };
            cmbAracTuru.Items.AddRange(new string[] { "Binek", "Minibüs", "Hafif Ticari", "Arazi / Pikap" });
            cmbAracTuru.SelectedIndex = 0;

            TextBox txtModel = new TextBox()
            {
                PlaceholderText = "Marka / Model",
                Location = new Point(421, 44),
                Size = new Size(210, 34),
                Font = new Font("Segoe UI", 10F),
                BorderStyle = BorderStyle.FixedSingle
            };

            Button btnAracEkle = AksiyonButonu("➕ Araç Ekle", Color.FromArgb(22, 163, 74), 22, 92, 145);
            Button btnMusaitYap = AksiyonButonu("🚘 Müsait", TemaYardimcisi.TmtysMavi, 179, 92, 130);
            Button btnBakimaAl = AksiyonButonu("🛠 Bakıma", Color.FromArgb(245, 158, 11), 321, 92, 135);
            Button btnAracSil = AksiyonButonu("🗑 Sil", Color.FromArgb(220, 38, 38), 468, 92, 110);

            Panel tabloKart = new Panel()
            {
                Location = new Point(28, 192),
                Size = new Size(icGenislik, Math.Max(360, pnlIcerik.ClientSize.Height - 220)),
                BackColor = Color.White,
                Padding = new Padding(22, 16, 22, 18),
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right
            };

            Label lblTabloBaslik = new Label()
            {
                Text = "📋  Kayıtlı Araç Filosu",
                Dock = DockStyle.Top,
                Height = 32,
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                ForeColor = TemaYardimcisi.KoyuYazi
            };

            DataGridView dgvArac = YeniTabloOlustur();
            dgvArac.Dock = DockStyle.Fill;
            dgvArac.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvArac.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvArac.MultiSelect = false;
            dgvArac.ReadOnly = true;
            dgvArac.RowHeadersVisible = false;
            dgvArac.RowTemplate.Height = 36;
            dgvArac.ColumnHeadersHeight = 40;
            dgvArac.ColumnHeadersDefaultCellStyle.BackColor = TemaYardimcisi.KoyuLacivert;
            dgvArac.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvArac.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            dgvArac.EnableHeadersVisualStyles = false;

            Action aracListele = () =>
            {
                using (var bag = VeritabaniYardimcisi.YeniBaglantiAc())
                using (var adp = new SQLiteDataAdapter(@"SELECT Plaka, AracTuru AS 'Araç Türü', Model, Durum,
                    IFNULL(GorevBitisZamani, '-') AS 'Görev Bitiş Saati',
                    IFNULL(SonBakimTarihi, '-') AS 'Son Bakım'
                    FROM Araclar ORDER BY Plaka ASC", bag))
                {
                    DataTable dt = new DataTable();
                    adp.Fill(dt);
                    dgvArac.DataSource = dt;
                }
            };

            btnAracEkle.Click += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(txtPlaka.Text)) return;
                using (var bag = VeritabaniYardimcisi.YeniBaglantiAc())
                using (var cmd = new SQLiteCommand("INSERT OR IGNORE INTO Araclar (Plaka, AracTuru, Model, Durum, SonBakimTarihi) VALUES (@p, @t, @m, 'Müsait', @b)", bag))
                {
                    cmd.Parameters.AddWithValue("@p", txtPlaka.Text.Trim().ToUpper());
                    cmd.Parameters.AddWithValue("@t", cmbAracTuru.Text);
                    cmd.Parameters.AddWithValue("@m", txtModel.Text.Trim());
                    cmd.Parameters.AddWithValue("@b", DateTime.Now.ToString("yyyy-MM-dd"));
                    cmd.ExecuteNonQuery();
                }
                VeritabaniYardimcisi.LogKaydet($"Yeni araç eklendi: {txtPlaka.Text.Trim().ToUpper()}");
                txtPlaka.Clear();
                txtModel.Clear();
                aracListele();
            };

            Action<string> durumDegistir = (yeniDurum) =>
            {
                if (dgvArac.SelectedRows.Count == 0) return;
                string plaka = dgvArac.SelectedRows[0].Cells["Plaka"].Value.ToString();
                using (var bag = VeritabaniYardimcisi.YeniBaglantiAc())
                using (var cmd = new SQLiteCommand(
                    yeniDurum == "Bakımda"
                        ? "UPDATE Araclar SET Durum = @d, GorevBitisZamani = NULL, SonBakimTarihi = @b WHERE Plaka = @p"
                        : "UPDATE Araclar SET Durum = @d, GorevBitisZamani = NULL WHERE Plaka = @p", bag))
                {
                    cmd.Parameters.AddWithValue("@d", yeniDurum);
                    cmd.Parameters.AddWithValue("@p", plaka);
                    if (yeniDurum == "Bakımda")
                        cmd.Parameters.AddWithValue("@b", DateTime.Now.ToString("yyyy-MM-dd"));
                    cmd.ExecuteNonQuery();
                }
                VeritabaniYardimcisi.LogKaydet($"Araç durumu güncellendi ({plaka} -> {yeniDurum})");
                aracListele();
            };

            btnMusaitYap.Click += (s, e) => durumDegistir("Müsait");
            btnBakimaAl.Click += (s, e) => durumDegistir("Bakımda");

            btnAracSil.Click += (s, e) =>
            {
                if (dgvArac.SelectedRows.Count == 0) return;
                string plaka = dgvArac.SelectedRows[0].Cells["Plaka"].Value.ToString();
                using (var bag = VeritabaniYardimcisi.YeniBaglantiAc())
                using (var cmd = new SQLiteCommand("DELETE FROM Araclar WHERE Plaka = @p", bag))
                {
                    cmd.Parameters.AddWithValue("@p", plaka);
                    cmd.ExecuteNonQuery();
                }
                VeritabaniYardimcisi.LogKaydet($"Araç silindi: {plaka}");
                aracListele();
            };

            ustKart.Controls.AddRange(new Control[] { lblFormBaslik, txtPlaka, cmbAracTuru, txtModel, btnAracEkle, btnMusaitYap, btnBakimaAl, btnAracSil });
            tabloKart.Controls.Add(dgvArac);
            tabloKart.Controls.Add(lblTabloBaslik);
            dgvArac.BringToFront();

            pnlIcerik.Controls.Add(tabloKart);
            pnlIcerik.Controls.Add(ustKart);
            aracListele();
        }

        private void DuyuruVeRaporGoster()
        {
            lblSayfaBaslik.Text = "Duyuru Yönetimi, Rapor Dışa Aktarma ve Sistem İşlem Geçmişi";
            pnlIcerik.Controls.Clear();

            Panel ust = new Panel() { Dock = DockStyle.Top, Height = 120, BackColor = Color.White, Padding = new Padding(25, 15, 25, 15) };
            TextBox txtBaslik = new TextBox() { PlaceholderText = "Duyuru Başlığı", Location = new Point(25, 18), Size = new Size(260, 32) };
            TextBox txtIcerik = new TextBox() { PlaceholderText = "Duyuru Metni...", Location = new Point(300, 18), Size = new Size(440, 32) };
            // Duyuru Başlığı: Sadece harf ve boşluk (sayılar yazılmaz)
            txtBaslik.KeyPress += (s, e) =>
            {
                if (!char.IsControl(e.KeyChar) && !char.IsLetter(e.KeyChar) && e.KeyChar != ' ')
                    e.Handled = true;
            };
            txtBaslik.TextChanged += (s, e) =>
            {
                string temiz = Regex.Replace(txtBaslik.Text, @"[^a-zA-ZçğıöşüÇĞİÖŞÜ\s]", "");
                if (txtBaslik.Text != temiz)
                {
                    int pos = txtBaslik.SelectionStart;
                    txtBaslik.Text = temiz;
                    txtBaslik.SelectionStart = Math.Max(0, Math.Min(pos, txtBaslik.Text.Length));
                }
            };

            // Duyuru Metni / Açıklaması: Sadece harf ve boşluk (sayılar yazılmaz)
            txtIcerik.KeyPress += (s, e) =>
            {
                if (!char.IsControl(e.KeyChar) && !char.IsLetter(e.KeyChar) && e.KeyChar != ' ')
                    e.Handled = true;
            };
            txtIcerik.TextChanged += (s, e) =>
            {
                string temiz = Regex.Replace(txtIcerik.Text, @"[^a-zA-ZçğıöşüÇĞİÖŞÜ\s]", "");
                if (txtIcerik.Text != temiz)
                {
                    int pos = txtIcerik.SelectionStart;
                    txtIcerik.Text = temiz;
                    txtIcerik.SelectionStart = Math.Max(0, Math.Min(pos, txtIcerik.Text.Length));
                }
            };
            Button btnDuyuruYayinla = AksiyonButonu("📢 Duyuru Yayınla", TemaYardimcisi.TmtysMavi, 25, 62, 180);
            Button btnExcelAktar = AksiyonButonu("📥 Tüm Talepleri CSV (Excel) İndir", Color.FromArgb(22, 163, 74), 220, 62, 270);

            btnDuyuruYayinla.Click += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(txtBaslik.Text) || string.IsNullOrWhiteSpace(txtIcerik.Text)) return;
                using (var bag = VeritabaniYardimcisi.YeniBaglantiAc())
                using (var cmd = new SQLiteCommand("INSERT INTO Duyurular (Baslik, Icerik, Tarih) VALUES (@b, @i, @t)", bag))
                {
                    cmd.Parameters.AddWithValue("@b", txtBaslik.Text.Trim());
                    cmd.Parameters.AddWithValue("@i", txtIcerik.Text.Trim());
                    cmd.Parameters.AddWithValue("@t", DateTime.Now.ToString("yyyy-MM-dd"));
                    cmd.ExecuteNonQuery();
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
                using (var bag = VeritabaniYardimcisi.YeniBaglantiAc())
                using (var cmd = new SQLiteCommand("SELECT 'Malzeme', PersonelAdi, Birim, MalzemeAdi, Miktar, Durum, Tarih FROM MalzemeTalepleri UNION ALL SELECT 'Tasit', PersonelAdi, Birim, GidilecekYer, YolcuSayisi, Durum, Tarih FROM TasitTalepleri", bag))
                using (var rdr = cmd.ExecuteReader())
                {
                    while (rdr.Read())
                        sb.AppendLine($"{rdr[0]};{rdr[1]};{rdr[2]};{rdr[3]};{rdr[4]};{rdr[5]};{rdr[6]}");
                }
                File.WriteAllText(sfd.FileName, sb.ToString(), Encoding.UTF8);
                VeritabaniYardimcisi.LogKaydet("Sistem talep raporu CSV olarak dışa aktarıldı.");
                MessageBox.Show("Rapor başarıyla kaydedildi!", "Dışa Aktarım Tamamlandı");
            };

            ust.Controls.AddRange(new Control[] { txtBaslik, txtIcerik, btnDuyuruYayinla, btnExcelAktar });

            Panel logPanel = new Panel() { Dock = DockStyle.Fill, Padding = new Padding(25) };
            DataGridView dgvLog = YeniTabloOlustur(); dgvLog.Dock = DockStyle.Fill;
            using (var bag = VeritabaniYardimcisi.YeniBaglantiAc())
            using (var adp = new SQLiteDataAdapter("SELECT TarihSaat AS 'Tarih / Saat', KullaniciAdi AS 'İşlemi Yapan', Islem AS 'Sistem İşlem Kaydı' FROM IslemGecmisi ORDER BY Id DESC", bag))
            { DataTable dt = new DataTable(); adp.Fill(dt); dgvLog.DataSource = dt; }
            logPanel.Controls.Add(dgvLog);

            pnlIcerik.Controls.Add(logPanel);
            pnlIcerik.Controls.Add(ust);
        }

        private void BirimleriComboyaYukle(ComboBox cmb)
        {
            cmb.Items.Clear();
            using (var bag = VeritabaniYardimcisi.YeniBaglantiAc())
            using (var cmd = new SQLiteCommand("SELECT BirimAdi FROM Birimler ORDER BY BirimAdi ASC", bag))
            using (var rdr = cmd.ExecuteReader())
            {
                while (rdr.Read()) cmb.Items.Add(rdr["BirimAdi"].ToString());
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

        private Panel IstatistikKartiOlustur(string baslik, string deger, Color vurguRenk, int x, int y, int genislik = 270)
        {
            Panel kart = new Panel() { Size = new Size(genislik, 130), Location = new Point(x, y), BackColor = Color.White };
            kart.Controls.Add(new Panel() { Size = new Size(genislik, 6), Location = new Point(0, 0), BackColor = vurguRenk });
            kart.Controls.Add(new Label() { Text = baslik, Font = new Font("Segoe UI", 10F, FontStyle.Bold), ForeColor = Color.FromArgb(100, 116, 139), AutoSize = true, Location = new Point(18, 22) });
            kart.Controls.Add(new Label() { Text = deger, Font = new Font("Segoe UI", 26F, FontStyle.Bold), ForeColor = TemaYardimcisi.KoyuYazi, AutoSize = true, Location = new Point(18, 56) });
            return kart;
        }

        private int SayiGetir(string sql)
        {
            try
            {
                using (var baglanti = VeritabaniYardimcisi.YeniBaglantiAc())
                using (var cmd = new SQLiteCommand(sql, baglanti))
                    return Convert.ToInt32(cmd.ExecuteScalar());
            }
            catch { return 0; }
        }

        private void btnMalzemeTalep_Click(object sender, EventArgs e) { }
        private void btnTasitTalep_Click(object sender, EventArgs e) { }
    }
}