using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TRABAJO_T3
{
    internal class Libreria
    {
        string[] nombres = new string[0];
        decimal[] precios = new decimal[0];
        int POS = 0;

        
        public void Registrar()
        {
            string nombre;
            decimal precio;

            Console.WriteLine("\nIngrese el nombre del libro: ");
            nombre = Console.ReadLine();

            
            while (nombre == "")
            {
                Console.WriteLine("El nombre no puede estar vacío. Ingrese nuevamente: ");
                nombre = Console.ReadLine();
            }

            
            Console.WriteLine("Ingrese el precio del libro (0 - 1000): ");
            while (!decimal.TryParse(Console.ReadLine(), out precio) || precio < 0 || precio > 1000)
            {
                Console.WriteLine("Precio inválido. Ingrese un valor entre 0 - 1000: ");
            }

           
            bool existe = false;
            for (int i = 0;i < nombres.Length; i++)
            {
                if (nombres[i] == nombre)
                {
                    existe = true;
                    break;
                }
            }

            if (existe)
            {
                Console.WriteLine("\nEse libro ya fue registrado: ");
                return;
            }

           
            Array.Resize(ref nombres, nombres.Length + 1);
            Array.Resize(ref precios, precios.Length + 1);

            nombres[POS] = nombre;
            precios[POS] = precio;
            POS++;

            Console.WriteLine("\nLibro registrado correctamente.");
        }

      
        public void Mostrar()
        {
            if (nombres.Length == 0)
            {
                Console.WriteLine("\nNo hay libros registrados.");
                return;
            }

            Console.WriteLine("\nPOS\tNOMBRE\t\tPRECIO");
            for (int i = 0;i < nombres.Length; i++)
            {
                Console.WriteLine(i + "\t" + nombres[i] + "\t\tS/. " + precios[i]);
            }
        }

        public void Modificar()
        {
            if (nombres.Length == 0)
            {
                Console.WriteLine("\nNo hay libros para modificar.");
                return;
            }

            Console.WriteLine("\nIngrese el nombre del libro que desea modificar: ");
            string buscar = Console.ReadLine();

            int indice = -1;
            for (int i = 0; i < nombres.Length; i++)
            {
                if (nombres[i] == buscar)
                {
                    indice = i;
                    break;
                }
            }

            if (indice == -1)
            {
                Console.WriteLine("\nNo se encontró ese libro.");
                return;
            }

            Console.WriteLine("\nIngrese el nuevo nombre del libro: ");
            string nuevoNombre = Console.ReadLine();

            while (nuevoNombre == "")
            {
                Console.WriteLine("El nombre no puede estar vacío. Ingrese nuevamente: ");
                nuevoNombre = Console.ReadLine();
            }

            Console.WriteLine("Ingrese el nuevo precio (0 - 1000): ");
            decimal nuevoPrecio;
            while (!decimal.TryParse(Console.ReadLine(), out nuevoPrecio) || nuevoPrecio < 0 || nuevoPrecio > 1000)
            {
                Console.WriteLine("Precio inválido. Ingrese un valor entre 0 - 1000: ");
            }

            nombres[indice] = nuevoNombre;
            precios[indice] = nuevoPrecio;

            Console.WriteLine("\nLibro modificado correctamente.");
        }

        
        public void Eliminar()
        {
            if (nombres.Length == 0)
            {
                Console.WriteLine("\nNo hay libros registrados para eliminar.");
                return;
            }

            Console.WriteLine("\nIngrese el nombre del libro que desea eliminar: ");
            string eliminar = Console.ReadLine();

            int indice = -1;
            for (int i = 0; i < nombres.Length; i++)
            {
                if (nombres[i] == eliminar)
                {
                    indice = i;
                    break;
                }
            }

            if (indice == -1)
            {
                Console.WriteLine("\nNo se encontró el libro indicado.");
                return;
            }

            for (int i = indice; i < nombres.Length - 1; i++)
            {
                nombres[i] = nombres[i + 1];
                precios[i] = precios[i + 1];
            }

            Array.Resize(ref nombres, nombres.Length - 1);
            Array.Resize(ref precios, precios.Length - 1);
            POS--;

            Console.WriteLine("\nEl libro se ha eliminado de manera correcta.");
        }

    }   

           
}
