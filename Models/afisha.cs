using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Kino.Models
{
    public class afisha
    {
        public int id {  get; set; }
        public int id_kinoter { get; set; }
        public string name { get; set; }
        public string time { get; set; }
        public int price { get; set; }

        public afisha(int id, int id_kinoter, string name, string time, int price)
        {
            this.id = id;
            this.id_kinoter = id_kinoter;
            this.name = name;
            this.time = time;
            this.price = price;
        }
    }
}
