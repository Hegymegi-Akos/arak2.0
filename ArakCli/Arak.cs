using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ArakCli
{
    public class Arak
    {
        public int Kod { get;private set; }
        public string Megnevezes { get; private set; }
        public int Januar { get; private set; }

        public int December { get; private set; }

        public Arak(string sor)
        {
            string[] temp = sor.Split('\t');
            Kod = int.Parse(temp[0]);
            Megnevezes = temp[1].Split(',')[0];
            Januar = int.Parse(temp[2]);
            December = int.Parse(temp[3]);






        }
        public int Valtozas()
        {
            return (December - Januar);
        }

    }
}
