using System;

namespace ArregloBidi
{
    internal class Program
    {
        private static void Main(string[] args)
        {
            Console.WriteLine("#############################");
            Console.WriteLine(" Mi primer arreglo bidimensional");
            int[,] matriz = new int[3, 2];
            int[,] matriz1 = new int[3, 2];
            int[,] matriz2 = new int[3, 2];

            Console.WriteLine("#########################");
            Console.Write("\n");
            Console.WriteLine("ingresemos los datos a la matriz 1");
            for (int i = 0; i < 3; i++)
            {
                //este for es externo y completa las filas
                for (int j = 0; j < 2; j++)
                {
                    // este for es interno y completa las columnas
                    Console.WriteLine("ingrese el elemento[" + i + "," + j + "]");
                    matriz[i, j] = int.Parse(Console.ReadLine());
                }
            }
            Console.WriteLine("######################################");
            Console.Write("\n");
            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 2; j++)
                {
                    Console.WriteLine("ingrese el elemento[" + i + "," + j + "]");
                    matriz1[i, j] = int.Parse(Console.ReadLine());
                }
            }
            Console.WriteLine("#########DATOS DE LA MATRIZ 1 #########");
            for (int i = 0; i < 3; i++)
            {
                Console.Write("\n");
                for (int j = 0; j < 2; j++)
                {
                    Console.WriteLine("\t" + matriz[i, j] + "\t");
                }

            }
            Console.WriteLine("#########DATOS DE LA MATRIZ 2 #########");
            for (int i = 0; i < 3; i++)
            {
                Console.Write("\n");
                for (int j = 0; j < 2; j++)
                {
                    Console.WriteLine("\t" + matriz[i, j] + "\t");
                }

            }
            Console.Write("\n");
            Console.Write("##########MULTIPLICANDO LAS MATRICES 1 Y 2#############");
            Console.Write("\n");
            for (int i = 0;  i < 3; i++)
            {
                Console.Write("\n");
                for (int j = 0; j < 2; j++)
                {
                    matriz2[i, j] = matriz[i, j] * matriz1[i, j];
                    Console.Write("\t" + matriz2[i, j] + "\t");
                }
            }
            
            }
        }

}