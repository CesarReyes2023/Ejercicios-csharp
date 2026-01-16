using System;

namespace Anuncios
{
    class Program
    {
        static void Main(string[] args)
        {
            int opcion = 0;

            do
            {
                Console.Clear();
                Console.WriteLine("===== MENU DE ANUNCIOS =====");
                Console.WriteLine("1. Anunciar venta de una casa");
                Console.WriteLine("2. Anunciar natalicio de un bebé");
                Console.WriteLine("3. Anunciar adopción de cachorritos");
                Console.WriteLine("4. Salir");
                Console.WriteLine("\nSeleccione una opción:");

                if (!int.TryParse(Console.ReadLine(), out opcion))
                {
                    Console.WriteLine("Debe ingresar un número válido.");
                    Console.WriteLine("Presione una tecla para continuar...");
                    Console.ReadKey();
                    continue;
                }

                string mensaje = "";

                switch (opcion)
                {
                    case 1:
                        Console.WriteLine("Ingrese la ubicación de la casa:");
                        string ubicacion = Console.ReadLine();
                        mensaje = AnunciarVentaCasa(ubicacion);
                        break;

                    case 2:
                        Console.WriteLine("Ingrese el nombre del bebé:");
                        string nombre = Console.ReadLine();
                        Console.WriteLine("Ingrese la fecha de nacimiento:");
                        string fechaNacimiento = Console.ReadLine();
                        mensaje = AnunciarNatalicio(nombre, fechaNacimiento);
                        break;

                    case 3:
                        Console.WriteLine("Ingrese el nombre del cachorro macho:");
                        string macho = Console.ReadLine();
                        Console.WriteLine("Ingrese el nombre del cachorro hembra:");
                        string hembra = Console.ReadLine();

                        Console.WriteLine("Ingrese el color del cachorro macho:");
                        string colorm = Console.ReadLine();
                        Console.WriteLine("Ingrese el color del cachorro hembra:");
                        string colorh = Console.ReadLine();

                        Console.WriteLine("Ingrese la edad del cachorro macho:");
                        string edadm = Console.ReadLine();
                        Console.WriteLine("Ingrese la edad del cachorro hembra:");
                        string edadh = Console.ReadLine();

                        mensaje = AnunciarAdopcion(macho, hembra, colorm, colorh, edadm, edadh);
                        break;

                    case 4:
                        Console.WriteLine("\nSaliendo del programa...");
                        break;

                    default:
                        Console.WriteLine("Opción no válida.");
                        break;
                }

                if (opcion >= 1 && opcion <= 3)
                {
                    Console.WriteLine("\n===== ANUNCIO =====");
                    Console.WriteLine(mensaje);
                }

                if (opcion != 4)
                {
                    Console.WriteLine("\nPresione una tecla para volver al menú...");
                    Console.ReadKey();
                }

            } while (opcion != 4);
        }

        static string AnunciarVentaCasa(string ubicacion)
        {
            return $"Se vende linda casa ubicada en {ubicacion}. " +
                   $"¡No pierdas esta gran oportunidad de tener un nuevo hogar!";
        }

        static string AnunciarNatalicio(string nombre, string fechaNacimiento)
        {
            return $"Con alegría confirmamos el nacimiento de {nombre}. " +
                   $"Nació el {fechaNacimiento}. ¡Bienvenido al mundo!";
        }

        static string AnunciarAdopcion(string macho, string hembra, string colorm, string colorh, string edadm, string edadh)
        {
            return $"Se anuncian dos adorables cachorritos en adopción. " +
                   $"El macho se llama {macho}, es de color {colorm} y tiene {edadm} de edad. " +
                   $"La hembra se llama {hembra}, es de color {colorh} y tiene {edadh} de edad. " +
                   $"Ambos buscan un hogar lleno de amor.";
        }
    }
}
