using System.Data;
using MySql.Data.MySqlClient;
using HakemOtomasyonu.DAL;

namespace HakemOtomasyonu.BL
{
    public class KartOlayiBL
    {
        VeritabaniBaglantisi db = new VeritabaniBaglantisi();

        public DataTable KartOlaylariniGetir()
        {
            return db.ProcedureCalistir_TabloGetir("sp_KartOlayDetay");
        }

        public void KartOlayiEkle(int macID, int futbolcuID, string kartTuru, int dakika, string aciklama)
        {
            MySqlParameter[] parametreler = {
                new MySqlParameter("p_MacID", macID),
                new MySqlParameter("p_FutbolcuID", futbolcuID),
                new MySqlParameter("p_KartTuru", kartTuru),
                new MySqlParameter("p_Dakika", dakika),
                new MySqlParameter("p_Aciklama", aciklama)
            };
            db.ProcedureCalistir_IslemYap("sp_KartOlayiEkle", parametreler);
        }

        public void KartOlayiGuncelle(int olayID, int macID, int futbolcuID, string kartTuru, int dakika, string aciklama)
        {
            MySqlParameter[] parametreler = {
                new MySqlParameter("p_OlayID", olayID),
                new MySqlParameter("p_MacID", macID),
                new MySqlParameter("p_FutbolcuID", futbolcuID),
                new MySqlParameter("p_KartTuru", kartTuru),
                new MySqlParameter("p_Dakika", dakika),
                new MySqlParameter("p_Aciklama", aciklama)
            };
            db.ProcedureCalistir_IslemYap("sp_KartOlayiGuncelle", parametreler);
        }

        public void KartOlayiSil(int olayID)
        {
            MySqlParameter[] parametreler = {
                new MySqlParameter("p_OlayID", olayID)
            };
            db.ProcedureCalistir_IslemYap("sp_KartOlayiSil", parametreler);
        }
    }
}
