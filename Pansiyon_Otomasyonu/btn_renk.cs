using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Pansiyon_Otomasyonu
{
    internal class btn_renk
    {
        //odanın dolu mu boş mu olduğunu kontrol ediyoruz

        public static string filePath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "PansiyonOtomasyonu", "sql_connection_config.txt");
        static string connectionString = File.ReadAllText(filePath);

        private readonly SqlConnection baglanti = new SqlConnection(connectionString); // Bağlantı dizesi doğrudan burada kullanılmalı
        public btn_renk(Button btn_name,String odaNo)
        {
            //odanın dolu mu boş mu olduğunu kontrol ediyoruz

       

        baglanti.Open();
            SqlCommand komut = new SqlCommand("Select kullananMusteri from oda where odano = @odano", baglanti);
            komut.Parameters.AddWithValue("@odano", odaNo);

            SqlDataReader dr = komut.ExecuteReader();

            if (dr.Read()) // dr de veri varsa çalışır
            {
                if (!String.IsNullOrEmpty(dr["kullananMusteri"].ToString()))
                {
                    btn_name.BackColor = Color.Red;

                }
                else { btn_name.BackColor = Color.Green; }
               
            }
            else { btn_name.BackColor = Color.Green; }



            baglanti.Close();
        }
    }
}
