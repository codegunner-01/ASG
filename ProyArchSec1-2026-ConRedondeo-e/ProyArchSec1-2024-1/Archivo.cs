using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace ProyArchSec1_2024_1
{
    class Archivo
    {
        string narch;
        FileStream stream;
        BinaryWriter writer1;
        BinaryReader reader1;

        public Archivo()
        {
            narch = "";
        }
        public void Abrir_Grab(string narch1)
        {
            narch = narch1;
            stream = new FileStream(narch, FileMode.CreateNew, FileAccess.Write);
            writer1 = new BinaryWriter(stream);
        }
        public void Grabar(int n)
        {
            writer1.Write(n);
        }


        public void Cerrar_Grab()
        {
            writer1.Close();
            stream.Close();
        }
        public void Abrir_Leer(string narch1)
        {
            narch = narch1;
            stream = new FileStream(narch, FileMode.Open, FileAccess.Read);
            reader1 = new BinaryReader(stream);
        }
        public int leer()
        {
            return reader1.ReadInt32();
        }

        public void Cerrar_Leer()
        {
            reader1.Close();
            stream.Close();
        }
        public bool Verif_Fin()
        {
            return stream.Position == stream.Length;
        }

        public string Descargar(string narch1)
        {
            string s = "";
            Abrir_Leer(narch1);
            leer();
            while (!Verif_Fin())
            {
                s = s + leer() + " | ";
            }
            Cerrar_Leer();
            return s;
        }



        // EJERCICIO 1 
        public double Ejer1(string narch1)
        {
            entero nu = new entero();
            double suma = 0;
            int i = 0;
            Abrir_Leer(narch1);
            leer();
            while (!Verif_Fin())
            {
                nu.cargar(leer());
                suma = suma + nu.descargar();
                i++;
            }
            Cerrar_Leer();
            return Math.Round(suma / i);
        }



        // EJERCICIO 2 
        public double Ejer2(string narch1)
        {
            entero nu = new entero();
            int i = 0;
            double desviEstandar = 0;
            double termino;
            double media = Ejer1(narch1);
            Abrir_Leer(narch1);
            leer();
            while (!Verif_Fin())
            {
                nu.cargar(leer());
                termino = Math.Pow((Math.Abs(nu.descargar() - media)), 2);
                desviEstandar = desviEstandar + termino;
                i++;
            }
            Cerrar_Leer();
            return Math.Round(Math.Sqrt(desviEstandar / (i - 1)));
        }

        // EJERCICIO 3  
        public void Ejer3(string narch1, string narch2, Archivo a2)
        {
            entero na = new entero();
            double notam = Ejer1(narch1) + Ejer2(narch1);
            Abrir_Leer(narch1);
            a2.Abrir_Grab(narch2);
            leer();
            a2.Grabar(0);
            while (!Verif_Fin())
            {
                na.cargar(leer());
                if (na.verifMayor(notam))
                    a2.Grabar(na.descargar());
            }
            Cerrar_Leer();
            a2.Cerrar_Grab();
        }


       

        // EJERCICIO 4


        public void Ejer4(string narch1, VectorEnt V, VectorEnt V1, VectorEnt V2, int r)
        {
            entero na = new entero();
            int cont = 0;
            int rango = 0;
            Abrir_Leer(narch1);
            na.cargar(leer());
            int a = na.descargar();
            int limite = a + r;
            while (!Verif_Fin())
            {
                na.cargar(leer());
                if (na.verifMenor(limite))
                {
                    cont++;
                }
                else
                {
                    rango++;
                    V.cargar(a, rango);
                    V1.cargar(limite - 1, rango);
                    V2.cargar(cont, rango);
                    cont = 1;
                    a = limite;
                    limite = limite + r;
                }
            }
            rango++;
            V.cargar(a, rango);
            V1.cargar(limite - 1, rango);
            V2.cargar(cont, rango);
            Cerrar_Leer();
        }


        // EJERCICIO 5 
       
        public int NumRegistros()
        {
            return (int)(stream.Length / sizeof(int)) - 1;
        }

        public int LeerPos(int pos)
        {
            long offset = pos * sizeof(int);
            stream.Seek(offset, SeekOrigin.Begin);
            return reader1.ReadInt32();
        }

        public int Ejer5(string narch1, int dato)
        {
            Abrir_Leer(narch1);
            int inicio = 1;
            int fin = NumRegistros();
            int pos = 0;
            bool ban = false;
            while (!ban && inicio <= fin)
            {
                int medio = (inicio + fin) / 2;
                int valor = LeerPos(medio);
                if (valor == dato)
                {
                    pos = medio;
                    ban = true;
                }
                else if (dato < valor)
                    fin = medio - 1;
                else
                    inicio = medio + 1;
            }
            Cerrar_Leer();
            return pos;
        }

        // EJERCICIO 6 
        public int Ejer6(string narch1)
        {
            entero na = new entero();
            entero ant = new entero();
            int ne = 0;
            Abrir_Leer(narch1);
            leer();
            na.cargar(leer());
            ant.cargar(na.descargar());
            ne = 1;
            while (!Verif_Fin())
            {
                na.cargar(leer());
                if (na.descargar() != ant.descargar())
                {
                    ne++;
                    ant.cargar(na.descargar());
                }
            }
            Cerrar_Leer();
            return ne;
        }
    }
}
