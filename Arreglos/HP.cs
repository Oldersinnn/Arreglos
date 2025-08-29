using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Arreglos
{
    class HP
    {
        Personajes p = new Personajes();
        Personajes[] arreglopersonajes;
        public void Agregar()
        {
            
            Console.WriteLine("Numero de personajes a agregar");
            int n = Convert.ToInt32(Console.ReadLine());
            arreglopersonajes = new Personajes[n];
            for (int i = 0; i < n; i++)
            {
                Console.WriteLine("Nombre");
                p.Nombre = Console.ReadLine();
                Console.WriteLine("Casa");
                p.Casa = Console.ReadLine();
                Console.WriteLine("Varita");
                p.Varita = Console.ReadLine();
                Console.WriteLine("Altura");
                p.Altura = Convert.ToDouble(Console.ReadLine());

                arreglopersonajes[i] = new Personajes(p.Nombre, p.Casa, p.Varita, p.Altura);
            }
        }
        public void Mostrar()
        {
            foreach (var pj in arreglopersonajes)
            {
                Console.WriteLine("-------------------------------------");
                Console.WriteLine("Nombre: " + pj.Nombre);
                Console.WriteLine("Casa: " + pj.Casa);
                Console.WriteLine("Varita: " + pj.Varita);
                Console.WriteLine("Altura: " + pj.Altura);
                Console.WriteLine("-------------------------------------");
            }
        }
    }
}
