using System;
namespace arreglobi
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // como definir un arreglo bidimencional
            Console.WriteLine("##############################################");
            Console.WriteLine("Mi primer arreglo bidimensional");
            int[,] matriz = new int[2, 2];
            Console.WriteLine("ingresemos los datos a la matriz");
            for (int i = 0; i < 2; i++)
            {
                // este for es externo y completa las filas
                for (int j = 0; j < 2; j++)
                {
                    //este for es interno y completa las filas
                    Console.WriteLine("ingrese el elemento[" + i + "," +j + "]:");
                    matriz[i, j] = int.Parse(Console.ReadLine());
                }
            }
            Console.WriteLine("#####################################################");
            for (int i = 0; i < 2; i++)
            {
                Console.Write("\n");
                for (int j = 0; j < 2; j++)
                {
                    Console.Write("\t" + matriz[i, j] + "\t");
                }
            }
        }
    }
}