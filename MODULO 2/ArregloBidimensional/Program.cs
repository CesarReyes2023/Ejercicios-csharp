using System;

namespace ArregloBidimensional
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Definiendo un arreglo bidimensional
            Console.WriteLine("*****************************************");
            Console.WriteLine("SUMANDO MATRIZ DE 3 X 2");
            Console.WriteLine("Mi primer arreglo bidimensional");
            Console.WriteLine("*****************************************");

            int[,] matriz = new int[3, 2];
            int[,] matriz1 = new int[3, 2];
            int[,] matriz2 = new int[3, 2];

            Console.WriteLine("Ingresar datos de la primera matriz:");
            Console.WriteLine("--------------------------------------------");

            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 2; j++)
                {
                    Console.Write($"Ingrese el elemento [{i}, {j}]: ");
                    matriz[i, j] = int.Parse(Console.ReadLine());
                }
            }

            Console.WriteLine("\n**************** Datos de la matriz 1 ***************");
            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 2; j++)
                {
                    Console.Write("\t" + matriz[i, j] + "\t");
                }
                Console.WriteLine();
            }

            Console.WriteLine("\n------------ Ingresar datos de la segunda matriz [2] ------------");
            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 2; j++)
                {
                    Console.Write($"Ingrese el elemento [{i}, {j}]: ");
                    matriz1[i, j] = int.Parse(Console.ReadLine());
                }
            }

            Console.WriteLine("\n**************** Datos de la matriz 2 ***************");
            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 2; j++)
                {
                    Console.Write("\t" + matriz1[i, j] + "\t");
                }
                Console.WriteLine();
            }

            Console.WriteLine("\n************ Sumando las matrices [1] + [2] ************");
            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 2; j++)
                {
                    matriz2[i, j] = matriz[i, j] + matriz1[i, j];
                }
            }

            Console.WriteLine("\n**************** Resultado (Matriz Suma) ***************");
            Mostrar(matriz2);

            Console.WriteLine("\nPresione cualquier tecla para continuar...");
            Console.ReadKey();
        }

        static void Mostrar(int[,] matriz2)
        {
            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 2; j++)
                {
                    Console.Write("\t" + matriz2[i, j] + "\t");
                }
                Console.WriteLine();
            }
        }
    }
}
