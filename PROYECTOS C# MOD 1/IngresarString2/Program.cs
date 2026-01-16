using System;

class Program
{
    static void Main(string[] args)
    {
        int cantidad;
        Console.WriteLine("Ingrese el total de tipos de carne");
        cantidad = int.Parse(Console.ReadLine());

        Console.WriteLine("************************************");

        string[] carnes = new string[cantidad];
        for (int i = 0; i < cantidad; i++)
        {
            Console.WriteLine("Ingrese los tipos de carne");
            carnes[i] = Console.ReadLine();
        }

        Console.WriteLine("************************************"); 

        
        for (int i = 0; i < cantidad; i++)
        {
            Console.WriteLine(carnes[i] + " ");
        }
        

        Console.ReadKey();
    }
}