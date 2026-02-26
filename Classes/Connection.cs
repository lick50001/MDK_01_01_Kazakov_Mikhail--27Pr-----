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
        public readonly string config = "server=localhost;uid=root;pwd=;database=Kino;";
        public MySqlConnection MyConn()
        {
            MySqlConnection conn = new MySqlConnection(config);
            conn.Open();    

            return conn;
        }

        public MySqlDataReader Query(string Cmd, MySqlConnection conn) {
            MySqlCommand cmd = new MySqlCommand(Cmd, conn);
            return cmd.ExecuteReader();
        }

        public void MyClose(MySqlConnection conn)
        {
            conn.Close();
            MySqlConnection.ClearPool(conn);
        }
    }
}
