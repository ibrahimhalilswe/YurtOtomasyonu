using System;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Text;

namespace YurtOtomasyonu
{
    /// <summary>
    /// Yapay zekaya verilecek bilgileri veritabanından okuyup metne çevirir.
    /// Yalnızca SELECT çalıştırır; şifre ve T.C. kimlik numarası metne eklenmez.
    /// </summary>
    public class YurtVeriOzeti
    {
        private static readonly CultureInfo turkce = new CultureInfo("tr-TR");
        private readonly string connectionString = Properties.Settings.Default.Yurt_OtomasyonuConnectionString;

        /// <summary>
        /// Yalnızca verilen öğrenciye ait bilgiler ile herkese açık duyuru ve etkinlikler.
        /// </summary>
        public string OgrenciOzeti(string tcKimlikNo)
        {
            var ozet = new StringBuilder();
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                Ekle(ozet, connection, "Öğrenci",
                    "SELECT b.OgrAd AS Ad, b.OgrSoyAd AS Soyad, b.OdaNo AS Oda, " +
                    "(SELECT TOP 1 o.YatakNo FROM OdaListesi o WHERE o.TCKimlikNo = b.TCKimlikNo) AS Yatak " +
                    "FROM Ogrenci_Bilgi b WHERE b.TCKimlikNo = @tc", tcKimlikNo);
                Ekle(ozet, connection, "Aidatları",
                    "SELECT Ay, Yil AS Yıl, AidatTutari AS TutarTL, CASE WHEN OdemeDurumu = 1 THEN N'Ödendi' ELSE N'Ödenmedi' END AS Durum, " +
                    "OdemeTarihi AS ÖdemeTarihi, Notlar FROM AidatDurum WHERE TCKimlikNo = TRY_CAST(@tc AS bigint)", tcKimlikNo);
                Ekle(ozet, connection, "Ödenmemiş aidat toplamı",
                    "SELECT COUNT(*) AS Adet, ISNULL(SUM(AidatTutari), 0) AS ToplamTL FROM AidatDurum " +
                    "WHERE TCKimlikNo = TRY_CAST(@tc AS bigint) AND OdemeDurumu = 0", tcKimlikNo);
                Ekle(ozet, connection, "Talepleri",
                    "SELECT TalepTuru AS Tür, TalepDetay AS Detay, TalepTarihi AS Tarih, Durum, YoneticiNotu AS YöneticiNotu " +
                    "FROM Talepler WHERE TCKimlikNo = @tc ORDER BY TalepTarihi DESC", tcKimlikNo);
                Ekle(ozet, connection, "Şikayetleri",
                    "SELECT SikayetBaslik AS Başlık, SikayetDetay AS Detay, SikayetTarihi AS Tarih, Durum, YoneticiNotu AS YöneticiNotu " +
                    "FROM Sikayetler WHERE TCKimlikNo = @tc ORDER BY SikayetTarihi DESC", tcKimlikNo);
                DuyuruVeEtkinlikEkle(ozet, connection);
            }
            return ozet.ToString();
        }

        /// <summary>
        /// Yurdun genel durumu. Sayılar ve toplamlar SQL ile hesaplanır, yapay zekaya hazır verilir.
        /// </summary>
        public string YoneticiOzeti()
        {
            var ozet = new StringBuilder();
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                Ekle(ozet, connection, "Öğrenci sayısı", "SELECT COUNT(*) AS Toplam FROM Ogrenci_Bilgi");
                Ekle(ozet, connection, "Doluluk",
                    "SELECT COUNT(DISTINCT OdaNo) AS OdaSayısı, COUNT(*) AS ToplamYatak, COUNT(TCKimlikNo) AS DoluYatak, " +
                    "COUNT(*) - COUNT(TCKimlikNo) AS BoşYatak FROM OdaListesi");
                Ekle(ozet, connection, "Boş yataklar",
                    "SELECT OdaNo AS Oda, YatakNo AS Yatak FROM OdaListesi WHERE TCKimlikNo IS NULL ORDER BY OdaNo, YatakNo");
                Ekle(ozet, connection, "Aylık aidat durumu",
                    "SELECT Yil AS Yıl, Ay, SUM(CASE WHEN OdemeDurumu = 1 THEN 1 ELSE 0 END) AS ÖdeyenKişi, " +
                    "SUM(CASE WHEN OdemeDurumu = 0 THEN 1 ELSE 0 END) AS ÖdemeyenKişi, " +
                    "SUM(CASE WHEN OdemeDurumu = 1 THEN AidatTutari ELSE 0 END) AS TahsilEdilenTL, " +
                    "SUM(CASE WHEN OdemeDurumu = 0 THEN AidatTutari ELSE 0 END) AS BekleyenTL " +
                    "FROM AidatDurum GROUP BY Yil, Ay ORDER BY Yil, MIN(AidatID)");
                Ekle(ozet, connection, "Öğrenci bazında aidat",
                    "SELECT b.OgrAd + ' ' + b.OgrSoyAd AS Öğrenci, b.OdaNo AS Oda, " +
                    "ISNULL(STUFF((SELECT ', ' + a.Ay + ' ' + CAST(a.Yil AS nvarchar(4)) FROM AidatDurum a " +
                    "WHERE a.TCKimlikNo = TRY_CAST(b.TCKimlikNo AS bigint) AND a.OdemeDurumu = 0 " +
                    "ORDER BY a.AidatID FOR XML PATH('')), 1, 2, ''), N'yok') AS ÖdenmemişAylar " +
                    "FROM Ogrenci_Bilgi b ORDER BY b.OdaNo");
                Ekle(ozet, connection, "Gider toplamları (türe göre)",
                    "SELECT GiderTuru AS Tür, SUM(Tutar) AS ToplamTL FROM Giderler GROUP BY GiderTuru");
                Ekle(ozet, connection, "Gider genel toplamı", "SELECT ISNULL(SUM(Tutar), 0) AS ToplamTL FROM Giderler");
                Ekle(ozet, connection, "Giderler",
                    "SELECT GiderAdi AS Ad, GiderTuru AS Tür, Tutar AS TutarTL, Tarih FROM Giderler ORDER BY Tarih");
                Ekle(ozet, connection, "Talep sayıları", "SELECT Durum, COUNT(*) AS Adet FROM Talepler GROUP BY Durum");
                Ekle(ozet, connection, "Son talepler",
                    "SELECT TOP 50 b.OgrAd + ' ' + b.OgrSoyAd AS Öğrenci, b.OdaNo AS Oda, t.TalepTuru AS Tür, t.TalepDetay AS Detay, " +
                    "t.TalepTarihi AS Tarih, t.Durum FROM Talepler t LEFT JOIN Ogrenci_Bilgi b ON b.TCKimlikNo = t.TCKimlikNo " +
                    "ORDER BY t.TalepTarihi DESC");
                Ekle(ozet, connection, "Şikayet sayıları", "SELECT Durum, COUNT(*) AS Adet FROM Sikayetler GROUP BY Durum");
                Ekle(ozet, connection, "Son şikayetler",
                    "SELECT TOP 50 AdSoyad AS Öğrenci, OdaNo AS Oda, SikayetBaslik AS Başlık, SikayetDetay AS Detay, " +
                    "SikayetTarihi AS Tarih, Durum FROM Sikayetler ORDER BY SikayetTarihi DESC");
                DuyuruVeEtkinlikEkle(ozet, connection);
            }
            return ozet.ToString();
        }

        private static void DuyuruVeEtkinlikEkle(StringBuilder ozet, SqlConnection connection)
        {
            Ekle(ozet, connection, "Duyurular",
                "SELECT TOP 30 Baslik AS Başlık, Icerik AS İçerik, Tarih, GecerlilikTarihi AS GeçerlilikTarihi FROM Duyurular ORDER BY Tarih DESC");
            Ekle(ozet, connection, "Etkinlikler",
                "SELECT TOP 30 Baslik AS Başlık, Icerik AS İçerik, Kategori, Tarih AS Başlangıç, BitisTarihi AS Bitiş FROM Etkinlikler ORDER BY Tarih DESC");
        }

        /// <summary>
        /// Sorgu sonucunu "## Başlık" altında, her satır "Sütun: değer" olacak şekilde özete ekler.
        /// </summary>
        private static void Ekle(StringBuilder ozet, SqlConnection connection, string baslik, string sorgu, string tcKimlikNo = null)
        {
            var tablo = new DataTable();
            using (SqlCommand command = new SqlCommand(sorgu, connection))
            using (SqlDataAdapter adapter = new SqlDataAdapter(command))
            {
                if (tcKimlikNo != null)
                {
                    command.Parameters.AddWithValue("@tc", tcKimlikNo);
                }
                adapter.Fill(tablo);
            }

            ozet.AppendLine("## " + baslik);
            if (tablo.Rows.Count == 0)
            {
                ozet.AppendLine("Kayıt yok.");
            }
            foreach (DataRow satir in tablo.Rows)
            {
                var alanlar = tablo.Columns.Cast<DataColumn>()
                    .Where(sutun => satir[sutun] != DBNull.Value)
                    .Select(sutun => sutun.ColumnName + ": " + Yaz(satir[sutun]));
                ozet.AppendLine("- " + string.Join("; ", alanlar));
            }
        }

        private static string Yaz(object deger)
        {
            return deger is DateTime tarih ? tarih.ToString("dd.MM.yyyy") : Convert.ToString(deger, turkce);
        }
    }
}
