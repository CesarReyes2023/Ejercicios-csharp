using System;

namespace BibliotecaPOO
{
    class Program
    {
        static void Main(string[] args)
        {
            // Crear un libro dentro de la biblioteca
            Libro libro1 = new Libro();
            libro1.Nombre = "La Tregua";
            libro1.Autor = "Mario Benedetti";
            libro1.Edicion = "Edición Alfaguara 1992";
            libro1.Genero = "Novela Narrativa";

            // Mandamos a llamar los metodos de salida utilizando interpolacion 
            Console.WriteLine("=== INFORMACIÓN DEL LIBRO ===");
            Console.WriteLine($"Nombre: {libro1.Nombre}");
            Console.WriteLine($"Autor: {libro1.Autor}");
            Console.WriteLine($"Edición: {libro1.Edicion}");
            Console.WriteLine($"Género: {libro1.Genero}");
            Console.WriteLine();

            // proseguimos a invocar los metodos
            libro1.Leer();
            libro1.Compartir();
            libro1.Archivarlo();

            Console.ReadLine();
        }
    }

    // Creamos la Clase Biblioteca la cual es representada con la clase Libro
    class Libro
    {
        public string Nombre { get; set; }
        public string Autor { get; set; }
        public string Edicion { get; set; }
        public string Genero { get; set; }

        public void Leer()
        {
            Console.WriteLine("Leer(): Lo lei porque buscaba una historia sencilla de amor como un respiro de medio rutina");
        }

        public void Compartir()
        {
            Console.WriteLine("Compartir(): Lo comparti porque es un libro que toca a cualquiera y deja una reflexion que merece llegar a mas personas.");
        }

        public void Archivarlo()
        {
            Console.WriteLine("Archivarlo(): El libro fue devuelto y archivado en su estante correspondiente dentro de la biblioteca.");
        }
    }
}
