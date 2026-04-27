using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data.SqlClient;
using DXApplication1.ValeoDataSetTableAdapters;

namespace DXApplication1
{
    
    public class dpTrosoci
    {
        public static System.Data.DataSet GetData()
        {
            using (System.Data.IDbConnection Connection = ConnectionString.GetConnection())
            {
                ValeoDataSet ds = new ValeoDataSet();
                TrosociTableAdapter ta = new TrosociTableAdapter();
                ta.Connection = Connection as System.Data.SqlClient.SqlConnection;
                ta.Fill(ds.Trosoci);
                ta.Dispose();
                return ds;
            }
        }       
      
    }
}
