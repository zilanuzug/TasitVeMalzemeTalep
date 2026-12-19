using System;
using System.Data.SQLite;
using System.Drawing;
using System.Windows.Forms;

namespace TasitMalzemeTalep
{
    public partial class Form1 : Form
    {
        private TextBox txtKullaniciYeni, txtSifreYeni;

        public Form1()
        {
            InitializeComponent();
            this.Controls.Clear();

            this.Text = "TMTYS - Kurumsal Giriş Paneli";
            this.WindowState = FormWindowState.Maximized;
            this.BackColor = TemaYardimcisi.DisArkaPlan;

            VeritabaniYardimcisi.VeritabaniniHazirla();

            Panel kart = new Panel()
            {
                Size = new Size(420, 430),
                BackColor = Color.White
            };
            this.Controls.Add(kart);

            // Kartı ekranın tam ortasında tut
            this.Resize += (s, e) =>
            {
                kart.Location = new Point(
                    (this.ClientSize.Width - kart.Width) / 2,
                    (this.ClientSize.Height - kart.Height) / 2);
            };
            kart.Location = new Point(
                (Screen.PrimaryScreen.WorkingArea.Width - kart.Width) / 2,
                (Screen.PrimaryScreen.WorkingArea.Height - kart.Height) / 2);

            Label lblLogo = new Label()
            {
                Text = "TMTYS",
                Font = new Font("Segoe UI", 28F, FontStyle.Bold),
                ForeColor = TemaYardimcisi.TmtysMavi,
                Size = new Size(420, 52),
                Location = new Point(0, 28),
                TextAlign = ContentAlignment.MiddleCenter
            };

            Label lblAlt = new Label()
            {
                Text = "Kurumsal Giriş Paneli",
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                ForeColor = TemaYardimcisi.KoyuYazi,
                Size = new Size(420, 28),
                Location = new Point(0, 82),
                TextAlign = ContentAlignment.MiddleCenter
            };

            Label lblKadi = new Label()
            {
                Text = "Kullanıcı Adı:",
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = TemaYardimcisi.KoyuYazi,
                Location = new Point(45, 130),
                AutoSize = true
            };

            txtKullaniciYeni = new TextBox()
            {
                Location = new Point(45, 155),
                Size = new Size(330, 34),
                Font = new Font("Segoe UI", 11F),
                BorderStyle = BorderStyle.FixedSingle
            };

            Label lblSifre = new Label()
            {
                Text = "Şifre:",
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = TemaYardimcisi.KoyuYazi,
                Location = new Point(45, 205),
                AutoSize = true
            };

            txtSifreYeni = new TextBox()
            {
                Location = new Point(45, 230),
                Size = new Size(330, 34),
                Font = new Font("Segoe UI", 11F),
                BorderStyle = BorderStyle.FixedSingle,
                UseSystemPasswordChar = true
            };

            Button btnGiris = new Button()
            {
                Text = "Giriş Yap",
                Location = new Point(45, 290),
                Size = new Size(330, 44),
                BackColor = TemaYardimcisi.TmtysMavi,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                FlatAppearance = { BorderSize = 0 },
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnGiris.Click += BtnGiris_Click;
            this.AcceptButton = btnGiris;

            // TÜM KULLANICILAR İÇİN ŞİFREMİ UNUTTUM BAĞLANTISI
            LinkLabel lnkSifremiUnuttum = new LinkLabel()
            {
                Text = "Şifremi Unuttum?",
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                LinkColor = TemaYardimcisi.TmtysMavi,
                ActiveLinkColor = Color.FromArgb(2, 132, 199),
                AutoSize = false,
                Size = new Size(330, 28),
                Location = new Point(45, 350),
                TextAlign = ContentAlignment.MiddleCenter,
                Cursor = Cursors.Hand
            };
            lnkSifremiUnuttum.Click += (s, e) => SifremiUnuttumPenceresiAc();

            kart.Controls.AddRange(new Control[]
            {
                lblLogo, lblAlt, lblKadi, txtKullaniciYeni, lblSifre, txtSifreYeni, btnGiris, lnkSifremiUnuttum
            });
        }

        private void BtnGiris_Click(object sender, EventArgs e)
        {
            string kadi = txtKullaniciYeni.Text.Trim();
            string sifre = txtSifreYeni.Text.Trim();

            if (string.IsNullOrEmpty(kadi) || string.IsNullOrEmpty(sifre))
            {
                MessageBox.Show("Lütfen kullanıcı adı ve şifre giriniz!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                bool girisBasarili = false;
                using (var baglanti = VeritabaniYardimcisi.YeniBaglantiAc())
                using (var cmd = new SQLiteCommand("SELECT AdSoyad, Birim, Rol FROM Kullanicilar WHERE KullaniciAdi = @k AND Sifre = @s", baglanti))
                {
                    cmd.Parameters.AddWithValue("@k", kadi);
                    cmd.Parameters.AddWithValue("@s", sifre);

                    using (var rdr = cmd.ExecuteReader())
                    {
                        if (rdr.Read())
                        {
                            VeritabaniYardimcisi.AktifKullaniciAdi = kadi;
                            VeritabaniYardimcisi.AktifAdSoyad = rdr["AdSoyad"].ToString();
                            VeritabaniYardimcisi.AktifBirim = rdr["Birim"].ToString();
                            VeritabaniYardimcisi.AktifRol = rdr["Rol"].ToString();
                            girisBasarili = true;
                        }
                    }
                }

                if (girisBasarili)
                {
                    VeritabaniYardimcisi.LogKaydet("Sisteme giriş yapıldı.");
                    Form2 anaForm = new Form2();
                    anaForm.Show();
                    this.Hide();
                }
                else
                {
                    MessageBox.Show("Kullanıcı adı veya şifre hatalı!", "Giriş Başarısız", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Giriş hatası: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SifremiUnuttumPenceresiAc()
        {
            Form frmSifre = new Form()
            {
                Text = "Şifre Sıfırlama Doğrulaması - TMTYS",
                Size = new Size(440, 520),
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false,
                BackColor = Color.White
            };

            Label lblBilgi = new Label()
            {
                Text = "Bilgilerinizi ve seçtiğiniz güvenlik sorusunu doğrulayın:",
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                ForeColor = TemaYardimcisi.KoyuYazi,
                Location = new Point(30, 18),
                Size = new Size(370, 24)
            };

            Label lblK = new Label() { Text = "Kullanıcı Adı:", Location = new Point(30, 52), AutoSize = true, Font = new Font("Segoe UI", 9F, FontStyle.Bold) };
            TextBox txtK = new TextBox() { Text = txtKullaniciYeni.Text.Trim(), Location = new Point(30, 74), Size = new Size(365, 28), Font = new Font("Segoe UI", 10F) };

            Label lblAd = new Label() { Text = "Ad Soyad:", Location = new Point(30, 112), AutoSize = true, Font = new Font("Segoe UI", 9F, FontStyle.Bold) };
            TextBox txtAd = new TextBox() { Location = new Point(30, 134), Size = new Size(365, 28), Font = new Font("Segoe UI", 10F) };

            Label lblBirim = new Label() { Text = "Bağlı Olduğu Birim:", Location = new Point(30, 172), AutoSize = true, Font = new Font("Segoe UI", 9F, FontStyle.Bold) };
            ComboBox cmbBirim = new ComboBox() { DropDownStyle = ComboBoxStyle.DropDownList, Location = new Point(30, 194), Size = new Size(365, 28), Font = new Font("Segoe UI", 10F) };

            try
            {
                using (var baglanti = VeritabaniYardimcisi.YeniBaglantiAc())
                using (var cmd = new SQLiteCommand("SELECT BirimAdi FROM Birimler ORDER BY BirimAdi ASC", baglanti))
                using (var rdr = cmd.ExecuteReader())
                {
                    while (rdr.Read()) cmbBirim.Items.Add(rdr["BirimAdi"].ToString());
                }
                if (cmbBirim.Items.Count > 0) cmbBirim.SelectedIndex = 0;
            }
            catch { }

            // DİNAMİK GÜVENLİK SORUSU SEÇİMİ
            Label lblSoruSec = new Label()
            {
                Text = "Güvenlik Sorunuzu Seçin:",
                Location = new Point(30, 232),
                AutoSize = true,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                ForeColor = TemaYardimcisi.TmtysMavi
            };
            ComboBox cmbSoru = new ComboBox()
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                Location = new Point(30, 254),
                Size = new Size(365, 28),
                Font = new Font("Segoe UI", 10F)
            };
            cmbSoru.Items.AddRange(new object[]
            {
                "En sevdiğiniz meyve nedir?",
                "İlk evcil hayvanınızın adı nedir?",
                "Doğduğunuz şehir neresidir?",
                "En sevdiğiniz renk nedir?",
                "İlkokul öğretmeninizin adı nedir?"
            });
            cmbSoru.SelectedIndex = 0;

            Label lblCevap = new Label() { Text = "Güvenlik Sorusu Cevabı:", Location = new Point(30, 292), AutoSize = true, Font = new Font("Segoe UI", 9F, FontStyle.Bold) };
            TextBox txtCevap = new TextBox()
            {
                Location = new Point(30, 314),
                Size = new Size(365, 28),
                Font = new Font("Segoe UI", 10F),
                PlaceholderText = "Cevabınızı yazınız..."
            };

            Label lblYeni = new Label() { Text = "Yeni Şifre:", Location = new Point(30, 352), AutoSize = true, Font = new Font("Segoe UI", 9F, FontStyle.Bold) };
            TextBox txtYeni = new TextBox() { Location = new Point(30, 374), Size = new Size(365, 28), Font = new Font("Segoe UI", 10F), UseSystemPasswordChar = true };

            Button btnGuncelle = new Button()
            {
                Text = "Doğrula ve Şifremi Güncelle",
                Location = new Point(30, 420),
                Size = new Size(365, 40),
                BackColor = Color.FromArgb(22, 163, 74),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                FlatAppearance = { BorderSize = 0 },
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };

            btnGuncelle.Click += (s, e) =>
            {
                string k = txtK.Text.Trim();
                string ad = txtAd.Text.Trim();
                string birim = cmbBirim.Text;
                string soru = cmbSoru.Text;
                string cevap = txtCevap.Text.Trim();
                string yeniSifre = txtYeni.Text.Trim();

                if (string.IsNullOrEmpty(k) || string.IsNullOrEmpty(ad) || string.IsNullOrEmpty(birim) || string.IsNullOrEmpty(soru) || string.IsNullOrEmpty(cevap) || string.IsNullOrEmpty(yeniSifre))
                {
                    MessageBox.Show("Lütfen tüm alanları doldurunuz!", "Eksik Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                try
                {
                    using (var baglanti = VeritabaniYardimcisi.YeniBaglantiAc())
                    using (var cmd = new SQLiteCommand(@"UPDATE Kullanicilar 
                        SET Sifre = @yeni 
                        WHERE KullaniciAdi = @k AND AdSoyad = @ad AND Birim = @b 
                        AND GuvenlikSorusu = @soru AND LOWER(GuvenlikCevabi) = LOWER(@cevap)", baglanti))
                    {
                        cmd.Parameters.AddWithValue("@yeni", yeniSifre);
                        cmd.Parameters.AddWithValue("@k", k);
                        cmd.Parameters.AddWithValue("@ad", ad);
                        cmd.Parameters.AddWithValue("@b", birim);
                        cmd.Parameters.AddWithValue("@soru", soru);
                        cmd.Parameters.AddWithValue("@cevap", cevap);
                        int etkilenen = cmd.ExecuteNonQuery();

                        if (etkilenen > 0)
                        {
                            VeritabaniYardimcisi.LogKaydet($"Dinamik güvenlik sorusu doğrulanarak şifre sıfırlandı: {k}");
                            MessageBox.Show("Güvenlik sorusu ve bilgileriniz doğrulandı! Şifreniz başarıyla güncellendi.", "İşlem Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            txtKullaniciYeni.Text = k;
                            txtSifreYeni.Clear();
                            frmSifre.Close();
                        }
                        else
                        {
                            MessageBox.Show("Kullanıcı bilgileri, seçilen güvenlik sorusu veya cevap eşleşmedi!", "Doğrulama Başarısız", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Şifre güncellenirken hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            };

            frmSifre.Controls.AddRange(new Control[]
            {
                lblBilgi, lblK, txtK, lblAd, txtAd, lblBirim, cmbBirim,
                lblSoruSec, cmbSoru, lblCevap, txtCevap, lblYeni, txtYeni, btnGuncelle
            });
            frmSifre.ShowDialog();
        }

        // Designer.cs uyumluluğu için boş olay metotları
        private void btnGiris_Click(object sender, EventArgs e) { }
        private void Form1_Load(object sender, EventArgs e) { }
    }
}