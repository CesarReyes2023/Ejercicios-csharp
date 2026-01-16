using System;

    class Panaderia
{
    static void Main(string[] args)
    {
        string[] panDulce = new string[5];
        string[] panFrances = new string[5];
        string[] panKeto = new string[5];
        Console.WriteLine("----PANADERIA EL CHAMBRE----\n");

        bool continuar = true;

        while (continuar)
        {
            Console.WriteLine("\n Selecciona una opcion");
            Console.WriteLine("1. Ingresar PAN DULCE");
            Console.WriteLine("2. Ingresar PAN FRANCES");
            Console.WriteLine("3. Ingresar PAN KETO");
            Console.WriteLine("4. Mostrar menu registrado");
            Console.WriteLine("5. Salir");

            Console.Write("Opcion:");
            string opcion = Console.ReadLine();

            switch (opcion)
            {
                case "1":
                    Console.WriteLine("\n Ingrese 5 tipos de PAN DULCE (nombre y cantidad) ");
                    for (int i = 0; i < panDulce.Length; i++)
                    {
                        Console.WriteLine($"Pan dulce #{i + 1}");
                        panDulce[i] = Console.ReadLine().ToUpper();
                    }
                    break;
                case "2":
                    Console.WriteLine("\n Ingrese 5 tipos de PAN FRANCES (nombre y cantidad) ");
                    for (int i = 0; i < panFrances.Length; i++)
                    {
                        Console.WriteLine($"Pan frances #{i + 1}");
                        panFrances[i] = Console.ReadLine().ToUpper();
                    }
                    break;
                case "3":
                    Console.WriteLine("\n Ingrese 5 tipos de PAN KETO (nombre y cantidad) ");
                    for (int i = 0; i < panKeto.Length; i++)
                    {
                        Console.WriteLine($"Pan Keto #{i + 1}");
                        panKeto[i] = Console.ReadLine().ToUpper();
                    }
                    break;
                case "4":
                    Console.WriteLine("\n===MENU REGISTRADO ===");
                    Console.WriteLine("\n PAN DULCE:");
                    for (int i = 0; i < 5; i++)
                        Console.WriteLine($"- {panDulce[i]}");
                    Console.WriteLine("\n PAN FRANCES:");
                    for (int i = 0; i < 5; i++)
                        Console.WriteLine($"- {panFrances[i]}");
                    Console.WriteLine("\n PAN KETO:");
                    for (int i = 0; i < 5; i++)
                        Console.WriteLine($"- {panKeto[i]}");

                    break;
                case "5":
                    continuar = false;
                    Console.WriteLine("Gracias por usar el sistema. Hasta pronto");
                    break;

                default:
                    Console.WriteLine("Opcion no valida. Intente nuevamente");
                    break;
            }
        }

    }

}

