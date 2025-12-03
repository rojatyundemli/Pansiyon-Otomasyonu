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
    public partial class GecmisIslemler : Form
    {
        public GecmisIslemler()
        {
            InitializeComponent();
        }

        public static string filePath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "PansiyonOtomasyonu", "sql_connection_config.txt");
        static string connectionString = File.ReadAllText(filePath);

        private readonly SqlConnection baglanti = new SqlConnection(connectionString); // Bağlantı dizesi doğrudan burada kullanılmalı

        private void btn_geri_Click(object sender, EventArgs e)
        {
            AnaSayfa anasayfa = new AnaSayfa();
            anasayfa.Show();
            this.Close();
            this.Hide();
        }


        private void GecmisIslemler_Load(object sender, EventArgs e)
        {
            fatura_Listele();
            this.MaximizeBox = false;

        }

        private void fatura_Listele() 
        {
           
                try
                {
                    
                        baglanti.Open();

                        string sorgu = "SELECT FaturaID, MusteriAdi, OdaNo, GirisTarihi, CikisTarihi, IskontoYapildi, ToplamTutar FROM Fatura";
                        SqlDataAdapter da = new SqlDataAdapter(sorgu, baglanti);
                        DataTable dt = new DataTable();
                        da.Fill(dt);

                        dataGridView1.DataSource = dt;

                    dataGridView1.Columns["IskontoYapildi"].ReadOnly = true; //bu sütunu sadece okunur hale getiriyor değişiklilik yapmayalım diye
                
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Hata: " + ex.Message);
                }
        }

        
    }
}
