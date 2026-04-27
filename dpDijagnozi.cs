using DXApplication1.ValeoDataSetTableAdapters;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace DXApplication1
{
    public class dpDijagnozi
    {
        public static System.Data.DataSet GetData()
        {
            using (System.Data.IDbConnection Connection = ConnectionString.GetConnection())
            {
                ValeoDataSet ds = new ValeoDataSet();
                DijagnoziTableAdapter ta = new DijagnoziTableAdapter();
                ta.Connection = Connection as System.Data.SqlClient.SqlConnection;            
                ta.Fill(ds.Dijagnozi);
                ta.Dispose();
                return ds;
            }
        }
        public static System.Data.DataSet GetData(string Value)
        {
            using (System.Data.IDbConnection Connection = ConnectionString.GetConnection())
            {
                ValeoDataSet ds = new ValeoDataSet();
                DijagnoziTableAdapter ta = new DijagnoziTableAdapter();
                ta.Connection = Connection as System.Data.SqlClient.SqlConnection;
                ta.FillByValue(ds.Dijagnozi, Value);
                ta.Dispose();
                return ds;
            }
        }


        public static System.Data.DataSet DeleteDataByKey(int ID)
        {
            using (System.Data.IDbConnection Connection = ConnectionString.GetConnection())
            {
                ValeoDataSet ds = new ValeoDataSet();
                DijagnoziTableAdapter ta = new DijagnoziTableAdapter();
                ta.Connection = Connection as System.Data.SqlClient.SqlConnection; 
                ta.Delete(ID);
                ta.Dispose();
                return ds;
            }
        }

        public static System.Data.DataSet InsertData(string ID, string Dijagnoza)
        {
            using (System.Data.IDbConnection Connection = ConnectionString.GetConnection())
            {
                ValeoDataSet ds = new ValeoDataSet();
                DijagnoziTableAdapter ta = new DijagnoziTableAdapter();
                ta.Connection = Connection as System.Data.SqlClient.SqlConnection; 
                ta.Insert(ID, Dijagnoza);
                ta.Dispose();
                return ds;
            }
        }
    }
}
