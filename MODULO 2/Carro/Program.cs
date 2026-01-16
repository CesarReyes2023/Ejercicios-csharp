using System;

class Program
{
    static void Main()
    {
        string[] vehiculo1 = new string[3];
        string[] vehiculo2 = new string[3];

        Console.WriteLine("=== Comparador de Vehículos Sedán ===\n");

        Console.Write("Ingrese marca del primer vehículo: ");
        vehiculo1[0] = Console.ReadLine();
        Console.Write("Ingrese modelo del primer vehículo: ");
        vehiculo1[1] = Console.ReadLine();
        Console.Write("Ingrese año del primer vehículo: ");
        vehiculo1[2] = Console.ReadLine();

        Console.WriteLine();

        Console.Write("Ingrese marca del segundo vehículo: ");
        vehiculo2[0] = Console.ReadLine();
        Console.Write("Ingrese modelo del segundo vehículo: ");
        vehiculo2[1] = Console.ReadLine();
        Console.Write("Ingrese año del segundo vehículo: ");
        vehiculo2[2] = Console.ReadLine();

        Console.WriteLine("\nVehículo 1 → Marca: {0}, Modelo: {1}, Año: {2}", vehiculo1[0], vehiculo1[1], vehiculo1[2]);
        Console.WriteLine("Vehículo 2 → Marca: {0}, Modelo: {1}, Año: {2}", vehiculo2[0], vehiculo2[1], vehiculo2[2]);

        if (vehiculo1[0].Equals(vehiculo2[0], StringComparison.OrdinalIgnoreCase) &&
            vehiculo1[1].Equals(vehiculo2[1], StringComparison.OrdinalIgnoreCase) &&
            vehiculo1[2].Equals(vehiculo2[2], StringComparison.OrdinalIgnoreCase))
        {
            Console.WriteLine("\nLos vehículos son IGUALES.");
        }
        else
        {
            Console.WriteLine("\n Los vehículos son DIFERENTES.");
        }
    }
}