using System;
using System.Diagnostics.Contracts;

class Estudiante
{
    public string Nombre { get; set; }
    public int Edad { get; set; }
    public string Carrera { get; set; }
    public int Año { get; set; }

    public void CapturarDatos()
    {
        Console.WriteLine("Ingrese el nombre del estudiante");
        Nombre = Console.ReadLine();

        Console.WriteLine("Ingrese la edad del estudiante");
        Edad = int.Parse(Console.ReadLine());

        Console.WriteLine("Ingrese La carrerera del estudiante");
        Carrera = Console.ReadLine();

        Console.WriteLine("Año que cursa");
        Año = int.Parse(Console.ReadLine());
    }

    public void MostrarDatos()
    {
        Console.WriteLine($" Nombre: {Nombre}");
        Console.WriteLine($"Edad : {Edad}");
        Console.WriteLine($"Carrera: {Carrera}");
        Console.WriteLine($"Año que cursa: {Año}");


    }

}
class Materia
{
    public string Nombre { get; set; }
    private double[] Notas = new double[3];
    public double Promedio { get; private set; }
    public string Resultado { get; private set; }
    public bool ValidarMateria()
    {
        return (Nombre == "Ciencias" ||
                Nombre == "Matematicas" ||
                Nombre == "Programacion");
    }
    public void IngresarNotas()
    {
        Console.WriteLine($"\n Ingreso de notas para {Nombre.ToUpper()}---");
        for (int i = 0; i < 2; i++) 
        {
        Notas[i] = LeerNota($"Ingrese nota: {i + 1}:");

        }
        Notas[2] = LeerNota($"Ingrese nota del examen::");
        CalcularPromedio();
    }
    private double LeerNota(string mensaje)
    {
        double nota;
        Console.Write(mensaje);
        while (!double.TryParse(Console.ReadLine(), out nota) || nota < 0 || nota > 10)
        {
            Console.WriteLine("Valor invalido. Ingrese una nota entre 1 y 10");
        }
        return nota;
    }
    private void CalcularPromedio()
    {
        Promedio = (Notas[0] * 0.3) + (Notas[1] * 0.3) + (Notas[2] * 0.4);
        Resultado = Promedio >= 7.0 ? "APROBADO" : "REPROBADO";
    }

    public void MostrarDatos()
    {
        Console.WriteLine("Notas ingresadas :");
        Console.WriteLine($"Nota 1 {Notas[0]}");
        Console.WriteLine($"Nota 2 {Notas[1]}");
        Console.WriteLine($"Examen {Notas[2]}");
        Console.WriteLine($"Promedio final: {Promedio:F2}");
        Console.WriteLine($"Estado: {Resultado}");
    }
}
    class RegistrarNotas{
    static void Main()
    {
        Console.WriteLine("=====REGISTRO DE NOTAS BACHILLERATO");

        Estudiante estudiante = new Estudiante();
        estudiante.CapturarDatos();
        Materia materia = new Materia();
        Console.WriteLine("\n Materias disponibles : Ciencias. Matematicas ,Programacion");
        Console.Write("Seleccione una materia");
        materia.Nombre = Console.ReadLine();

        if (!materia.ValidarMateria())
        {
            Console.WriteLine("\n La materia ingresada no es valida");
            return;
        }
        materia.IngresarNotas();
        Console.WriteLine("\n===RESULTADOS===");
        estudiante.MostrarDatos();
        Console.WriteLine($"Materia   : {materia.Nombre}");
        materia.MostrarDatos();
    }
    
    }