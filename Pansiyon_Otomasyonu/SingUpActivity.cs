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
     class SingUpActivity
    {
        public static string filePath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "PansiyonOtomasyonu", "sql_connection_config.txt");
        static string connectionString = File.ReadAllText(filePath);

        private readonly SqlConnection baglanti = new SqlConnection(connectionString); // Bağlantı dizesi doğrudan burada kullanılmalı
        public SingUpActivity(String kullaniciAdi,String parola)
        {
            baglanti.Open();
            SqlCommand kontrol = new SqlCommand("select COUNT(*) from Kullanici where kullanici_adi='" + kullaniciAdi + "'", baglanti); //aynı isimde başka kayıt olup olmadığını kontrol ettik
            int count = (int)kontrol.ExecuteScalar();

            if (count > 0) { MessageBox.Show("Kullanıcı Adı Daha Önce Alınmış"); baglanti.Close(); }
            else
            {
                SqlConnection baglanti_iki = new SqlConnection("Data Source=ROJAT\\MSSQLSERVER01;Initial Catalog=Pansiyon;Integrated Security=True");
                SqlCommand Ekle = new SqlCommand("insert into Kullanici(kullanici_adi,kullanici_parola) values(@kullanici_adi,@kullanici_parola)", baglanti_iki); //aynı formda iki tek bağlantı ile iki şilem yapamayız
                baglanti_iki.Open();
                Ekle.Parameters.AddWithValue("@kullanici_adi", kullaniciAdi);
                Ekle.Parameters.AddWithValue("@kullanici_parola", parola);

                Ekle.ExecuteNonQuery();

                baglanti.Close();
                baglanti_iki.Close();



                MessageBox.Show("Kullanıcı oluşturuldu");

                Login_frm form1 = new Login_frm();
                form1.Show();
                SingUp_frm kayitOl = new SingUp_frm();
                kayitOl.Hide();

            }
        }
    }
}
