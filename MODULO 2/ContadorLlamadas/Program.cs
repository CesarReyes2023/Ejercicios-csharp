using System;

public class CalculadoraAvanzada
{
   
    public static int contadorOperaciones = 0;

    public static void Main(string[] args)
    {
        Console.WriteLine("=== Calculadora Avanzada ===");

        int suma1 = Sumar(5, 7);
        int suma2 = Sumar(10, 20);
        int suma3 = Sumar(-3, 12);

        Console.WriteLine($"\nNúmero total de operaciones realizadas: {contadorOperaciones}");
    }

    
    public static int Sumar(int a, int b)
    {
        contadorOperaciones++; 
        int resultado = a + b; 
        Console.WriteLine($"Operación {contadorOperaciones}: {a} + {b} = {resultado}");
        return resultado;
    }
}
