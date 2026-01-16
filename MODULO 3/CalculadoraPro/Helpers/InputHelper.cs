using System;

namespace CalculadoraPro.Helpers
{
    public static class InputHelper
    {
        public static int LeerEnteroPositivo(string mensaje)
        {
            int valor;
            while (true)
            {
                Console.Write(mensaje);
                if (int.TryParse(Console.ReadLine(), out valor) && valor >= 0) return valor;
                Console.WriteLine("ERROR: Ingrese un entero positivo");

            }

        }

        public static double LeerDouble(string mensaje)
        {
            double valor;
            while (true)
            {
                Console.WriteLine(mensaje);
                if (double.TryParse(Console.ReadLine(), out valor))
                return valor;
                Console.WriteLine("Error: Ingrese un numero valido ");
                
            }
        }

    }
}