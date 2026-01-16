using System;

namespace EjercicioAnimal
{
    class Program
    {
        static void Main(string[] args)
        {
            // === INSTANCIA 1 ===
            Animal perro1 = new Animal();
            perro1.Nombre = "Rocky";
            perro1.Caracter = "Juguetón";
            perro1.Raza = "Labrador";
            perro1.Tamaño = 0.60f;

            // === INSTANCIA 2 ===
            Animal perro2 = new Animal();
            perro2.Nombre = "Max";
            perro2.Caracter = "Valiente";
            perro2.Raza = "Pastor Alemán";
            perro2.Tamaño = 0.70f;

            // === INSTANCIA 3 ===
            Animal perro3 = new Animal();
            perro3.Nombre = "Luna";
            perro3.Caracter = "Tranquila";
            perro3.Raza = "Poodle";
            perro3.Tamaño = 0.35f;

            // MOSTRAR ATRIBUTOS
            Console.WriteLine("=== PERRO 1 ===");
            Console.WriteLine($"Nombre: {perro1.Nombre}");
            Console.WriteLine($"Carácter: {perro1.Caracter}");
            Console.WriteLine($"Raza: {perro1.Raza}");
            Console.WriteLine($"Tamaño: {perro1.Tamaño} m");
            perro1.Saltar();
            perro1.Comer();
            perro1.Vigilar();
            Console.WriteLine();

            Console.WriteLine("=== PERRO 2 ===");
            Console.WriteLine($"Nombre: {perro2.Nombre}");
            Console.WriteLine($"Carácter: {perro2.Caracter}");
            Console.WriteLine($"Raza: {perro2.Raza}");
            Console.WriteLine($"Tamaño: {perro2.Tamaño} m");
            perro2.Saltar();
            perro2.Comer();
            perro2.Vigilar();
            Console.WriteLine();

            Console.WriteLine("=== PERRO 3 ===");
            Console.WriteLine($"Nombre: {perro3.Nombre}");
            Console.WriteLine($"Carácter: {perro3.Caracter}");
            Console.WriteLine($"Raza: {perro3.Raza}");
            Console.WriteLine($"Tamaño: {perro3.Tamaño} m");
            perro3.Saltar();
            perro3.Comer();
            perro3.Vigilar();
            Console.WriteLine();

            Console.ReadLine();
        }
    }

    // Clase Animal
    class Animal
    {
        public string Nombre { get; set; }
        public string Caracter { get; set; }
        public string Raza { get; set; }
        public float Tamaño { get; set; }   // en metros

        public void Saltar()
        {
            Console.WriteLine("Saltar(): El animal dio un salto ágil mostrando energía y fuerza.");
        }

        public void Comer()
        {
            Console.WriteLine("Comer(): El animal está comiendo su alimento favorito.");
        }

        public void Vigilar()
        {
            Console.WriteLine("Vigilar(): El animal está atento y vigilante ante cualquier movimiento extraño.");
        }
    }
}
