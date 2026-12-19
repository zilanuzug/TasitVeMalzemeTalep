using System;
using System.Data.SQLite;
using System.Drawing;
using System.Windows.Forms;

namespace TasitMalzemeTalep
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            VeritabaniYardimcisi.VeritabaniniHazirla();

            // Mevcut dağınık etiketleri gizle
            foreach (Control c in this.Controls)
                if (c is Label) c.Visible = false;

            // Temiz etiketleri ve kutuları kart içine hizala
            Label lblKadi = new Label() { Text = "Kullanıcı Adı:", AutoSize = true, Location = new Point(55, 130) };
            this.Controls.Add(lblKadi);
            txtKullaniciAdi.Location = new Point(55, 155);
            txtKullaniciAdi.Size = new Size(310, 30);

            Label lblSifre = new Label() { Text = "Şifre:", AutoSize = true, Location = new Point(55, 200) };
            this.Controls.Add(lblSifre);
            txtSifre.Location = new Point(55, 225);
            txtSifre.Size = new Size(310, 30);
            txtSifre.PasswordChar = '*';

            btnGiris.Location = new Point(55, 280);
            btnGiris.Size = new Size(310, 44);
            btnGiris.Text = "Giriş Yap";
            btnGiris.Click -= btnGiris_Click;
            btnGiris.Click += btnGiris_Click;

            // Enter ile Şifreye Geçiş ve Giriş Yapma
            this.ActiveControl = txtKullaniciAdi;

            txtKullaniciAdi.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                {
                    e.SuppressKeyPress = true;
                    e.Handled = true;
                    txtSifre.Focus();
                }
            };

            txtSifre.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                {
                    e.SuppressKeyPress = true;
                    e.Handled = true;
                    btnGiris_Click(this, EventArgs.Empty);
                }
            };

            TemaYardimcisi.KartTasarimiUygula(this, "Kurumsal Giriş Paneli", 420, 380);
            this.FormClosed += (s, e) => { Application.Exit(); };
        }


        private void btnGiris_Click(object sender, EventArgs e)
        {
            string kAdi = txtKullaniciAdi.Text.Trim();
            string sifre = txtSifre.Text.Trim();

            if (string.IsNullOrEmpty(kAdi) || string.IsNullOrEmpty(sifre))
            {
                MessageBox.Show("Lütfen kullanıcı adı ve şifrenizi giriniz!",
                    "Eksik Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            bool girisBasarili = false;

            string adSoyad = "";
            string birim = "";
            string rol = "";

            try
            {
                using (var baglanti = VeritabaniYardimcisi.YeniBaglantiAc())
                {
                    string sql = @"SELECT AdSoyad, Birim, Rol
                           FROM Kullanicilar
                           WHERE KullaniciAdi = @kadi
                           AND Sifre = @sifre";

                    using (var komut = new SQLiteCommand(sql, baglanti))
                    {
                        komut.Parameters.AddWithValue("@kadi", kAdi);
                        komut.Parameters.AddWithValue("@sifre", sifre);

                        using (var okuyucu = komut.ExecuteReader())
                        {
                            if (okuyucu.Read())
                            {
                                adSoyad = okuyucu["AdSoyad"]?.ToString() ?? kAdi;
                                birim = okuyucu["Birim"]?.ToString() ?? "Genel Birim";
                                rol = okuyucu["Rol"]?.ToString() ?? "Personel";

                                girisBasarili = true;
                            }
                        }
                    }
                }

                // Veritabanı bağlantısı kapandıktan sonra kullanıcı bilgilerini aktar.
                if (girisBasarili)
                {
                    VeritabaniYardimcisi.AktifKullaniciAdi = kAdi;
                    VeritabaniYardimcisi.AktifAdSoyad = adSoyad;
                    VeritabaniYardimcisi.AktifBirim = birim;
                    VeritabaniYardimcisi.AktifRol = rol;

                    Form2 anaMenu = new Form2();
                    anaMenu.Show();
                    this.Hide();
                }
                else
                {
                    MessageBox.Show("Kullanıcı adı veya şifre hatalı!",
                        "Hatalı Giriş", MessageBoxButtons.OK, MessageBoxIcon.Error);

                    txtSifre.Clear();
                    txtSifre.Focus();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Giriş hatası: " + ex.Message,
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void Form1_Load(object sender, EventArgs e) { }
    }
}