using System;

class Ejercicio2
{
    static void Main()
    {
        Console.Write("Ingrese una cadena de texto: ");
        string cadena = Console.ReadLine();

        int longitud = cadena.Length;
        Console.WriteLine($"\nLa longitud de la cadena es: {longitud}");

        Console.WriteLine("\nLa cadena en forma vertical es:");
        foreach (char c in cadena)
        {
            Console.WriteLine(c);
        }
    }
}
