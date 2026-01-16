using System;
using System.Linq;

class OperacionesAvanzadas
{
    static void Main(string[] args)
    {
        string texto1 =
            "Entonces apareció el zorro:\n" +
            "-¡Buenos días! -dijo el zorro.\n" +
            "-¡Buenos días! -respondió cortésmente el Principito que se volteó pero no vio nada.\n" +
            "-Estoy aquí, bajo el manzano -dijo la voz.\n" +
            "-¿Quién eres tú? -preguntó el Principito-. ¡Qué bonito eres!\n" +
            "-Soy un zorro -dijo el zorro.\n" +
            "-Ven a jugar conmigo -le propuso el Principito-, ¡estoy tan triste!\n" +
            "-No puedo jugar contigo -dijo el zorro-, no estoy domesticado.\n" +
            "-¡Ah, perdón! -dijo el Principito.\n" +
            "Pero después de una breve reflexión, añadió:\n" +
            "-¿Qué significa “domesticar”?\n" +
            "-Tú no eres de aquí -dijo el zorro- ¿qué buscas?\n" +
            "-Busco a los hombres -le respondió el Principito-. ¿Qué significa “domesticar”?\n" +
            "-Los hombres -dijo el zorro- tienen escopetas y cazan. ¡Es muy molesto! Pero también crían gallinas. Es lo único que les interesa. ¿Tú buscas gallinas?\n" +
            "\n" +
            "-No -dijo el Principito-. Busco amigos. ¿Qué significa “domesticar”? -volvió a preguntar el Principito.";

        Console.WriteLine("--- Texto Original (texto1) ---");
        Console.WriteLine(texto1);
        Console.WriteLine("------------------------------\n");

        ContarPalabras(texto1);
        Console.WriteLine("------------------------------\n");

        texto1 = ReemplazarSubcadena(texto1, "dijo", "expreso");
        Console.WriteLine("--- Texto después de reemplazar 'dijo' por 'expreso' ---");
        Console.WriteLine(texto1);
        Console.WriteLine("------------------------------\n");

        texto1 = ReemplazarSubcadena(texto1, "zorro", "desconfiado");
        Console.WriteLine("--- Texto después de reemplazar 'zorro' por 'desconfiado' ---");
        Console.WriteLine(texto1);
        Console.WriteLine("------------------------------\n");

        BuscarPosicionSubcadena(texto1);
        Console.WriteLine("------------------------------\n");

        ExtraerSubcadena(texto1);
        Console.WriteLine("------------------------------\n");
    }

    static void ContarPalabras(string texto)
    {
        char[] delimitadores = { ' ', ',', '.', '!', '?', '-', ':', ';', '\n' };
        int conteo = texto.Split(delimitadores, StringSplitOptions.RemoveEmptyEntries).Length;
        Console.WriteLine($" 1. Conteo de palabras: El texto1 tiene un total de **{conteo}** palabras.");
    }

    static string ReemplazarSubcadena(string texto, string original, string reemplazo)
    {
        return texto.Replace(original, reemplazo);
    }

    static void BuscarPosicionSubcadena(string texto)
    {
        string subcadena = "¡estoy tan triste!";
        int posicion = texto.IndexOf(subcadena);

        Console.Write($"4. Posición de la subcadena '{subcadena}' : ");
        Console.WriteLine($"El índice de inicio es **{posicion}**.");
    }

    static void ExtraerSubcadena(string texto)
    {
        // Buscar automáticamente la frase después de reemplazos
        string fraseObjetivo = "Los hombres -expreso el desconfiado- tienen escopetas y cazan. ¡Es muy molesto! Pero también crían gallinas. Es lo único que les interesa. ¿Tú buscas gallinas?";

        int indiceInicio = texto.IndexOf(fraseObjetivo);

        if (indiceInicio == -1)
        {
            Console.WriteLine(" Error: La frase objetivo para la extracción no fue encontrada.");
            return;
        }

        string subcadenaExtraida = texto.Substring(indiceInicio);

        int coordenadaX = 5;
        int coordenadaY = 25;

        if (coordenadaY < Console.WindowHeight)
            Console.SetCursorPosition(coordenadaX, coordenadaY);

        Console.WriteLine("5. Extracción de subcadena (desde índice):");
        Console.WriteLine(subcadenaExtraida);

        Console.WriteLine($"\n[INFO] La frase comienza en el índice **{indiceInicio}** y se imprimió en ({coordenadaX}, {coordenadaY}).");
    }
}
