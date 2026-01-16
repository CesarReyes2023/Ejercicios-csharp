using System;

class Zoo
{
    static void Main(string[] args)
    {
        Console.WriteLine("Ingrese su nombre completo:");
        string nombre = Console.ReadLine();

        Console.WriteLine("\n== Menú de opciones ==");
        Console.WriteLine("1. Acuáticos");
        Console.WriteLine("2. Aeroterrestres");
        Console.WriteLine("\nSeleccione una categoría:");
        string categoria = Console.ReadLine();

        if (categoria == "Acuaticos" || categoria == "Acuáticos")
        {
            Console.WriteLine("¿Desea ver animales Pequeños o Grandes?");
            string tamano = Console.ReadLine();

            if (tamano == "Pequeño")
            {
                Console.WriteLine("\nAnimales acuáticos pequeños:");
                Console.WriteLine("- Pez payaso");
                Console.WriteLine("- Pez espada");
                Console.WriteLine("- Pez globo");
                Console.WriteLine("Para mayor información, escriba 'info':");
                string info = Console.ReadLine();

                if (info == "info")
                {
                    Console.WriteLine("\nPez payaso: Omnívoro. Vive en aguas cálidas del Índico y Pacífico.");
                    Console.WriteLine("Pez espada: Se alimenta de calamares y crustáceos. Vive en todos los océanos.");
                    Console.WriteLine("Pez globo: Se alimenta de algas y moluscos. Vive en zonas tropicales.");
                }
            }
            else if (tamano == "Grandes")
            {
                Console.WriteLine("\nAnimal acuático grande:");
                Console.WriteLine("- Tiburón ballena");
                Console.WriteLine("Para mayor información, escriba 'info':");
                string info = Console.ReadLine();

                if (info == "info")
                {
                    Console.WriteLine("\nTiburón ballena: Se alimenta de plancton y peces pequeños. Vive en océanos cálidos y templados.");
                }
            }
            else
            {
                Console.WriteLine("Tamaño no reconocido.");
            }
        }
       
        else if (categoria == "Aeroterrestres")
        {
            Console.WriteLine("¿Desea ver animales Pequeños o Grandes?");
            string tamano = Console.ReadLine();

            if (tamano == "Pequeño")
            {
                Console.WriteLine("\nAnimales aeroterrestres pequeños:");
                Console.WriteLine("- Colibrí");
                Console.WriteLine("- Ardilla");
                Console.WriteLine("- Murciélago");
                Console.WriteLine("Para mayor información, escriba 'info':");
                string info = Console.ReadLine();

                if (info == "info")
                {
                    Console.WriteLine("\nColibrí: Se alimenta de néctar. Vive en América.");
                    Console.WriteLine("Ardilla: Omnívora. Vive en bosques y parques.");
                    Console.WriteLine("Murciélago: Come insectos o frutas. Vive en cuevas y árboles.");
                }
            }
            else if (tamano == "Grandes")
            {
                Console.WriteLine("\nAnimales aeroterrestres grandes:");
                Console.WriteLine("- Águila");
                Console.WriteLine("- Avestruz");
                Console.WriteLine("- Cóndor");
                Console.WriteLine("Para mayor información, escriba 'info':");
                string info = Console.ReadLine();

                if (info == "info")
                {
                    Console.WriteLine("\nÁguila: Cazadora. Vive en montañas.");
                    Console.WriteLine("Avestruz: No vuela. Vive en sabanas africanas.");
                    Console.WriteLine("Cóndor: Gran carroñero. Vive en montañas de América.");
                }
            }
            else
            {
                Console.WriteLine("Tamaño no reconocido.");
            }
        }
        else
        {
            Console.WriteLine("Categoría no reconocida.");
        }

        Console.WriteLine("\nGracias por visitar el zoológico, " + nombre + "!");
    }
}
