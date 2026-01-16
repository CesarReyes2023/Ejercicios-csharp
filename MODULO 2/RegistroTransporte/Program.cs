using System;
using System.Collections.Generic;

class Transporte
{
    public int Id { get; set; }
    public string Tipo { get; set; }
}

class Program
{
    static void Main()
    {
        
        List<Transporte> publico = new List<Transporte>()
        {
            new Transporte(){ Id = 1, Tipo = "Buses" },
            new Transporte(){ Id = 2, Tipo = "Coster" },
            new Transporte(){ Id = 3, Tipo = "Taxis" }
        };

        
        List<Transporte> privado = new List<Transporte>()
        {
            new Transporte(){ Id = 1, Tipo = "Vehículo" },
            new Transporte(){ Id = 2, Tipo = "Moto" },
            new Transporte(){ Id = 3, Tipo = "Uber" }
        };

        Console.WriteLine("Seleccione qué tipo de transporte desea ver:");
        Console.WriteLine("1 - Público");
        Console.WriteLine("2 - Privado");
        Console.Write("Ingrese opción: ");

        int opcion = int.Parse(Console.ReadLine());
        Console.WriteLine();

        
        if (opcion == 1)
        {
            Console.WriteLine("=== Transporte Público ===");
            MostrarLista(publico);
        }
        else if (opcion == 2)
        {
            Console.WriteLine("=== Transporte Privado ===");
            MostrarLista(privado);
        }
        else
        {
            Console.WriteLine("Opción no válida.");
        }

        Console.WriteLine("\n--- Se modificará el transporte público con ID 3 ---");
        Console.WriteLine("Cambiando 'Taxis' por 'Tren'...\n");


        publico[2].Tipo = "Tren";   

        Console.WriteLine("=== Nueva lista de transporte público ===");
        MostrarLista(publico);
    }

    static void MostrarLista(List<Transporte> lista)
    {
        foreach (var item in lista)
        {
            Console.WriteLine($"ID: {item.Id} - Tipo: {item.Tipo}");
        }
    }
}
