using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TRABAJO_T3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string conti;
            Libreria l = new Libreria();

            do
            {
                Console.WriteLine("*Bienvenidos al sistema de registro de libros\n*");
                Console.WriteLine("*************** Menú de opciones ***************");
                Console.WriteLine("* 1. Registrar libro                           *");
                Console.WriteLine("* 2. Mostrar   libro                           *");
                Console.WriteLine("* 3. Modificar libro                           *");
                Console.WriteLine("* 4. Eliminar  libro                           *");
                Console.WriteLine("* 5. Salir                                     *");
                Console.WriteLine("\n**********************************************");

                int opc;


                while (true)
                {
                    Console.Write("Ingrese una opción: ");
                    if (int.TryParse(Console.ReadLine(), out opc) && (opc >= 1 && opc <= 5))
                        break;
                    else
                        Console.WriteLine("Ingrese una opción válida\n");
                }


                switch (opc)
                {
                    case 1:
                        l.Registrar();
                        break;
                    case 2:
                        l.Mostrar();
                        break;
                    case 3:
                        l.Modificar();
                        break;
                    case 4:
                        l.Eliminar();
                        break;
                    case 5:
                        Console.WriteLine("\n Saliendo del sistema...");
                        break;
                }

                if (opc != 5)
                {
                    while (true)
                    {
                        Console.Write("\n¿Desea continuar? (s/n): ");
                        conti = Console.ReadLine();
                        if (conti == "s" || conti == "n")
                            break;
                        else
                            Console.WriteLine("Ingrese solo 's' o 'n'.");
                    }
                }
                else
                {
                    conti = "n";
                }

            } while (conti == "s");



        }
    }
}
