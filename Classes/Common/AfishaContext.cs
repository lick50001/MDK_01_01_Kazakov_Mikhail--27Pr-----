using Kino.Models;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace Kino.Classes.Common
{
    public class AfishaContext:afisha
    {
        public AfishaContext(int Id, int id_kinoter, string name, string time, int price) : base(Id, id_kinoter, name, time, price) { }

        public static List<AfishaContext> Select()
        {
            List<AfishaContext> AllAfishes = new List<AfishaContext>();

            string SQL = "SELECT * FROM Kino.afisha;";

            MySqlConnection conn = Connection.OpenConnection();
            MySqlDataReader Data = Connection.Query(SQL, conn);

            while (Data.Read())
            {
                AllAfishes.Add(new AfishaContext(
                    Data.GetInt32(0), Data.GetInt32(1), Data.GetString(2), Data.GetString(3), Data.GetInt32(4)));
            }

            Connection.CloseConnection(conn);

            return AllAfishes;
        }

        public void Add()
        {
            string SQL = $"INSERT INTO `Kino`.`afisha` (`id_kinoter`, `name`, `time`, `price`) VALUES ('{id_kinoter}', '{name}', '{time}', '{price}');";
            MySqlConnection conn = Connection.OpenConnection();
            Connection.Query(SQL, conn);
            Connection.CloseConnection(conn);
        }

        public void Edit()
        {
            string SQL = $"UPDATE `Kino`.`afisha` SET `name` = '{name}', `time` = '{time}', `price` = '{price}' WHERE `id` = {id};";

            MySqlConnection conn = Connection.OpenConnection();
            Connection.Query(SQL, conn);
            Connection.CloseConnection(conn);
        }

        public void Delete()
        {
            string SQL = $"DELETE FROM `Kino`.`afisha` WHERE `id` = {id};";

            MySqlConnection conn = Connection.OpenConnection();
            Connection.Query(SQL, conn);
            Connection.CloseConnection(conn);
        }
    }
}
