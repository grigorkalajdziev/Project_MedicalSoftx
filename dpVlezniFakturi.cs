using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data.SqlClient;
using DXApplication1.ValeoDataSetTableAdapters;

namespace DXApplication1
{
    
    public class dpVlezniFakturi
    {
        public static System.Data.DataSet GetData()
        {
            using (System.Data.IDbConnection Connection = ConnectionString.GetConnection())
            {
                ValeoDataSet ds = new ValeoDataSet();
                VlezniFakturiTableAdapter ta = new VlezniFakturiTableAdapter();
                ta.Connection = Connection as System.Data.SqlClient.SqlConnection;
                ta.Fill(ds.VlezniFakturi);
                ta.Dispose();
                return ds;
            }
        }       
      
    }
}
