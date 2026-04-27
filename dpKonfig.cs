using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using DXApplication1.ValeoDataSetTableAdapters;

namespace DXApplication1
{
    public class dpKonfig
    {
        public static System.Data.DataSet GetData()
        {
            using (System.Data.IDbConnection Connection = ConnectionString.GetConnection())
            {
                ValeoDataSet ds = new ValeoDataSet();
                KonfigTableAdapter ta = new KonfigTableAdapter();
                ta.Connection = Connection as System.Data.SqlClient.SqlConnection; 
                ta.Fill(ds.Konfig);
                ta.Dispose();
                return ds;
            }
        }

        public static System.Data.DataSet DeleteDataByKey(int ID)
        {
            using (System.Data.IDbConnection Connection = ConnectionString.GetConnection())
            {
                ValeoDataSet ds = new ValeoDataSet();
                KonfigTableAdapter ta = new KonfigTableAdapter();
                ta.Connection = Connection as System.Data.SqlClient.SqlConnection; 
                ta.Delete(ID);
                ta.Dispose();
                return ds;
            }
        }     
    }
}
