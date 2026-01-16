
using System;


class Program
{
    static void Main()
    {
        Console.WriteLine("=== Calcula de masa corporal IMC ===\n");

        Console.Write("Ingrese el nombre del paciente: ");
        string nombre = Console.ReadLine();

        Console.Write("Ingrese la edad: ");
        int edad = int.Parse(Console.ReadLine());

        Console.Write("Ingrese el sexo (Hombre/Mujer): ");
        string sexo = Console.ReadLine().Trim().ToLower();

        Console.Write("Ingrese el peso en kilogramos (kg): ");
        double peso = double.Parse(Console.ReadLine());

        Console.Write("Ingrese la altura en metros (m): ");
        double altura = double.Parse(Console.ReadLine());

        if (altura <= 0 || peso <= 0)
        {
            Console.WriteLine("\nError: La altura y el peso deben ser mayores que 0.");
            return;
        }

        double imc = peso / (altura * altura);
        string tipo = "";

        if (sexo == "hombre")
        {
            if (imc < 20)
                tipo = "Bajo peso";
            else if (imc >= 20 && imc <= 24.99)
                tipo = "Peso normal";
            else if (imc >= 26 && imc <= 29.99)
                tipo = "Obesidad leve";
            else if (imc >= 30 && imc <= 40)
                tipo = "Obesidad severa";
            else if (imc > 40)
                tipo = "Obesidad muy severa";
        }
        else if (sexo == "mujer")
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
            tipo = "Sexo no válido. Debe ingresar 'Hombre' o 'Mujer'.";
        }

        Console.WriteLine("\n=== Resultados del Paciente ===");
        Console.WriteLine($"Nombre: {nombre}");
        Console.WriteLine($"Edad: {edad} años");
        Console.WriteLine($"Sexo: {sexo}");
        Console.WriteLine($"IMC: {imc:F2}");
        Console.WriteLine($"Clasificación: {tipo}");

        Console.WriteLine("\nPresione una tecla para salir...");
        Console.ReadKey();
    }
}