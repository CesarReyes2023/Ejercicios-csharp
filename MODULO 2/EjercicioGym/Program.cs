using System;

namespace Gimnacio
{
    class Program
    {
        static void Main(string[] args)
        {
            // Crear instancia de la clase Deportista
            Deportista deportista1 = new Deportista();
            deportista1.nombre = "Cesar";
            deportista1.apellido = "Reyes";
            deportista1.direccion = "Planes de Renderos KM 8 1/2 Casa De Piedra";
            deportista1.edad = 30;
            deportista1.estatura = 1.75f;
            deportista1.peso = 72.5f;

            // Mostrar atributos
            Console.WriteLine($"Nombre: {deportista1.nombre}") ;
            Console.WriteLine($"Apellido: {deportista1.apellido}  ") ;
            Console.WriteLine($"Dirección: {deportista1.direccion} " );
            Console.WriteLine($"Edad: {deportista1.edad}" );
            Console.WriteLine($"Estatura en Metros: {deportista1.estatura} " );
            Console.WriteLine($"Peso KG: {deportista1.peso} " );

            // Invocar métodos de la clase
            deportista1.correr();
            deportista1.saltar();
            deportista1.caminar();
            deportista1.levantarpeso();
            deportista1.nadar();

            Console.ReadLine();
        }
    }

    // Definición de la clase Deportista (gym)
    class Deportista
    {
        public string nombre = "";
        public string apellido = "";
        public string direccion = "";
        public int edad = 0;
        public float estatura = 0.0f;
        public float peso = 0.0f;

        public void correr()
        {
            Console.WriteLine("Tonifica las piernas y permite mejorar el estado físico y el ritmo cardiaco.");
        }

        public void saltar()
        {
            Console.WriteLine("El saltar ayuda a fortalecer los músculos y mejora la coordinación.");
        }

        public void caminar()
        {
            Console.WriteLine("Caminar es un excelente ejercicio para mantener la salud cardiovascular.");
        }

        public void levantarpeso()
        {
            Console.WriteLine("Levantar peso aumenta la fuerza muscular y desarrolla masa corporal.");
        }

        public void nadar()
        {
            Console.WriteLine("Nadar ejercita todo el cuerpo y mejora la resistencia física.");
        }
    }
}


     
