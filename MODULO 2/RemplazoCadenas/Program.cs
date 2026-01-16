using System;

class ReemplazoDeCadenas
{
    static void Main(string[] args)
    {
        
        string cadenaOriginal = "La programación abre muchas puertas, es divertida y por momentos se pone difícil";
        
        Console.WriteLine("--- Primer Reemplazo ---");
        Console.WriteLine($"Cadena Principal Original: **{cadenaOriginal}**");
        Console.WriteLine("\n[Paso 1] Ingrese una frase para reemplazar la subcadena \"es divertida\":");
        string fraseReemplazo1 = Console.ReadLine();

        
        
        string nuevaCadena1 = cadenaOriginal.Replace("es divertida", fraseReemplazo1);
        
       
        Console.WriteLine("\n--- Resultados del Primer Cambio ---");
        Console.WriteLine($"Cadena Principal:        **{cadenaOriginal}**");
        Console.WriteLine($"Nueva Cadena Modificada 1: **{nuevaCadena1}**");
        
       
        Console.WriteLine("\n--- Segundo Reemplazo ---");
        Console.WriteLine("[Paso 2] Ingrese una frase para reemplazar la palabra \"difícil\":");
        string fraseReemplazo2 = Console.ReadLine();
        
      
        string nuevaCadena2 = nuevaCadena1.Replace("difícil", fraseReemplazo2);

        
        Console.WriteLine("\n--- Resultados del Segundo Cambio ---");
        Console.WriteLine($"Cadena Final Modificada 2: **{nuevaCadena2}**");
        Console.WriteLine("\nPresione cualquier tecla para terminar...");
        Console.ReadKey();
    }
}