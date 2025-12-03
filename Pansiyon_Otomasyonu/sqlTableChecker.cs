using System;
using System.Data.SqlClient;
using System.IO;

namespace Pansiyon_Otomasyonu
{
    internal class SqlTableChecker
    {
        // SQL bağlantı dizesini bir dosyadan alıyoruz
        public static string filePath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "PansiyonOtomasyonu", "sql_connection_config.txt");
        static string connectionString = File.ReadAllText(filePath);

        private readonly SqlConnection baglanti = new SqlConnection(connectionString); // Bağlantı dizesi doğrudan burada kullanılmalı

        public void CheckAndCreateTables()
        {
            string checkMusteriTable = "IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'Musteri') " +
                                       "BEGIN " +
                                       "CREATE TABLE Musteri (TC CHAR(11) PRIMARY KEY, AdSoyad NVARCHAR(50), Yas INT, Cinsiyet NVARCHAR(10), TelefonNo CHAR(11), Eposta NVARCHAR(100)); " +
                                       "END";

            string checkKullaniciTable = "IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'Kullanici') " +
                                         "BEGIN " +
                                         "CREATE TABLE Kullanici (kullanici_adi NVARCHAR(50), kullanici_parola NVARCHAR(50)); " +
                                         "END";

            string checkOdaTable = "IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'Oda') " +
                                   "BEGIN " +
                                   "CREATE TABLE Oda (OdaNo INT PRIMARY KEY, OdaTipi NVARCHAR(50), OdaAciklama NVARCHAR(100), " +
                                   "kullananMusteri NVARCHAR(50), OdaGunlukUcret Int, GirisTarihi DATE, CikisTarihi DATE); " +
                                   "END";

            string checkFaturaTable = "IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'Fatura') " +
                                      "BEGIN " +
                                      "CREATE TABLE Fatura (FaturaID INT PRIMARY KEY IDENTITY(1,1), MusteriAdi NVARCHAR(50), OdaNo INT, " +
                                      "GirisTarihi DATE, CikisTarihi DATE, IskontoYapildi BIT, ToplamTutar INT); " +
                                      "END";

            try
            {
                baglanti.Open();

                // Müşteri tablosunu kontrol et ve oluştur
                SqlCommand command1 = new SqlCommand(checkMusteriTable, baglanti);
                command1.ExecuteNonQuery();

                // Kullanıcı tablosunu kontrol et ve oluştur
                SqlCommand command2 = new SqlCommand(checkKullaniciTable, baglanti);
                command2.ExecuteNonQuery();

                // Oda tablosunu kontrol et ve oluştur
                SqlCommand command3 = new SqlCommand(checkOdaTable, baglanti);
                command3.ExecuteNonQuery();

                // Fatura tablosunu kontrol et ve oluştur
                SqlCommand command4 = new SqlCommand(checkFaturaTable, baglanti);
                command4.ExecuteNonQuery();

                // Oda tablosuna verileri ekle
                InsertOdaDataIfEmpty();

                // Admin kullanıcısını ekle
                InsertAdminUser();

                Console.WriteLine("Tablolar başarıyla kontrol edildi ve oluşturuldu.");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Hata oluştu: " + ex.Message);
            }
            finally
            {
                baglanti.Close();
            }
        }

        // Oda tablosuna verileri ekle, eğer tablo boşsa
        private void InsertOdaDataIfEmpty()
        {
            string checkOdaCount = "SELECT COUNT(*) FROM Oda";
            string insertOda = "INSERT INTO Oda (OdaNo, OdaTipi, OdaAciklama, kullananMusteri, OdaGunlukUcret, GirisTarihi, CikisTarihi) " +
                               "VALUES " +
                               "(100, 'Standart', 'Tek kişilik', '', 450, '2024-03-12', '2024-03-12')," +
                               "(101, 'Standart', 'İki kişilik', '', 450, '2024-03-12', '2024-03-12')," +
                               "(102, 'Standart', 'İki kişilik', '', 450, '2024-03-12', '2024-03-12')," +
                               "(103, 'Standart', 'İki kişilik', '', 450, '2024-03-12', '2024-03-12')," +
                               "(104, 'Standart', 'Üç kişilik', '', 450, '2024-03-12', '2024-03-12')," +
                               "(105, 'Standart', 'Üç kişilik', '', 450, '2024-03-12', '2024-03-12')," +
                               "(106, 'Standart', 'Üç kişilik', '', 450, '2024-03-12', '2024-03-12')," +
                               "(107, 'Standart', 'Dört kişilik', '', 450, '2024-03-12', '2024-03-12')," +
                               "(108, 'Standart', 'Dört kişilik', '', 450, '2024-03-12', '2024-03-12')," +
                               "(109, 'Standart', 'Dört kişilik', '', 450, '2024-03-12', '2024-03-12')," +
                               "(110, 'Standart', 'Dört kişilik', '', 450, '2024-03-12', '2024-03-12')," +
                               "(111, 'Standart', 'Tek kişilik', '', 450, '2024-03-12', '2024-03-12')," +
                               "(112, 'Standart', 'Tek kişilik', '', 450, '2024-03-12', '2024-03-12')," +
                               "(113, 'Standart', 'Tek kişilik', '', 450, '2024-03-12', '2024-03-12')," +
                               "(114, 'Standart', 'İki kişilik', '', 450, '2024-03-12', '2024-03-12')," +
                               "(115, 'Standart', 'Tek kişilik', '', 450, '2024-03-12', '2024-03-12')," +
                               "(116, 'Standart', 'Tek kişilik', '', 450, '2024-03-12', '2024-03-12')," +
                               "(117, 'Standart', 'İki kişilik', '', 450, '2024-03-12', '2024-03-12')," +
                               "(118, 'Standart', 'Tek kişilik', '', 450, '2024-03-12', '2024-03-12')," +
                               "(119, 'Standart', 'Tek kişilik', '', 450, '2024-03-12', '2024-03-12');";

            try
            {
                // Oda tablosunun boş olup olmadığını kontrol et
                SqlCommand checkCommand = new SqlCommand(checkOdaCount, baglanti);
                int count = (int)checkCommand.ExecuteScalar();

                // Eğer Oda tablosunda hiç veri yoksa, verileri ekle
                if (count == 0)
                {
                    SqlCommand insertCommand = new SqlCommand(insertOda, baglanti);
                    insertCommand.ExecuteNonQuery();
                    Console.WriteLine("Oda tablosuna veriler başarıyla eklendi.");
                }
                else
                {
                    Console.WriteLine("Oda tablosunda zaten veri mevcut. Veriler eklenmedi.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Oda verilerini kontrol ederken hata oluştu: " + ex.Message);
            }
        }

        // Admin kullanıcısını ekleyen fonksiyon
        private void InsertAdminUser()
        {
            string insertUser = "INSERT INTO Kullanici (kullanici_adi, kullanici_parola) VALUES ('admin', 'admin');";

            try
            {
                // Kullanıcı eklemek için komut çalıştırıyoruz
                SqlCommand insertCommand = new SqlCommand(insertUser, baglanti);
                insertCommand.ExecuteNonQuery();
                Console.WriteLine("Varsayılan kullanıcı (admin) başarıyla eklendi.");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Kullanıcı eklerken hata oluştu: " + ex.Message);
            }
        }
    }
}
