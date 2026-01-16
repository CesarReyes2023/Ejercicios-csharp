using System;
namespace sumaVectores
{
    internal class Program
    {
        public static void Main(string[] args)
        {
            int[] sumatoria = { 3, 6, 7, 3, 8, 3, 5, 2 };
            int total = 0;
            Console.WriteLine("================================");
            foreach (int i in sumatoria)
            {
                total = total + i;
            }
            Console.WriteLine("=================================");
            Console.WriteLine("la sumatoria del vector es");
            Console.WriteLine(total);
            Console.WriteLine("==================================");


        }
    }
}