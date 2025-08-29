using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Arreglos
{
    class Program
    {
        static void Main(string[] args)
        {
            HP h = new HP();
            while (true)
            {
                switch (Menu()) {
                    case 1:
                        h.Agregar();
                        break;
                    case 2:
                        h.Mostrar();
                        break;
                    default:
                        Console.WriteLine("Opcion no valida");
                        break;
                }
            }
        }
        static int Menu()
        {
            Console.WriteLine("1.- Agregar");
            Console.WriteLine("2.- Mostrar");
            int opc = Convert.ToInt32(Console.ReadLine());
            return opc;
        }
    }
}
