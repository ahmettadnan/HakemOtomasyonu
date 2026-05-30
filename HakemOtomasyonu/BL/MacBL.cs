using System;
using System.Data;
using MySql.Data.MySqlClient;
using HakemOtomasyonu.DAL;

namespace HakemOtomasyonu.BL
{
    public class MacBL
    {
        VeritabaniBaglantisi db = new VeritabaniBaglantisi();

        public DataTable MaclariGetir()
        {
            return db.ProcedureCalistir_TabloGetir("sp_MacDetay");
        }

        public void MacEkle(int evSahibiTakimID, int deplasmanTakimID, string stadyum, DateTime macTarihi)
        {
            MySqlParameter[] parametreler = {
                new MySqlParameter("p_EvSahibiTakimID", evSahibiTakimID),
                new MySqlParameter("p_DeplasmanTakimID", deplasmanTakimID),
                new MySqlParameter("p_Stadyum", stadyum),
                new MySqlParameter("p_MacTarihi", macTarihi)
            };
            db.ProcedureCalistir_IslemYap("sp_MacEkle", parametreler);
        }

        public void MacGuncelle(int macID, int evSahibiTakimID, int deplasmanTakimID, string stadyum, DateTime macTarihi, string macSkoru)
        {
            MySqlParameter[] parametreler = {
                new MySqlParameter("p_MacID", macID),
                new MySqlParameter("p_EvSahibiTakimID", evSahibiTakimID),
                new MySqlParameter("p_DeplasmanTakimID", deplasmanTakimID),
                new MySqlParameter("p_Stadyum", stadyum),
                new MySqlParameter("p_MacTarihi", macTarihi),
                new MySqlParameter("p_MacSkoru", macSkoru)
            };
            db.ProcedureCalistir_IslemYap("sp_MacGuncelle", parametreler);
        }

        public void MacSil(int macID)
        {
            MySqlParameter[] parametreler = {
                new MySqlParameter("p_MacID", macID)
            };
            db.ProcedureCalistir_IslemYap("sp_MacSil", parametreler);
        }
    }
}
