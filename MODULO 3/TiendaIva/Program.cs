using System;
using TiendaIva.Business;


namespace TiendaIva
{
    class Program
    {
        static void Main(string[] args)
        {
            Tienda tienda = new Tienda();
            int opcion;

            do
            {
                Console.Clear();
                Console.WriteLine("=====Tienda El Buen Vivir =======");
                Console.WriteLine("1. Evaluar producto (IVA)");
                Console.WriteLine("2. Salir");
                Console.WriteLine("Seleccione una opcion");

                opcion = int.Parse(Console.ReadLine());

                switch (opcion)
                {
                    case 1:
                    tienda.EvaluarProducto();
                    break;
                    case 2:
                    Console.WriteLine("Saliendo del programa");
                    break;

                    default:
                    Console.WriteLine("Opcion no valida");
                    break;

                }
                Console.WriteLine("\nPresione una tecla para continuar...");
                Console.ReadKey();

            }while (opcion != 2);
                
            }

        }
    }
