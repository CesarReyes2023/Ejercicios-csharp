using System;

class Program
{
    static void Main(string[] args)
    {
        int[] numeros = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10,};
        int[] numero = new int[10];

        Console.WriteLine("Los valores de los arreglos son");
        for (int i = 0; i < numeros.Length; i++)
        {
            Console.WriteLine(numeros[i]);
            
        }
        
    }
}