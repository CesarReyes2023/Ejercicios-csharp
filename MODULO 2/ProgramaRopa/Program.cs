using System;

public record RopaHombre(string Camisa, string Pantalon, string Zapatos);
public record PersonaHombre(string Camisa, string Pantalon, string Zapatos);

public record RopaMujer(string Blusa, string Falda, string Zapatos);
public record PersonaMujer(string Blusa, string Falda, string Zapatos);

class Program
{
    static void Main()
    {
        
        var ropahombre = new RopaHombre("azul", "negro", "café");
        var personahombre = new PersonaHombre(ropahombre.Camisa, ropahombre.Pantalon, ropahombre.Zapatos);

        var ropamujer = new RopaMujer("blanca", "negra", "rojos");
        var personamujer = new PersonaMujer(ropamujer.Blusa, ropamujer.Falda, ropamujer.Zapatos);

        
        Console.WriteLine("=== REGISTROS INICIALES ===\n");

        Console.WriteLine("Ropa Hombre:");
        Console.WriteLine($"Camisa: {ropahombre.Camisa}, Pantalón: {ropahombre.Pantalon}, Zapatos: {ropahombre.Zapatos}");

        Console.WriteLine("\nRopa Mujer:");
        Console.WriteLine($"Blusa: {ropamujer.Blusa}, Falda: {ropamujer.Falda}, Zapatos: {ropamujer.Zapatos}");

       
        Console.WriteLine("\n=== CAMBIOS EN LOS REGISTROS (creando copias) ===");

        
        var ropahombreActualizado = ropahombre with { Pantalon = "azul" };
        Console.WriteLine($"El color del pantalón del hombre cambió a: {ropahombreActualizado.Pantalon}");

       
        var ropamujerActualizado = ropamujer with { Zapatos = "azul negro" };
        Console.WriteLine($"El color de los zapatos de la mujer cambió a: {ropamujerActualizado.Zapatos}");

        
        Console.WriteLine("\n=== REGISTROS ACTUALIZADOS ===");

        Console.WriteLine("Ropa Hombre (original):");
        Console.WriteLine($"Camisa: {ropahombre.Camisa}, Pantalón: {ropahombre.Pantalon}, Zapatos: {ropahombre.Zapatos}");

        Console.WriteLine("\nRopa Hombre (actualizado):");
        Console.WriteLine($"Camisa: {ropahombreActualizado.Camisa}, Pantalón: {ropahombreActualizado.Pantalon}, Zapatos: {ropahombreActualizado.Zapatos}");

        Console.WriteLine("\nRopa Mujer (original):");
        Console.WriteLine($"Blusa: {ropamujer.Blusa}, Falda: {ropamujer.Falda}, Zapatos: {ropamujer.Zapatos}");

        Console.WriteLine("\nRopa Mujer (actualizado):");
        Console.WriteLine($"Blusa: {ropamujerActualizado.Blusa}, Falda: {ropamujerActualizado.Falda}, Zapatos: {ropamujerActualizado.Zapatos}");

        Console.WriteLine("\nFin del programa...");
    }
}
