using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Core.Auxiliares
{
    public class CadenaConexionBD
    {
        public static string obtenerCadenaConexion()
        {
            string connectionString = string.Empty;

            //string result = string.Empty;
            //byte[] encryted = System.Text.Encoding.Unicode.GetBytes("wincaja");
            //result = Convert.ToBase64String(encryted);


            string file = @"C:\Sinfonia\config_pv.snf";
            if (System.IO.File.Exists(file))
            {
                string[] lines = System.IO.File.ReadAllLines(file);

                string dataSource = "Data Source=" + lines[0] + ";";
                string initialCatalog = "Initial Catalog=" + lines[1] + ";";
                string persistSecurityInfo = "Persist Security Info=true;";
                string userID = "User ID=" + lines[2] + ";";

                //string result = string.Empty;
                //byte[] decryted = Convert.FromBase64String(lines[3]);
                //result = System.Text.Encoding.Unicode.GetString(decryted, 0, decryted.ToArray().Length);
                //result = System.Text.Encoding.Unicode.GetString(decryted);

                string password = "";

                if (lines[0] == "192.168.1.14")
                {
                    password = "Password=" + lines[3];
                }
                else
                {
                    password = "Password=" + "LeAcGF";
                }

              //  string password = "Password=" + lines[3]; //ESTA ES LA BUENAdebes
                    
                //string password = "Password=" + "LeAcGF";

                connectionString = dataSource + initialCatalog + persistSecurityInfo + userID + password;
               // connectionString = @"Data Source =JCCM\SQLEXPRESS; Initial Catalog = PV_APIZACO; Integrated Security = True";
            }
            return connectionString;
        }
       
    }
}