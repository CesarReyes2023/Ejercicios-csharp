using System;

class Program
{
    static void Main(string[] args)
    {
        double[,] matriz = new double[2,2];

        Console.WriteLine("Calculo de matriz del determinante de una matriz");

        for (int i = 0; i < 2; i++)
        {
            for (int j = 0; j < 2; j++)
            {
                Console.Write($"Ingrese el valor para la posicion [{i + 1}, {j + 1}]");
                matriz[i,j] = Convert.ToDouble(Console.ReadLine());

            }
        }
        for (int i = 0; i < 2; i++)
        {
            for (int j = 0; j < 2; j++)
            {
                Console.Write($"{matriz[i,j],6}");
            }
            Console.WriteLine("");
            
        }
            double determinante = (matriz [0,0] * matriz [1,1] - (matriz [0,1] * matriz [1,0]));
            Console.WriteLine($"\n El determinante de la matriz es {determinante}");
         
    }
}