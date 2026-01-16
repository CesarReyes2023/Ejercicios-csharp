using System;

class Program
{
    public static void Main(string[] args)
    {
        Console.WriteLine("===Calcula el indice de masa corporal===\n");
        Console.WriteLine("Ingrese datos del paciente");
        Console.Write("Ingrese nombre del paciente: ");
        string nombre = Console.ReadLine();
        Console.Write("Ingrese edad del paciente: ");
        int edad = int.Parse(Console.ReadLine());
        Console.Write("Ingrese sexo del paciente (hombre/mujer): ");
        string sexo = Console.ReadLine();

        Console.Write("Ingrese el peso en Kilogramos (KG): ");
        double peso = double.Parse(Console.ReadLine());

        Console.Write("Ingrese altura en metros: ");
        double altura = double.Parse(Console.ReadLine());

        double masa = peso / (altura * altura);
        string tipo = "";

        if (sexo == "hombre")
        {
            if (masa < 20) tipo = "Bajo peso";
            else if (masa >= 20 && masa <= 24.99) 
            tipo = "Peso normal";
            else if (masa >= 26 && masa <= 29.99) 
            tipo = "Obesidad leve"; 
            else if (masa >= 30 && masa <= 40) 
            tipo = "Obesidad severa";
            else if (masa > 40) 
            tipo = "Obesidad muy severa";
        }
        else if (sexo == "mujer")
        {
            if (masa < 20) 
            tipo = "Bajo peso";
            else if (masa >= 20 && masa <= 23.99) 
            tipo = "Peso normal";
            else if (masa >= 24 && masa <= 28.99) 
            tipo = "Obesidad leve";
            else if (masa >= 29 && masa <= 37) 
            tipo = "Obesidad severa";
            else if (masa > 37) 
            tipo = "Obesidad muy severa";
        }
        else
        {
            tipo = "Sexo no válido. Debe ingresar Hombre o Mujer.";
        }

        Console.WriteLine("\n=== Resultados del Paciente ===");
        Console.WriteLine($"Nombre: {nombre}");
        Console.WriteLine($"Edad: {edad} años");
        Console.WriteLine($"Sexo: {sexo}");
        Console.WriteLine($"IMC: {masa:F2}");
        Console.WriteLine($"Clasificación IMC: {tipo}");
    }
}