using System;
using CalculadoraPro.Models;
using CalculadoraPro.Helpers;

namespace CalculadoraPro
{
    class Program
    {
        static void Main(string[] args)
        {
            // 1. CONSTANTES (Requisito)
            const int S1 = 10, S2 = 10, S3 = 10;
            const int R1 = 50, R2 = 20;
            const double B1 = 2.5, E1 = 3; // Ejemplo con punto

            Console.WriteLine("--- PRUEBAS CON CONSTANTES ---");
            new Suma { Numero1 = S1, Numero2 = S2, Numero3 = S3 }.Resultado();
            new Resta { Numero1 = R1, Numero2 = R2 }.Resultado();
            new Potencia { BaseNumero = B1, Exponente = E1 }.Resultado();

            Console.WriteLine("\n--- INGRESO POR TECLADO ---");

            // SUMA
            Suma s = new Suma();
            s.Numero1 = InputHelper.LeerEnteroPositivo("Suma - Ingrese n1: ");
            s.Numero2 = InputHelper.LeerEnteroPositivo("Suma - Ingrese n2: ");
            s.Numero3 = InputHelper.LeerEnteroPositivo("Suma - Ingrese n3: ");
            s.Resultado();

            // RESTA
            Resta r = new Resta();
            r.Numero1 = InputHelper.LeerEnteroPositivo("\nResta - Ingrese n1: ");
            r.Numero2 = InputHelper.LeerEnteroPositivo("Resta - Ingrese n2: ");
            r.Resultado();

            // POTENCIA (Acepta decimales)
            Potencia p = new Potencia();
            p.BaseNumero = InputHelper.LeerDouble("\nPotencia - Ingrese base (ej: 5.5): ");
            p.Exponente = InputHelper.LeerDouble("Potencia - Ingrese exponente (ej: 2): ");
            p.Resultado();

            Console.WriteLine("\nPresione ENTER para salir...");
            Console.ReadLine();
        }
    }
}