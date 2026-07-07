using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyArchSec1_2024_1
{
    class entero
    {
        private int n;

        public entero()
        {
            n = 0;
        }
        public void cargar(int d)
        {
            n = d;
        }
        public int descargar()
        {
            return n;
        }

        public bool verifMayor(double n1)
        {
            return n > n1;
        }

        public bool verifMenor(double n1)
        {
            return n < n1;
        }
    }
}
