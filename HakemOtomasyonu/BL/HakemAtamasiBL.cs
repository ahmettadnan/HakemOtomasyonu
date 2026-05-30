using System.Data;
using MySql.Data.MySqlClient;
using HakemOtomasyonu.DAL;

namespace HakemOtomasyonu.BL
{
    public class HakemAtamasiBL
    {
        VeritabaniBaglantisi db = new VeritabaniBaglantisi();

        public DataTable AtamalariGetir()
        {
            return db.ProcedureCalistir_TabloGetir("sp_AtamaDetay");
        }

        public void AtamaEkle(int macID, int hakemID, string hakemGorevi)
        {
            MySqlParameter[] parametreler = {
                new MySqlParameter("p_MacID", macID),
                new MySqlParameter("p_HakemID", hakemID),
                new MySqlParameter("p_HakemGorevi", hakemGorevi)
            };
            db.ProcedureCalistir_IslemYap("sp_AtamaEkle", parametreler);
        }

        public void AtamaGuncelle(int atamaID, int macID, int hakemID, string hakemGorevi, int performansPuani)
        {
            MySqlParameter[] parametreler = {
                new MySqlParameter("p_AtamaID", atamaID),
                new MySqlParameter("p_MacID", macID),
                new MySqlParameter("p_HakemID", hakemID),
                new MySqlParameter("p_HakemGorevi", hakemGorevi),
                new MySqlParameter("p_PerformansPuani", performansPuani)
            };
            db.ProcedureCalistir_IslemYap("sp_AtamaGuncelle", parametreler);
        }

        public void AtamaSil(int atamaID)
        {
            MySqlParameter[] parametreler = {
                new MySqlParameter("p_AtamaID", atamaID)
            };
            db.ProcedureCalistir_IslemYap("sp_AtamaSil", parametreler);
        }
    }
}
