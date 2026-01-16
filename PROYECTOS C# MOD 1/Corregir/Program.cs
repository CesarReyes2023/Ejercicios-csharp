using System;

class Zoo
{
    static void Main(string[] args)
    {
        Console.WriteLine("Ingrese su nombre completo");
        string nombre = Console.ReadLine();
        string animal = " Acuaticos, Aeroterrestre";

        Console.WriteLine("== Menu de opciones ==");
        Console.WriteLine("== Opciones ==");
        Console.WriteLine("== Acuaticos / Aeroterrestres ==");
        Console.WriteLine();
        Console.WriteLine("Ingrese el animal");
        string categoria = Console.ReadLine();

        if (categoria == "Acuaticos" || categoria == "Acuaticos")
        {
            Console.WriteLine("== Pequeño / Grandes ==");
            string tamaño = (Console.ReadLine());

            if (tamaño == "Pequeño")
            {

                Console.WriteLine("Pez payaso");
                Console.WriteLine("Pez espada");
                Console.WriteLine("Pez globo");
                Console.WriteLine("Para mayor informacion escriba info");
                string info = Console.ReadLine();
                if (info == "info")

                {
                    Console.WriteLine(" Pez payaso: El pez payaso es omnívoro y se alimenta de algas, zooplancton, pequeños crustáceos y los restos de comida que deja su anémona huésped. Reside en aguas cálidas y poco profundas de los océanos Índico y Pacífico, incluyendo el Mar Rojo, el Pacífico Occidental, Australia, Indonesia y las islas Salomón");
                    Console.WriteLine(" Pez espada: El pez espada se alimenta de peces pelágicos, calamares y crustáceos, que atrapa golpeándolos con su espada. Se encuentra en los océanos tropicales, templados y, a veces, fríos del mundo, incluyendo el Atlántico, Índico y Pacífico.");
                    Console.WriteLine(" Pez globo: Los peces globo se alimentan principalmente de algas, invertebrados pequeños y moluscos con concha, aunque su dieta puede variar según el hábitat. Se encuentran en aguas tropicales y templadas de todo el mundo, habitando en océanos, arrecifes de coral, estuarios y algunos ríos de Sudamérica, África y el Sudeste Asiático.");

                }
            }
            else if (tamaño == "Grandes")
            {
                Console.WriteLine("El tiburón ballena");
                Console.WriteLine("El tiburón ballena");
                Console.WriteLine("El tiburón ballena");
                Console.WriteLine("Para mayor informacion escriba info");
                string info = Console.ReadLine();

                if (info == "info")
                {
                    Console.WriteLine("\nTiburón ballena: Se alimenta de plancton y peces pequeños. Vive en océanos cálidos y templados.");
                }


            }
            else
            {
                Console.WriteLine("Tamaño no reconocido");
            }

        }
        else if (categoria == "Aeroterrestres")
        {
            Console.WriteLine("== Pequeño / Grandes ==");
            string tamaño = Console.ReadLine();
            if (tamaño == "Pequeño")
            {
                Console.WriteLine("Pez payaso");
                Console.WriteLine("Pez espada");
                Console.WriteLine("Pez globo");
                Console.WriteLine("Para mayor informacion escriba info");
                string info = Console.ReadLine();

                if (info == "info")
                {
                Console.WriteLine(" Pez payaso: El pez payaso es omnívoro y se alimenta de algas, zooplancton, pequeños crustáceos y los restos de comida que deja su anémona huésped. Reside en aguas cálidas y poco profundas de los océanos Índico y Pacífico, incluyendo el Mar Rojo, el Pacífico Occidental, Australia, Indonesia y las islas Salomón");
                Console.WriteLine(" Pez espada: El pez espada se alimenta de peces pelágicos, calamares y crustáceos, que atrapa golpeándolos con su espada. Se encuentra en los océanos tropicales, templados y, a veces, fríos del mundo, incluyendo el Atlántico, Índico y Pacífico.");
                Console.WriteLine(" Pez globo: Los peces globo se alimentan principalmente de algas, invertebrados pequeños y moluscos con concha, aunque su dieta puede variar según el hábitat. Se encuentran en aguas tropicales y templadas de todo el mundo, habitando en océanos, arrecifes de coral, estuarios y algunos ríos de Sudamérica, África y el Sudeste Asiático.");
                }
            }
            else if (tamaño == "Grandes")
            {
                Console.WriteLine("El tiburón ballena");
                Console.WriteLine("El tiburón ballena");
                Console.WriteLine("El tiburón ballena");
                Console.WriteLine("Para mayor informacion escriba info");
                string info = Console.ReadLine();

                if (info == "info")
                {
               Console.WriteLine(" Pez payaso: El pez payaso es omnívoro y se alimenta de algas, zooplancton, pequeños crustáceos y los restos de comida que deja su anémona huésped. Reside en aguas cálidas y poco profundas de los océanos Índico y Pacífico, incluyendo el Mar Rojo, el Pacífico Occidental, Australia, Indonesia y las islas Salomón");
                Console.WriteLine(" Pez espada: El pez espada se alimenta de peces pelágicos, calamares y crustáceos, que atrapa golpeándolos con su espada. Se encuentra en los océanos tropicales, templados y, a veces, fríos del mundo, incluyendo el Atlántico, Índico y Pacífico.");
                Console.WriteLine(" Pez globo: Los peces globo se alimentan principalmente de algas, invertebrados pequeños y moluscos con concha, aunque su dieta puede variar según el hábitat. Se encuentran en aguas tropicales y templadas de todo el mundo, habitando en océanos, arrecifes de coral, estuarios y algunos ríos de Sudamérica, África y el Sudeste Asiático.");
                }

            }
            else
            {
                Console.WriteLine("Tamaño no reconocido.");
            }

        }
        else
        {
            Console.WriteLine("Categoria no reconocida.");
        }
    }
}
    