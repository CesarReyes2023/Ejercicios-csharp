using System;

class Ejercicio1
{
    public static void Main(string[] args)
    {
        string[] nombres = { "Cesar", "Roberto", "Manuel", "Douglas" };
        int[] edades = { 29, 45, 42, 26 };
        double[] salarios = { 700, 500, 400, 600 };
        Console.WriteLine("Nombre\tEdad\tSalario");
        for (int i=0; i<nombres.Length; i++)
        {
            Console.WriteLine($"{nombres[i]}\t{edades[i]}\t{salarios[i]}");
        }
    }
}