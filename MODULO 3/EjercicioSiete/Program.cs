using System;

namespace EjercicioSiete
{
    // 1. CLASE ABSTRACTA BASE
    public abstract class dictado
    {
        // Método virtual que permite ser sobreescrito por las subclases
        public virtual void mensaje()
        {
            Console.WriteLine("El arte de programar en diferentes lenguajes es una bendición ya que ayuda a comprender la forma de entender la vida.");
        }
    }

    // 2. PRIMERA SUBCLASE (Correccion1)
    public class Correccion1 : dictado
    {
        // Sobreescribimos el método original con el nuevo texto
        public override void mensaje()
        {
            Console.WriteLine("El arte de conocer diferentes lenguajes de programación es una bendición ya que ayuda a la forma de entender la vida.");
        }
    }

    // 3. SEGUNDA SUBCLASE (Correccion2)
    public class Correccion2 : dictado
    {
        // Sobreescribimos el método original con el segundo texto solicitado
        public override void mensaje()
        {
            Console.WriteLine("saben que, el que no aprende a programar en c#, u otro lenguaje le costara la vida.");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== EJERCICIO N° 7: SOBREESCRITURA DE MÉTODOS ===\n");

            // Creamos la instancia de la primera corrección
            dictado c1 = new Correccion1();
            Console.Write("Salida Correccion1: ");
            c1.mensaje(); // Llama al método sobreescrito de la subclase 1

            // Creamos la instancia de la segunda corrección
            dictado c2 = new Correccion2();
            Console.Write("\nSalida Correccion2: ");
            c2.mensaje(); // Llama al método sobreescrito de la subclase 2

            Console.WriteLine("\n================================================");
            Console.WriteLine("Presione cualquier tecla para salir...");
            Console.ReadKey();
        }
    }
}