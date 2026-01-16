using System;

class Examen
{
    public double Nota1 { get; set; }
    public double Nota2 { get; set; }
    public double Nota3 { get; set; }
    public double NotaFinal { get; private set; }

    
    public void CalcularNotaFinal()
    {
        NotaFinal = (Nota1 + Nota2 + Nota3) / 3;
    }
}

class Alumno
{
    public string Nombre { get; set; }
    public string Apellido { get; set; }
    public string Dui { get; set; }
    public double NotaFinal { get; private set; }
    public Examen ExamenAlumno { get; set; }

    
    public void AsignarNotaFinal()
    {
        NotaFinal = ExamenAlumno.NotaFinal;
    }

    
    public void MostrarDatos()
    {
        Console.WriteLine($"\nAlumno: {Nombre} {Apellido}");
        Console.WriteLine($"DUI: {Dui}");
        Console.WriteLine($"Nota Final: {NotaFinal:F2}");
        Console.WriteLine(">> Detalle del Examen:");
        Console.WriteLine($"Nota 1: {ExamenAlumno.Nota1}");
        Console.WriteLine($"Nota 2: {ExamenAlumno.Nota2}");
        Console.WriteLine($"Nota 3: {ExamenAlumno.Nota3}");
        Console.WriteLine($"Promedio: {ExamenAlumno.NotaFinal:F2}");
    }
}

class Program
{
    static void Main()
    {
        Console.Write("¿Cuántos alumnos desea registrar?: ");
        int cantidad = Convert.ToInt32(Console.ReadLine());

       
        Alumno[] alumnos = new Alumno[cantidad];

        for (int i = 0; i < cantidad; i++)
        {
            Console.WriteLine($"\n=== Registro del Alumno #{i + 1} ===");

            alumnos[i] = new Alumno();
            alumnos[i].ExamenAlumno = new Examen();

            
            Console.Write("Nombre: ");
            alumnos[i].Nombre = Console.ReadLine();

            Console.Write("Apellido: ");
            alumnos[i].Apellido = Console.ReadLine();

            Console.Write("DUI: ");
            alumnos[i].Dui = Console.ReadLine();

            
            Console.WriteLine("\n--- Ingreso de Notas ---");
            Console.Write("Nota 1: ");
            alumnos[i].ExamenAlumno.Nota1 = Convert.ToDouble(Console.ReadLine());

            Console.Write("Nota 2: ");
            alumnos[i].ExamenAlumno.Nota2 = Convert.ToDouble(Console.ReadLine());

            Console.Write("Nota 3: ");
            alumnos[i].ExamenAlumno.Nota3 = Convert.ToDouble(Console.ReadLine());

           
            alumnos[i].ExamenAlumno.CalcularNotaFinal();
            alumnos[i].AsignarNotaFinal();
        }

       
        Console.WriteLine("\n\n=== LISTA DE ALUMNOS Y SUS EXÁMENES ===");
        foreach (var alumno in alumnos)
        {
            alumno.MostrarDatos();
        }

        Console.WriteLine("\nFin del programa...");
    }
}
