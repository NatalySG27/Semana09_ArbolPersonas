using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clases
{
    public class Arbol
    {
        public Nodo raiz_prin = null;
        Random rnd = new Random();
        public void Insertar(ref Nodo raiz, string nombre, int edad)
        {
            int codigo = rnd.Next(1000, 9999);

            if (raiz == null)
            {
                Nodo nuevo = new Nodo();

                nuevo.codBus = codigo;
                nuevo.nomb = nombre;
                nuevo.edad = edad;

                raiz = nuevo;

                Console.WriteLine($"Código generado: {codigo}");
            }
            else
            {
                if (codigo < raiz.codBus)
                {
                    Insertar(ref raiz.izq, nombre, edad);
                }
                else if (codigo > raiz.codBus)
                {
                    Insertar(ref raiz.der, nombre, edad);
                }
            }
        }

        public void Mostrar(Nodo raiz, int nivel)
        {
            if (raiz != null)
            {
                Mostrar(raiz.der, nivel + 1);
                for (int i = 0; i < nivel; i++)
                {
                    Console.Write("   ");
                }
                Console.WriteLine(raiz.codBus);
                Mostrar(raiz.izq, nivel + 1);
            }
        }

        public void Buscar(Nodo raiz, int codigo)
        {
            if (raiz == null)
            {
                Console.WriteLine("Persona no encontrada");
            }
            else
            {
                if (codigo < raiz.codBus)
                {
                    Buscar(raiz.izq, codigo);
                }
                else if (codigo > raiz.codBus)
                {
                    Buscar(raiz.der, codigo);
                }
                else
                {
                    Console.WriteLine("\n===== PERSONA ENCONTRADA =====");
                    Console.WriteLine($"Código : {raiz.codBus}");
                    Console.WriteLine($"Nombre : {raiz.nomb}");
                    Console.WriteLine($"Edad   : {raiz.edad}");
                }
            }
        }
    }
}
