using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace TasitMalzemeTalep
{
    public partial class Form3 : Form
    {
        private readonly CokluMalzemeTalepRepository repo = new CokluMalzemeTalepRepository();
        private DataTable tumAktifMalzemeler = new DataTable();
        private readonly List<SecilenMalzemeKalemi> sepetListesi = new List<SecilenMalzemeKalemi>();
        private bool katalogGuncelleniyor = false;

        // Üst Talep Bilgi Kontrolleri
        private Label lblTalepNoDeger, lblTalepTarihDeger, lblPersonelDeger, lblBirimDeger, lblSecilenSayisi;
        private TextBox txtGenelAciklama;

        // Sol Katalog ve Filtre Kontrolleri
        private TextBox txtArama;
        private ComboBox cmbKategori, cmbStokDurumu;
        private DataGridView dgvKatalog;

        // Sağ Sepet Kontrolleri
        private DataGridView dgvSepet;
        private Button btnTumunuTalepEt, btnSepetiTemizle;

        // 2. Sekme: Personel Talep Takibi
        private DataGridView dgvAnaTalepler, dgvTalepDetaylari;
        private Label lblSeciliTalepBaslik;

        public Form3()
        {
            InitializeComponent();
            this.Controls.Clear();

            this.Text = "TMTYS — Çoklu Malzeme Talep ve Takip Sistemi";
            this.BackColor = TemaYardimcisi.DisArkaPlan;
            this.Font = TemaYardimcisi.FontNormal;

            ArayuzuOlustur();
            VerileriYukle();
        }

        private void ArayuzuOlustur()
        {
            TabControl tabControl = new TabControl()
            {
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Padding = new Point(16, 8)
            };

            TabPage tabYeniTalep = new TabPage("🛒  Yeni Çoklu Malzeme Talebi Oluştur") { BackColor = TemaYardimcisi.DisArkaPlan, Padding = new Padding(12) };
            TabPage tabTakip = new TabPage("📋  Taleplerim ve Kalem Bazlı Değerlendirme Takibi") { BackColor = TemaYardimcisi.DisArkaPlan, Padding = new Padding(12) };

            YeniTalepSekmesiniKur(tabYeniTalep);
            TalepTakipSekmesiniKur(tabTakip);

            tabControl.TabPages.Add(tabYeniTalep);
            tabControl.TabPages.Add(tabTakip);
            tabControl.SelectedIndexChanged += (s, e) =>
            {
                if (tabControl.SelectedTab == tabTakip)
                    PersonelTalepleriniYukle();
            };

            this.Controls.Add(tabControl);
        }

        private void YeniTalepSekmesiniKur(TabPage sayfa)
        {
            // 1. ÜST TALEP BİLGİ KARTI (Talep No, Tarih, Personel, Birim, Genel Açıklama)
            Panel pnlUstBilgi = new Panel()
            {
                Dock = DockStyle.Top,
                Height = 98,
                BackColor = Color.White,
                Padding = new Padding(14, 10, 14, 10)
            };

            lblTalepNoDeger = BilgiEtiketiOlustur(pnlUstBilgi, "Otomatik Talep No:", "MT-2026-0001", 14, 10, TemaYardimcisi.TmtysMavi);
            lblTalepTarihDeger = BilgiEtiketiOlustur(pnlUstBilgi, "Talep Tarihi:", DateTime.Now.ToString("dd.MM.yyyy HH:mm"), 230, 10, TemaYardimcisi.KoyuLacivert);
            lblPersonelDeger = BilgiEtiketiOlustur(pnlUstBilgi, "Talep Eden Personel:", VeritabaniYardimcisi.AktifAdSoyad, 450, 10, TemaYardimcisi.KoyuLacivert);
            lblBirimDeger = BilgiEtiketiOlustur(pnlUstBilgi, "İlgili Birim:", VeritabaniYardimcisi.AktifBirim, 720, 10, TemaYardimcisi.KoyuLacivert);

            Label lblAciklama = new Label()
            {
                Text = "Genel Talep Açıklaması / Kullanım Gerekçesi:",
                Location = new Point(14, 58),
                AutoSize = true,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                ForeColor = TemaYardimcisi.GriYazi
            };
            txtGenelAciklama = new TextBox()
            {
                Location = new Point(285, 55),
                Width = 680,
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                PlaceholderText = "Örn: Aylık birim kırtasiye ve sarf malzeme ihtiyacı..."
            };
            pnlUstBilgi.Controls.Add(lblAciklama);
            pnlUstBilgi.Controls.Add(txtGenelAciklama);

            // 2. ORTA BÖLÜM: SOLDA AKTİF MALZEME LİSTESİ, SAĞDA SEÇİLEN MALZEMELER SEPETİ
            SplitContainer split = new SplitContainer()
            {
                Dock = DockStyle.Fill,
                Orientation = Orientation.Vertical,
                SplitterDistance = 560,
                Padding = new Padding(0, 10, 0, 0)
            };

            // --- SOL PANEL: AKTİF MALZEME KATALOĞU + ARAMA & FİLTRELEME ---
            Panel pnlSol = new Panel() { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(12) };
            Label lblSolBaslik = new Label()
            {
                Text = "📦  Aktif Depo Malzeme Listesi (Çoklu Seçim İçin İşaretleyiniz)",
                Dock = DockStyle.Top,
                Height = 28,
                Font = TemaYardimcisi.FontAltBaslik,
                ForeColor = TemaYardimcisi.KoyuLacivert
            };

            Panel pnlFiltre = new Panel() { Dock = DockStyle.Top, Height = 44, BackColor = Color.FromArgb(248, 250, 252), Padding = new Padding(6) };
            txtArama = new TextBox() { Location = new Point(8, 10), Width = 200, PlaceholderText = "🔍 Malzeme adı veya açıklama ara..." };
            cmbKategori = new ComboBox() { Location = new Point(216, 10), Width = 145, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbStokDurumu = new ComboBox() { Location = new Point(369, 10), Width = 155, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbStokDurumu.Items.AddRange(new object[] { "Tüm Stok Durumları", "Stokta Mevcut (>0)", "Kritik Seviyede", "Stokta Yok (0)" });
            cmbStokDurumu.SelectedIndex = 0;

            txtArama.TextChanged += (s, e) => KatalogFiltrele();
            cmbKategori.SelectedIndexChanged += (s, e) => KatalogFiltrele();
            cmbStokDurumu.SelectedIndexChanged += (s, e) => KatalogFiltrele();

            pnlFiltre.Controls.AddRange(new Control[] { txtArama, cmbKategori, cmbStokDurumu });

            dgvKatalog = new DataGridView() { Dock = DockStyle.Fill };
            TemaYardimcisi.DataGridViewModernlestir(dgvKatalog);
            dgvKatalog.ReadOnly = false;
            dgvKatalog.CurrentCellDirtyStateChanged += (s, e) =>
            {
                if (dgvKatalog.IsCurrentCellDirty)
                    dgvKatalog.CommitEdit(DataGridViewDataErrorContexts.Commit);
            };
            dgvKatalog.CellValueChanged += DgvKatalog_CellValueChanged;
            dgvKatalog.CellContentClick += (s, e) =>
            {
                if (e.RowIndex >= 0 && dgvKatalog.Columns[e.ColumnIndex].Name != "Secim")
                {
                    bool mevcut = Convert.ToBoolean(dgvKatalog.Rows[e.RowIndex].Cells["Secim"].Value ?? false);
                    dgvKatalog.Rows[e.RowIndex].Cells["Secim"].Value = !mevcut;
                }
            };

            pnlSol.Controls.Add(dgvKatalog);
            pnlSol.Controls.Add(pnlFiltre);
            pnlSol.Controls.Add(lblSolBaslik);

            // --- SAĞ PANEL: SEÇİLEN MALZEMELER SEPETİ VE MİKTAR GİRİŞİ ---
            Panel pnlSag = new Panel() { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(12) };

            Panel pnlSagUst = new Panel() { Dock = DockStyle.Top, Height = 32 };
            Label lblSagBaslik = new Label()
            {
                Text = "🛒  Talep Edilecek Malzeme Listesi",
                Dock = DockStyle.Left,
                Width = 280,
                Font = TemaYardimcisi.FontAltBaslik,
                ForeColor = TemaYardimcisi.KoyuLacivert
            };
            lblSecilenSayisi = new Label()
            {
                Text = "Seçilen Malzeme: 0 kalem",
                Dock = DockStyle.Right,
                Width = 200,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                ForeColor = TemaYardimcisi.TmtysMavi,
                TextAlign = ContentAlignment.MiddleRight
            };
            pnlSagUst.Controls.Add(lblSagBaslik);
            pnlSagUst.Controls.Add(lblSecilenSayisi);

            dgvSepet = new DataGridView() { Dock = DockStyle.Fill };
            TemaYardimcisi.DataGridViewModernlestir(dgvSepet);
            dgvSepet.ReadOnly = false;
            SepetSutunlariniOlustur();
            dgvSepet.CellEndEdit += DgvSepet_CellEndEdit;
            dgvSepet.CellClick += DgvSepet_CellClick;
            dgvSepet.DataError += (s, e) =>
            {
                MessageBox.Show("Lütfen miktar alanına yalnızca geçerli bir tam sayı giriniz.", "Geçersiz Değer", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                e.Cancel = true;
            };

            // Alt Onay Çubuğu
            Panel pnlSagAlt = new Panel() { Dock = DockStyle.Bottom, Height = 54, Padding = new Padding(0, 10, 0, 0) };
            btnSepetiTemizle = new Button()
            {
                Text = "Listeyi Temizle",
                Dock = DockStyle.Left,
                Width = 140,
                BackColor = Color.SlateGray,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnSepetiTemizle.FlatAppearance.BorderSize = 0;
            btnSepetiTemizle.Click += (s, e) => SepetiSifirla();

            btnTumunuTalepEt = new Button()
            {
                Text = "✔   Tüm Malzemeleri Talep Et",
                Dock = DockStyle.Right,
                Width = 250,
                BackColor = TemaYardimcisi.YesilOnay,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnTumunuTalepEt.FlatAppearance.BorderSize = 0;
            btnTumunuTalepEt.Click += BtnTumunuTalepEt_Click;

            pnlSagAlt.Controls.Add(btnSepetiTemizle);
            pnlSagAlt.Controls.Add(btnTumunuTalepEt);

            pnlSag.Controls.Add(dgvSepet);
            pnlSag.Controls.Add(pnlSagAlt);
            pnlSag.Controls.Add(pnlSagUst);

            split.Panel1.Controls.Add(pnlSol);
            split.Panel2.Controls.Add(pnlSag);

            sayfa.Controls.Add(split);
            sayfa.Controls.Add(pnlUstBilgi);
        }

        private void TalepTakipSekmesiniKur(TabPage sayfa)
        {
            SplitContainer scTakip = new SplitContainer()
            {
                Dock = DockStyle.Fill,
                Orientation = Orientation.Horizontal,
                SplitterDistance = 260
            };

            Panel pnlUst = new Panel() { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(12) };
            Label lblUst = new Label()
            {
                Text = "📄  Oluşturulan Çoklu Malzeme Talepleri (Detayları görmek için bir talebe tıklayınız)",
                Dock = DockStyle.Top,
                Height = 30,
                Font = TemaYardimcisi.FontAltBaslik,
                ForeColor = TemaYardimcisi.KoyuLacivert
            };
            dgvAnaTalepler = new DataGridView() { Dock = DockStyle.Fill };
            TemaYardimcisi.DataGridViewModernlestir(dgvAnaTalepler);
            dgvAnaTalepler.CellClick += (s, e) =>
            {
                if (e.RowIndex < 0) return;
                int reqId = Convert.ToInt32(dgvAnaTalepler.Rows[e.RowIndex].Cells["RequestId"].Value);
                string reqNo = dgvAnaTalepler.Rows[e.RowIndex].Cells["Talep No"].Value.ToString();
                lblSeciliTalepBaslik.Text = $"🔍  {reqNo} Numaralı Talebin Malzeme Kalemleri ve Değerlendirme Durumu";
                dgvTalepDetaylari.DataSource = repo.TalepDetayKalemleriniGetir(reqId);
                if (dgvTalepDetaylari.Columns.Contains("DetailId"))
                    dgvTalepDetaylari.Columns["DetailId"].Visible = false;
            };
            pnlUst.Controls.Add(dgvAnaTalepler);
            pnlUst.Controls.Add(lblUst);

            Panel pnlAlt = new Panel() { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(12) };
            lblSeciliTalepBaslik = new Label()
            {
                Text = "🔍  Seçili Talebin Malzeme Kalemleri",
                Dock = DockStyle.Top,
                Height = 30,
                Font = TemaYardimcisi.FontAltBaslik,
                ForeColor = TemaYardimcisi.TmtysMavi
            };
            dgvTalepDetaylari = new DataGridView() { Dock = DockStyle.Fill };
            TemaYardimcisi.DataGridViewModernlestir(dgvTalepDetaylari);
            pnlAlt.Controls.Add(dgvTalepDetaylari);
            pnlAlt.Controls.Add(lblSeciliTalepBaslik);

            scTakip.Panel1.Controls.Add(pnlUst);
            scTakip.Panel2.Controls.Add(pnlAlt);
            sayfa.Controls.Add(scTakip);
        }

        private Label BilgiEtiketiOlustur(Panel parent, string baslik, string deger, int x, int y, Color renk)
        {
            Label lblB = new Label()
            {
                Text = baslik,
                Location = new Point(x, y),
                AutoSize = true,
                Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                ForeColor = TemaYardimcisi.GriYazi
            };
            Label lblD = new Label()
            {
                Text = deger,
                Location = new Point(x, y + 18),
                AutoSize = true,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = renk
            };
            parent.Controls.Add(lblB);
            parent.Controls.Add(lblD);
            return lblD;
        }

        private void VerileriYukle()
        {
            lblTalepNoDeger.Text = repo.SonrakiTalepNumarasiniOnizle();
            lblTalepTarihDeger.Text = DateTime.Now.ToString("dd.MM.yyyy HH:mm");

            cmbKategori.Items.Clear();
            foreach (string kat in repo.KategorileriGetir())
                cmbKategori.Items.Add(kat);
            if (cmbKategori.Items.Count > 0) cmbKategori.SelectedIndex = 0;

            tumAktifMalzemeler = repo.AktifMalzemeleriGetir();
            KatalogFiltrele();
            PersonelTalepleriniYukle();
        }

        private void KatalogFiltrele()
        {
            if (tumAktifMalzemeler == null || tumAktifMalzemeler.Columns.Count == 0) return;

            katalogGuncelleniyor = true;
            string aranan = txtArama.Text.Trim().ToLower();
            string seciliKat = cmbKategori.SelectedItem?.ToString() ?? "Tümü";
            int stokFiltre = cmbStokDurumu.SelectedIndex;

            DataTable gosterim = new DataTable();
            gosterim.Columns.Add("Secim", typeof(bool));
            gosterim.Columns.Add("Id", typeof(int));
            gosterim.Columns.Add("Malzeme Adı", typeof(string));
            gosterim.Columns.Add("Kategori", typeof(string));
            gosterim.Columns.Add("Mevcut Stok", typeof(int));
            gosterim.Columns.Add("Birim", typeof(string));
            gosterim.Columns.Add("Açıklama", typeof(string));

            foreach (DataRow r in tumAktifMalzemeler.Rows)
            {
                int id = Convert.ToInt32(r["Id"]);
                string ad = r["MalzemeAdi"].ToString();
                string kat = r["Kategori"].ToString();
                int stok = Convert.ToInt32(r["StokMiktari"]);
                int kritik = Convert.ToInt32(r["KritikSeviye"]);
                string birim = r["Birim"].ToString();
                string aciklama = r["Aciklama"].ToString();

                if (!string.IsNullOrEmpty(aranan) && !ad.ToLower().Contains(aranan) && !aciklama.ToLower().Contains(aranan))
                    continue;
                if (seciliKat != "Tümü" && kat != seciliKat)
                    continue;
                if (stokFiltre == 1 && stok <= 0) continue;
                if (stokFiltre == 2 && stok > kritik) continue;
                if (stokFiltre == 3 && stok != 0) continue;

                bool sepetteVarMi = sepetListesi.Any(s => s.MaterialId == id);
                gosterim.Rows.Add(sepetteVarMi, id, ad, kat, stok, birim, aciklama);
            }

            dgvKatalog.DataSource = gosterim;
            if (dgvKatalog.Columns.Contains("Id")) dgvKatalog.Columns["Id"].Visible = false;
            if (dgvKatalog.Columns.Contains("Secim"))
            {
                dgvKatalog.Columns["Secim"].HeaderText = "Seç";
                dgvKatalog.Columns["Secim"].FillWeight = 32;
                dgvKatalog.Columns["Secim"].ReadOnly = false;
            }
            foreach (DataGridViewColumn col in dgvKatalog.Columns)
            {
                if (col.Name != "Secim") col.ReadOnly = true;
            }
            katalogGuncelleniyor = false;
        }

        private void SepetSutunlariniOlustur()
        {
            dgvSepet.Columns.Clear();
            dgvSepet.Columns.Add(new DataGridViewTextBoxColumn { Name = "MaterialId", Visible = false });
            dgvSepet.Columns.Add(new DataGridViewTextBoxColumn { Name = "MalzemeAdi", HeaderText = "Malzeme Adı", ReadOnly = true, FillWeight = 130 });
            dgvSepet.Columns.Add(new DataGridViewTextBoxColumn { Name = "TalepMiktari", HeaderText = "Talep Miktarı ✎", ReadOnly = false, FillWeight = 75 });
            dgvSepet.Columns.Add(new DataGridViewTextBoxColumn { Name = "Birim", HeaderText = "Birim", ReadOnly = true, FillWeight = 55 });
            dgvSepet.Columns.Add(new DataGridViewTextBoxColumn { Name = "MevcutStok", HeaderText = "Mevcut Stok", ReadOnly = true, FillWeight = 65 });
            dgvSepet.Columns.Add(new DataGridViewButtonColumn { Name = "Sil", HeaderText = "İşlem", Text = "🗑 Sil", UseColumnTextForButtonValue = true, FillWeight = 55 });
        }

        private void DgvKatalog_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (katalogGuncelleniyor || e.RowIndex < 0 || dgvKatalog.Columns[e.ColumnIndex].Name != "Secim") return;

            var row = dgvKatalog.Rows[e.RowIndex];
            int matId = Convert.ToInt32(row.Cells["Id"].Value);
            bool secildiMi = Convert.ToBoolean(row.Cells["Secim"].Value);

            if (secildiMi)
            {
                if (sepetListesi.Any(x => x.MaterialId == matId)) return;

                sepetListesi.Add(new SecilenMalzemeKalemi
                {
                    MaterialId = matId,
                    MalzemeAdi = row.Cells["Malzeme Adı"].Value.ToString(),
                    Kategori = row.Cells["Kategori"].Value.ToString(),
                    MevcutStok = Convert.ToInt32(row.Cells["Mevcut Stok"].Value),
                    Birim = row.Cells["Birim"].Value.ToString(),
                    TalepMiktari = 1
                });
            }
            else
            {
                sepetListesi.RemoveAll(x => x.MaterialId == matId);
            }

            SepetiYenile();
        }

        private void SepetiYenile()
        {
            dgvSepet.Rows.Clear();
            foreach (var item in sepetListesi)
            {
                int idx = dgvSepet.Rows.Add(item.MaterialId, item.MalzemeAdi, item.TalepMiktari, item.Birim, item.MevcutStok);
                dgvSepet.Rows[idx].Cells["TalepMiktari"].Style.BackColor = Color.FromArgb(240, 249, 255);
                dgvSepet.Rows[idx].Cells["TalepMiktari"].Style.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            }
            lblSecilenSayisi.Text = $"Seçilen Malzeme: {sepetListesi.Count} kalem";
        }

        private void DgvSepet_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || dgvSepet.Columns[e.ColumnIndex].Name != "TalepMiktari") return;

            int matId = Convert.ToInt32(dgvSepet.Rows[e.RowIndex].Cells["MaterialId"].Value);
            string girilen = dgvSepet.Rows[e.RowIndex].Cells["TalepMiktari"].Value?.ToString() ?? "";

            if (!int.TryParse(girilen, out int yeniMiktar) || yeniMiktar <= 0)
            {
                MessageBox.Show("Miktar sıfırdan büyük pozitif bir tam sayı olmalıdır.", "Miktar Uyarısı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                var eski = sepetListesi.FirstOrDefault(x => x.MaterialId == matId);
                dgvSepet.Rows[e.RowIndex].Cells["TalepMiktari"].Value = eski?.TalepMiktari ?? 1;
                return;
            }

            var kalem = sepetListesi.FirstOrDefault(x => x.MaterialId == matId);
            if (kalem != null) kalem.TalepMiktari = yeniMiktar;
        }

        private void DgvSepet_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || dgvSepet.Columns[e.ColumnIndex].Name != "Sil") return;

            int matId = Convert.ToInt32(dgvSepet.Rows[e.RowIndex].Cells["MaterialId"].Value);
            sepetListesi.RemoveAll(x => x.MaterialId == matId);
            SepetiYenile();
            KatalogFiltrele();
        }

        private void SepetiSifirla()
        {
            sepetListesi.Clear();
            txtGenelAciklama.Clear();
            SepetiYenile();
            KatalogFiltrele();
        }

        private void BtnTumunuTalepEt_Click(object sender, EventArgs e)
        {
            dgvSepet.EndEdit();

            if (sepetListesi.Count == 0)
            {
                MessageBox.Show("Lütfen sol taraftaki listeden en az bir malzeme seçiniz.", "Malzeme Seçilmedi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            foreach (var k in sepetListesi)
            {
                if (k.TalepMiktari <= 0)
                {
                    MessageBox.Show($"'{k.MalzemeAdi}' için miktar sıfırdan büyük olmalıdır.", "Miktar Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }

            // Yanlışlıkla talep oluşturulmasını önlemek için özetli son onay penceresi
            string kalemOzeti = string.Join("\n", sepetListesi.Select(x => $"  • {x.MalzemeAdi}: {x.TalepMiktari} {x.Birim}"));
            DialogResult onay = MessageBox.Show(
                $"Aşağıdaki {sepetListesi.Count} kalem malzeme için tek bir kurumsal talep oluşturulacaktır:\n\n{kalemOzeti}\n\nOnaylıyor musunuz?",
                "Talep Oluşturma Son Onayı",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (onay != DialogResult.Yes) return;

            var sonuc = repo.CokluMalzemeTalebiKaydet(
                VeritabaniYardimcisi.AktifKullaniciAdi,
                VeritabaniYardimcisi.AktifAdSoyad,
                VeritabaniYardimcisi.AktifBirim,
                txtGenelAciklama.Text.Trim(),
                sepetListesi);

            if (sonuc.Basarili)
            {
                MessageBox.Show(sonuc.Mesaj, "Talep Oluşturuldu", MessageBoxButtons.OK, MessageBoxIcon.Information);
                SepetiSifirla();
                VerileriYukle();
            }
            else
            {
                MessageBox.Show(sonuc.Mesaj, "Kayıt Başarısız", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void PersonelTalepleriniYukle()
        {
            dgvAnaTalepler.DataSource = repo.PersonelAnaTalepleriniGetir(
                VeritabaniYardimcisi.AktifKullaniciAdi,
                VeritabaniYardimcisi.AktifRol,
                VeritabaniYardimcisi.AktifBirim);

            if (dgvAnaTalepler.Columns.Contains("RequestId"))
                dgvAnaTalepler.Columns["RequestId"].Visible = false;
        }

        private void btnTalepOlustur_Click(object sender, EventArgs e) { }
    }
}