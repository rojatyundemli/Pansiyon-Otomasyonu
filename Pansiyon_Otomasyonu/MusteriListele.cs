using System;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Windows.Forms;

namespace Pansiyon_Otomasyonu
{
    public partial class MusteriListele : Form
    {
        public static string filePath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "PansiyonOtomasyonu", "sql_connection_config.txt");
        static string connectionString = File.ReadAllText(filePath);

        private readonly SqlConnection baglanti = new SqlConnection(connectionString); // Bağlantı dizesi doğrudan burada kullanılmalı
        private readonly DataSet daset = new DataSet(); /* private readonly salt okunur yapmayı sağlıyor*/

        public MusteriListele()
        {
            InitializeComponent();
        }

        private void MusteriListele_Load(object sender, EventArgs e)
        {
            this.MaximizeBox = false;

            Musteri_Listele();

            txt_tcara.KeyPress += new KeyPressEventHandler(txt_tcara_KeyPress);
            txt_tc.KeyPress += new KeyPressEventHandler(txt_tc_KeyPress);
            txt_telefon.KeyPress += new KeyPressEventHandler(txt_telefon_KeyPress);
            txt_yas.KeyPress += new KeyPressEventHandler(txt_yas_KeyPress);

        }

        private void Musteri_Listele()
        {
            try
            {
                baglanti.Open();
                SqlDataAdapter adtr = new SqlDataAdapter("SELECT * FROM Musteri", baglanti);
                daset.Clear(); //her seferinde üst üste eklemesin diye
                adtr.Fill(daset, "Musteri");
                dataGridView1.DataSource = daset.Tables["Musteri"];
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Hata: {ex.Message}");
            }
            finally
            {
                baglanti.Close();
            }
        }

        private void btn_güncelle_Click(object sender, EventArgs e)
        {
            try
            {
                baglanti.Open();
                SqlCommand komut = new SqlCommand(
                    "UPDATE Musteri SET AdSoyad=@AdSoyad, Yas=@Yas, Cinsiyet=@Cinsiyet, TelefonNo=@TelefonNo, Eposta=@Eposta WHERE TC=@TC",
                    baglanti);
                komut.Parameters.AddWithValue("@TC", txt_tc.Text);
                komut.Parameters.AddWithValue("@AdSoyad", txt_adsoyad.Text);
                komut.Parameters.AddWithValue("@Yas", txt_yas.Text);
                komut.Parameters.AddWithValue("@Cinsiyet", combobax_cinsiyet.Text);
                komut.Parameters.AddWithValue("@TelefonNo", txt_telefon.Text);
                komut.Parameters.AddWithValue("@Eposta", txt_eposta.Text);

                komut.ExecuteNonQuery();
                MessageBox.Show("Güncelleme İşlemi Gerçekleştirildi.");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Hata: {ex.Message}");
            }
            finally
            {
                baglanti.Close();
                daset.Clear();
                Musteri_Listele();

            }
        }

        private void txt_tcara_TextChanged(object sender, EventArgs e)
        {

            try
            {
                // TC numarasını al
                string tcNo = txt_tcara.Text.Trim();

                // Eğer TC numarası boşsa, listeyi temizle
                if (string.IsNullOrEmpty(tcNo))
                {
                    // Veritabanındaki tüm müşteri verilerini çek
                    Musteri_Listele();
                    return;
                }

                // Bağlantıyı aç
                baglanti.Open();

                // SQL sorgusunu hazırla, burada TC numarasına göre filtreleme yapıyoruz
                SqlCommand komut_iki = new SqlCommand("SELECT * FROM Musteri WHERE TC LIKE @TC", baglanti);

                // Parametre olarak TC numarasını ekleyin
                komut_iki.Parameters.AddWithValue("@TC", "%" + tcNo + "%"); // % işareti aramada kısmı eşleşmeye izin verir

                // Verileri almak için SqlDataAdapter kullan
                SqlDataAdapter da = new SqlDataAdapter(komut_iki);

                // Verileri tutmak için DataTable oluştur
                DataTable dt = new DataTable();

                // Verileri DataTable'a doldur
                da.Fill(dt);

                // DataGridView'e verileri ata
                dataGridView1.DataSource = dt;

                
            }
            catch (Exception ex)
            {
                // Hata mesajını göster
                MessageBox.Show("Hata: " + ex.Message);
            }
            finally
            {
                // Bağlantıyı kapat
                baglanti.Close();

            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

            try
            {
                // Seçilen satırdaki TC'yi almak için
                if (e.RowIndex >= 0) // Satır seçili olduğunda
                {
                    // Seçilen satırdaki TC'yi al (veritabanındaki TC kolonu)
                    string selectedTC = dataGridView1.Rows[e.RowIndex].Cells["TC"].Value.ToString();

                    // TC'yi TextBox'a yazdır
                    txt_tc.Text = selectedTC;
                    musteribilgilerinigetir();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
            }


        }

        private void musteribilgilerinigetir()
        {
            // TC numarasını al
            string tcNo = txt_tc.Text.Trim();

            // Eğer TC numarası boşsa, TextBox'ları temizle
            if (string.IsNullOrEmpty(tcNo))
            {
                txt_adsoyad.Clear();
                txt_yas.Clear();
                txt_eposta.Clear();
                txt_telefon.Clear();
                return;
            }

            baglanti.Open();

            SqlCommand komut_uc = new SqlCommand("Select  AdSoyad,Yas,Cinsiyet,TelefonNo,Eposta From Musteri where TC = @TC", baglanti);

            komut_uc.Parameters.AddWithValue("@TC", tcNo);



            // Verileri almak için SqlDataReader kullan
            SqlDataReader dr = komut_uc.ExecuteReader();

            // Eğer veri varsa, TextBox'lara yazdır
            if (dr.Read())
            {
                // Veritabanındaki bilgileri al
                txt_adsoyad.Text = dr["AdSoyad"].ToString();
                txt_yas.Text = dr["Yas"].ToString();
                combobax_cinsiyet.Text = dr["Cinsiyet"].ToString();
                txt_telefon.Text = dr["TelefonNo"].ToString();
                txt_eposta.Text = dr["Eposta"].ToString();
            }
          

            baglanti.Close();
        }

        private void txt_tc_TextChanged(object sender, EventArgs e)
        {
            musteribilgilerinigetir();
        }

        private void btn_sil_Click(object sender, EventArgs e)
        {
            DialogResult dialog;
            dialog = MessageBox.Show("Bu Kaydı Silmek İstiyormusunuz?", "Sil", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
            if (dialog == DialogResult.Yes)
            {

                try
                {
                    // TC numarasını al
                    string tcNo = txt_tc.Text.Trim();

                    // Eğer TC boşsa, işlem yapma
                    if (string.IsNullOrEmpty(tcNo))
                    {
                        MessageBox.Show("Lütfen silinecek TC numarasını girin.");
                        return;
                    }

                    // Bağlantıyı aç
                    baglanti.Open();

                    // SQL komutunu hazırla
                    SqlCommand komut = new SqlCommand("DELETE FROM Musteri WHERE TC = @TC", baglanti);

                    // TC'yi parametre olarak ekle
                    komut.Parameters.AddWithValue("@TC", tcNo);

                    // Silme işlemini gerçekleştirme
                    int rowsAffected = komut.ExecuteNonQuery();

                    // Eğer herhangi bir kayıt silindiyse, başarılı mesajı
                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Müşteri kaydı başarıyla silindi.");
                    }
                    else
                    {
                        MessageBox.Show("Bu TC numarasına ait müşteri bulunamadı.");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Hata: " + ex.Message);
                }
                finally
                {
                    // Bağlantıyı kapat
                    baglanti.Close();
                }

            }

              


           
            Musteri_Listele();
        }

        private void btn_geri_Click(object sender, EventArgs e)
        {
            AnaSayfa anaSayfa = new AnaSayfa();
            anaSayfa.Show();
            this.Close();
            this.Hide();

        }

        private void txt_tcara_KeyPress(object sender, KeyPressEventArgs e) //
        {
            // Yalnızca rakamların girilmesine izin ver
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != (char)Keys.Back) //  e.KeyChar != (char)Keys.Back kodu şu anlama geliyor :silmek için Backspace tuşuna izin ver
            {
                e.Handled = true; // Eğer karakter rakam değilse, giriş yapılmasın
            }

            // Maksimum 11 haneli tc  numarası
            if (txt_tcara.Text.Length >= 11 && e.KeyChar != (char)Keys.Back)
            {
                e.Handled = true; // 11 haneli ttcel numarasından fazlasını engelle
            }
        }

        private void txt_tc_KeyPress(object sender, KeyPressEventArgs e) //
        {
            // Yalnızca rakamların girilmesine izin ver
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != (char)Keys.Back)
            {
                e.Handled = true; // Eğer karakter rakam değilse, giriş yapılmasın
            }

            // Maksimum 11 haneli TC kimlik numarası
            if (txt_tc.Text.Length >= 11 && e.KeyChar != (char)Keys.Back)
            {
                e.Handled = true; // 11 haneli TC numarasından fazlasını engelle
            }
        }

        private void txt_telefon_KeyPress(object sender, KeyPressEventArgs e) //
        {
            // Yalnızca rakamların girilmesine izin ver
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != (char)Keys.Back) //  e.KeyChar != (char)Keys.Back kodu şu anlama geliyor :silmek için Backspace tuşuna izin ver
            {
                e.Handled = true; // Eğer karakter rakam değilse, giriş yapılmasın
            }

            // Maksimum 11 haneli telefon  numarası
            if (txt_telefon.Text.Length >= 11 && e.KeyChar != (char)Keys.Back)
            {
                e.Handled = true; // 11 haneli tel numarasından fazlasını engelle
            }
        }

        private void txt_yas_KeyPress(object sender, KeyPressEventArgs e) //
        {
            // Yalnızca rakamların girilmesine izin ver
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != (char)Keys.Back) //  e.KeyChar != (char)Keys.Back kodu şu anlama geliyor :silmek için Backspace tuşuna izin ver
            {
                e.Handled = true; // Eğer karakter rakam değilse, giriş yapılmasın
            }

            // Maksimum 3 haneli yas  
            if (txt_yas.Text.Length >= 3 && e.KeyChar != (char)Keys.Back)
            {
                e.Handled = true;
            }
        }
    }
}

        
