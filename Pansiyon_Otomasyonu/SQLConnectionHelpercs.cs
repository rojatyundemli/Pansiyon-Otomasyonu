using System;
using System.Data.SqlClient;
using System.IO;
using System.Windows.Forms;

namespace Pansiyon_Otomasyonu
{
    public partial class SQLConnectionHelpercs : Form
    {
        public SQLConnectionHelpercs()
        {
            InitializeComponent();
        }

        private void SQLConnectionHelpercs_Load(object sender, EventArgs e)
        {
            
        }

        private void btn_testet_Click(object sender, EventArgs e)
        {
            try
            {
                // Kullanıcıdan alınan bilgilerle bağlantı dizesi oluştur
                string connectionString = GetConnectionString();

                // Bağlantıyı test et
                using (SqlConnection baglanti = new SqlConnection(connectionString))
                {
                    baglanti.Open();
                    MessageBox.Show("Bağlantı başarılı!", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Bağlantı başarısız: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btn_kaydet_Click(object sender, EventArgs e)
        {
            try
            {
                // Kullanıcıdan alınan bilgilerle bağlantı dizesini oluştur
                string connectionString = GetConnectionString();

                // Belgeler klasöründe özel bir klasör oluştur
                string documentsPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "PansiyonOtomasyonu");
                Directory.CreateDirectory(documentsPath); // Klasör yoksa oluştur

                // Dosya yolunu oluştur
                string filePath = Path.Combine(documentsPath, "sql_connection_config.txt");

                // Bağlantı dizesini dosyaya kaydet
                File.WriteAllText(filePath, connectionString);

                MessageBox.Show($"Bağlantı bilgileri başarıyla kaydedildi!\nKaydedilen yol: {filePath}", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Kaydetme başarısız: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }


            SqlTableChecker sqlTableChecker = new SqlTableChecker();
            sqlTableChecker.CheckAndCreateTables();
            




            this.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                // Belgeler klasöründeki dosya yolunu oluştur
                string filePath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "PansiyonOtomasyonu", "sql_connection_config.txt");

                // Dosyanın var olup olmadığını kontrol et
                if (File.Exists(filePath))
                {
                    // Dosyadaki metni oku
                    string connectionString = File.ReadAllText(filePath);

                    // Metni ekrana yazdır
                    MessageBox.Show("Kaydedilen bağlantı dizesi:\n" + connectionString, "Bağlantı Bilgisi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    // Dosya yoksa kullanıcıya bilgi ver
                    MessageBox.Show("Bağlantı bilgileri dosyası bulunamadı. Lütfen bağlantı ayarlarını yapın.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                // Hata durumunda kullanıcıya bilgi ver
                MessageBox.Show("Bağlantı bilgileri okunamadı: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void chk_windowsAuth_CheckedChanged(object sender, EventArgs e)
        {
            // Windows Authentication seçildiyse kullanıcı adı ve şifre alanlarını pasifleştir
            bool isWindowsAuth = chc_winAuth.Checked;
            txt_kullaniciAdi.Enabled = !isWindowsAuth;
            txt_sifre.Enabled = !isWindowsAuth;
        }

        private string GetConnectionString()
        {
            // Kullanıcı bilgilerini formdan oku
            string serverName = txt_Serveradi.Text.Trim();
            string databaseName = txt_VeritabaniAdi.Text.Trim();
            string userName = txt_kullaniciAdi.Text.Trim();
            string password = txt_sifre.Text.Trim();
            bool windowsAuth = chc_winAuth.Checked;

            // Bağlantı dizesini oluştur
            if (windowsAuth)
            {
                return $"Data Source={serverName};Initial Catalog={databaseName};Integrated Security=True";
            }
            else
            {
                return $"Data Source={serverName};Initial Catalog={databaseName};User ID={userName};Password={password}";
            }
        }
    }
}
