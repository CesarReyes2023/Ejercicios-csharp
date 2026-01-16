using System;
using System.Collections.Generic;

class Paciente
{
    public string Nombre { get; set; }
    public int Edad { get; set; }
    public string Sexo { get; set; }
    public double Peso { get; set; }
    public double Altura { get; set; }

    
    public double CalcularIMC => Peso / (Altura * Altura);

    public string ClasificacionIMC()
    {
        double imc = CalcularIMC;
        string tipo = "";

        if (Sexo.ToLower() == "hombre")
        {
            if (imc < 20)
                tipo = "Bajo peso";
            else if (imc >= 20 && imc <= 24.99)
                tipo = "Peso normal";
            else if (imc > 24.99 && imc <= 29.99)
                tipo = "Obesidad leve";
            else if (imc >= 30 && imc <= 40)
                tipo = "Obesidad severa";
            else if (imc > 40)
                tipo = "Obesidad muy severa";
        }
        else if (Sexo.ToLower() == "mujer")
        {
            if (imc < 20)
                tipo = "Bajo peso";
            else if (imc >= 20 && imc <= 23.99)
                tipo = "Peso normal";
            else if (imc >= 24 && imc <= 28.99)
                tipo = "Obesidad leve";
            else if (imc >= 29 && imc <= 37)
                tipo = "Obesidad severa";
            else if (imc > 37)
                tipo = "Obesidad muy severa";
        }
        else
        {
            tipo = "Sexo no válido";
        }

        return tipo;
    }

    public double PesoIdealMin() =>
        (Sexo.ToLower() == "hombre" || Sexo.ToLower() == "mujer") ? 20 * Altura * Altura : 0;

    public double PesoIdealMax() =>
        Sexo.ToLower() == "hombre" ? 24.99 * Altura * Altura :
        Sexo.ToLower() == "mujer" ? 23.99 * Altura * Altura : 0;

    public string Recomendacion()
    {
        double min = PesoIdealMin();
        double max = PesoIdealMax();

        if (Peso < min)
            return $"Ganar {(min - Peso):F2} kg";
        else if (Peso > max)
            return $"Perder {(Peso - max):F2} kg";
        else
            return "Peso normal";
    }
}

class Program
{
    static void Main()
    {
        List<Paciente> pacientes = new List<Paciente>();
        string continuar;

        do
        {
            Paciente paciente = new Paciente();

            Console.WriteLine("\n=== INGRESAR DATOS DEL PACIENTE ===");
            Console.Write("Nombre: ");
            paciente.Nombre = Console.ReadLine();

            Console.Write("Edad: ");
            paciente.Edad = int.Parse(Console.ReadLine());

            Console.Write("Sexo (Hombre/Mujer): ");
            paciente.Sexo = Console.ReadLine();

            Console.Write("Peso en kilogramos (kg): ");
            paciente.Peso = double.Parse(Console.ReadLine());

            Console.Write("Altura en metros (m): ");
            paciente.Altura = double.Parse(Console.ReadLine());

            if (paciente.Peso <= 0 || paciente.Altura <= 0)
            {
                Console.WriteLine(" Error: La altura y el peso deben ser mayores que 0.");
            }
            else
            {
                pacientes.Add(paciente);
                Console.WriteLine(" Paciente ingresado correctamente.");
            }

            Console.Write("\n¿Deseas agregar otro paciente? (S/N): ");
            continuar = Console.ReadLine().Trim().ToLower();

        } while (continuar == "s");

        // Mostrar resumen
        Console.WriteLine("\n==== RESUMEN DE TODOS LOS PACIENTES ====");
        Console.WriteLine("{0,-20} {1,-5} {2,-8} {3,-6} {4,-20} {5,-20}", 
            "Nombre", "Edad", "Sexo", "IMC", "Clasificación", "Recomendación");

        foreach (var p in pacientes)
        {
            Console.WriteLine("{0,-20} {1,-5} {2,-8} {3,-6:F2} {4,-20} {5,-20}",
                p.Nombre,
                p.Edad,
                p.Sexo,
                p.CalcularIMC,
                p.ClasificacionIMC(),
                p.Recomendacion());
        }

        Console.WriteLine("\nPresiona una tecla para salir...");
        Console.ReadKey();
    }
}
