using System;
using System.Data.SqlClient;
using System.IO;
using System.Windows.Forms;

namespace Pansiyon_Otomasyonu
{
    public partial class MusteriKayit : Form
    {
       
        public MusteriKayit()
        {
            InitializeComponent();
        }

        private void MusteriKayit_Load(object sender, EventArgs e)
        {
            this.MaximizeBox = false;

            // Form yüklendiğinde yapılacak işlemler (eğer varsa)
            // txt_tc'ye KeyPress olayını bağla
            txt_tc.KeyPress += new KeyPressEventHandler(txt_tc_KeyPress);
            txt_tel.KeyPress += new KeyPressEventHandler(txt_telefon_KeyPress);
            txt_yas.KeyPress += new KeyPressEventHandler(txt_yas_KeyPress);

        }

        private void btn_kayit_Click(object sender, EventArgs e)
        {
            CustomerRegistrationActivity customerRegistrationActivity = new CustomerRegistrationActivity
            {
                TC = txt_tc.Text,
                AdSoyad = txt_adsoyad.Text,
                Yas = int.TryParse(txt_yas.Text, out int yas) ? yas : 0, // Yaş girişini kontrol et
                Cinsiyet = combobax_cinsiyet.Text,
                TelefonNo = txt_tel.Text,
                Eposta = txt_eposta.Text


            };
            if (customerRegistrationActivity.TCKontrol(customerRegistrationActivity.TC))
            {
                MessageBox.Show("Bu TC numarası zaten kaydedilmiş. Lütfen başka bir TC numarası girin.");
            }
            else
            {
                // Müşteri kaydını ekle
                customerRegistrationActivity.MusteriEkle();
                MessageBox.Show("Müşteri Kaydedildi");
            }
        }

        private void btn_geri_Click(object sender, EventArgs e)
        {
            // Ana sayfaya geri dönüş
            AnaSayfa anasayfa = new AnaSayfa();
            anasayfa.Show();
            this.Close();
            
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
            if (txt_tel.Text.Length >= 11 && e.KeyChar != (char)Keys.Back)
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
