using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Pansiyon_Otomasyonu
{



    internal class CustomerRegistrationActivity
    {

        public static string filePath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "PansiyonOtomasyonu", "sql_connection_config.txt");
        static string connectionString = File.ReadAllText(filePath);

        private readonly SqlConnection baglanti = new SqlConnection(connectionString); // Bağlantı dizesi doğrudan burada kullanılmalı



        // Özellikler
        public string TC { get; set; }
        public string AdSoyad { get; set; }
        public int Yas { get; set; }
        public string Cinsiyet { get; set; }
        public string TelefonNo { get; set; }
        public string Eposta { get; set; }




        // TC numarasını kontrol et
        public bool TCKontrol(string tc)
        {
            using (SqlCommand kontrolCommand = new SqlCommand("SELECT COUNT(*) FROM Musteri WHERE TC = @TC", baglanti))
            {
                kontrolCommand.Parameters.AddWithValue("@TC", tc);
                baglanti.Open();
                int mevcutKayitSayisi = (int)kontrolCommand.ExecuteScalar();
                baglanti.Close();
                return mevcutKayitSayisi > 0; // TC numarası varsa true döner
            }
        }

        // Yeni müşteri ekle
        public void MusteriEkle()
        {
            using (SqlCommand Ekle = new SqlCommand("INSERT INTO Musteri(TC, AdSoyad, Yas, Cinsiyet, TelefonNo, Eposta) VALUES(@TC, @AdSoyad, @Yas, @Cinsiyet, @TelefonNo, @Eposta)", baglanti))
            {
                Ekle.Parameters.AddWithValue("@TC", TC);
                Ekle.Parameters.AddWithValue("@AdSoyad", AdSoyad);
                Ekle.Parameters.AddWithValue("@Yas", Yas);
                Ekle.Parameters.AddWithValue("@Cinsiyet", Cinsiyet);
                Ekle.Parameters.AddWithValue("@TelefonNo", TelefonNo);
                Ekle.Parameters.AddWithValue("@Eposta", Eposta);

                baglanti.Open();
                Ekle.ExecuteNonQuery();
                baglanti.Close();
            }
        }


    }

}

