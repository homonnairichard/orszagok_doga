using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Orszagok
{
    public class Orszag
    {
        public string nev { get; set; }
        public int nepesseg { get; set; }
        public string kontinens { get; set; }
        public Orszag(string nev, int nepesseg, string kontinens)
        {
            this.nev = nev;
            this.nepesseg = nepesseg;
            this.kontinens = kontinens;
        }
    }
}
