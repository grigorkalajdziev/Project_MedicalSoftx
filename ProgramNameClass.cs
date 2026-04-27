using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;

namespace DXApplication1
{
    public class ProgramNameClass
    {
        public static string NameProgram()
        {
            string Name;

            dpKonfig dpKonfig = new dpKonfig();             

            DataSet dsKonfig = dpKonfig.GetData();
            Name = dsKonfig.Tables["Konfig"].Rows[0]["ImeProgram"].ToString();

            return Name;
        }
    }
}
