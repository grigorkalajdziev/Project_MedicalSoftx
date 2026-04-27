using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data.SqlClient;
using System.Windows.Forms;
using System.Net;
using System.Net.Sockets;

namespace DXApplication1
{   
    public class ConnectionString
    {
        public static SqlConnection GetConnection()
        {
            SqlConnection con = new SqlConnection();           
            try
            {

                con.ConnectionString = "Data Source=GLIC;Initial Catalog=Valeo;Persist Security Info=True;User ID=Glic;Password=glic;";
                

                //Валео
                //con.ConnectionString = "Data Source=DESKTOP-G1E20E9;Initial Catalog=ValeoProd;Persist Security Info=True;User ID=Glic;Password=glic;";  
                
                
                con.Open();
            }
            catch (SqlException ex)
            {
                con.Close();
                MessageBox.Show(ex.ToString());
                System.Environment.Exit(0);                
            }

            return con;
        }

        public static String SetConnection()
        {
            string SqlConnection = String.Empty;

            SqlConnection = "Data Source=GLIC;Initial Catalog=Valeo;Persist Security Info=True;User ID=Glic;Password=glic";

            //Валео
            //SqlConnection = "Data Source=DESKTOP-G1E20E9;Initial Catalog=ValeoProd;Persist Security Info=True;User ID=Glic;Password=glic"; 
           

            return SqlConnection;
        }     
    }
}
