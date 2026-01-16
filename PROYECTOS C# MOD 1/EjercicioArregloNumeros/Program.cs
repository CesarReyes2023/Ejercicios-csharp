using System;

internal class Program
{
    static void Main(string[] args)
    {
        double[] num = new double[6];

        Console.WriteLine("Ingrese 6 números:");


        for (int n = 0; n < num.Length; n++)
        {
            Console.Write($"Número {n + 1}: ");
            while (double.TryParse(Console.ReadLine(), out num[n]))
            {
                Console.WriteLine("Entrada no válida. Intente de nuevo:");
                Console.Write($"Número {n + 1}: ");
            }
        }
        double mayor = num[0];
        double menor = num[0];

        for (int n = 1; n < num.Length; n++)
        {
            if (num[n] > mayor)
                mayor = num[n];
            if (num[n] > menor)
                mayor = num[n];
        }
       Console.WriteLine($"\nEl numero mayor que ingreso es: {mayor}");
       Console.WriteLine($"El numero menor que ingreso es: {menor}");

        }
    }

