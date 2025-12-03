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
    internal class odaAtama_teslim
    {

        public static string filePath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "PansiyonOtomasyonu", "sql_connection_config.txt");
        static string connectionString = File.ReadAllText(filePath);

        private readonly SqlConnection baglanti = new SqlConnection(connectionString); // Bağlantı dizesi doğrudan burada kullanılmalı

        public odaAtama_teslim(int odano,  ref string txt_kullananmusteri,  ref DateTime date_girisTarihi, ref DateTime date_cikisTarihi)
        {

          
            baglanti.Open();
            SqlCommand komut = new SqlCommand("Select kullananMusteri,Giristarihi,CikisTarihi from oda where odano = @odano", baglanti);
            komut.Parameters.AddWithValue("@odano", odano);

            SqlDataReader dr = komut.ExecuteReader();

            // Eğer veri varsa, TextBox'lara yazdır
            if (dr.Read())
            {
                // Veritabanındaki bilgileri al
               
               
                txt_kullananmusteri = dr["kullananMusteri"].ToString();
               

                if (!DBNull.Value.Equals(dr["Giristarihi"]) && !string.IsNullOrEmpty(dr["Giristarihi"].ToString()))
                {
                    date_girisTarihi = Convert.ToDateTime(dr["Giristarihi"]);
                }
                else
                {
                    // Eğer tarih boşsa, varsayılan bir tarih atanabilir
                    date_girisTarihi = DateTime.Now;
                }
                if (!DBNull.Value.Equals(dr["CikisTarihi"]) && !string.IsNullOrEmpty(dr["CikisTarihi"].ToString()))
                {
                    date_cikisTarihi = Convert.ToDateTime(dr["CikisTarihi"]);
                }
                else
                {
                    // Eğer tarih boşsa, varsayılan bir tarih atanabilir
                    date_cikisTarihi = DateTime.Now;
                }
            }



            baglanti.Close();




        }

    }
}
