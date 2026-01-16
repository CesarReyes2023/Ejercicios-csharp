using System;

class Program
{
    static void Main(string[] args)
    {
        Console.Write("VALIDACIÓN PERSONALIZADA");

        // Bucle para permitir pruebas
        while (true)
        {
            Console.Write("\nIngrese un dato (o escriba 'salir' para terminar): ");
            string entrada = Console.ReadLine();

            if (entrada.ToLower() == "salir")
            {
                break;
            }

            try
            {
                // Llamamos el método de validación
                ProcesarDato(entrada);
            }
            catch (DatoNoValidoException ex)
            {
                // Excepción personalizada
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"\nERROR DETECTADO: {ex.Message}");
                Console.WriteLine("Por favor, ingrese un dato válido.");
                Console.ResetColor();
            }
            catch (Exception ex)
            {
                // Excepción general
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine($"\n[Error General] Ocurrió un error inesperado: {ex.Message}");
                Console.ResetColor();
            }
        }
    }

    public static void ProcesarDato(string dato)
    {
        if (string.IsNullOrWhiteSpace(dato))
        {
            throw new DatoNoValidoException("El dato ingresado está vacío o es inválido.");
        }

        // Si es válido
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine($"\nDato válido: '{dato.Trim()}' procesado exitosamente.");
        Console.ResetColor();
    }
}


public class DatoNoValidoException : Exception
{
    public DatoNoValidoException()
        : base("Dato no válido.") { }

    public DatoNoValidoException(string mensaje)
        : base(mensaje) { }
}
