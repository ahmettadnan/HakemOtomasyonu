using System.Data;
using MySql.Data.MySqlClient;
using HakemOtomasyonu.DAL;

namespace HakemOtomasyonu.BL
{
    public class FutbolcuBL
    {
        VeritabaniBaglantisi db = new VeritabaniBaglantisi();

        public DataTable FutbolculariGetir()
        {
            return db.ProcedureCalistir_TabloGetir("sp_FutbolcuDetay");
        }

        public void FutbolcuEkle(int takimID, string ad, string soyad, string mevki, int formaNo)
        {
            MySqlParameter[] parametreler = {
                new MySqlParameter("p_TakimID", takimID),
                new MySqlParameter("p_Ad", ad),
                new MySqlParameter("p_Soyad", soyad),
                new MySqlParameter("p_Mevki", mevki),
                new MySqlParameter("p_FormaNo", formaNo)
            };
            db.ProcedureCalistir_IslemYap("sp_FutbolcuEkle", parametreler);
        }

        public void FutbolcuGuncelle(int futbolcuID, int takimID, string ad, string soyad, string mevki, int formaNo, string cezaDurumu)
        {
            MySqlParameter[] parametreler = {
                new MySqlParameter("p_FutbolcuID", futbolcuID),
                new MySqlParameter("p_TakimID", takimID),
                new MySqlParameter("p_Ad", ad),
                new MySqlParameter("p_Soyad", soyad),
                new MySqlParameter("p_Mevki", mevki),
                new MySqlParameter("p_FormaNo", formaNo),
                new MySqlParameter("p_CezaDurumu", cezaDurumu)
            };
            db.ProcedureCalistir_IslemYap("sp_FutbolcuGuncelle", parametreler);
        }

        public void FutbolcuSil(int futbolcuID)
        {
            MySqlParameter[] parametreler = {
                new MySqlParameter("p_FutbolcuID", futbolcuID)
            };
            db.ProcedureCalistir_IslemYap("sp_FutbolcuSil", parametreler);
        }
    }
}
