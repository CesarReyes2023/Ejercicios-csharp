// Ejemplo de función con variables locales
// Introducción a C#, Por Nacho Cabanes

using System;

public class Program
{
    public static int Potencia(int nBase, int nExponente)
    {
        int temporal = 1; // valor inicial

        for (int i = 1; i <= nExponente; i++)
        {
            temporal *= nBase;
        }

        return temporal;
    }

    public static void Main()
    {
        int num1, num2;

        Console.WriteLine("Introduzca la base:");
        num1 = Convert.ToInt32(Console.ReadLine());

        Console.WriteLine("Introduzca el exponente:");
        num2 = Convert.ToInt32(Console.ReadLine());

        int resultado = Potencia(num1, num2);

        Console.WriteLine("{0} elevado a {1} vale {2}", num1, num2, resultado);
    }
}
