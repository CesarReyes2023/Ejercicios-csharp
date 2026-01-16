using System;

namespace Ingresardatos
{
    internal class Program
    {
        private static void Main(string[] args)
        {
            int cantidad;
            Console.WriteLine("ingrese el tamaño del vector");
            cantidad = int.Parse(Console.ReadLine());
            Console.WriteLine("******************************");
            int[] numeros = new int[cantidad];
            for (int i = 0; i < cantidad; i++)
            {
                Console.WriteLine("Ingrese datos del areglo");
                numeros[i] = int.Parse(Console.ReadLine());

            }
            Console.WriteLine("*********************");
            for (int i = 0; i < cantidad; i++)
            {
                Console.WriteLine(numeros[i] + "");
            }
            Console.ReadKey();

        }
    }
}