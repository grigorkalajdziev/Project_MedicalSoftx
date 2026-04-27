using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data.SqlClient;
using System.Data;
using System.Collections;
using DXApplication1.ValeoDataSetTableAdapters;

namespace DXApplication1
{
    public class dpPacienti
    {
        public static System.Data.DataSet GetData()
        {
            using (System.Data.IDbConnection Connection = ConnectionString.GetConnection())
            {
                ValeoDataSet ds = new ValeoDataSet();                
                PacientiTableAdapter ta = new PacientiTableAdapter();
                ta.Connection = Connection as System.Data.SqlClient.SqlConnection;
                ta.Fill(ds.Pacienti);
                ta.Dispose();

                ds.EnforceConstraints = false;
                
                PacientiDetaliTableAdapter taPD = new PacientiDetaliTableAdapter();
                taPD.Connection = Connection as System.Data.SqlClient.SqlConnection;
                taPD.Fill(ds.PacientiDetali);
                taPD.Dispose();

                return ds;
            }
        }      

        public static System.Data.DataSet FillDataByImePrezime(string Ime, string Prezime)
        {
            using (System.Data.IDbConnection Connection = ConnectionString.GetConnection())
            {
                ValeoDataSet ds = new ValeoDataSet();
                PacientiTableAdapter ta = new PacientiTableAdapter();
                ta.Connection = Connection as System.Data.SqlClient.SqlConnection;
                ds.EnforceConstraints = false;
                ta.FillByImePrezimePacient(ds.Pacienti, Ime, Prezime);
                ta.Dispose();

                return ds;
            }
        }

        public static string GetDataByImePrezime(string Ime, string Prezime)
        {
            using (System.Data.IDbConnection Connection = ConnectionString.GetConnection())
            {
                object i;
                ValeoDataSet ds = new ValeoDataSet();
                PacientiTableAdapter ta = new PacientiTableAdapter();
                ta.Connection = Connection as System.Data.SqlClient.SqlConnection; 
                i = ta.ImePrezimeSifra(Ime, Prezime);
                ta.Dispose();

                return Convert.ToString(i);
            }
        }

        public static string GetDataByKeyMaxSifra()
        {
            using (System.Data.IDbConnection Connection = ConnectionString.GetConnection())
            {
                object i;
                ValeoDataSet ds = new ValeoDataSet();
                PacientiTableAdapter ta = new PacientiTableAdapter();
                ta.Connection = Connection as System.Data.SqlClient.SqlConnection; 
                i = ta.MaxSifra();
                ta.Dispose();

                return Convert.ToString(i);
            }
        }

        public static System.Data.DataSet DeleteDataByKey(string SifraPacient, decimal Cena, DateTime Datum)
        {
            using (System.Data.IDbConnection Connection = ConnectionString.GetConnection())
            {
                ValeoDataSet ds = new ValeoDataSet();
                PacientiDetaliTableAdapter ta = new PacientiDetaliTableAdapter();
                ta.Connection = Connection as System.Data.SqlClient.SqlConnection; 
                ta.Delete(SifraPacient, Cena, Datum);
                ta.Dispose();
                return ds;
            }
        }

        public static void UpdateCena(string SifraPacient)
        {
            using (System.Data.IDbConnection Connection = ConnectionString.GetConnection())
            {
                ValeoDataSet ds = new ValeoDataSet();
                PacientiTableAdapter ta = new PacientiTableAdapter();
                ta.Connection = Connection as System.Data.SqlClient.SqlConnection; 
                ta.UpdateCena(SifraPacient);
                ta.Dispose();
            }
        }
    }
}
