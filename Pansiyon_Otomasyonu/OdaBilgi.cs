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
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TextBox;

namespace Pansiyon_Otomasyonu
{
    public partial class OdaBilgi : Form
    {
        public OdaBilgi()
        {
            InitializeComponent();
        }

        public static string filePath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "PansiyonOtomasyonu", "sql_connection_config.txt");
        static string connectionString = File.ReadAllText(filePath);

        private readonly SqlConnection baglanti = new SqlConnection(connectionString); // Bağlantı dizesi doğrudan burada kullanılmalı


        // Oda bilgileri için değişkenleri tanımlayın
        string odatipi = "", odaaciklama = "", kullananMusteri = "";
        int gunlukUcret = 0;
        DateTime girisTarihi, cikisTarihi;

      



        private void OdaBilgi_Load(object sender, EventArgs e)
        {
            this.MaximizeBox = false;

            btn_renk_ayarlama();

            txt_odano.KeyPress += new KeyPressEventHandler(txt_odano_KeyPress);
            txt_gunlukfiyat.KeyPress += new KeyPressEventHandler(txt_gunlukucret_KeyPress);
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
                    btn_renk _Renk = new btn_renk(btn, i.ToString()) ; //oda no i yaptık hepsinin aynı renk olmaması için
                }
            }
        }



        //textbox taki oda no değiştiğnde bilgiler de  eş zamanlı değişsin
        private void txt_odano_TextChanged(object sender, EventArgs e)
        {

            baglanti.Open();
            SqlCommand komut = new SqlCommand("Select odatipi,odaaciklama,kullananMusteri,odagunlukucret,Giristarihi,CikisTarihi from oda where odano = @odano", baglanti);
            komut.Parameters.AddWithValue("@odano", txt_odano.Text);

            SqlDataReader dr = komut.ExecuteReader();

            // Eğer veri varsa, TextBox'lara yazdır
            if (dr.Read())
            {
                // Veritabanındaki bilgileri al
                cmb_odatipi.Text = dr["odatipi"].ToString();
                txt_acıklama.Text = dr["odaaciklama"].ToString();
                txt_kullananMusteri.Text = dr["kullananMusteri"].ToString();
                txt_gunlukfiyat.Text = dr["odagunlukucret"].ToString();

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

        private void btn_güncelle_Click(object sender, EventArgs e)
        {
           
                baglanti.Open();
                SqlCommand komut = new SqlCommand("UPDATE oda SET odatipi=@odatipi, odaaciklama=@odaaciklama, kullananMusteri=@kullananMusteri, odagunlukucret=@odagunlukucret , Giristarihi=@GirisTarihi , CikisTarihi=@CikisTarihi WHERE odano=@odano", baglanti);
                komut.Parameters.AddWithValue("@odano", txt_odano.Text);
                komut.Parameters.AddWithValue("@odatipi", cmb_odatipi.Text);
                komut.Parameters.AddWithValue("@odaaciklama", txt_acıklama.Text);
                komut.Parameters.AddWithValue("@kullananMusteri", txt_kullananMusteri.Text);
                komut.Parameters.AddWithValue("@odagunlukucret", txt_gunlukfiyat.Text.ToString());
                komut.Parameters.AddWithValue("@Giristarihi", date_girisTarihi.Value); //Date formatında olduğu için Text yerine Value Alıyoruz
                komut.Parameters.AddWithValue("@CikisTarihi", date_cikistarihi.Value);



            komut.ExecuteNonQuery();
                MessageBox.Show("Güncelleme İşlemi Gerçekleştirildi.");
           baglanti.Close() ;
            txt_odano.Text = "";
            cmb_odatipi.Text = "";
            txt_kullananMusteri.Text = "";
            txt_acıklama.Text = "";
            txt_gunlukfiyat.Text = "";
            date_girisTarihi.Text = "";
            date_cikistarihi.Text = "";

            btn_renk_ayarlama();


        }

        private void btn_geri_Click(object sender, EventArgs e)
        {
            AnaSayfa anasayfa = new AnaSayfa();
            anasayfa.Show();
            this.Close();
        }


        private void OdaButtonClick(int odano, Button odaButton)
        {
            // Sınıfı oluştur ve metodu çağır
            oda_atama oda = new oda_atama(odano, ref odatipi, ref odaaciklama, ref kullananMusteri, ref gunlukUcret,ref girisTarihi ,ref cikisTarihi);

            // TextBox ve ComboBox'ları doldur
            txt_odano.Text = odano.ToString();
            cmb_odatipi.Text = odatipi;
            txt_acıklama.Text = odaaciklama;
            txt_kullananMusteri.Text = kullananMusteri;
            txt_gunlukfiyat.Text = gunlukUcret.ToString();
            date_girisTarihi.Text = girisTarihi.ToString();
            date_cikistarihi.Text=cikisTarihi.ToString();


            btn_renk_ayarlama();
        }       

        private void oda_100_Click(object sender, EventArgs e)
        {
            OdaButtonClick(100,Oda_100 );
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

        private void txt_gunlukucret_KeyPress(object sender, KeyPressEventArgs e) //
        {
            // Yalnızca rakamların girilmesine izin ver
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != (char)Keys.Back)
            {
                e.Handled = true; // Eğer karakter rakam değilse, giriş yapılmasın
            }
        }

    }
}
