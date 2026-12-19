using System;
using System.Collections.Generic;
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
        private bool bildirimKontrolEdiliyor = false;

        private readonly string[] guvenlikSorulari = new string[]
        {
            "En sevdiğiniz meyve nedir?",
            "İlk evcil hayvanınızın adı nedir?",
            "Doğduğunuz şehir neresidir?",
            "En sevdiğiniz renk nedir?",
            "İlkokul öğretmeninizin adı nedir?"
        };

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

                Button btnStokArac = MenuButonuOlustur("🛠   Stok & Araç Yönetimi", y);
                btnStokArac.Click += (s, e) => { ButonAktifYap(btnStokArac); StokVeAracYonetimiGoster(); };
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
                                 rol == "Admin" ? " WHERE Durum IN ('Yönetici Onayı Bekliyor', 'Onaylandı', 'Reddedildi')" :
                                 $" WHERE KullaniciAdi = '{VeritabaniYardimcisi.AktifKullaniciAdi.Replace("'", "''")}'";

            string bekleyenKosul = rol == "BirimSorumlusu" ? $" WHERE Birim = '{VeritabaniYardimcisi.AktifBirim.Replace("'", "''")}' AND Durum='Birim Onayı Bekliyor'" :
                                   rol == "Admin" ? " WHERE Durum='Yönetici Onayı Bekliyor'" :
                                   $" WHERE KullaniciAdi = '{VeritabaniYardimcisi.AktifKullaniciAdi.Replace("'", "''")}' AND Durum IN ('Birim Onayı Bekliyor', 'Yönetici Onayı Bekliyor')";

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

        // PROFİLİM SAYFASI (GÜVENLİK SORUSU VE CEVABI GÜNCELLEME EKLENDİ)
        private void ProfilSayfasiniGoster()
        {
            lblSayfaBaslik.Text = "Kullanıcı Profil Bilgileri ve Güvenlik Ayarları";
            pnlIcerik.Controls.Clear();

            Panel kart = new Panel() { Location = new Point(40, 35), Size = new Size(560, 440), BackColor = Color.White, Padding = new Padding(30) };

            Label lblBilgi = new Label()
            {
                Text = $"Ad Soyad:  {VeritabaniYardimcisi.AktifAdSoyad}\n\n" +
                       $"Kullanıcı Adı:  {VeritabaniYardimcisi.AktifKullaniciAdi}\n\n" +
                       $"Bağlı Olduğu Birim:  {VeritabaniYardimcisi.AktifBirim}\n\n" +
                       $"Sistem Yetki Rolü:  {VeritabaniYardimcisi.AktifRol}",
                Font = new Font("Segoe UI", 11.5F, FontStyle.Bold),
                ForeColor = TemaYardimcisi.KoyuYazi,
                Location = new Point(30, 25),
                Size = new Size(500, 165)
            };

            Label lblCizgi = new Label() { Text = "──────────────────────────────────────────────────", ForeColor = Color.FromArgb(226, 232, 240), Location = new Point(30, 195), AutoSize = true };

            Label lblGuvenlikBaslik = new Label()
            {
                Text = "🔐 Şifre Sıfırlama Güvenlik Sorusu",
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                ForeColor = TemaYardimcisi.TmtysMavi,
                Location = new Point(30, 222),
                AutoSize = true
            };

            Label lblSoruSec = new Label() { Text = "Güvenlik Sorunuz:", Location = new Point(30, 256), AutoSize = true, Font = new Font("Segoe UI", 9.5F, FontStyle.Bold) };
            ComboBox cmbSoru = new ComboBox() { DropDownStyle = ComboBoxStyle.DropDownList, Location = new Point(30, 278), Size = new Size(495, 30), Font = new Font("Segoe UI", 10F) };
            cmbSoru.Items.AddRange(guvenlikSorulari);

            Label lblCevap = new Label() { Text = "Cevabınız:", Location = new Point(30, 316), AutoSize = true, Font = new Font("Segoe UI", 9.5F, FontStyle.Bold) };
            TextBox txtCevap = new TextBox() { Location = new Point(30, 338), Size = new Size(495, 30), Font = new Font("Segoe UI", 10F) };

            // Mevcut soruyu ve cevabı veritabanından getir
            try
            {
                using (var bag = VeritabaniYardimcisi.YeniBaglantiAc())
                using (var cmd = new SQLiteCommand("SELECT GuvenlikSorusu, GuvenlikCevabi FROM Kullanicilar WHERE KullaniciAdi = @k", bag))
                {
                    cmd.Parameters.AddWithValue("@k", VeritabaniYardimcisi.AktifKullaniciAdi);
                    using (var rdr = cmd.ExecuteReader())
                    {
                        if (rdr.Read())
                        {
                            string mevcutSoru = rdr["GuvenlikSorusu"]?.ToString() ?? "";
                            int idx = cmbSoru.Items.IndexOf(mevcutSoru);
                            cmbSoru.SelectedIndex = idx >= 0 ? idx : 0;
                            txtCevap.Text = rdr["GuvenlikCevabi"]?.ToString() ?? "";
                        }
                        else
                        {
                            cmbSoru.SelectedIndex = 0;
                        }
                    }
                }
            }
            catch { cmbSoru.SelectedIndex = 0; }

            Button btnKaydet = AksiyonButonu("💾 Güvenlik Sorusu ve Cevabı Kaydet", Color.FromArgb(22, 163, 74), 30, 382, 495);
            btnKaydet.Click += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(txtCevap.Text))
                {
                    MessageBox.Show("Lütfen güvenlik sorusu için bir cevap giriniz!", "Eksik Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                using (var bag = VeritabaniYardimcisi.YeniBaglantiAc())
                using (var cmd = new SQLiteCommand("UPDATE Kullanicilar SET GuvenlikSorusu = @s, GuvenlikCevabi = @c WHERE KullaniciAdi = @k", bag))
                {
                    cmd.Parameters.AddWithValue("@s", cmbSoru.Text);
                    cmd.Parameters.AddWithValue("@c", txtCevap.Text.Trim());
                    cmd.Parameters.AddWithValue("@k", VeritabaniYardimcisi.AktifKullaniciAdi);
                    cmd.ExecuteNonQuery();
                }
                VeritabaniYardimcisi.LogKaydet("Profil üzerinden güvenlik sorusu ve cevabı güncellendi.");
                MessageBox.Show("Güvenlik sorunuz ve cevabınız başarıyla güncellendi!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            };

            kart.Controls.AddRange(new Control[] { lblBilgi, lblCizgi, lblGuvenlikBaslik, lblSoruSec, cmbSoru, lblCevap, txtCevap, btnKaydet });
            pnlIcerik.Controls.Add(kart);
        }

        // KULLANICI YÖNETİMİ (GÜVENLİK SORUSU VE CEVABI EKLENDİ)
        // KULLANICI YÖNETİMİ (Güvenlik sorusu ve cevabı yönetici ekranından tamamen kaldırıldı)
        private void KullaniciYonetimiGoster()
        {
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

            Button btnEkle = AksiyonButonu("➕ Kullanıcı Ekle", TemaYardimcisi.TmtysMavi, 25, 70, 180);
            Button btnRolGuncelle = AksiyonButonu("🔄 Seçili Kullanıcının Rol/Birimini Güncelle", Color.FromArgb(22, 163, 74), 220, 70, 320);
            Button btnSil = AksiyonButonu("🗑 Kullanıcıyı Sil", Color.FromArgb(220, 38, 38), 555, 70, 170);

            DataGridView dgv = YeniTabloOlustur();
            Panel tabloPanel = new Panel() { Dock = DockStyle.Fill, Padding = new Padding(25) };
            tabloPanel.Controls.Add(dgv);

            Action listele = () =>
            {
                using (var bag = VeritabaniYardimcisi.YeniBaglantiAc())
                using (var adp = new SQLiteDataAdapter("SELECT Id, AdSoyad AS 'Ad Soyad', KullaniciAdi AS 'Kullanıcı Adı', Birim, Rol AS 'Yetki Rolü' FROM Kullanicilar", bag))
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

            ustForm.Controls.AddRange(new Control[] { txtAdSoyad, txtKadi, txtSifre, cmbBirim, cmbRol, btnEkle, btnRolGuncelle, btnSil });
            pnlIcerik.Controls.Add(tabloPanel);
            pnlIcerik.Controls.Add(ustForm);
            listele();
        }
        private void BirimYonetimiGoster()
        {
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
                using (var bag = VeritabaniYardimcisi.YeniBaglantiAc())
                using (var adp = new SQLiteDataAdapter("SELECT Id, BirimAdi AS 'Tanımlı Birim Adı' FROM Birimler ORDER BY BirimAdi ASC", bag))
                {
                    DataTable dt = new DataTable(); adp.Fill(dt); dgv.DataSource = dt;
                    if (dgv.Columns["Id"] != null) dgv.Columns["Id"].Visible = false;
                }
            };

            btnEkle.Click += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(txtBirim.Text)) return;
                using (var bag = VeritabaniYardimcisi.YeniBaglantiAc())
                using (var cmd = new SQLiteCommand("INSERT OR IGNORE INTO Birimler (BirimAdi) VALUES (@b)", bag))
                { cmd.Parameters.AddWithValue("@b", txtBirim.Text.Trim()); cmd.ExecuteNonQuery(); }
                VeritabaniYardimcisi.LogKaydet($"Yeni birim tanımlandı: {txtBirim.Text}");
                txtBirim.Clear(); listele();
            };

            btnSil.Click += (s, e) =>
            {
                if (dgv.SelectedRows.Count == 0) return;
                int id = Convert.ToInt32(dgv.SelectedRows[0].Cells["Id"].Value);
                using (var bag = VeritabaniYardimcisi.YeniBaglantiAc())
                using (var cmd = new SQLiteCommand("DELETE FROM Birimler WHERE Id = @id", bag)) { cmd.Parameters.AddWithValue("@id", id); cmd.ExecuteNonQuery(); }
                listele();
            };

            ust.Controls.AddRange(new Control[] { txtBirim, btnEkle, btnSil });
            pnlIcerik.Controls.Add(tabloPanel);
            pnlIcerik.Controls.Add(ust);
            listele();
        }

        private void StokVeAracYonetimiGoster()
        {
            lblSayfaBaslik.Text = "Malzeme Stok ve Kurum Araç / Bakım Yönetimi";
            pnlIcerik.Controls.Clear();

            TableLayoutPanel split = new TableLayoutPanel() { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1, Padding = new Padding(20) };
            split.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45F));
            split.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55F));

            // SOL: STOK YÖNETİMİ
            Panel solKart = new Panel() { Dock = DockStyle.Fill, BackColor = Color.White, Margin = new Padding(0, 0, 10, 0), Padding = new Padding(15) };
            Label lblStokBaslik = new Label() { Text = "📦 Malzeme & Stok Yönetimi (Kritik Eşik: <60)", Font = new Font("Segoe UI", 12F, FontStyle.Bold), Dock = DockStyle.Top, Height = 35 };
            Panel stokForm = new Panel() { Dock = DockStyle.Top, Height = 88 };
            TextBox txtMalzeme = new TextBox() { PlaceholderText = "Malzeme Adı", Location = new Point(0, 5), Size = new Size(170, 30) };
            TextBox txtAdet = new TextBox() { PlaceholderText = "Miktar", Location = new Point(178, 5), Size = new Size(75, 30) };
            ComboBox cmbBirim = new ComboBox() { DropDownStyle = ComboBoxStyle.DropDownList, Location = new Point(260, 5), Size = new Size(95, 30) };
            cmbBirim.Items.AddRange(new string[] { "Adet", "Paket", "Kutu", "Metre", "Litre", "Set" }); cmbBirim.SelectedIndex = 0;
            Button btnStokEkle = AksiyonButonu("➕ Kaydet / Stok Artır", TemaYardimcisi.TmtysMavi, 0, 44, 185);
            Button btnStokSil = AksiyonButonu("🗑 Sil", Color.FromArgb(220, 38, 38), 193, 44, 90);
            stokForm.Controls.AddRange(new Control[] { txtMalzeme, txtAdet, cmbBirim, btnStokEkle, btnStokSil });

            DataGridView dgvStok = YeniTabloOlustur(); dgvStok.Dock = DockStyle.Fill;
            Action stokListele = () =>
            {
                using (var bag = VeritabaniYardimcisi.YeniBaglantiAc())
                using (var adp = new SQLiteDataAdapter("SELECT MalzemeAdi AS 'Malzeme', StokMiktari AS 'Mevcut Stok', Birim, CASE WHEN StokMiktari = 0 THEN '🚨 Tükendi' WHEN StokMiktari < 60 THEN '⚠ Kritik (<60)' ELSE '✔ Yeterli' END AS 'Durum' FROM Malzemeler ORDER BY StokMiktari ASC", bag))
                { DataTable dt = new DataTable(); adp.Fill(dt); dgvStok.DataSource = dt; }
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
                txtMalzeme.Clear(); txtAdet.Clear(); stokListele();
            };
            btnStokSil.Click += (s, e) =>
            {
                if (dgvStok.SelectedRows.Count == 0) return;
                string ad = dgvStok.SelectedRows[0].Cells["Malzeme"].Value.ToString();
                using (var bag = VeritabaniYardimcisi.YeniBaglantiAc())
                using (var cmd = new SQLiteCommand("DELETE FROM Malzemeler WHERE MalzemeAdi = @ad", bag))
                { cmd.Parameters.AddWithValue("@ad", ad); cmd.ExecuteNonQuery(); }
                VeritabaniYardimcisi.LogKaydet($"Malzeme silindi: {ad}");
                stokListele();
            };
            solKart.Controls.Add(dgvStok); solKart.Controls.Add(stokForm); solKart.Controls.Add(lblStokBaslik);

            // SAĞ: ARAÇ & BAKIM YÖNETİMİ
            Panel sagKart = new Panel() { Dock = DockStyle.Fill, BackColor = Color.White, Margin = new Padding(10, 0, 0, 0), Padding = new Padding(15) };
            Label lblAracBaslik = new Label() { Text = "🚗 Araç Envanteri & Otomatik Görev Durumu", Font = new Font("Segoe UI", 12F, FontStyle.Bold), Dock = DockStyle.Top, Height = 35 };
            Panel aracForm = new Panel() { Dock = DockStyle.Top, Height = 88 };

            TextBox txtPlaka = new TextBox() { PlaceholderText = "Plaka (65 K 0577)", Location = new Point(0, 5), Size = new Size(125, 30) };
            ComboBox cmbAracTuru = new ComboBox() { DropDownStyle = ComboBoxStyle.DropDown, Location = new Point(132, 5), Size = new Size(145, 30) };
            cmbAracTuru.Items.AddRange(new string[] { "Binek", "Minibüs", "Hafif Ticari", "Arazi / Pikap" });
            cmbAracTuru.SelectedIndex = 0;

            TextBox txtModel = new TextBox() { PlaceholderText = "Marka / Model", Location = new Point(284, 5), Size = new Size(155, 30) };

            Button btnAracEkle = AksiyonButonu("➕ Araç Ekle", Color.FromArgb(22, 163, 74), 0, 44, 115);
            Button btnMusaitYap = AksiyonButonu("🏁 Müsait Yap", TemaYardimcisi.TmtysMavi, 121, 44, 120);
            Button btnBakimaAl = AksiyonButonu("🔧 Bakıma Al", Color.FromArgb(245, 158, 11), 247, 44, 115);
            Button btnAracSil = AksiyonButonu("🗑 Sil", Color.FromArgb(220, 38, 38), 368, 44, 72);

            aracForm.Controls.AddRange(new Control[] { txtPlaka, cmbAracTuru, txtModel, btnAracEkle, btnMusaitYap, btnBakimaAl, btnAracSil });

            DataGridView dgvArac = YeniTabloOlustur(); dgvArac.Dock = DockStyle.Fill;
            Action aracListele = () =>
            {
                VeritabaniYardimcisi.SuresiDolanAraclariMusaitYap();
                using (var bag = VeritabaniYardimcisi.YeniBaglantiAc())
                using (var adp = new SQLiteDataAdapter("SELECT Plaka, AracTuru AS 'Araç Türü', Model, Durum, IFNULL(GorevBitisZamani, '-') AS 'Görev Bitiş Saati', SonBakimTarihi AS 'Son Bakım' FROM Araclar", bag))
                { DataTable dt = new DataTable(); adp.Fill(dt); dgvArac.DataSource = dt; }
            };

            btnAracEkle.Click += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(txtPlaka.Text) || string.IsNullOrWhiteSpace(cmbAracTuru.Text)) return;
                using (var bag = VeritabaniYardimcisi.YeniBaglantiAc())
                using (var cmd = new SQLiteCommand("INSERT INTO Araclar (Plaka, AracTuru, Model, Durum, SonBakimTarihi) VALUES (@p, @tur, @m, 'Müsait', @t) ON CONFLICT(Plaka) DO UPDATE SET AracTuru = @tur, Model = @m", bag))
                {
                    cmd.Parameters.AddWithValue("@p", txtPlaka.Text.Trim().ToUpper());
                    cmd.Parameters.AddWithValue("@tur", cmbAracTuru.Text.Trim());
                    cmd.Parameters.AddWithValue("@m", txtModel.Text.Trim());
                    cmd.Parameters.AddWithValue("@t", DateTime.Now.ToString("yyyy-MM-dd"));
                    cmd.ExecuteNonQuery();
                }
                VeritabaniYardimcisi.LogKaydet($"Araç eklendi/güncellendi: {txtPlaka.Text.Trim().ToUpper()}");
                txtPlaka.Clear(); txtModel.Clear(); aracListele();
            };

            btnMusaitYap.Click += (s, e) =>
            {
                if (dgvArac.SelectedRows.Count == 0) return;
                string plaka = dgvArac.SelectedRows[0].Cells["Plaka"].Value.ToString();
                using (var bag = VeritabaniYardimcisi.YeniBaglantiAc())
                using (var cmd = new SQLiteCommand("UPDATE Araclar SET Durum = 'Müsait', GorevBitisZamani = NULL WHERE Plaka = @p", bag))
                { cmd.Parameters.AddWithValue("@p", plaka); cmd.ExecuteNonQuery(); }
                VeritabaniYardimcisi.LogKaydet($"Araç manuel olarak Müsait yapıldı: {plaka}");
                aracListele();
            };

            btnBakimaAl.Click += (s, e) =>
            {
                if (dgvArac.SelectedRows.Count == 0) return;
                string plaka = dgvArac.SelectedRows[0].Cells["Plaka"].Value.ToString();
                using (var bag = VeritabaniYardimcisi.YeniBaglantiAc())
                using (var cmd = new SQLiteCommand("UPDATE Araclar SET Durum = 'Bakımda', GorevBitisZamani = NULL, SonBakimTarihi = @t WHERE Plaka = @p", bag))
                { cmd.Parameters.AddWithValue("@p", plaka); cmd.Parameters.AddWithValue("@t", DateTime.Now.ToString("yyyy-MM-dd")); cmd.ExecuteNonQuery(); }
                VeritabaniYardimcisi.LogKaydet($"Araç bakıma alındı: {plaka}");
                aracListele();
            };

            btnAracSil.Click += (s, e) =>
            {
                if (dgvArac.SelectedRows.Count == 0) return;
                string plaka = dgvArac.SelectedRows[0].Cells["Plaka"].Value.ToString();
                using (var bag = VeritabaniYardimcisi.YeniBaglantiAc())
                using (var cmd = new SQLiteCommand("DELETE FROM Araclar WHERE Plaka = @p", bag))
                { cmd.Parameters.AddWithValue("@p", plaka); cmd.ExecuteNonQuery(); }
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