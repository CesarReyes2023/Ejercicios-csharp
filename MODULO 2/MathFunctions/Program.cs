using System;

internal class Program
{
    static void Main(string[] args)
    {
        var math = new MathHelper();

        Console.WriteLine("Ingrese un número para calcular su cuadrado:");
        int number = int.Parse(Console.ReadLine());

        int result = math.Square(number);

        Console.WriteLine($"El cuadrado de {number} es {result}");
    }
}
