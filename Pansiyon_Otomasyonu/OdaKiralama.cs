using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace Pansiyon_Otomasyonu
{
    public partial class OdaKiralama : Form
    {
        // Veritabanı bağlantı dizesi.
        public static string filePath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "PansiyonOtomasyonu", "sql_connection_config.txt");
        static string connectionString = File.ReadAllText(filePath);

        private readonly SqlConnection baglanti = new SqlConnection(connectionString); // Bağlantı dizesi doğrudan burada kullanılmalı
        public OdaKiralama() // Formun yapıcı metodu.
        {



            InitializeComponent(); // Form bileşenlerini başlatır.

            if (grid_oda != null)
            {
                grid_oda.CellFormatting += grid_oda_CellFormatting; // CellFormatting olayını bağlama //cellformatting ile datagridviewin renk ayarlarını yaptık
            }
        }
        public bool iskontoUygulandı;
        private void OdaKiralama_Load(object sender, EventArgs e) // Form yüklendiğinde çalışır.
        {
            this.MaximizeBox = false;


            Musteri_Listele();
            Oda_Listele();
            ComboboxDoldur();
            Iskonto_Hesapla();

            txt_tc.KeyPress += new KeyPressEventHandler(txt_tc_KeyPress);
            txt_odano.KeyPress += new KeyPressEventHandler(txt_odano_KeyPress);
            txt_iskonto_miktar.KeyPress += new KeyPressEventHandler(txt_iskontomiktar_KeyPress);
        }

        // Veritabanından veri almak için bir genel metot.
        private DataTable GetDataTable(string komut, Dictionary<string, object> parameters = null) // komut yazısını hazır olarak alır ve sorgu (@odatipi) gerekiyorsa girilir ve obje(txt_odano) girilir gerekmiyorsa girilmez
        {
            using (SqlConnection baglanti_ = new SqlConnection(connectionString)) // Veritabanı bağlantısı başlatılır. 
            using (SqlCommand komut_ = new SqlCommand(komut, baglanti_)) // SQL komutu hazırlanır.
            {
                if (parameters != null) // Eğer parametreler varsa, komuta eklenir.
                {
                    foreach (var param in parameters) // Tüm parametreler dolaşılır.
                    {
                        komut_.Parameters.AddWithValue(param.Key, param.Value); // Parametreler komuta eklenir.
                    }
                }

                SqlDataAdapter adapter = new SqlDataAdapter(komut_); // Verileri almak için bir adapter oluşturulur.
                DataTable dt = new DataTable(); // Verileri saklamak için bir DataTable oluşturulur.
                adapter.Fill(dt); // DataTable, adapter ile doldurulur.
                return dt; // DataTable döndürülür.
            }
        }

        // Müşteri listesini doldurur.
        private void Musteri_Listele()
        {
            grid_musteri.DataSource = GetDataTable("SELECT * FROM Musteri"); // Müşteri tablosunu grid'e bağlar.
        }

        // Odaları listelemek için metot.
        private void Oda_Listele()
        {
            string komut = (cmb_tip.SelectedItem?.ToString() == "Hepsi" || string.IsNullOrEmpty(cmb_tip.SelectedItem?.ToString()))
                ? "SELECT * FROM oda" // Eğer "Hepsi" seçiliyse, tüm odaları seç.
                : "SELECT * FROM oda WHERE odatipi = @odatipi"; // Belirli bir oda tipi seçiliyse, sadece o tipteki odaları seç.

            var parameters = (cmb_tip.SelectedItem?.ToString() == "Hepsi" || string.IsNullOrEmpty(cmb_tip.SelectedItem?.ToString()))
                ? null // "Hepsi" seçiliyse parametre gerekmez.
                : new Dictionary<string, object> { { "@odatipi", cmb_tip.SelectedItem.ToString() } }; // Seçilen oda tipini parametre olarak ekle.

            grid_oda.DataSource = GetDataTable(komut, parameters); // Odaları grid'e bağlar.
        }

        // TC numarasına göre müşteri araması yapar.
        private void txt_tcara_TextChanged(object sender, EventArgs e)
        {
            string tcNo = txt_tcara.Text.Trim(); // TC numarasını alır ve boşlukları temizler.
            if (string.IsNullOrEmpty(tcNo)) // Eğer TC numarası boşsa...
            {
                Musteri_Listele(); // Tüm müşterileri listele.
                return;
            }

            grid_musteri.DataSource = GetDataTable("SELECT * FROM Musteri WHERE TC LIKE @TC", new Dictionary<string, object> { { "@TC", "%" + tcNo + "%" } }); // TC'ye göre müşteri ara. new Dictionary ile tc numarasının nerden alınacağını söylüyoruz(txt_tcara)
        }

        // Oda numarasına göre oda araması yapar.
        private void txt_odano_TextChanged(object sender, EventArgs e)
        {
            string odaNo = txt_odano.Text.Trim(); // Oda numarasını alır ve boşlukları temizler.
            if (string.IsNullOrEmpty(odaNo)) // Eğer oda numarası boşsa...
            {
                Oda_Listele(); // Tüm odaları listele.
                return;
            }

            grid_oda.DataSource = GetDataTable("SELECT * FROM oda WHERE odano LIKE @odano", new Dictionary<string, object> { { "@odano", "%" + odaNo + "%" } }); // Oda numarasına göre oda ara.
        }

        // Combobox'ı oda tipleriyle doldurur.
        private void ComboboxDoldur()
        {
            cmb_tip.Items.Clear(); // Combobox'ı temizler.
            cmb_tip.Items.Add("Hepsi"); // "Hepsi" seçeneğini ekler.
            DataTable dt = GetDataTable("SELECT DISTINCT odatipi FROM oda"); // Tüm farklı oda tiplerini alır.

            foreach (DataRow row in dt.Rows) // Her oda tipini döner.
            {
                if (row["odatipi"] != DBNull.Value) // Eğer oda tipi boş değilse...
                    cmb_tip.Items.Add(row["odatipi"].ToString()); // Combobox'a ekle.
            }

            cmb_tip.SelectedIndex = 0; // İlk seçenek olarak "Hepsi"yi seç.
        }

        // Ücret hesaplama işlemi.
        public void Fiyat_Hesapla()
        {
            if (!int.TryParse(txt_gunlukfiyat.Text, out int gunlukUcret) ||
                date_cikistarihi.Value < date_giristarihi.Value)
                return;

            int toplamGun = (date_cikistarihi.Value - date_giristarihi.Value).Days;
            toplamGun = Math.Max(0, toplamGun);

            txt_ucret.Text = (gunlukUcret * toplamGun).ToString();
            Iskonto_Hesapla();
        }


        // İskonto hesaplama işlemi.
        public void Iskonto_Hesapla()
        {
            grpbox_iskonto.Visible = checkbx_iskonto.Checked;

            if (checkbx_iskonto.Checked &&
                int.TryParse(txt_ucret.Text, out int toplamUcret) &&
                float.TryParse(txt_iskonto_miktar.Text, out float iskontoMiktar))
            {
                float iskontoTutar = toplamUcret - (toplamUcret * iskontoMiktar / 100);
                txt_iskonto_tutar.Text = iskontoTutar.ToString();
            }
        }




        private void OdaBilgileriniGetirVeDoldur()
        {
            string odaNo = txt_odano.Text.Trim(); // txt_odano içerisindeki oda numarasını al.



            // Veritabanından ilgili oda bilgilerini al.
            string sorgu = "SELECT * FROM oda WHERE odano = @odano";
            var parameters = new Dictionary<string, object> { { "@odano", odaNo } };
            DataTable odaBilgileri = GetDataTable(sorgu, parameters);

            if (odaBilgileri.Rows.Count > 0) // Eğer oda bilgisi bulunursa.
            {
                DataRow row = odaBilgileri.Rows[0]; // İlk satırı al.

                // TextBox'lara oda bilgilerini yazdır.
                cmb_odatipi.Text = row["odatipi"]?.ToString(); // Oda tipi.
                txt_gunlukfiyat.Text = row["odagunlukucret"]?.ToString(); // Günlük fiyat.
                txt_acıklama.Text = row["odaaciklama"]?.ToString(); // Açıklama.

                // Giriş ve çıkış tarihlerini doldur (örnek).
                if (row["Giristarihi"] != DBNull.Value)
                    date_giristarihi.Value = Convert.ToDateTime(row["Giristarihi"]);
                if (row["CikisTarihi"] != DBNull.Value)
                    date_cikistarihi.Value = Convert.ToDateTime(row["CikisTarihi"]);

                // İlgili DataGridView'i güncelle.
                grid_oda.DataSource = odaBilgileri; // Oda bilgilerini grid'e bağla.
            }
            else
            {
                // Eğer bilgi bulunamazsa uyarı ver.
                MessageBox.Show("Girilen oda numarasına ait bilgi bulunamadı.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                // Alanları temizle.

                txt_gunlukfiyat.Clear();
                txt_acıklama.Clear();
                date_giristarihi.Value = DateTime.Now;
                date_cikistarihi.Value = DateTime.Now;
                grid_oda.DataSource = null;
            }
        }

        private void musteriBilgileriniGetirVeDoldur()
        {
            string tc = txt_tc.Text.Trim(); // txt_tc içerisindeki oda numarasını al.



            // Veritabanından ilgili oda bilgilerini al.
            string sorgu = "SELECT * FROM Musteri WHERE TC = @TC";
            var parameters = new Dictionary<string, object> { { "@TC", tc } };
            DataTable odaBilgileri = GetDataTable(sorgu, parameters);

            if (odaBilgileri.Rows.Count > 0) // Eğer oda bilgisi bulunursa.
            {
                DataRow row = odaBilgileri.Rows[0]; // İlk satırı al.

                // TextBox'lara oda bilgilerini yazdır.
                txt_adsoyad.Text = row["AdSoyad"]?.ToString(); // Oda tipi.




                // İlgili DataGridView'i güncelle.
                grid_musteri.DataSource = odaBilgileri; // Oda bilgilerini grid'e bağla.
            }
            else
            {
                // Eğer bilgi bulunamazsa uyarı ver.
                MessageBox.Show("Girilen oda numarasına ait bilgi bulunamadı.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);




            }
        }




        private void grid_oda_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            // "kullananmusteri" sütununun index numarasını bulun veya adını kullanın
            int kullaniciSutunIndex = grid_oda.Columns["kullananMusteri"].Index;

            // Eğer işlem yapılan sütun "kullananmusteri" sütunuysa...
            if (e.ColumnIndex == kullaniciSutunIndex)
            {
                // Hücrenin değerini al
                string kullananMusteri = e.Value?.ToString(); // Hücre değeri

                // Eğer "kullananmusteri" boşsa, satırı yeşil renkte yap
                if (string.IsNullOrEmpty(kullananMusteri))
                {
                    // Satırdaki tüm hücrelerin arka plan rengini yeşil yap
                    grid_oda.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.Green;
                    grid_oda.Rows[e.RowIndex].DefaultCellStyle.ForeColor = Color.White; // Yazı rengini beyaz yap (isteğe bağlı)
                }
                else // Eğer "kullananmusteri" doluysa, satırı kırmızı renkte yap
                {
                    // Satırdaki tüm hücrelerin arka plan rengini kırmızı yap
                    grid_oda.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.Red;
                    grid_oda.Rows[e.RowIndex].DefaultCellStyle.ForeColor = Color.White; // Yazı rengini beyaz yap (isteğe bağlı)
                }
            }
        }




        // Oda tipine göre listeleme yapar.
        private void cmb_tip_SelectedIndexChanged(object sender, EventArgs e)
        {

            Oda_Listele(); // Seçilen oda tipine göre listeleme yap.
        }

        // İskonto seçeneği değiştirildiğinde çalışır.
        private void checkbx_iskonto_CheckedChanged(object sender, EventArgs e)
        {
            Iskonto_Hesapla(); // İskontoyu yeniden hesapla.
        }

        // İskonto miktarı değiştiğinde çalışır.
        private void txt_iskonto_miktar_TextChanged(object sender, EventArgs e)
        {
            Iskonto_Hesapla(); // İskontoyu yeniden hesapla.
        }

        // Ana sayfaya dönüş işlemi.
        private void btn_geri_Click(object sender, EventArgs e)
        {
            new AnaSayfa().Show(); // Ana sayfa formunu aç.
            Close(); // Mevcut formu kapat.
        }





        private void grid_oda_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // Seçilen hücreyi kontrol et
            if (e.RowIndex >= 0 && grid_oda.Columns["odano"] != null) // Eğer bir satır seçildiyse ve "odano" adlı sütun varsa
            {
                // Seçilen satırdaki "odano" sütununun değerini al
                string selectedOdaNo = grid_oda.Rows[e.RowIndex].Cells["odano"].Value?.ToString();
                txt_odano.Text = selectedOdaNo; // Oda numarasını TextBox'a yazdır
            }

            Oda_Listele();
            OdaBilgileriniGetirVeDoldur();
            Fiyat_Hesapla();
            Iskonto_Hesapla();
        }

        private void grid_musteri_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && grid_musteri.Columns["TC"] != null) // Eğer bir satır seçildiyse ve "TC" adlı sütun varsa
            {
                // Seçilen satırdaki "TC" sütununun değerini al
                string selectedTC = grid_musteri.Rows[e.RowIndex].Cells["TC"].Value?.ToString();
                txt_tc.Text = selectedTC; // tc  TextBox'a yazdır
            }
            Musteri_Listele();
            musteriBilgileriniGetirVeDoldur();
            Fiyat_Hesapla();
            Iskonto_Hesapla();
        }



        private void btn_kirala_Click(object sender, EventArgs e)
        {
            // Kullanıcıdan alınan veriler
            String odano = txt_odano.Text; // Oda numarasını alın
            string odaTipi = cmb_odatipi.Text.Trim(); // Oda tipi
            string kullananMusteri = txt_adsoyad.Text.Trim(); // Kullanan müşteri adı
            DateTime girisTarihi = date_giristarihi.Value; // Giriş tarihi
            DateTime cikisTarihi = date_cikistarihi.Value; // Çıkış tarihi

            double gunSayisi = (cikisTarihi - girisTarihi).TotalDays; // Gün sayısını hesapla
            int gunlukUcret = Convert.ToInt32(txt_ucret.Text);  // Günlük ücreti al
            int toplamTutar;
            if (checkbx_iskonto.Checked)
            {
                toplamTutar=Convert.ToInt32(txt_iskonto_tutar.Text);
            }
            else
            { toplamTutar = Convert.ToInt32(txt_ucret.Text); }
         

            if (checkbx_iskonto.Checked)
            {
                iskontoUygulandı = true;
            }
            else
            {
                iskontoUygulandı = false;
            }

            // SQL UPDATE komutunu yaz
            string komut = "UPDATE oda SET  kullananMusteri = @kullananMusteri, Giristarihi = @Giristarihi, CikisTarihi = @CikisTarihi WHERE odano = @odano";

            // Parametreleri ayarla
            var parameters = new Dictionary<string, object>
        {
             {"@odano",odano }, //odanumarasına göre bulup güncelle
             { "@kullananMusteri", kullananMusteri }, // Yeni kullanan müşteri
             { "@Giristarihi", girisTarihi }, // Yeni giriş tarihi
             { "@CikisTarihi", cikisTarihi } // Yeni çıkış tarihi
        };

            // Veritabanında güncelleme işlemini gerçekleştir
            GetDataTable(komut, parameters);

            // Güncelleme başarılı ise, kullanıcıya bilgi mesajı göster
            MessageBox.Show("Oda başarıyla güncellendi.", "Başarı", MessageBoxButtons.OK, MessageBoxIcon.Information);

            // Oda listesini güncelle
            Oda_Listele();



            FaturaKayit faturaKayit = new FaturaKayit(ref kullananMusteri, ref odano, ref girisTarihi, ref cikisTarihi, ref iskontoUygulandı,  ref toplamTutar);










        }






        // Tüm alanları temizler.
        private void btn_iptal_Click(object sender, EventArgs e)
        {
            Oda_Listele();
            Musteri_Listele();

            txt_adsoyad.Clear(); // Ad ve soyadı temizle.
            txt_acıklama.Clear(); // Açıklamayı temizle.
            txt_gunlukfiyat.Clear(); // Günlük fiyatı temizle.
            txt_odano.Clear(); // Oda numarasını temizle.
            txt_tc.Clear(); // TC numarasını temizle.
            txt_tcara.Clear(); // TC arama alanını temizle.
            txt_ucret.Clear(); // Ücreti temizle.
            cmb_odatipi.Text = ""; // Oda tipi seçimini temizle.
            date_giristarihi.Value = DateTime.Now; // Giriş tarihini sıfırla.
            date_cikistarihi.Value = DateTime.Now; // Çıkış tarihini sıfırla.
        }

        private void txt_tc_TextChanged(object sender, EventArgs e)
        {
            Musteri_Listele();

        }

        private void txt_ucret_TextChanged(object sender, EventArgs e)
        {

        }

        private void date_giristarihi_ValueChanged(object sender, EventArgs e)
        {
            Fiyat_Hesapla();
            Iskonto_Hesapla();
        }

        private void date_cikistarihi_ValueChanged(object sender, EventArgs e)
        {
            Fiyat_Hesapla();
            Iskonto_Hesapla();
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

        private void txt_odano_KeyPress(object sender, KeyPressEventArgs e) //
        {
            // Yalnızca rakamların girilmesine izin ver
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != (char)Keys.Back)
            {
                e.Handled = true; // Eğer karakter rakam değilse, giriş yapılmasın
            }

            // Maksimum 11 haneli TC kimlik numarası
            if (txt_odano.Text.Length >= 3 && e.KeyChar != (char)Keys.Back)
            {
                e.Handled = true; // 11 haneli TC numarasından fazlasını engelle
            }
        }

        private void txt_iskontomiktar_KeyPress(object sender, KeyPressEventArgs e) //
        {
            // Yalnızca rakamların girilmesine izin ver
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != (char)Keys.Back)
            {
                e.Handled = true; // Eğer karakter rakam değilse, giriş yapılmasın
            }

            // Maksimum 11 haneli TC kimlik numarası
            if (txt_iskonto_tutar.Text.Length >= 3 && e.KeyChar != (char)Keys.Back)
            {
                e.Handled = true; // 11 haneli TC numarasından fazlasını engelle
            }
        }
    }
}