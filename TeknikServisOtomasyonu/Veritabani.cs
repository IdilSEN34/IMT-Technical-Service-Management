using Microsoft.Data.SqlClient;
using System;
using System.IO;

namespace TeknikServisOtomasyonu
{
    public static class Veritabani
    {
        public static SqlConnection BaglantiOlustur()
        {
            string dosyaYolu = Path.Combine(
                AppContext.BaseDirectory, "baglanti.txt");

            string baglantiAdresi = File.Exists(dosyaYolu)
                ? File.ReadAllText(dosyaYolu).Trim()
                : "Server=localhost;" +
                  "Database=TeknikServisDB_Revize1;" +
                  "Integrated Security=True;" +
                  "TrustServerCertificate=True;" +
                  "Encrypt=True;";

            return new SqlConnection(baglantiAdresi);
        }
    }
}