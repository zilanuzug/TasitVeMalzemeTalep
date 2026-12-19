using System;
using System.Data.SQLite;

namespace TasitMalzemeTalep
{
    public static class VeritabaniYardimcisi
    {
        public static string BaglantiCumlesi = "Data Source=TalepSistemi.db;Version=3;BusyTimeout=5000;Pooling=True;";

        public static string AktifKullaniciAdi = "";
        public static string AktifAdSoyad = "";
        public static string AktifBirim = "";
        public static string AktifRol = "Personel";

        public static SQLiteConnection YeniBaglantiAc()
        {
            var baglanti = new SQLiteConnection(BaglantiCumlesi);
            baglanti.Open();
            using (var pragma = new SQLiteCommand("PRAGMA journal_mode=WAL; PRAGMA busy_timeout=5000;", baglanti))
            {
                pragma.ExecuteNonQuery();
            }
            return baglanti;
        }

        public static void VeritabaniniHazirla()
        {
            using (var baglanti = YeniBaglantiAc())
            {
                string tablolar = @"
                CREATE TABLE IF NOT EXISTS Kullanicilar (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    KullaniciAdi TEXT UNIQUE NOT NULL,
                    Sifre TEXT NOT NULL,
                    AdSoyad TEXT NOT NULL,
                    Birim TEXT NOT NULL,
                    Rol TEXT NOT NULL DEFAULT 'Personel',
                    GuvenlikSorusu TEXT DEFAULT 'En sevdiğiniz meyve nedir?',
                    GuvenlikCevabi TEXT DEFAULT ''
                );

                CREATE TABLE IF NOT EXISTS Birimler (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    BirimAdi TEXT UNIQUE NOT NULL
                );

                CREATE TABLE IF NOT EXISTS Malzemeler (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    MalzemeAdi TEXT UNIQUE NOT NULL,
                    StokMiktari INTEGER NOT NULL DEFAULT 0,
                    Birim TEXT NOT NULL DEFAULT 'Adet'
                );

                CREATE TABLE IF NOT EXISTS Araclar (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Plaka TEXT UNIQUE NOT NULL,
                    AracTuru TEXT NOT NULL,
                    Model TEXT,
                    Durum TEXT NOT NULL DEFAULT 'Müsait',
                    GorevBitisZamani TEXT,
                    SonBakimTarihi TEXT
                );

                CREATE TABLE IF NOT EXISTS MalzemeTalepleri (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    KullaniciAdi TEXT,
                    PersonelAdi TEXT,
                    Birim TEXT,
                    MalzemeAdi TEXT,
                    Miktar TEXT,
                    Aciklama TEXT,
                    Durum TEXT DEFAULT 'Birim Onayı Bekliyor',
                    YoneticiNotu TEXT,
                    Tarih TEXT
                );

                CREATE TABLE IF NOT EXISTS TasitTalepleri (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    KullaniciAdi TEXT,
                    PersonelAdi TEXT,
                    Birim TEXT,
                    TasitTuru TEXT,
                    KullanimTarihi TEXT,
                    BitisSaati TEXT,
                    GidilecekYer TEXT,
                    GidisAmaci TEXT,
                    YolcuSayisi TEXT,
                    AtananPlaka TEXT,
                    Durum TEXT DEFAULT 'Birim Onayı Bekliyor',
                    YoneticiNotu TEXT,
                    Tarih TEXT
                );

                CREATE TABLE IF NOT EXISTS Duyurular (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Baslik TEXT NOT NULL,
                    Icerik TEXT NOT NULL,
                    Tarih TEXT NOT NULL
                );

                CREATE TABLE IF NOT EXISTS IslemGecmisi (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    TarihSaat TEXT NOT NULL,
                    KullaniciAdi TEXT NOT NULL,
                    Islem TEXT NOT NULL
                );

                CREATE TABLE IF NOT EXISTS KullaniciBildirimleri (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    HedefKullanici TEXT NOT NULL,
                    TalepTuru TEXT NOT NULL,
                    TalepDetay TEXT NOT NULL,
                    SonucDurum TEXT NOT NULL,
                    YoneticiNotu TEXT,
                    TarihSaat TEXT NOT NULL,
                    OkunduMu INTEGER DEFAULT 0
                );";

                using (var cmd = new SQLiteCommand(tablolar, baglanti))
                    cmd.ExecuteNonQuery();

                // Eksik sütun varsa güvenle ekle
                SutunYoksaEkle(baglanti, "Kullanicilar", "GuvenlikSorusu", "TEXT DEFAULT 'En sevdiğiniz meyve nedir?'");
                SutunYoksaEkle(baglanti, "Kullanicilar", "GuvenlikCevabi", "TEXT DEFAULT ''");
                SutunYoksaEkle(baglanti, "TasitTalepleri", "AtananPlaka", "TEXT");
                SutunYoksaEkle(baglanti, "TasitTalepleri", "BitisSaati", "TEXT");
                SutunYoksaEkle(baglanti, "MalzemeTalepleri", "YoneticiNotu", "TEXT");
                SutunYoksaEkle(baglanti, "TasitTalepleri", "YoneticiNotu", "TEXT");

                // Varsayılan Birimler
                string[] birimler = { "Bilgi İşlem Şube Md.", "İdari ve Mali İşler Şube Md.", "İnsan Kaynakları Şube Md.", "Destek Hizmetleri Şube Md." };
                foreach (var b in birimler)
                {
                    using (var cmd = new SQLiteCommand("INSERT OR IGNORE INTO Birimler (BirimAdi) VALUES (@b)", baglanti))
                    {
                        cmd.Parameters.AddWithValue("@b", b);
                        cmd.ExecuteNonQuery();
                    }
                }

                // Varsayılan Kullanıcılar (Güvenlik sorusu cevaplarıyla)
                using (var cmd = new SQLiteCommand(@"
                    INSERT OR IGNORE INTO Kullanicilar (KullaniciAdi, Sifre, AdSoyad, Birim, Rol, GuvenlikSorusu, GuvenlikCevabi) VALUES 
                    ('zilan', '1234', 'Zilan Uzuğ', 'Bilgi İşlem Şube Md.', 'Admin', 'En sevdiğiniz meyve nedir?', 'Çilek'),
                    ('sorumlu', '1234', 'Ahmet Yılmaz', 'Bilgi İşlem Şube Md.', 'BirimSorumlusu', 'En sevdiğiniz meyve nedir?', 'Elma'),
                    ('personel', '1234', 'Ayşe Demir', 'Bilgi İşlem Şube Md.', 'Personel', 'En sevdiğiniz meyve nedir?', 'Muz');", baglanti))
                    cmd.ExecuteNonQuery();

                // Önceden eklenmiş ve cevabı boş kalmış varsayılan kullanıcılar için cevapları tamamla
                using (var cmd = new SQLiteCommand(@"
                    UPDATE Kullanicilar SET GuvenlikSorusu = 'En sevdiğiniz meyve nedir?' WHERE GuvenlikSorusu IS NULL OR GuvenlikSorusu = '';
                    UPDATE Kullanicilar SET GuvenlikCevabi = 'Çilek' WHERE KullaniciAdi = 'zilan' AND (GuvenlikCevabi IS NULL OR GuvenlikCevabi = '');
                    UPDATE Kullanicilar SET GuvenlikCevabi = 'Elma' WHERE KullaniciAdi = 'sorumlu' AND (GuvenlikCevabi IS NULL OR GuvenlikCevabi = '');
                    UPDATE Kullanicilar SET GuvenlikCevabi = 'Muz' WHERE KullaniciAdi = 'personel' AND (GuvenlikCevabi IS NULL OR GuvenlikCevabi = '');", baglanti))
                    cmd.ExecuteNonQuery();

                // Varsayılan Malzemeler
                using (var cmd = new SQLiteCommand(@"
                    INSERT OR IGNORE INTO Malzemeler (MalzemeAdi, StokMiktari, Birim) VALUES 
                    ('A4 Fotokopi Kağıdı', 120, 'Paket'),
                    ('Arşiv Kutusu', 85, 'Adet'),
                    ('Toner Kartuş (Siyah)', 45, 'Adet'),
                    ('Cat6 Ağ Kablosu', 200, 'Metre'),
                    ('Tükenmez Kalem (Mavi)', 150, 'Adet');", baglanti))
                    cmd.ExecuteNonQuery();

                // Varsayılan Araçlar
                using (var cmd = new SQLiteCommand(@"
                    INSERT OR IGNORE INTO Araclar (Plaka, AracTuru, Model, Durum, SonBakimTarihi) VALUES 
                    ('65 AA 101', 'Binek', 'Renault Megane', 'Müsait', '2026-10-01'),
                    ('65 BB 202', 'Minibüs', 'Ford Transit', 'Müsait', '2026-10-15'),
                    ('65 CC 303', 'Hafif Ticari', 'Fiat Doblo', 'Müsait', '2026-11-01'),
                    ('65 DD 404', 'Arazi / Pikap', 'Toyota Hilux', 'Müsait', '2026-11-10');", baglanti))
                    cmd.ExecuteNonQuery();
            }
        }

        private static void SutunYoksaEkle(SQLiteConnection baglanti, string tablo, string sutun, string tip)
        {
            try
            {
                using (var cmd = new SQLiteCommand($"ALTER TABLE {tablo} ADD COLUMN {sutun} {tip}", baglanti))
                    cmd.ExecuteNonQuery();
            }
            catch { }
        }

        public static void SuresiDolanAraclariMusaitYap()
        {
            try
            {
                using (var baglanti = YeniBaglantiAc())
                using (var cmd = new SQLiteCommand(@"UPDATE Araclar 
                    SET Durum = 'Müsait', GorevBitisZamani = NULL 
                    WHERE Durum = 'Görevde' AND GorevBitisZamani IS NOT NULL AND GorevBitisZamani <= @simdi", baglanti))
                {
                    cmd.Parameters.AddWithValue("@simdi", DateTime.Now.ToString("yyyy-MM-dd HH:mm"));
                    cmd.ExecuteNonQuery();
                }
            }
            catch { }
        }

        public static void LogKaydet(string islem)
        {
            try
            {
                using (var baglanti = YeniBaglantiAc())
                using (var cmd = new SQLiteCommand("INSERT INTO IslemGecmisi (TarihSaat, KullaniciAdi, Islem) VALUES (@ts, @k, @i)", baglanti))
                {
                    cmd.Parameters.AddWithValue("@ts", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
                    cmd.Parameters.AddWithValue("@k", string.IsNullOrEmpty(AktifKullaniciAdi) ? "Sistem" : AktifKullaniciAdi);
                    cmd.Parameters.AddWithValue("@i", islem);
                    cmd.ExecuteNonQuery();
                }
            }
            catch { }
        }
    }
}