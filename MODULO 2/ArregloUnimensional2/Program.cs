using System;

class Ejercicio2
{
    public static void Main(string[] args)
    {
        string[] semana = { "Lunes", "Martes", "Miercoles", "Jueves", "Viernes", };
        string[] fechas = { "03/11/2025", "04/11/2025", "05/11/2025", "06/11/2025", "07/11/2025" };

        Console.WriteLine("Dia\t\tFecha");
        for (int i = 0; i < semana.Length; i++)
        {
            Console.WriteLine($"{semana[i]}\t{fechas[i]}");
        }
    }
}