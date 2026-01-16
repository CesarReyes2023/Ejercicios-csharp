using System;

class Multiplicacion
{
    static void Main()
    {
        int a, b, c, multiplicar;

        Console.WriteLine("Ingrese el primer valor:");
        a = int.Parse(Console.ReadLine());

        Console.WriteLine("Ingrese el segundo valor:");
        b = int.Parse(Console.ReadLine());

        Console.WriteLine("Ingrese el tercer valor:");
        c = int.Parse(Console.ReadLine());

        multiplicar = a * b * c;

        Console.WriteLine("La multiplicación de los tres números es: " + multiplicar);
    }
}
