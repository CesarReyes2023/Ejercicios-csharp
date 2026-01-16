using System;

class Program
{
    static void Main(string[] args)
    {
        string opcion;
        char continuar;

        do
        {
            Console.Clear();
            Console.WriteLine("========= MENU DE RAZAS ===========");
            Console.WriteLine("1. Dogo del Tibet");
            Console.WriteLine("2. Moloso Presa Mayo");
            Console.WriteLine("3. Perro Lobo Checoslovaco");
            Console.WriteLine("Selecciona una opción (1 - 2 - 3):");
            opcion = Console.ReadLine();

            Console.WriteLine();

            switch (opcion)
            {
                case "1":
                    Console.WriteLine("DOGO DEL TIBET");
                    Console.WriteLine("RASGOS GENÉTICOS: Los análisis genéticos modernos indican que el Dogo del Tíbet pertenece a un grupo primitivo de perros guardianes del Asia central. Es considerado un descendiente directo de los primeros perros domesticados del Asia del Sur, hace más de 3.000 a 5.000 años. Se cree que representa una de las ramas más antiguas del mastín original, del cual más tarde derivaron otros mastines europeos.");
                    Console.WriteLine("CARACTERÍSTICAS: El mastín tibetano, de aspecto leonino y gigantescas proporciones, es decidido, inteligente y obediente... a veces. Otras veces, hace lo que le da la gana. Debido a su tozudez, será excelente compañía para un criador experto que entienda su personalidad y necesidades específicas. Se recomienda que viva en una propiedad amplia y no tenga que interactuar con vecinos próximos ni desconocidos.");
                    break;

                case "2":
                    Console.WriteLine("MOLOSO PRESA MAYO");
                    Console.WriteLine("RASGOS GENÉTICOS: El Moloso de Presa Mallorquín forma parte del grupo de molosos de presa europeos, del cual también derivan o están emparentadas las siguientes razas: Presa Canario, Mastín Napolitano, Mastín Español, Alano Español moderno y el Bulldog inglés antiguo (extinto, pero base genética).");
                    Console.WriteLine("CARACTERÍSTICAS: Es un perro de gran tamaño, musculoso y fuerte, creado a partir de cruces de razas como Bull Terrier, Pitbull, Mastiff, Cane Corso y Presa Canario. Tiene una mordida en tijera, patas bien anguladas y movimiento fuerte. Temperamento: desconfiado con extraños pero afectuoso con su familia; ideal para dueños con experiencia debido a su fuerza y carácter guardián.");
                    break;

                case "3":
                    Console.WriteLine("PERRO LOBO CHECOSLOVACO");
                    Console.WriteLine("RASGOS GENÉTICOS: Desciende del cruce entre el lobo de los Cárpatos y el Pastor Alemán. Esta raza fue creada en Checoslovaquia en 1955 como experimento militar para combinar la fuerza e instinto del lobo con la obediencia del Pastor Alemán.");
                    Console.WriteLine("CARACTERÍSTICAS: De apariencia lobuna, cuerpo ágil y musculoso. Cabeza triangular, orejas erectas y ojos ámbar penetrantes. Pelaje denso y resistente, con una capa interna lanosa. Colores: gris plateado o amarillento, con máscara facial clara.");
                    break;

                default:
                    Console.WriteLine("Opción inválida. Intenta nuevamente.");
                    break;
            }

            Console.WriteLine();
            Console.Write("¿Desea conocer otra raza? (s/n): ");
            continuar = char.ToLower(Console.ReadKey().KeyChar);
            Console.WriteLine();

        } while (continuar == 's');

        Console.WriteLine("\n¡Muchas gracias por usar nuestro programa!");
    }
}
