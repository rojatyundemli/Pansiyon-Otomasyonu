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
    internal class oda_atama
    {

        public static string filePath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "PansiyonOtomasyonu", "sql_connection_config.txt");
        static string connectionString = File.ReadAllText(filePath);

        private readonly SqlConnection baglanti = new SqlConnection(connectionString); // Bağlantı dizesi doğrudan burada kullanılmalı

        public  oda_atama( int odano, ref string cmb_odatipi,ref string txt_odaaciklama,ref string txt_kullananmusteri,ref int txt_gunlukfiyat, ref DateTime date_girisTarihi,ref DateTime date_cikisTarihi)
        {

           
            baglanti.Open();
            SqlCommand komut = new SqlCommand("Select odatipi,odaaciklama,kullananMusteri,odagunlukucret,Giristarihi,CikisTarihi from oda where odano = @odano", baglanti);
            komut.Parameters.AddWithValue("@odano", odano);

            SqlDataReader dr = komut.ExecuteReader();

            // Eğer veri varsa, TextBox'lara yazdır
            if (dr.Read())
            {
                // Veritabanındaki bilgileri al
                cmb_odatipi = dr["odatipi"].ToString();
                txt_odaaciklama = dr["odaaciklama"].ToString();
                txt_kullananmusteri = dr["kullananMusteri"].ToString();
                txt_gunlukfiyat = int.Parse( dr["odagunlukucret"].ToString());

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




           

            //if (String.IsNullOrEmpty(dr["kullananMusteri"].ToString()))
            //{
            //    button_name.BackColor=Color.Green;
            //}
            //else { button_name.BackColor=Color.Red; }




            baglanti.Close();


          
           
        }

       

    }
}
