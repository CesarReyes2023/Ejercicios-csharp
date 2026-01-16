using System;

class Zapateria
{
    private string[] articulos;
    public void CapturarArticulos()
    {
        Console.WriteLine("¿===Cuantos articulos deseas agregar ?");
        int n = int.Parse(Console.ReadLine());

        articulos = new string[n];
        for (int i = 0; i < n; i++)
        {
            Console.WriteLine($" Ingrese el nombre del articulo {i + 1} :");
            articulos[i] = Console.ReadLine().ToUpper();

        }
    }

    public void OrdenarArticulos()
    {
        Array.Sort(articulos);
    }
    public void MostrarArticulos()
    {
        Console.WriteLine("\n=== lISTA DE ARTICULOS ORDENADOS ===");
        foreach (string articulo in articulos)
        {
            Console.WriteLine(articulo);

        }
        Console.WriteLine($"\n Cantidad total de articulos {articulos.Length}");

    }
}
    
    class Program
{
    static void Main()
    {
        Zapateria zapateria = new Zapateria();

        zapateria.CapturarArticulos();
        zapateria.OrdenarArticulos();
        zapateria.MostrarArticulos();

        Console.WriteLine("\n Presione una tecla para salir...");
        Console.ReadKey();
    }
}
    
    

