using System;
using System.Data.SqlClient;
using System.IO;
using System.Windows.Forms;

namespace Pansiyon_Otomasyonu
{
    class LoginActivity
    {
        public static string filePath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "PansiyonOtomasyonu", "sql_connection_config.txt");
        static string connectionString = File.ReadAllText(filePath);
        
         private readonly SqlConnection baglanti = new SqlConnection(connectionString); // Bağlantı dizesi doğrudan burada kullanılmalı

        public LoginActivity(string kullaniciadi, string parola)
    {
        try
        {
            // Parametreli sorgu kullanarak SQL Injection'dan korun
            string query = "SELECT * FROM Kullanici WHERE kullanici_adi = @kullaniciadi AND kullanici_parola = @parola";

            SqlCommand girissagla = new SqlCommand(query, baglanti);

            // Parametreleri ekleyin
            girissagla.Parameters.AddWithValue("@kullaniciadi", kullaniciadi);
            girissagla.Parameters.AddWithValue("@parola", parola);

            baglanti.Open();

            SqlDataReader dr = girissagla.ExecuteReader();
            if (dr.Read())
            {
                AnaSayfa anaSayfa = new AnaSayfa();
                anaSayfa.Show();
                baglanti.Close();

                Login_frm form1 = new Login_frm();
                form1.Hide();
            }
            else
            {
                MessageBox.Show("Kullanıcı Bulunamadı");
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show("Bir hata oluştu: " + ex.Message);
        }
    }
}
}
