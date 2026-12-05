using System;
using System.Data.SQLite;
using System.IO;

namespace TasitMalzemeTalep
{
    public static class VeritabaniYardimcisi
    {
        private static string dbDosyasi = "TalepSistemi.db";
        public static string BaglantiCumlesi = $"Data Source={dbDosyasi};Version=3;Foreign Keys=True;";

        public static string AktifKullaniciAdi = "";
        public static string AktifAdSoyad = "";
        public static string AktifBirim = "";
        public static string AktifRol = "";

        public static string SifreHashle(string duzSifre) => GuvenlikYardimcisi.SifreHashle(duzSifre);

        public static SQLiteConnection YeniBaglantiAc()
        {
            var baglanti = new SQLiteConnection(BaglantiCumlesi);
            baglanti.Open();
            using (var cmd = new SQLiteCommand("PRAGMA foreign_keys = ON;", baglanti))
                cmd.ExecuteNonQuery();
            return baglanti;
        }

        public static void OtomatikYedekAl()
        {
            try
            {
                if (!File.Exists(dbDosyasi)) return;
                string yedekKlasoru = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Yedekler");
                if (!Directory.Exists(yedekKlasoru))
                    Directory.CreateDirectory(yedekKlasoru);

                string bugunYedek = Path.Combine(yedekKlasoru, $"TalepSistemi_Yedek_{DateTime.Now:yyyyMMdd}.db");
                if (!File.Exists(bugunYedek))
                    File.Copy(dbDosyasi, bugunYedek, true);
            }
            catch { }
        }

        public static void VeritabaniniHazirla()
        {
            if (!File.Exists(dbDosyasi))
                SQLiteConnection.CreateFile(dbDosyasi);

            OtomatikYedekAl();

            using (var baglanti = YeniBaglantiAc())
            {
                MigrationManager.MigrasyonlariUygula(baglanti);

                BirimYoksaEkle(baglanti, "Yönetim / Müdürlük");
                BirimYoksaEkle(baglanti, "Bilgi İşlem Şube Md.");
                BirimYoksaEkle(baglanti, "İdari ve Mali İşler");
                BirimYoksaEkle(baglanti, "Destek Hizmetleri");

                using (var kontrol = new SQLiteCommand("SELECT COUNT(*) FROM Kullanicilar WHERE Rol = 'Admin'", baglanti))
                {
                    if ((long)kontrol.ExecuteScalar() == 0)
                    {
                        string hashliSifre = SifreHashle("523478");
                        using (var ekle = new SQLiteCommand("INSERT INTO Kullanicilar (KullaniciAdi, Sifre, AdSoyad, Birim, Rol) VALUES ('zilan', @s, 'Zilan Uzuğ', 'Yönetim / Müdürlük', 'Admin')", baglanti))
                        {
                            ekle.Parameters.AddWithValue("@s", hashliSifre);
                            ekle.ExecuteNonQuery();
                        }
                    }
                }
            }
            AracDurumlariniSenkronizeEt();
        }

        public static int AracDurumlariniSenkronizeEt()
        {
            int degisen = 0;
            try
            {
                using (var baglanti = YeniBaglantiAc())
                {
                    string simdi = DateTime.Now.ToString("yyyy-MM-dd HH:mm");

                    string sqlBitir = @"UPDATE Araclar 
                                        SET Durum = 'Müsait', GorevBitisZamani = NULL 
                                        WHERE Durum = 'Görevde' 
                                          AND GorevBitisZamani IS NOT NULL 
                                          AND GorevBitisZamani != '' 
                                          AND GorevBitisZamani <= @simdi";
                    using (var cmd = new SQLiteCommand(sqlBitir, baglanti))
                    {
                        cmd.Parameters.AddWithValue("@simdi", simdi);
                        degisen += cmd.ExecuteNonQuery();
                    }

                    string sqlBaslat = @"SELECT AtananPlaka, BitisSaati FROM TasitTalepleri 
                                         WHERE Durum = 'Onaylandı' 
                                           AND AtananPlaka IS NOT NULL AND AtananPlaka != ''
                                           AND BaslangicZamani IS NOT NULL AND BaslangicZamani != ''
                                           AND BaslangicZamani <= @simdi AND BitisSaati > @simdi";
                    using (var cmd = new SQLiteCommand(sqlBaslat, baglanti))
                    {
                        cmd.Parameters.AddWithValue("@simdi", simdi);
                        using (var rdr = cmd.ExecuteReader())
                        {
                            while (rdr.Read())
                            {
                                string plaka = rdr["AtananPlaka"].ToString();
                                string bitis = rdr["BitisSaati"].ToString();
                                using (var up = new SQLiteCommand("UPDATE Araclar SET Durum = 'Görevde', GorevBitisZamani = @b WHERE Plaka = @p AND Durum = 'Müsait'", baglanti))
                                {
                                    up.Parameters.AddWithValue("@b", bitis);
                                    up.Parameters.AddWithValue("@p", plaka);
                                    degisen += up.ExecuteNonQuery();
                                }
                            }
                        }
                    }
                }
                if (degisen > 0)
                    LogKaydet($"Araç filo durumları zaman çizelgesine göre otomatik senkronize edildi ({degisen} güncelleme).");
            }
            catch { }
            return degisen;
        }

        public static void BildirimOlustur(SQLiteConnection baglanti, SQLiteTransaction tr, string hedefKullanici, string baslik, string mesaj)
        {
            if (string.IsNullOrWhiteSpace(hedefKullanici)) return;
            using (var cmd = new SQLiteCommand("INSERT INTO Notifications (TargetUsername, Title, Message, IsRead, CreatedAt) VALUES (@u, @b, @m, 0, @t)", baglanti, tr))
            {
                cmd.Parameters.AddWithValue("@u", hedefKullanici);
                cmd.Parameters.AddWithValue("@b", baslik);
                cmd.Parameters.AddWithValue("@m", mesaj);
                cmd.Parameters.AddWithValue("@t", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
                cmd.ExecuteNonQuery();
            }
        }

        public static void LogKaydet(string islem)
        {
            try
            {
                using (var baglanti = YeniBaglantiAc())
                using (var cmd = new SQLiteCommand("INSERT INTO IslemGecmisi (KullaniciAdi, Islem, TarihSaat) VALUES (@k, @i, @t)", baglanti))
                {
                    cmd.Parameters.AddWithValue("@k", string.IsNullOrEmpty(AktifKullaniciAdi) ? "Sistem" : AktifKullaniciAdi);
                    cmd.Parameters.AddWithValue("@i", islem);
                    cmd.Parameters.AddWithValue("@t", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
                    cmd.ExecuteNonQuery();
                }
            }
            catch { }
        }

        private static void BirimYoksaEkle(SQLiteConnection baglanti, string birimAdi)
        {
            using (var ekle = new SQLiteCommand("INSERT OR IGNORE INTO Birimler (BirimAdi) VALUES (@b)", baglanti))
            {
                ekle.Parameters.AddWithValue("@b", birimAdi);
                ekle.ExecuteNonQuery();
            }
        }
    }
}