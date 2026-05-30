using System;
using System.Data;
using MySql.Data.MySqlClient;
using HakemOtomasyonu.DAL; // DAL katmanındaki bağlantıyı kullanmak için içeri alıyoruz

namespace HakemOtomasyonu.BL
{
    public class HakemBL
    {
        // DAL katmanındaki kurala uygun sınıfımızı burada çağırıyoruz
        VeritabaniBaglantisi db = new VeritabaniBaglantisi();

        // 1. HAKEMLERİ LİSTELEME
        public DataTable HakemleriGetir()
        {
            // İçinde gram SQL yok! Sadece Workbench'te oluşturduğumuz Procedure adını veriyoruz
            return db.ProcedureCalistir_TabloGetir("sp_HakemListele");
        }

        // 2. HAKEM EKLEME
        public void HakemEkle(string ad, string soyad, string klasman, string telefon, decimal tabanUcret)
        {
            MySqlParameter[] parametreler = {
                new MySqlParameter("p_Ad", ad),
                new MySqlParameter("p_Soyad", soyad),
                new MySqlParameter("p_Klasman", klasman),
                new MySqlParameter("p_Telefon", telefon),
                new MySqlParameter("p_TabanUcret", tabanUcret)
            };
            db.ProcedureCalistir_IslemYap("sp_HakemEkle", parametreler);
        }

        // 3. HAKEM GÜNCELLEME
        public void HakemGuncelle(int hakemID, string ad, string soyad, string klasman, string telefon, decimal tabanUcret, string lisansDurumu)
        {
            MySqlParameter[] parametreler = {
                new MySqlParameter("p_HakemID", hakemID),
                new MySqlParameter("p_Ad", ad),
                new MySqlParameter("p_Soyad", soyad),
                new MySqlParameter("p_Klasman", klasman),
                new MySqlParameter("p_Telefon", telefon),
                new MySqlParameter("p_TabanUcret", tabanUcret),
                new MySqlParameter("p_LisansDurumu", lisansDurumu)
            };
            db.ProcedureCalistir_IslemYap("sp_HakemGuncelle", parametreler);
        }

        // 4. HAKEM SİLME
        public void HakemSil(int hakemID)
        {
            MySqlParameter[] parametreler = {
                new MySqlParameter("p_HakemID", hakemID)
            };
            db.ProcedureCalistir_IslemYap("sp_HakemSil", parametreler);
        }
    }
}