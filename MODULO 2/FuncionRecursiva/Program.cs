using System;
using System.ComponentModel;
using System.Security.Cryptography.X509Certificates;
public class FatorialCalculator
{
    public static void Main(string[] args)
    {
        Console.WriteLine("Ingrese un numero entero para calcular su factorial");
        string input = Console.ReadLine();

        if(int.TryParse(input, out int numero))
        {
            if (numero < 0)
            {
               Console.WriteLine("El factorial no esta definido para numeros negativos"); 
            }
            else
            {
                long resultado = CalcularFactorialIterativo(numero);
                Console.WriteLine($"El factorial de {numero} es: {resultado}");
            }
        }
        else
        {
            // Metodo iterativo usando el bucle for
            Console.WriteLine("Entrada no valida. Por favor, ingresa un numero entero");
        }
    }
    public static long CalcularFactorialIterativo(int n)
    {
        long factorial = 1;
        for (int i = 1; i <= n; i++)
        {
            factorial *= i;
        }
        return factorial;
    }
    // Metodo Recursivo (Ejemplo alternativo)
    public static long CalcularFactorialRecursivo(int n)
    {
        if(n < 0)
        {
            throw new ArgumentException("El factorial no esta definido para numeros negativos");
        }
        if(n == 0 || n == 1)
        {
            return 1;
        }
        else
        {
            return n * CalcularFactorialRecursivo(n -1);
        }
    }
}