using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data.SqlClient;
using DXApplication1.ValeoDataSetTableAdapters;

namespace DXApplication1
{
    
    public class dpKomitenti
    {
        public static System.Data.DataSet GetData()
        {
            using (System.Data.IDbConnection Connection = ConnectionString.GetConnection())
            {
                ValeoDataSet ds = new ValeoDataSet();
                KomitentiTableAdapter ta = new KomitentiTableAdapter();
                ta.Connection = Connection as System.Data.SqlClient.SqlConnection;
                ta.Fill(ds.Komitenti);
                ta.Dispose();
                return ds;
            }
        }       
      
    }
}
