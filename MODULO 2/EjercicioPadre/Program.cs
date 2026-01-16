using System;

namespace HerenciaPolimorfismo
{
    // Clase Padre
    class Padre
    {
        public virtual void Obligaciones()
        {
            Console.WriteLine("Pago de recibos, mantenimiento del hogar, alimentación y gastos de educación.");
        }
    }

    // Subclase Hijo
    class Hijo : Padre
    {
        public override void Obligaciones()
        {
            Console.WriteLine("Yo cubriré los gastos de alimentación y gastos de educación.");
        }
    }

    // Subclase Hija
    class Hija : Padre
    {
        public override void Obligaciones()
        {
            Console.WriteLine("Yo cubriré los gastos de pago de recibos y mi alimentación.");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            // Instancias de las subclases
            Padre hijo = new Hijo();
            Padre hija = new Hija();

            Console.WriteLine("Obligaciones del Hijo:");
            hijo.Obligaciones();

            Console.WriteLine("\nObligaciones de la Hija:");
            hija.Obligaciones();

            Console.ReadLine();
        }
    }
}

