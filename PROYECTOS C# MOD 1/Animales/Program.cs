using System;

class Animales
{
    static void Main(string[] args)
    {
        Console.WriteLine("Ingrese su nombre");
        Console.WriteLine("=== CATEGORÍAS DE ANIMALES ===");
        Console.WriteLine("1. Aeroterrestres");
        Console.WriteLine("2. Acuáticos");
        Console.WriteLine("3. Terrestres");
        Console.Write("Seleccione una opción (1, 2 o 3): ");
        int opcion = Convert.ToInt32(Console.ReadLine());

        Console.Write("¿Desea animales pequeños o grandes?: ");
        string tamaño = Console.ReadLine().ToLower();

        tamaño = tamaño.Replace("r", "n").Replace("é", "e").Replace("á", "a");

        Console.Clear();

        if (opcion == 1 && (tamaño == "pequenos" || tamaño == "pequeños"))
        {
            Console.WriteLine("=== AEROTERRESTRES PEQUEÑOS ===");
            Console.WriteLine("Colibrí - Alimentación: Néctar - Origen: América");
            Console.WriteLine("Gorrión - Alimentación: Granos - Origen: Europa");
            Console.WriteLine("Canario - Alimentación: Semillas - Origen: Islas Canarias");
        }
        else if (opcion == 1 && tamaño == "grandes")
        {
            Console.WriteLine("=== AEROTERRESTRES GRANDES ===");
            Console.WriteLine("Águila - Alimentación: Carnívora - Origen: Montañas");
            Console.WriteLine("Cóndor - Alimentación: Carroñero - Origen: Andes");
            Console.WriteLine("Pelícano - Alimentación: Piscívoro - Origen: Zonas costeras");
        }
        else if (opcion == 2 && (tamaño == "pequenos" || tamaño == "pequeños"))
        {
            Console.WriteLine("=== ACUÁTICOS PEQUEÑOS ===");
            Console.WriteLine("Guppy - Alimentación: Omnívoro - Origen: América del Sur");
            Console.WriteLine("Tetra Neón - Alimentación: Omnívoro - Origen: Amazonas");
            Console.WriteLine("Caballito de mar - Alimentación: Carnívoro - Origen: Océanos cálidos");
        }
        else if (opcion == 2 && tamaño == "grandes")
        {
            Console.WriteLine("=== ACUÁTICOS GRANDES ===");
            Console.WriteLine("Tiburón blanco - Alimentación: Carnívoro - Origen: Océano Atlántico");
            Console.WriteLine("Ballena azul - Alimentación: Planctívoro - Origen: Océano Pacífico");
            Console.WriteLine("Delfín - Alimentación: Piscívoro - Origen: Océanos tropicales");

        }
        else if (opcion == 3 && (tamaño == "pequenos" || tamaño == "pequeños"))
        {
            Console.WriteLine("=== TERRESTRES PEQUENOS ===");
            Console.WriteLine("Gatos Esfinge - Alimentación: Comida para gatos - Origen: Egipto pero estan en todo el mundo ");
            Console.WriteLine("Perro Chihuahua - Alimentación: Comida Especial - Origen: America");
            Console.WriteLine("Ardillas - Alimentación: Frutos secos - Origen: America");
        }
        else if (opcion == 3 && tamaño == "grandes")
        {
            Console.WriteLine("=== TERRESTRES PEQUENOS ===");
            Console.WriteLine("Elefante - Alimentación: Herbivoros - Origen: Africa ");
            Console.WriteLine("Jirafa - Alimentación: Herbivoros - Origen: Africa");
            Console.WriteLine("Hipopotamo - Alimentación: Herbivoros - Origen: Africa");
        }
        else
            {
                Console.WriteLine("Opción o tamaño no válido.");
            }

            Console.WriteLine("\nPresione una tecla para salir...");
            Console.ReadKey();
        }
    }


