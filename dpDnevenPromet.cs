using DXApplication1.ValeoDataSetTableAdapters;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DXApplication1
{
    public class dpDnevenPromet
    {
        public static System.Data.DataSet GetData()
        {
            using (System.Data.IDbConnection Connection = ConnectionString.GetConnection())
            {
                ValeoDataSet ds = new ValeoDataSet();
                DnevenIzvestajTableAdapter ta = new DnevenIzvestajTableAdapter();
                ta.Connection = Connection as System.Data.SqlClient.SqlConnection; 
                ta.Fill(ds.DnevenIzvestaj);
                ta.Dispose();

                return ds;
            }
        }

        public static System.Data.DataSet DeleteDataByKey(int ID)
        {
            using (System.Data.IDbConnection Connection = ConnectionString.GetConnection())
            {
                ValeoDataSet ds = new ValeoDataSet();
                DnevenIzvestajTableAdapter ta = new DnevenIzvestajTableAdapter();
                ta.Connection = Connection as System.Data.SqlClient.SqlConnection; 
                ta.Delete(ID);
                ta.Dispose();
                return ds;
            }
        }

        public static System.Data.DataSet InsertData(string Ime, string Prezime, string IDbr, DateTime DatumRaganje, string UlicaBr, string Telephone, string Dijagnoza, string Naod, string Zabeleska, DateTime Datum, decimal Cena, bool Zatvoreno, string SifraPacient, string Email, string TipTerapija, string Vraboten, string NacinPlakanje)
        {
            using (System.Data.IDbConnection Connection = ConnectionString.GetConnection())
            {
                ValeoDataSet ds = new ValeoDataSet();
                DnevenIzvestajTableAdapter ta = new DnevenIzvestajTableAdapter();
                ta.Connection = Connection as System.Data.SqlClient.SqlConnection;
                ta.Insert(Ime, Prezime, IDbr, DatumRaganje, UlicaBr, Telephone, Dijagnoza, Naod, Zabeleska, Cena, Datum, Zatvoreno, SifraPacient, Email, TipTerapija, Vraboten, NacinPlakanje);
                ta.Dispose();
                return ds;
            }
        }        
    }
}
