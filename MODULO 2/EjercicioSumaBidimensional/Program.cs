using System;

namespace EjercicioSumaBidimensional
{
    internal class Program
    {
        private static void Main(string[] args)
        {
            Console.WriteLine("========================================================");
            Console.WriteLine("        SUMA DE DOS MATRICES DE 3x3");
            Console.WriteLine("========================================================");

            int[,] matriz1 = new int[3, 3];
            int[,] matriz2 = new int[3, 3];
            int[,] resultado = new int[3, 3];

          
            Console.WriteLine("\nPor favor, ingrese los datos de la primera matriz:");
            LeerMatriz(matriz1);

            Console.WriteLine("\n================ PRIMERA MATRIZ =================");
            Mostrar(matriz1);

            
            Console.WriteLine("\nPor favor, ingrese los datos de la segunda matriz:");
            LeerMatriz(matriz2);

            Console.WriteLine("\n================ SEGUNDA MATRIZ =================");
            Mostrar(matriz2);

           
            Console.WriteLine("\n------------ SUMANDO LAS MATRICES ------------");
            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 3; j++)
                {
                    resultado[i, j] = matriz1[i, j] + matriz2[i, j];
                }
            }

            Console.WriteLine("\n**************** MATRIZ RESULTANTE (SUMA) ****************");
            Mostrar(resultado);

            Console.WriteLine("\nPresione cualquier tecla para salir...");
            Console.ReadKey();
        }

        
         static void LeerMatriz(int[,] matriz)
        {
            for (int i = 0; i < matriz.GetLength(0); i++)
            {
                for (int j = 0; j < matriz.GetLength(1); j++)
                {
                    Console.Write($"Ingrese el elemento [{i}, {j}]: ");
                    matriz[i, j] = int.Parse(Console.ReadLine());
                }
            }
        }

        static void Mostrar(int[,] matriz)
        {
            for (int i = 0; i < matriz.GetLength(0); i++)
            {
                Console.WriteLine();
                for (int j = 0; j < matriz.GetLength(1); j++)
                {
                    Console.Write("\t" + matriz[i, j]);
                }
            }
            Console.WriteLine("\n");
        }
    }
}
