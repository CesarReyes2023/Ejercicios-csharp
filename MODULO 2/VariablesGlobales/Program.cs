using System;

public class JuegoPuntos
{
   
    public static int puntajeGlobal = 0;

    public static void Main(string[] args)
    {
        Console.WriteLine("=== Juego de Puntos ===");

        
        SumarPuntos("Jugador1", 10);
        SumarPuntos("Jugador2", 15);
        SumarPuntos("Jugador3", 20);

        Console.WriteLine($"\nPuntaje global final: {puntajeGlobal}");
    }

    
    public static void SumarPuntos(string jugador, int puntos)
    {
        int puntosLocales = puntos; 
        puntajeGlobal += puntosLocales; 

        Console.WriteLine($"Jugador: {jugador}");
        Console.WriteLine($"Puntos obtenidos esta ronda: {puntosLocales}");
        Console.WriteLine($"Puntaje global actualizado: {puntajeGlobal}\n");
    }
}
