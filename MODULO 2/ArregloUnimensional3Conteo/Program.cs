using System;

class ProgramaConteoPalabras
{
    static void Main()
    {
        Console.WriteLine("=== CONTEO DE PALABRAS ===\n");

        string texto1 = @"La libertad de cátedra es el derecho de los docentes a enseñar e investigar libremente dentro
de su área de conocimiento, sin temor a represalias, aunque con límites éticos y pedagógicos.
Un texto argumentativo puede defender su importancia como garantía para la
formación integral de los estudiantes y la autonomía universitaria.";

        string texto2 = @"El primer argumento a favor de la libertad de cátedra es que es el motor fundamental
de la investigación y la innovación. Al permitir que los docentes exploren cualquier
tema de interés, sin coartar sus ideas por presiones ideológicas, científicas o políticas,
se fomenta un ambiente de descubrimiento y avance del conocimiento. Un profesor
puede abordar temas polémicos o controversiales, como diferentes modelos de
desarrollo económico o teorías sobre el cambio climático, no para imponer una visión,
sino para que los estudiantes comprendan el debate y la pluralidad de enfoques
existentes.";

      
        Console.WriteLine("Texto 1:");
        ContarPalabras(texto1);

        Console.WriteLine("\nTexto 2:");
        ContarPalabras(texto2);
    }

    static void ContarPalabras(string texto)
    {
        
        char[] delimitadores = { ' ', ',', '.', ';', ':', '\n', '\r', '\t' };

        
        string[] palabras = texto.Split(delimitadores, StringSplitOptions.RemoveEmptyEntries);

        Console.WriteLine($"Cantidad total de palabras: {palabras.Length}");

        
        Console.WriteLine("Primeras 10 palabras:");
        for (int i = 0; i < palabras.Length && i < 10; i++)
        {
            Console.Write(palabras[i] + " ");
        }
        Console.WriteLine();
    }
}
