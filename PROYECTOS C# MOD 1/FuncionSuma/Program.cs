using System;

namespace funcion_suma
{
    class MainClass
    {
        public static void Main(string[] args)
        {
            int resultado = sum(5, 7, 4, 2);
            Console.WriteLine(resultado);  

            int resultado1 = mul(5, 7, 4, 2);  
            Console.WriteLine(resultado1);

            Console.ReadLine();
        }

        public static int sum(int num1, int num2, int num3, int num4)
        {
            return num1 + num2 + num3 + num4;
        }

        public static int mul(int mul1, int mul2, int mul3, int mul4)
        {
            return mul1 * mul2 * mul3 * mul4;
        }
    }
}
