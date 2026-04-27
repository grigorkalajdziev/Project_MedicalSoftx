using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data.SqlClient;
using DXApplication1.ValeoDataSetTableAdapters;

namespace DXApplication1
{
    
    public class dpIzlezniFakturi
    {
        public static System.Data.DataSet GetData()
        {
            using (System.Data.IDbConnection Connection = ConnectionString.GetConnection())
            {
                ValeoDataSet ds = new ValeoDataSet();
                IzlezniFakturiTableAdapter ta = new IzlezniFakturiTableAdapter();
                ta.Connection = Connection as System.Data.SqlClient.SqlConnection;
                ta.Fill(ds.IzlezniFakturi);
                ta.Dispose();
                return ds;
            }
        }       
      
    }
}
