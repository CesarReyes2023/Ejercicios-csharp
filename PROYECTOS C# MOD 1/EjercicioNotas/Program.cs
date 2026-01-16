using System;

internal class EstudianteNotas
{
    public static void Main(string[] args)
    {
        Console.WriteLine("DATOS DEL ESTUDIANTE");

        Console.WriteLine("Ingrese nombre del estudiante");
        string nombre = Console.ReadLine();
        Console.WriteLine("Ingrese edad del estudiante");
        int edad = int.Parse(Console.ReadLine());
        Console.WriteLine("Ingrese Carrera del estudiante");
        string carrera = Console.ReadLine();
        Console.WriteLine("Ingrese año que cursa");
        int año = int.Parse(Console.ReadLine());

        Console.WriteLine("\nMaterias:");
        Console.WriteLine("Ciencias");
        Console.WriteLine("Matematicas");
        Console.WriteLine("Programacion");
        Console.WriteLine("Seleccione una Materia");
        string materia = Console.ReadLine();

        double[] notas = new double[3];
        double promedio = 0;
        string resultado = "";

        if (materia == "Ciencias")
        {
            Console.WriteLine("Ingrese de notas de la materia de ciencias---");
            Console.Write("Ingrese la nota 1:");
            notas[0] = double.Parse(Console.ReadLine());
            Console.Write("Ingrese la nota 2:");
            notas[1] = double.Parse(Console.ReadLine());
            Console.WriteLine("Ingrese la nota del examen");
            notas[2] = double.Parse(Console.ReadLine());

            promedio = (notas[0] * 0.3) + (notas[1] * 0.3) + (notas[2] * 0.4);
        }
        if (materia == "Matematicas")
        {
            Console.WriteLine("Ingrese las notas de la materia matematicas---");
            Console.WriteLine("Ingrese la nota 1:");
            notas[0] = double.Parse(Console.ReadLine());
            Console.Write("Ingrese la nota 2:");
            notas[1] = double.Parse(Console.ReadLine());
            Console.Write("Ingrese la nota 3:");

            promedio = (notas[0] * 0.3) + (notas[1] * 0.3) + (notas[2] * 0.4);


        }

        if (materia == "Programacion")
        {
            Console.WriteLine("Ingrese notas de la materia de programacion---");
            Console.Write("Ingrese la nota 1:");
            notas[0] = double.Parse(Console.ReadLine());
            Console.Write("Ingrese la nota 2:");
            notas[1] = double.Parse(Console.ReadLine());
            Console.Write("Ingrese la nota 3:");
            notas[2] = double.Parse(Console.ReadLine());

            promedio = (notas[0] * 0.3) + (notas[1] * 0.3) + (notas[2] * 0.4);
        }

        if (materia != "Ciencias" && materia != "Matematicas" && materia != "Matematicas" && materia != "Programacion" && materia != "Programacion")

        {
            Console.WriteLine("\n ===Ingrese una entrada valida===");
            return;

        }
        if (promedio >= 7.0)
        {
            resultado = "APROBADO";
        }
        if (promedio <= 7.0)
        {
            resultado = "REPROBADO";
        }

        Console.WriteLine("\n ===Resultados finales===");
        Console.WriteLine($"Nombre : {nombre}");
        Console.WriteLine($"Edad  : {edad}");
        Console.WriteLine($"Carrera : {carrera}");
        Console.WriteLine($"Carrera : {año}");
        Console.WriteLine($"Materia : {materia}" );
        
        Console.WriteLine("Notas ingresadas" );
        Console.WriteLine($"Nota 1 : {notas[0]}");
        Console.WriteLine($"Nota 2 : {notas[1]}");
        Console.WriteLine($"Nota 3 : {notas[2]}");

        Console.WriteLine($"Promedio final del estudiante : {promedio:F2}");
        Console.WriteLine($"Resultado final del estudiante : {resultado}");
    


    }
}
