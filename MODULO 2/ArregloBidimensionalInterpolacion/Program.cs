using System;

namespace EjercicioMatrizTranspuesta
{
    internal class Program
    {
        private static void Main(string[] args)
        {
            Console.WriteLine("========================================================");
            Console.WriteLine("         MATRIZ TRANSPUESTA 3x3");
            Console.WriteLine("========================================================");

            int[,] matriz = new int[3, 3];
            int[,] transpuesta = new int[3, 3];

            
            Console.WriteLine("\nIngrese los valores de la matriz (3x3):");
            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 3; j++)
                {
                    Console.Write($"Ingrese el elemento [{i}, {j}]: ");
                    matriz[i, j] = int.Parse(Console.ReadLine());
                }
            }

            
            Console.WriteLine("\n================ MATRIZ ORIGINAL ================");
            Mostrar(matriz);

            // --- Calcular transpuesta ---
            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 3; j++)
                {
                    transpuesta[j, i] = matriz[i, j];
                }
            }

            
            Console.WriteLine("\n================ MATRIZ TRANSPUESTA ================");
            Mostrar(transpuesta);

            Console.WriteLine("\nPresione cualquier tecla para salir...");
            Console.ReadKey();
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
