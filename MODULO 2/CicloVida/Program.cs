using System;

// Clase estática para simular variables globales (estadísticas)
public static class Globals
{
    public static string variableGlobal = "Soy una variable global";    
}

public class Program
{
    public static void Main(string[] args)
    {
        // ----- Variables locales -----
        // Declaración de variables locales dentro del método Main

        string miNombre = "Alice";        // Variable local explícita
        int edad = 30;                    // Variable local explícita
        var profesion = "Ingeniería";     // Variable local con tipo inferido

        Console.WriteLine("--- Dentro de Main ---");
        Console.WriteLine($"Nombre: {miNombre}");
        Console.WriteLine($"Edad: {edad}");
        Console.WriteLine($"Profesión: {profesion}");

        // Se puede acceder a la variable global desde aquí
        Console.WriteLine($"Variable global: {Globals.variableGlobal}");

        // Llamada a una función que usa variables locales y globales
        MostrarInfo(10);
    }

    private static void MostrarInfo(int numero)
    {
        // --- Variables Locales ---
        // Esta variable solo es accesible dentro de este método
        double pi = 3.14159;

        Console.WriteLine("\n--- Dentro de MostrarInfo ---");
        Console.WriteLine($"Número recibido: {numero}");
        Console.WriteLine($"Variable local (pi): {pi}");

        // Acceso a la variable global desde este método
        Console.WriteLine($"Variable global: {Globals.variableGlobal}");
    }
}
