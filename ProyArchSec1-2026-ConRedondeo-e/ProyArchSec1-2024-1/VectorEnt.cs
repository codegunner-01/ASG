using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyArchSec1_2024_1
{
    class VectorEnt
    {
        const int MAX = 50;
        private int[] v;
        private int n;
        private int inicio;
        public VectorEnt()
        {
            n = 0;
            inicio = 0;
            v = new int[MAX];
        }

        public void cargarRand(int nu, int a, int b)
        {
            n = nu;
            inicio = a;
            Random r = new Random();
            int i;
            for (i = 1; i <= n; i++)
            {
                v[i] = r.Next(a, b);
            }
        }

        public void cargar(int n1, int i)
        {
            v[i] = n1;
            n = i;
        }
        public string descargar()
        {
            string s = "";
            int i;
            for (i = 1; i <= n; i++)
            {
                s = s + v[i] + " | ";
            }
            return s;
        }

        public void inter(int a, int b)
        {
            int aux = v[a];
            v[a] = v[b];
            v[b] = aux;
        }
        public void Ord()
        {
            int p, d;
            for (p = 1; p <= n - 1; p++)
            {
                for (d = p + 1; d <= n; d++)
                {
                    if (v[p] >= v[d])
                        inter(p, d);
                }
            }
        }
        public void GrabarV(string narch1)
        {
            Archivo a1 = new Archivo();
            int i;
            a1.Abrir_Grab(narch1);
            v[0] = inicio;
            a1.Grabar(v[0]);
            for (i = 1; i <= n; i++)
                a1.Grabar(v[i]);
            a1.Cerrar_Grab();
        }
        public void AccesarV(string narch1)
        {
            Archivo a1 = new Archivo();
            int i = 0;
            a1.Abrir_Leer(narch1);
            while (!a1.Verif_Fin())
            {
                i++;
                v[i] = a1.leer();
            }
            n = i;
            a1.Cerrar_Leer();
        }



        public int InicioRang()
        {
            return inicio;
        }
    }
}
