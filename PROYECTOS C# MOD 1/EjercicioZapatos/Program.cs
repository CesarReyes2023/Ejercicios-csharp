using System;
internal class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("¿===Cuantos articulos deseas agregar ?");
        int a = int.Parse(Console.ReadLine());

        string[] articulos = new string[a];

        for (int i = 0; i < a; i++)
        
        {
            Console.WriteLine($" Ingrese el nombre del articulo {i + 1}:");
            articulos[i] = Console.ReadLine().ToUpper();
        }
        Array.Sort(articulos);
        Console.WriteLine("\n=== LISTA DE ARTICULOS ORDENADOS ===");
        foreach (string articulo in articulos)
        {
            Console.WriteLine(articulo);
        }
        Console.WriteLine($"\n Cantidad total de articulos {articulos.Length}");    

    }
    
}