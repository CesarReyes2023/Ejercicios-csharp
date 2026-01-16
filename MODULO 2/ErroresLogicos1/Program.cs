using System;

class Program
{
    static void Main()
    {
        // Bloque try: contiene el codigo que podria generar una excepcion
        try
        {
            
            int a =10;
            int b =0;
            // Codigo que puede causar un error, como division por cero
            int resultado = a / b;
        }
        // Bloque catch: maneja el tipo especifico de excepcion (ej. DivideByZeroException)
        catch (DivideByZeroException ex)
        {
            // Muestra un mensaje de error si ocurre la excepcion
            Console.WriteLine($"Error ¡No se puede dividir entre cero !{ex.Message}");
            //Opcional: lanzar una excepcion mas especifica o relanzar
            // throw new ArgumentOutRangeException("El divisor no puede ser cero", ex);
        }
        // Bloque finally: (Opcional) se ejecuta siempre. haya o no excepcion
        finally
        {
            Console.WriteLine("La operacion se ha intentado");
        }
    }    
}
 
