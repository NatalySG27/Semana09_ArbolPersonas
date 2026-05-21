using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Clases;

namespace Ejecucion
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Arbol abb = new Arbol();
            int op = 0;
            do
            {
                Console.Clear();
                Console.WriteLine("=========MENU=========");
                Console.WriteLine("1. Insertar persona");
                Console.WriteLine("2. Mostrar árbol familiar");
                Console.WriteLine("3. Buscar por código");
                Console.WriteLine("0. Salir");
                Console.Write("Ingrese una opción: ");
                try
                {
                    op = int.Parse(Console.ReadLine());

                    switch (op)
                    {
                        case 0:
                            Console.WriteLine("Hasta pronto...");
                            break;
                        case 1:
                            Console.Write("Ingrese su nombre: ");
                            string nomb = Console.ReadLine();
                            Console.Write("Ingrese su edad: ");
                            int edad = int.Parse(Console.ReadLine());
                            abb.Insertar(ref abb.raiz_prin, nomb, edad);
                            Console.WriteLine();
                            Console.Write("Persona registrada correctamente");
                            break;
                        case 2:
                            abb.Mostrar(abb.raiz_prin, 0);
                            break;
                        case 3:
                            Console.Write("Ingrese código a buscar: ");
                            int codBus = int.Parse(Console.ReadLine());
                            abb.Buscar(abb.raiz_prin, codBus);
                            break;
                        default:
                            Console.WriteLine("Opcion no válida");
                            break;
                    }
                    Console.ReadKey();
                }
                catch (Exception e)
                {
                    Console.WriteLine("Error" + e);
                    op = 1;
                }

            }
            while (op != 0);
        }
    }
}
