using System;

public class MatrizTranspuesta
{
    public static void Main(string[] args)
    {
        // 1. Declarar e inicializar la matriz original
        int[,] matrizOriginal =
        {
            {1, 2, 3},
            {4, 5, 6},
            {7, 8, 9}
        };

        // 2. Obtener las dimensiones de la matriz original
        int filasOriginal = matrizOriginal.GetLength(0);
        int columnasOriginal = matrizOriginal.GetLength(1);

        // 3. Declarar la matriz transpuesta con las dimensiones invertidas
        int[,] matrizTranspuesta = new int[columnasOriginal, filasOriginal];

        // 4. Rellenar la matriz transpuesta
        for (int i = 0; i < filasOriginal; i++)
        {
            for (int j = 0; j < columnasOriginal; j++)
            {
                matrizTranspuesta[j, i] = matrizOriginal[i, j];
            }
        }

        // 5. Imprimir la matriz Original
        Console.WriteLine("Matriz Original:");
        ImprimirMatriz(matrizOriginal);

        // 6. Imprimir la matriz Transpuesta
        Console.WriteLine("\nMatriz Transpuesta:");
        ImprimirMatriz(matrizTranspuesta);
    }

    // Método auxiliar para imprimir una matriz
    public static void ImprimirMatriz(int[,] matriz)
    {
        for (int i = 0; i < matriz.GetLength(0); i++)
        {
            for (int j = 0; j < matriz.GetLength(1); j++)
            {
                Console.Write(matriz[i, j] + "\t");
            }
            Console.WriteLine();
        }
    }
}
