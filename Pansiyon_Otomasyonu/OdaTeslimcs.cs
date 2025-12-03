using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Pansiyon_Otomasyonu
{
    
    public partial class OdaTeslim : Form
    {
        public OdaTeslim()
        {
            InitializeComponent();
        }

        // Oda bilgileri için değişkenleri tanımlayın
        string kullananMusteri = "";

        DateTime girisTarihi, cikisTarihi;

        public static string filePath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "PansiyonOtomasyonu", "sql_connection_config.txt");
        static string connectionString = File.ReadAllText(filePath);

        private readonly SqlConnection baglanti = new SqlConnection(connectionString); // Bağlantı dizesi doğrudan burada kullanılmalı

        private void OdaTeslimcs_Load(object sender, EventArgs e)
        {
            this.MaximizeBox = false;

            btn_renk_ayarlama();
            txt_odano.KeyPress += new KeyPressEventHandler(txt_odano_KeyPress);
        }

        

        public void btn_renk_ayarlama()
        {
            //oda adlarına göre tek tek renk atamamıza gerek kalmaması için for döngüsü kullandık
            for (int i = 100; i < 120; i++)
            {
                String buton_adi = $"Oda_{i}";  // oda adları standart olduğu için genel kalıbı bu şekilde 

                Button btn = this.Controls[buton_adi] as Button; // form üzerinde buton_adi adında olan butonları kontrol edip btn öğesine atıyoruz

                if (btn != null)  //btn öğesi bulunursa
                {
                    btn_renk _Renk = new btn_renk(btn, i.ToString()); //oda no i yaptık hepsinin aynı renk olmaması için
                }
            }
        }

        

        private void txt_odano_TextChanged(object sender, EventArgs e)
        {

            baglanti.Open();
            SqlCommand komut = new SqlCommand("Select kullananMusteri,Giristarihi,CikisTarihi from oda where odano = @odano", baglanti);
            komut.Parameters.AddWithValue("@odano", txt_odano.Text);

            SqlDataReader dr = komut.ExecuteReader();

            // Eğer veri varsa, TextBox'lara yazdır
            if (dr.Read())
            {
                // Veritabanındaki bilgileri al
               
               
                txt_kullananMusteri.Text = dr["kullananMusteri"].ToString();
             

                // DateTimePicker için doğru kullanım
                if (!DBNull.Value.Equals(dr["GirisTarihi"])) //Giristarihi boş değilse verileri okuyacak
                {
                    date_girisTarihi.Value = Convert.ToDateTime(dr["GirisTarihi"]);
                }

                if (!DBNull.Value.Equals(dr["CikisTarihi"]))
                {
                    date_cikistarihi.Value = Convert.ToDateTime(dr["CikisTarihi"]);
                }
            }



            baglanti.Close();
        }


        private void btn_odateslim_Click(object sender, EventArgs e)
        {
            baglanti.Open();
            SqlCommand komut = new SqlCommand("UPDATE oda SET   kullananMusteri=@kullananMusteri,  Giristarihi=@GirisTarihi , CikisTarihi=@CikisTarihi WHERE odano=@odano", baglanti);
            komut.Parameters.AddWithValue("@odano", txt_odano.Text);

            komut.Parameters.AddWithValue("@kullananMusteri","");
            komut.Parameters.AddWithValue("@Giristarihi", date_girisTarihi.Value); //Date formatında olduğu için Text yerine Value Alıyoruz
            komut.Parameters.AddWithValue("@CikisTarihi", date_cikistarihi.Value);



            komut.ExecuteNonQuery();
            MessageBox.Show("Teslim İşlemi Gerçekleştirildi.");
            baglanti.Close();
            txt_odano.Text = "";
           
            txt_kullananMusteri.Text = "";
  
            date_girisTarihi.Value = DateTime.Now;
            date_cikistarihi.Value =DateTime.Now;

            btn_renk_ayarlama();
        }

        

        private void OdaButtonClick(int odano, Button odaButton)
        {
            // Sınıfı oluştur ve metodu çağır
            odaAtama_teslim oda = new odaAtama_teslim(odano,  ref kullananMusteri,  ref girisTarihi, ref cikisTarihi);

            // TextBox ve ComboBox'ları doldur
            txt_odano.Text = odano.ToString();
           
            txt_kullananMusteri.Text = kullananMusteri;
           
            date_girisTarihi.Text = girisTarihi.ToString();
            date_cikistarihi.Text = cikisTarihi.ToString();

          

            btn_renk_ayarlama();
        }

      

        private void btn_geri_Click(object sender, EventArgs e)
        {
            AnaSayfa anasayfa = new AnaSayfa();
            anasayfa.Show();
            this.Close();
        }


        private void Oda_100_Click(object sender, EventArgs e)
        {
            OdaButtonClick(100,Oda_100);
        }
        private void Oda_101_Click(object sender, EventArgs e)
        {
            OdaButtonClick(101, Oda_101);
        }

        private void Oda_102_Click(object sender, EventArgs e)
        {
            OdaButtonClick(102, Oda_102);
        }

        private void Oda_103_Click(object sender, EventArgs e)
        {
            OdaButtonClick(103, Oda_103);
        }

        private void Oda_104_Click(object sender, EventArgs e)
        {
            OdaButtonClick(104, Oda_104);
        }

        private void Oda_105_Click(object sender, EventArgs e)
        {
            OdaButtonClick(105, Oda_105);

        }

        private void Oda_106_Click(object sender, EventArgs e)
        {
            OdaButtonClick(106, Oda_106);

        }

        private void Oda_107_Click(object sender, EventArgs e)
        {
            OdaButtonClick(107, Oda_107);

        }

        private void Oda_108_Click(object sender, EventArgs e)
        {
            OdaButtonClick(108, Oda_108);

        }

        private void Oda_109_Click(object sender, EventArgs e)
        {
            OdaButtonClick(109, Oda_109);

        }

        private void Oda_110_Click(object sender, EventArgs e)
        {
            OdaButtonClick(110, Oda_110);

        }

        private void Oda_111_Click(object sender, EventArgs e)
        {
            OdaButtonClick(111, Oda_111);

        }

        private void Oda_112_Click(object sender, EventArgs e)
        {
            OdaButtonClick(112, Oda_112);

        }

        private void Oda_113_Click(object sender, EventArgs e)
        {
            OdaButtonClick(113, Oda_113);

        }

        private void Oda_114_Click(object sender, EventArgs e)
        {
            OdaButtonClick(114, Oda_114);

        }

        private void Oda_115_Click(object sender, EventArgs e)
        {
            OdaButtonClick(115, Oda_115);

        }

        private void Oda_116_Click(object sender, EventArgs e)
        {
            OdaButtonClick(116, Oda_116);

        }

        private void Oda_117_Click(object sender, EventArgs e)
        {
            OdaButtonClick(117, Oda_117);

        }

        private void Oda_118_Click(object sender, EventArgs e)
        {
            OdaButtonClick(118, Oda_118);

        }

        private void Oda_119_Click(object sender, EventArgs e)
        {
            OdaButtonClick(119, Oda_119);

        }

        private void txt_odano_KeyPress(object sender, KeyPressEventArgs e) //
        {
            // Yalnızca rakamların girilmesine izin ver
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != (char)Keys.Back)
            {
                e.Handled = true; // Eğer karakter rakam değilse, giriş yapılmasın
            }


            // Maksimum 3 haneli yas  
            if (txt_odano.Text.Length >= 3 && e.KeyChar != (char)Keys.Back)
            {
                e.Handled = true;
            }
        }
    }
}
