using System.Data;
using MySql.Data.MySqlClient;
using HakemOtomasyonu.DAL;

namespace HakemOtomasyonu.BL
{
    public class TakimBL
    {
        VeritabaniBaglantisi db = new VeritabaniBaglantisi();

        public DataTable TakimlariGetir()
        {
            return db.ProcedureCalistir_TabloGetir("sp_TakimListele");
        }

        public void TakimEkle(string takimAdi, int kurulusYili, string sehir, string ligKategorisi)
        {
            MySqlParameter[] parametreler = {
                new MySqlParameter("p_TakimAdi", takimAdi),
                new MySqlParameter("p_KurulusYili", kurulusYili),
                new MySqlParameter("p_Sehir", sehir),
                new MySqlParameter("p_LigKategorisi", ligKategorisi)
            };
            db.ProcedureCalistir_IslemYap("sp_TakimEkle", parametreler);
        }

        public void TakimGuncelle(int takimID, string takimAdi, int kurulusYili, string sehir, string ligKategorisi)
        {
            MySqlParameter[] parametreler = {
                new MySqlParameter("p_TakimID", takimID),
                new MySqlParameter("p_TakimAdi", takimAdi),
                new MySqlParameter("p_KurulusYili", kurulusYili),
                new MySqlParameter("p_Sehir", sehir),
                new MySqlParameter("p_LigKategorisi", ligKategorisi)
            };
            db.ProcedureCalistir_IslemYap("sp_TakimGuncelle", parametreler);
        }

        public void TakimSil(int takimID)
        {
            MySqlParameter[] parametreler = {
                new MySqlParameter("p_TakimID", takimID)
            };
            db.ProcedureCalistir_IslemYap("sp_TakimSil", parametreler);
        }
    }
}
