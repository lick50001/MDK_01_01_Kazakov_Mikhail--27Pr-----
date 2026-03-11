using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Kino.Classes
{
    public class Connection
    {
        public static readonly string config = "server=localhost;uid=root;pwd=;database=Kino;";
        public static MySqlConnection OpenConnection()
        {
            MySqlConnection conn = new MySqlConnection(config);
            conn.Open();    

            return conn;
        }

        public static MySqlDataReader Query(string Cmd, MySqlConnection conn) {
            MySqlCommand cmd = new MySqlCommand(Cmd, conn);
            return cmd.ExecuteReader();
        }

        public static void CloseConnection(MySqlConnection conn)
        {
            conn.Close();
            MySqlConnection.ClearPool(conn);
        }
    }
}
