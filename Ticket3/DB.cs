using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using MySql.Data.MySqlClient;
using System.Threading.Tasks;
using System.Security.Cryptography.X509Certificates;

namespace day6
{
    internal class DB
    {
        MySqlConnection conn = new MySqlConnection("server=cfif31.ru; port=3306; username=ISPr25-21_MerkulovAR; password=ISPr25-21_MerkulovAR; database=ISPr25-21_MerkulovAR_Tiicket3");
        public void OpenConnection()
        {
            if (conn.State == System.Data.ConnectionState.Closed) conn.Open();
        }
        public void CloseConnection()
        {
            if (conn.State == System.Data.ConnectionState.Open) conn.Close();
        }
        public MySqlConnection GetConnection()
        {
            return conn;
        }
    }
}
