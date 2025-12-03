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
    public partial class Login_frm : Form
    {
       


        public Login_frm()
        {
            InitializeComponent();
            this.MaximizeBox = false;
            
        }

        private void btn_girisyap_Click(object sender, EventArgs e)
        {
            
            LoginActivity loginActivity = new LoginActivity(txt_kullaniciadi.Text,txt_parola.Text);
        }

        private void btn_hesapolustur_Click(object sender, EventArgs e)
        {
         
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // eğer Sql yolu daha önce belirtildiyse her açıldığında tekrar tekrar sql yolu istemesin 
            // Dosya var mı diye kontrol et
            string configFilePath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "PansiyonOtomasyonu", "sql_connection_config.txt");

            if (!File.Exists(configFilePath))
            {
                SQLConnectionHelpercs sQLConnectionHelpercs = new SQLConnectionHelpercs();
                sQLConnectionHelpercs.Show();
                
            }
           
        }
    }
}
