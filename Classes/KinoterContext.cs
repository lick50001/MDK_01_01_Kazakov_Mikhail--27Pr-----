using Kino.Models;
using Kino.Pages;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Kino.Classes
{
    public class KinoterContext:kinoter
    {
         public KinoterContext(int Id, string Name, int CountZal, int CountPlaces) : base(Id, Name, CountZal, CountPlaces) { }

        public List<KinoterContext> Select()
        {
            List<KinoterContext> AllKinoter = new List<KinoterContext>();

            string SQL = "SELECT * FROM kinoter;";

            MySqlConnection conn = Connection.OpenConnection();
            MySqlDataReader Data = Connection.Query(SQL, conn);

            while (Data.Read())
            {
                AllKinoter.Add(new KinoterContext(
                    Data.GetInt32(0), Data.GetString(1), Data.GetInt32(2), Data.GetInt32(3)));
            } 

            Connection.CloseConnection(conn);

            return new List<KinoterContext>();
        }

        public void Add()
        {
            string SQL = $" INSERT INTO kinoter (name, count_zal, count) VALUES('{this.name}', '{this.count_zal}', '{this.count}');";
            MySqlConnection conn = Connection.OpenConnection();
            Connection.Query(SQL, conn);
            Connection.CloseConnection(conn);
        }

        public void Edit()
        {
            string SQL = $"UPDATE `Kino`.`kinoter` SET `name` = '{name}', `count_zal` = '{count_zal}', `count` = '{count}' WHERE (`id` = '{id}');";
            MySqlConnection conn = Connection.OpenConnection();
            Connection  .Query(SQL, conn);
            Connection.CloseConnection(conn);
        }

        public void Delete()
        {
            string SQL = $"DELETE FROM `Kino`.`kinoter` WHERE (`id` = '{id}');";
            MySqlConnection conn = Connection.OpenConnection(); 
            Connection.Query(SQL, conn);
            Connection.CloseConnection(conn);
        }
    }
}
