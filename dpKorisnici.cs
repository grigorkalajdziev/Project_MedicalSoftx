using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data.SqlClient;
using DXApplication1.ValeoDataSetTableAdapters;

namespace DXApplication1
{
    
    public class dpKorisnici
    {
        public static System.Data.DataSet GetData()
        {
            using (System.Data.IDbConnection Connection = ConnectionString.GetConnection())
            {
                ValeoDataSet ds = new ValeoDataSet();
                KorisniciTableAdapter ta = new KorisniciTableAdapter();
                ta.Connection = Connection as System.Data.SqlClient.SqlConnection;
                ta.Fill(ds.Korisnici);
                ta.Dispose();
                return ds;
            }
        }

        public static System.Data.DataSet DeleteDataByKey(int ID)
        {
            using (System.Data.IDbConnection Connection = ConnectionString.GetConnection())
            {
                ValeoDataSet ds = new ValeoDataSet();
                KorisniciTableAdapter ta = new KorisniciTableAdapter();
                ta.Connection = Connection as System.Data.SqlClient.SqlConnection;
                ta.Delete(ID);
                ta.Dispose();
                return ds;
            }
        }

        public static System.Data.DataSet GetDataByKey(int ID)
        {
            using (System.Data.IDbConnection Connection = ConnectionString.GetConnection())
            {
                ValeoDataSet ds = new ValeoDataSet();
                KorisniciTableAdapter ta = new KorisniciTableAdapter();
                ta.Connection = Connection as System.Data.SqlClient.SqlConnection;
                ta.FillByKey(ds.Korisnici, ID);
                ta.Dispose();
                return ds;
            }
        }
      
    }
}
