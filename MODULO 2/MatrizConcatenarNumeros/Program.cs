using System;

namespace Matriz
{
    class Matriz {
        private int[,] mat;
        public void Ingresar()
        {
            Console.WriteLine(" Inicia captura de datos");
            mat = new int[3, 4];
            for (int i = 0; i < 3; i++)
            {
                Console.Write("\n");
                for (int h = 0; h < 4; h++)
                {
                    Console.Write("Ingrese posicion [" + (i + 1) + "," + (h + 1) + "]");
                    string linea;
                    linea = Console.ReadLine();
                    mat[i, h] = int.Parse(linea);
                }
            }

        }
        public void Imprimir()
        {
            Console.WriteLine("----- Ordenar datos capturados -----");
            for (int i = 0; i < 3; i++)
            {
                Console.Write("\n");
                for (int h = 0; h < 4; h++)
                {
                    Console.Write(mat[i, h] + "");
                }
                Console.WriteLine();
            }
            Console.ReadKey();
        }
        static void Main(string[] args)
        {
            Matriz ma = new Matriz();
            ma.Ingresar();
            ma.Imprimir();
        }

    }
}
    
    
    