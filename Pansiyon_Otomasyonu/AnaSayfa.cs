using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Pansiyon_Otomasyonu
{
    public partial class AnaSayfa : Form
    {
        public AnaSayfa()
        {
            InitializeComponent();
        }

        private void AnaSayfa_Load_1(object sender, EventArgs e)
        {
            this.MaximizeBox = false;


        }


        private void btn_musterikayıt_Click(object sender, EventArgs e)
        {
            MusteriKayit musteriKayit = new MusteriKayit(); 
            musteriKayit.Show();
            this.Hide();
            this.Close();
            

        }

        private void tn_musteriListele_Click(object sender, EventArgs e)
        {
            MusteriListele musteriListele = new MusteriListele();
            musteriListele.Show();
            this.Hide();
            this.Close();


        }

        private void btn_odaDurum_Click(object sender, EventArgs e)
        {
            OdaBilgi odaBilgi = new OdaBilgi();
            odaBilgi.Show();
            this.Close();
            this.Hide();

        }

        private void btn_kirala_Click(object sender, EventArgs e)
        {
            OdaKiralama odaKiralama = new OdaKiralama();
            odaKiralama.Show();
            this.Close();
            this.Hide();

        }

        private void btn_odateslim_Click(object sender, EventArgs e)
        {
         OdaTeslim odateslim = new OdaTeslim();
            odateslim.Show();
            this.Close();
            this.Hide();

        }

        private void btn_Fatura_Click(object sender, EventArgs e)
        {
            GecmisIslemler gecmisIslemler = new GecmisIslemler();
            gecmisIslemler.Show();
            this.Close();
            this.Hide();

        }
    }
}
