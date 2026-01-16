using System;
using System.IO;

public class Program
{
    public static void Main(string[] args)
    {
        string rutaArchivo = @"C:\Users\Grupo B\Desktop\hermanos.txt";

        string linea1 = "Lista 1: Ana, María, Juan son hermanos y todos son menores 3 años cada uno, la primera tiene 45, los demás ¿cuántos años tienen?";
        string linea2 = "Lista 2: La respuesta puede ser: Ana 45, María 42, Juan 39";
        string linea3 = "Lista 3: La respuesta puede ser: María 45, Ana 42, Juan 39";

     
        using (StreamWriter writer = new StreamWriter(rutaArchivo))
        {
            writer.WriteLine(linea1);
            writer.WriteLine(linea2);
            writer.WriteLine(linea3);
        }
         Console.WriteLine("El archivo 'hermanos.txt' se creó exitosamente en el escritorio.");
    }
    }
    

