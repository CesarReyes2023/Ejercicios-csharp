using System;

namespace HerenciaPolimorfismoColores
{
    // Clase base
    class Colores
    {
        public virtual void Combinacion()
        {
            Console.WriteLine("La paleta de colores es muy amplia, pero me gustan los colores vivos.");
        }
    }

    // Subclase 1: TonoSuave
    class TonoSuave : Colores
    {
        // Variables estarán definidas en Main — aquí solo recibimos parámetros
        public string ColorA { get; set; }
        public string ColorB { get; set; }
        public string Mezcla { get; set; }

        public override void Combinacion()
        {
            Console.WriteLine($"{ColorA} más {ColorB} obtenemos {Mezcla}");
        }
    }

    // Subclase 2: TonoFuerte
    class TonoFuerte : Colores
    {
        public string ColorA { get; set; }
        public string ColorB { get; set; }
        public string Mezcla { get; set; }

        public override void Combinacion()
        {
            Console.WriteLine($"{ColorA} más {ColorB} obtenemos {Mezcla}");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            // =====================================
            // Variables definidas en el Main
            // =====================================

            // Para TonoSuave
            string color = "azul";
            string color1 = "verde";
            string mezcla1 = "café";

            // Para TonoFuerte
            string color2 = "amarillo";
            string color3 = "rojo";
            string mezcla2 = "naranja";

            // =====================================
            // Instancias de las subclases
            // =====================================

            TonoSuave suave = new TonoSuave();
            suave.ColorA = color;
            suave.ColorB = color1;
            suave.Mezcla = mezcla1;

            TonoFuerte fuerte = new TonoFuerte();
            fuerte.ColorA = color2;
            fuerte.ColorB = color3;
            fuerte.Mezcla = mezcla2;

            // =====================================
            // Salidas en pantalla usando polimorfismo
            // =====================================

            Console.WriteLine("Salida de Tono Suave:");
            suave.Combinacion();

            Console.WriteLine("\nSalida de Tono Fuerte:");
            fuerte.Combinacion();

            Console.ReadLine();
        }
    }
}
