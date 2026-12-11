using System;
using System.Data.SQLite;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace TasitMalzemeTalep
{
    public partial class Form1 : Form
    {
        private string hatirlaDosyasi = "son_kullanici.dat";

        private TextBox txtKullanici, txtParola;
        private Button btnGirisYap, btnGoz;
        private CheckBox chkBeniHatirla;
        private Label lblDurumMesaji;

        private int hataliDenemeSayisi = 0;
        private int kalanKilitSaniye = 0;
        private System.Windows.Forms.Timer kilitTimer;

        public Form1()
        {
            InitializeComponent();
            this.Controls.Clear();

            VeritabaniYardimcisi.VeritabaniniHazirla();

            this.Text = "TMTYS — Kurumsal Giriş Kapısı";
            this.Size = new Size(880, 520);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.BackColor = Color.White;

            ArayuzuOlustur();
            SonKullaniciyiYukle();

            this.FormClosed += (s, e) => { Application.Exit(); };
        }

        private void ArayuzuOlustur()
        {
            Panel solPanel = new Panel()
            {
                Dock = DockStyle.Left,
                Width = 370,
                BackColor = TemaYardimcisi.KoyuLacivert,
                Padding = new Padding(35)
            };

            Label lblKisaAd = new Label()
            {
                Text = "TMTYS",
                Font = new Font("Segoe UI", 34F, FontStyle.Bold),
                ForeColor = Color.FromArgb(56, 189, 248),
                Location = new Point(35, 75),
                AutoSize = true
            };

            Label lblTamAd = new Label()
            {
                Text = "Kurumsal Taşıt ve Malzeme\nTalep Yönetim Sistemi",
                Font = new Font("Segoe UI", 13F, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(38, 145),
                AutoSize = true
            };

            Label lblAciklama = new Label()
            {
                Text = "• Rol Tabanlı Yetkilendirme (RBAC)\n" +
                       "• SHA-256 Kriptografik Güvenlik\n" +
                       "• Akıllı Filo & Stok Rezervasyonu\n" +
                       "• Günlük Otomatik Veri Yedekleme",
                Font = new Font("Segoe UI", 10F),
                ForeColor = Color.FromArgb(148, 163, 184),
                Location = new Point(38, 225),
                AutoSize = true
            };

            Label lblSurum = new Label()
            {
                Text = "Kurumsal ERP Sürümü v2.1  |  SQLite Güvenli Altyapı",
                Font = new Font("Segoe UI", 8.5F),
                ForeColor = Color.FromArgb(100, 116, 139),
                Location = new Point(38, 430),
                AutoSize = true
            };

            solPanel.Controls.AddRange(new Control[] { lblKisaAd, lblTamAd, lblAciklama, lblSurum });

            Panel sagPanel = new Panel()
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Padding = new Padding(50)
            };

            Label lblGirisBaslik = new Label()
            {
                Text = "Sistem Oturumu Açın",
                Font = new Font("Segoe UI", 18F, FontStyle.Bold),
                ForeColor = TemaYardimcisi.KoyuYazi,
                Location = new Point(55, 55),
                AutoSize = true
            };

            Label lblAltBilgi = new Label()
            {
                Text = "Kurumsal kullanıcı bilgilerinizle güvenli giriş yapınız.",
                Font = new Font("Segoe UI", 9.5F),
                ForeColor = Color.FromArgb(100, 116, 139),
                Location = new Point(57, 92),
                AutoSize = true
            };

            Label lblKadi = new Label()
            {
                Text = "Kullanıcı Adı:",
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = TemaYardimcisi.KoyuYazi,
                Location = new Point(58, 142),
                AutoSize = true
            };

            txtKullanici = new TextBox()
            {
                Location = new Point(58, 168),
                Size = new Size(365, 34),
                Font = new Font("Segoe UI", 11F),
                BorderStyle = BorderStyle.FixedSingle
            };

            Label lblSifre = new Label()
            {
                Text = "Parola:",
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = TemaYardimcisi.KoyuYazi,
                Location = new Point(58, 218),
                AutoSize = true
            };

            txtParola = new TextBox()
            {
                Location = new Point(58, 244),
                Size = new Size(320, 34),
                Font = new Font("Segoe UI", 11F),
                BorderStyle = BorderStyle.FixedSingle,
                UseSystemPasswordChar = true
            };

            btnGoz = new Button()
            {
                Text = "👁",
                Location = new Point(383, 243),
                Size = new Size(40, 31),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(241, 245, 249),
                Cursor = Cursors.Hand
            };
            btnGoz.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btnGoz.Click += (s, e) => { txtParola.UseSystemPasswordChar = !txtParola.UseSystemPasswordChar; };

            chkBeniHatirla = new CheckBox()
            {
                Text = "Kullanıcı adımı hatırla",
                Location = new Point(58, 290),
                AutoSize = true,
                Font = new Font("Segoe UI", 9.5F),
                ForeColor = Color.FromArgb(71, 85, 105)
            };

            btnGirisYap = new Button()
            {
                Text = "Güvenli Giriş Yap  ➔",
                Location = new Point(58, 332),
                Size = new Size(365, 44),
                FlatStyle = FlatStyle.Flat,
                BackColor = TemaYardimcisi.TmtysMavi,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnGirisYap.FlatAppearance.BorderSize = 0;
            btnGirisYap.Click += GirisKontrolEt;

            lblDurumMesaji = new Label()
            {
                Text = "",
                Location = new Point(58, 390),
                Size = new Size(365, 45),
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(220, 38, 38)
            };

            txtKullanici.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; txtParola.Focus(); } };
            txtParola.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; GirisKontrolEt(s, e); } };

            sagPanel.Controls.AddRange(new Control[] { lblGirisBaslik, lblAltBilgi, lblKadi, txtKullanici, lblSifre, txtParola, btnGoz, chkBeniHatirla, btnGirisYap, lblDurumMesaji });

            this.Controls.Add(sagPanel);
            this.Controls.Add(solPanel);

            kilitTimer = new System.Windows.Forms.Timer() { Interval = 1000 };
            kilitTimer.Tick += (s, e) =>
            {
                kalanKilitSaniye--;
                if (kalanKilitSaniye <= 0)
                {
                    kilitTimer.Stop();
                    hataliDenemeSayisi = 0;
                    btnGirisYap.Enabled = true;
                    btnGirisYap.BackColor = TemaYardimcisi.TmtysMavi;
                    lblDurumMesaji.Text = "";
                }
                else
                {
                    lblDurumMesaji.Text = $"⚠ Çok fazla hatalı deneme! Güvenlik kilidi: {kalanKilitSaniye} sn.";
                }
            };
        }

        private void SonKullaniciyiYukle()
        {
            try
            {
                if (File.Exists(hatirlaDosyasi))
                {
                    string kayitli = File.ReadAllText(hatirlaDosyasi).Trim();
                    if (!string.IsNullOrEmpty(kayitli))
                    {
                        txtKullanici.Text = kayitli;
                        chkBeniHatirla.Checked = true;
                        txtParola.Focus();
                    }
                }
            }
            catch { }
        }

        private void GirisKontrolEt(object sender, EventArgs e)
        {
            string kadi = txtKullanici.Text.Trim();
            string sifreDuz = txtParola.Text.Trim();

            if (string.IsNullOrEmpty(kadi) || string.IsNullOrEmpty(sifreDuz))
            {
                lblDurumMesaji.Text = "Lütfen kullanıcı adı ve parola alanlarını doldurunuz!";
                return;
            }

            string sifreHash = VeritabaniYardimcisi.SifreHashle(sifreDuz);

            using (var baglanti = new SQLiteConnection(VeritabaniYardimcisi.BaglantiCumlesi))
            {
                try
                {
                    baglanti.Open();
                    string sql = "SELECT Id, KullaniciAdi, Sifre, AdSoyad, Birim, Rol FROM Kullanicilar WHERE KullaniciAdi = @k AND (Sifre = @hash OR Sifre = @duz)";
                    using (var cmd = new SQLiteCommand(sql, baglanti))
                    {
                        cmd.Parameters.AddWithValue("@k", kadi);
                        cmd.Parameters.AddWithValue("@hash", sifreHash);
                        cmd.Parameters.AddWithValue("@duz", sifreDuz);

                        using (var rdr = cmd.ExecuteReader())
                        {
                            if (rdr.GetSchemaTable().Select("ColumnName = 'AktifMi'").Length > 0 &&
    rdr["AktifMi"] != DBNull.Value && Convert.ToInt32(rdr["AktifMi"]) == 0)
                            {
                                VeritabaniYardimcisi.LogKaydet($"Pasif hesapla giriş denemesi engellendi: {txtKullanici.Text.Trim()}");
                                MessageBox.Show("Hesabınız sistem yöneticisi tarafından pasif duruma alınmıştır. Lütfen yöneticinizle iletişime geçiniz.", "Erişim Engellendi", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                                return;
                            }
                            if (rdr.Read())
                            {
                                int kullaniciId = Convert.ToInt32(rdr["Id"]);
                                string dbSifre = rdr["Sifre"].ToString();

                                VeritabaniYardimcisi.AktifKullaniciAdi = rdr["KullaniciAdi"].ToString();
                                VeritabaniYardimcisi.AktifAdSoyad = rdr["AdSoyad"]?.ToString() ?? kadi;
                                VeritabaniYardimcisi.AktifBirim = rdr["Birim"]?.ToString() ?? "Genel";
                                VeritabaniYardimcisi.AktifRol = rdr["Rol"].ToString();
                                rdr.Close();

                                if (dbSifre == sifreDuz)
                                {
                                    using (var upCmd = new SQLiteCommand("UPDATE Kullanicilar SET Sifre = @h WHERE Id = @id", baglanti))
                                    {
                                        upCmd.Parameters.AddWithValue("@h", sifreHash);
                                        upCmd.Parameters.AddWithValue("@id", kullaniciId);
                                        upCmd.ExecuteNonQuery();
                                    }
                                }

                                if (chkBeniHatirla.Checked)
                                    File.WriteAllText(hatirlaDosyasi, kadi);
                                else if (File.Exists(hatirlaDosyasi))
                                    File.Delete(hatirlaDosyasi);

                                VeritabaniYardimcisi.LogKaydet($"Sisteme güvenli giriş yapıldı (Rol: {VeritabaniYardimcisi.AktifRol})");

                                Form2 anaPanel = new Form2();
                                anaPanel.Show();
                                this.Hide();
                                return;
                            }
                        }
                    }

                    hataliDenemeSayisi++;
                    if (hataliDenemeSayisi >= 3)
                    {
                        kalanKilitSaniye = 30;
                        btnGirisYap.Enabled = false;
                        btnGirisYap.BackColor = Color.FromArgb(148, 163, 184);
                        lblDurumMesaji.Text = "⚠ 3 kez hatalı giriş yapıldı! Hesap 30 saniye kilitlendi.";
                        kilitTimer.Start();
                    }
                    else
                    {
                        lblDurumMesaji.Text = $"✖ Hatalı kullanıcı adı veya parola! (Kalan hak: {3 - hataliDenemeSayisi})";
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Veritabanı bağlantı hatası: " + ex.Message, "Sistem Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnGiris_Click(object sender, EventArgs e) { }
        private void Form1_Load(object sender, EventArgs e) { }
    }
}