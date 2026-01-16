using System;

namespace lista_ordenada
{
    class Program_lista
    {
        static void Main()
        {
            string[] alimentos = new string[8];
            string[] alimentosD = new string[8];

            Console.WriteLine("Ingrese 8 productos de uso diario:");

            for (int i = 0; i < alimentos.Length; i++)
            {
                Console.Write($"Ingrese el alimento #{i + 1}: ");
                alimentos[i] = Console.ReadLine();
                alimentosD[i] = alimentos[i];
            }

            
            for (int i = 0; i < alimentos.Length; i++)
            {
                alimentos[i] = alimentos[i].ToUpper();
                alimentosD[i] = alimentosD[i].ToUpper();
            }


            Array.Sort(alimentos);
            

            Console.WriteLine("\nLista de productos en mayúsculas y ordenada alfabéticamente:");
            foreach (string alimento in alimentos)
            {
                Console.WriteLine($"- {alimento}");
            }

            Console.WriteLine("\nLista de productos en mayúsculas y en orden ingresado:");
            foreach (string alimento in alimentosD)
            {
                Console.WriteLine($"- {alimento}");
            }

            Console.WriteLine($"\nCantidad total de alimentos: {alimentos.Length}");
        }
    }
}




















