using System;

class Program
{
    static void Main(string[] args)
    {
        // Metodo para insertar
        Console.WriteLine("----------Funcion Insertar------------");
        string nombre = "Juan";
        string apellido = "Perez";
        string nombreCompleto = string.Concat(nombre, " ", apellido);
        Console.WriteLine(nombreCompleto);
        Console.WriteLine("-------------------------------------------------");

        string primaryString = "Hola Mundo";
        string subString = ", ¡Bienvenido!";
        int positionToInsert = 10;
        primaryString = primaryString.Insert(positionToInsert, subString);
        Console.WriteLine("Cadena resultante" + primaryString);
        Console.WriteLine("----------------------------------------------------");

        string nombre1 = "Maria";
        int edad = 30;
        string mensaje = $"Hola mi nombre es {nombre1} y tengo {edad} años.";
        Console.WriteLine(mensaje);
        Console.WriteLine("---------------------------------------------------------");

        // Metodo Borrar
        Console.WriteLine("---------------Borrar-----------------");
        Console.WriteLine("---------------------------------------");
        string textOriginal = " ¡Muy buenos dias a todos, esperemos aprender algo nuevo de programacion!";
        Console.WriteLine(textOriginal);
        Console.WriteLine("\n");

        // 1. Eliminar espacios al principio y al final 
        string sinEspacios = textOriginal.Trim();
        Console.WriteLine("\n");
        Console.WriteLine(sinEspacios);

        // Eliminar caracteres desde una posicion especifica
        // Elimina 5 caracteres empezando en el indice 8
        string parteEliminada = textOriginal.Remove(8, 5);
        Console.WriteLine("\n");
        Console.WriteLine(parteEliminada);

        // 4. Usar expresiones regulares para eliminar patrones complejos
        // Elimina todos los caracteres que no son letras ni espacios
        string sinCaracteresEspeciales = System.Text.RegularExpressions.Regex.Replace(textOriginal, @"[^\w\s]", "");
        Console.WriteLine("\n");
        Console.WriteLine(sinCaracteresEspeciales);

        // funcion continua con borrar

        string primaryString2 = "por momentos la programacion es dificil y es emocionante";
        int posicion = 28;
        int amountString = 14;
        Console.WriteLine(primaryString2);
        Console.WriteLine("\n");

        // Aquí estaba el error → se usaba positionToInsert en vez de posicion
        primaryString2 = primaryString2.Remove(posicion, amountString);

        Console.WriteLine("\n");
        Console.WriteLine("Cadena resultante:" + primaryString2);
        Console.WriteLine("\n");

        Console.WriteLine("---------------funcion cambiar-----------------");
        Console.WriteLine("-------------------------------------------------");
        Console.WriteLine("\n");

        string primaryString3 = "El uso de una variable dentro de un programa se basa en un valor asignado";
        string subString2 = "valor";

        
        primaryString = primaryString3.Replace(subString2, "");

        Console.WriteLine("\n");
        Console.WriteLine("\n");
        Console.WriteLine(primaryString3);
        Console.WriteLine("\n");

        Console.WriteLine("Cadena resultante: " + primaryString);
        Console.WriteLine("-----------------------------------------------------------------------------");

    }
}
