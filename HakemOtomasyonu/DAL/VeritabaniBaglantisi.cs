using System;
using System.Configuration;
using System.Data;
using MySql.Data.MySqlClient;

namespace HakemOtomasyonu.DAL
{
    public class VeritabaniBaglantisi
    {
        // Baglanti dizesi App.config'in <connectionStrings> bolumunden okunur.
        // Boylece sifre kodun icinde sabit kalmaz, kaynak kodu paylasildiginda
        // dahi kullanici sadece App.config'i kendi MySQL kurulumuna gore duzenler.
        private static readonly string connectionString =
            ConfigurationManager.ConnectionStrings["HakemOtomasyonuDB"]?.ConnectionString
            ?? "Server=localhost;Database=hakem_otomasyonu;Uid=root;Pwd=YourPasswordHere;";

        
        public DataTable ProcedureCalistir_TabloGetir(string procedureAdi, MySqlParameter[] parametreler = null)
        {
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                using (MySqlCommand cmd = new MySqlCommand(procedureAdi, conn))
                {
                    // HOCANIN KURALI: Komut tipi kesinlikle Stored Procedure olmak zorunda!
                    cmd.CommandType = CommandType.StoredProcedure;

                    if (parametreler != null)
                    {
                        cmd.Parameters.AddRange(parametreler);
                    }

                    DataTable dt = new DataTable();
                    using (MySqlDataAdapter da = new MySqlDataAdapter(cmd))
                    {
                        da.Fill(dt); // Gelen veriyi tabloya doldurur
                    }
                    return dt;
                }
            }
        }

        
        public void ProcedureCalistir_IslemYap(string procedureAdi, MySqlParameter[] parametreler = null)
        {
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                using (MySqlCommand cmd = new MySqlCommand(procedureAdi, conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    if (parametreler != null)
                    {
                        cmd.Parameters.AddRange(parametreler);
                    }

                    conn.Open();
                    cmd.ExecuteNonQuery(); // Veritabanına işlemi uygular
                }
            }
        }
    }
}