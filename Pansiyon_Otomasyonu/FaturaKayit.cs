using System;
using System.Data.SqlClient;
using System.IO;

namespace Pansiyon_Otomasyonu
{
    internal class FaturaKayit
    {
        private static readonly string filePath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "PansiyonOtomasyonu", "sql_connection_config.txt");
        private static readonly string connectionString = File.ReadAllText(filePath);

        private readonly SqlConnection baglanti = new SqlConnection(connectionString);

        public FaturaKayit(ref string musteriAdi, ref string odaNo, ref DateTime girisTarihi, ref DateTime cikisTarihi, ref bool iskontoYapildi, ref int toplamTutar)
        {
            baglanti.Open();

            string faturaSorgu = "INSERT INTO Fatura (MusteriAdi, OdaNo, GirisTarihi, CikisTarihi, IskontoYapildi, ToplamTutar) " +
                                 "VALUES (@MusteriAdi, @OdaNo, @GirisTarihi, @CikisTarihi, @IskontoYapildi, @ToplamTutar)";

            using (SqlCommand komut = new SqlCommand(faturaSorgu, baglanti))
            {
                komut.Parameters.AddWithValue("@MusteriAdi", musteriAdi);
                komut.Parameters.AddWithValue("@OdaNo", odaNo);
                komut.Parameters.AddWithValue("@GirisTarihi", girisTarihi);
                komut.Parameters.AddWithValue("@CikisTarihi", cikisTarihi);
                komut.Parameters.AddWithValue("@IskontoYapildi", iskontoYapildi);
                komut.Parameters.AddWithValue("@ToplamTutar", toplamTutar);

                komut.ExecuteNonQuery();
            }

            baglanti.Close();
        }
    }
}
