using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nombres_y_apellidos
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string nombre = "Julia";
            string apellido = "Coello Valderrama";

            Console.WriteLine("Nombre: " + nombre);
            Console.WriteLine("Apellido: " + apellido);


            Console.WriteLine("\nPresiona cualquier tecla para salir...");
            Console.ReadKey();
        }
    }
}
