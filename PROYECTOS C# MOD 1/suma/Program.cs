using System;

class Suma
{
    static void Main()
    {
        int a, b, c, d, suma;

        Console.WriteLine("Ingrese el primer valor:");
        a = int.Parse(Console.ReadLine());

        Console.WriteLine("Ingrese el segundo valor:");
        b = int.Parse(Console.ReadLine());

        Console.WriteLine("Ingrese el tercer valor:");
        c = int.Parse(Console.ReadLine());

        Console.WriteLine("Ingrese el cuarto valor");

        d = int.Parse(Console.ReadLine());
         
        suma = a + b + c + d;

        Console.WriteLine("La sumatoria de los cuatro numeros es: " + suma);
    }
}



