using System;


class Carnes
{
    static void Main()
    {

        string[] carnes = new string[5];
        Console.WriteLine("Ingrese tipos de carne:");
        
        for (int i = 0; i < carnes.Length; i++)
        {
            Console.Write($"Carne #{i + 1}: ");
            carnes[i] = Console.ReadLine(); 
        }

            Console.WriteLine("\nLista de carnes ingresadas:");
        foreach (string carne in carnes)
        {
            Console.WriteLine($"- {carne}");
        }

        Console.WriteLine("\nPresione una tecla para salir...");
        Console.ReadKey();
    }
}
































