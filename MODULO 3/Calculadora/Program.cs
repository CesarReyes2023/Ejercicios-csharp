using System;

public class Calculadora
{
    public int Sumar(int a, int b)
    {
        return a + b;
    }

    public int Restar(int a, int b)
    {
        return a - b;
    }

    public int Sumar(int a, int b, int c)
    {
        return a + b + c;
    }

    public double Sumar(double a, double b)
    {
        return a + b;
    }

    public double Restar(double a, double b, double c)
    {
        return a - b - c;
    }

    public class Program
    {
        public static void Main(string[] args)
        {
            Calculadora miCalculadora = new Calculadora();

            Console.WriteLine("Ingrese el primer valor");
            int a = int.Parse(Console.ReadLine());
            Console.WriteLine("Ingrese el segundo valor");
            int b = int.Parse(Console.ReadLine());
            Console.WriteLine("Ingrese el tercer valor");
            int c = int.Parse(Console.ReadLine());

            int resultado1 = miCalculadora.Sumar(a, b);
            Console.WriteLine($"La suma de {a} y {b} es: {resultado1}");

            int resultado2 = miCalculadora.Sumar(a, b, c);
            Console.WriteLine($"La suma de {a}, {b} y {c} es: {resultado2}");

            double resultado3 = miCalculadora.Restar(a,b,c);
            Console.WriteLine($"La resta de {a} y {b} es: {resultado3}");
        }
    }
}
