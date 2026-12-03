using System;
using System.Data.SQLite;
using System.IO;

namespace TasitMalzemeTalep
{
    public static class VeritabaniYardimcisi
    {
        private static string dbDosyasi = "TalepSistemi.db";
        private static string baglantiCumlesi = $"Data Source={dbDosyasi};Version=3;";

        public static string AktifKullaniciAdi = "";
        public static string AktifAdSoyad = "";
        public static string AktifBirim = "";
        public static string AktifRol = "";

        public static void VeritabaniniHazirla()
        {
            if (!File.Exists(dbDosyasi))
            {
                SQLiteConnection.CreateFile(dbDosyasi);
            }

            using (var baglanti = new SQLiteConnection(baglantiCumlesi))
            {
                baglanti.Open();

                string sqlKullanicilar = @"
                    CREATE TABLE IF NOT EXISTS Kullanicilar (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        KullaniciAdi TEXT NOT NULL UNIQUE,
                        Sifre TEXT NOT NULL,
                        AdSoyad TEXT,
                        Birim TEXT,
                        Rol TEXT NOT NULL
                    );";

                string sqlBirimler = @"
                    CREATE TABLE IF NOT EXISTS Birimler (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        BirimAdi TEXT NOT NULL UNIQUE
                    );";

                string sqlMalzemeTalepleri = @"
                    CREATE TABLE IF NOT EXISTS MalzemeTalepleri (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        KullaniciAdi TEXT NOT NULL,
                        PersonelAdi TEXT,
                        Birim TEXT,
                        MalzemeAdi TEXT NOT NULL,
                        Miktar TEXT NOT NULL,
                        Aciklama TEXT,
                        Durum TEXT DEFAULT 'Beklemede',
                        YoneticiNotu TEXT,
                        Tarih TEXT
                    );";

                string sqlTasitTalepleri = @"
                    CREATE TABLE IF NOT EXISTS TasitTalepleri (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        KullaniciAdi TEXT NOT NULL,
                        PersonelAdi TEXT,
                        Birim TEXT,
                        TasitTuru TEXT,
                        KullanimTarihi TEXT,
                        BitisSaati TEXT,
                        GidilecekYer TEXT NOT NULL,
                        GidisAmaci TEXT NOT NULL,
                        YolcuSayisi INTEGER NOT NULL,
                        Durum TEXT DEFAULT 'Beklemede',
                        YoneticiNotu TEXT,
                        Tarih TEXT
                    );";

                string sqlStok = @"
                    CREATE TABLE IF NOT EXISTS Malzemeler (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        MalzemeAdi TEXT NOT NULL UNIQUE,
                        StokMiktari INTEGER NOT NULL,
                        Birim TEXT NOT NULL
                    );";

                string sqlAraclar = @"
                    CREATE TABLE IF NOT EXISTS Araclar (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        Plaka TEXT NOT NULL UNIQUE,
                        AracTuru TEXT NOT NULL,
                        Model TEXT,
                        Durum TEXT DEFAULT 'Müsait',
                        SonBakimTarihi TEXT,
                        GorevBitisZamani TEXT
                    );";

                string sqlDuyurular = @"
                    CREATE TABLE IF NOT EXISTS Duyurular (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        Baslik TEXT NOT NULL,
                        Icerik TEXT NOT NULL,
                        Tarih TEXT NOT NULL
                    );";

                string sqlLog = @"
                    CREATE TABLE IF NOT EXISTS IslemGecmisi (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        KullaniciAdi TEXT,
                        Islem TEXT,
                        TarihSaat TEXT
                    );";

                using (var cmd = new SQLiteCommand(sqlKullanicilar, baglanti)) cmd.ExecuteNonQuery();
                using (var cmd = new SQLiteCommand(sqlBirimler, baglanti)) cmd.ExecuteNonQuery();
                using (var cmd = new SQLiteCommand(sqlMalzemeTalepleri, baglanti)) cmd.ExecuteNonQuery();
                using (var cmd = new SQLiteCommand(sqlTasitTalepleri, baglanti)) cmd.ExecuteNonQuery();
                using (var cmd = new SQLiteCommand(sqlStok, baglanti)) cmd.ExecuteNonQuery();
                using (var cmd = new SQLiteCommand(sqlAraclar, baglanti)) cmd.ExecuteNonQuery();
                using (var cmd = new SQLiteCommand(sqlDuyurular, baglanti)) cmd.ExecuteNonQuery();
                using (var cmd = new SQLiteCommand(sqlLog, baglanti)) cmd.ExecuteNonQuery();

                SutunYoksaEkle(baglanti, "Kullanicilar", "AdSoyad", "TEXT");
                SutunYoksaEkle(baglanti, "Kullanicilar", "Birim", "TEXT");
                SutunYoksaEkle(baglanti, "MalzemeTalepleri", "YoneticiNotu", "TEXT");
                SutunYoksaEkle(baglanti, "TasitTalepleri", "YoneticiNotu", "TEXT");
                SutunYoksaEkle(baglanti, "TasitTalepleri", "BitisSaati", "TEXT");
                SutunYoksaEkle(baglanti, "Araclar", "GorevBitisZamani", "TEXT");

                BirimYoksaEkle(baglanti, "Yönetim / Müdürlük");
                BirimYoksaEkle(baglanti, "Bilgi İşlem Şube Md.");
                BirimYoksaEkle(baglanti, "İdari ve Mali İşler");
                BirimYoksaEkle(baglanti, "Destek Hizmetleri");

                using (var kontrol = new SQLiteCommand("SELECT COUNT(*) FROM Kullanicilar WHERE Rol = 'Admin'", baglanti))
                {
                    if ((long)kontrol.ExecuteScalar() == 0)
                    {
                        using (var ekle = new SQLiteCommand("INSERT INTO Kullanicilar (KullaniciAdi, Sifre, AdSoyad, Birim, Rol) VALUES ('zilan', '523478', 'Zilan Uzuğ', 'Yönetim / Müdürlük', 'Admin')", baglanti))
                            ekle.ExecuteNonQuery();
                    }
                }
            }
            SuresiDolanAraclariMusaitYap();
        }

        // Bitiş saati dolan görevdeki araçları otomatik 'Müsait' yapar
        public static int SuresiDolanAraclariMusaitYap()
        {
            int guncellenen = 0;
            try
            {
                using (var baglanti = new SQLiteConnection(baglantiCumlesi))
                {
                    baglanti.Open();
                    string simdi = DateTime.Now.ToString("yyyy-MM-dd HH:mm");
                    string sql = @"UPDATE Araclar 
                                   SET Durum = 'Müsait', GorevBitisZamani = NULL 
                                   WHERE Durum = 'Görevde' 
                                     AND GorevBitisZamani IS NOT NULL 
                                     AND GorevBitisZamani != '' 
                                     AND GorevBitisZamani <= @simdi";

                    using (var cmd = new SQLiteCommand(sql, baglanti))
                    {
                        cmd.Parameters.AddWithValue("@simdi", simdi);
                        guncellenen = cmd.ExecuteNonQuery();
                    }
                }
                if (guncellenen > 0)
                    LogKaydet($"{guncellenen} adet aracın görev süresi dolduğu için otomatik 'Müsait' durumuna geçirildi.");
            }
            catch { }
            return guncellenen;
        }

        public static void LogKaydet(string islem)
        {
            try
            {
                using (var baglanti = new SQLiteConnection(baglantiCumlesi))
                {
                    baglanti.Open();
                    using (var cmd = new SQLiteCommand("INSERT INTO IslemGecmisi (KullaniciAdi, Islem, TarihSaat) VALUES (@k, @i, @t)", baglanti))
                    {
                        cmd.Parameters.AddWithValue("@k", string.IsNullOrEmpty(AktifKullaniciAdi) ? "Sistem" : AktifKullaniciAdi);
                        cmd.Parameters.AddWithValue("@i", islem);
                        cmd.Parameters.AddWithValue("@t", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch { }
        }

        private static void SutunYoksaEkle(SQLiteConnection baglanti, string tablo, string sutun, string tip)
        {
            try
            {
                using (var cmd = new SQLiteCommand($"ALTER TABLE {tablo} ADD COLUMN {sutun} {tip};", baglanti))
                    cmd.ExecuteNonQuery();
            }
            catch { }
        }

        private static void BirimYoksaEkle(SQLiteConnection baglanti, string birimAdi)
        {
            using (var komut = new SQLiteCommand("SELECT COUNT(*) FROM Birimler WHERE BirimAdi = @b", baglanti))
            {
                komut.Parameters.AddWithValue("@b", birimAdi);
                if ((long)komut.ExecuteScalar() == 0)
                {
                    using (var ekle = new SQLiteCommand("INSERT INTO Birimler (BirimAdi) VALUES (@b)", baglanti))
                    {
                        ekle.Parameters.AddWithValue("@b", birimAdi);
                        ekle.ExecuteNonQuery();
                    }
                }
            }
        }
    }
}