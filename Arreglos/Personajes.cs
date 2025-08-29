using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Arreglos
{
    class Personajes
    {
        public Personajes()
        {
        }

        public Personajes(string nombre, string casa, string varita, double altura)
        {
            Nombre = nombre;
            Casa = casa;
            Varita = varita;
            Altura = altura;
        }

        public string Nombre { get; set; }
        public string Casa { get; set; }
        public string Varita { get; set; }
        public double Altura { get; set; }

    }
}
