using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

public class Empleado
{
    public int Id { get; set; }
    public string Nombre { get; set; }
    public int Edad { get; set; }
    public string Puesto { get; set; }
    public double Salario { get; set; }
}

public class Program
{
    private static List<Empleado> empleados = new List<Empleado>();
    private static int siguienteId = 1;
    private static string archivoDatos = "empleados.json";

    public static void Main(string[] args)
    {
        CargarDatos();
        bool salir = false;

        while (!salir)
        {
            Console.WriteLine("\n--- CRUD EMPLEADOS ---");
            Console.WriteLine("1. Crear Empleado");
            Console.WriteLine("2. Mostrar Empleados");
            Console.WriteLine("3. Actualizar Empleado");
            Console.WriteLine("4. Eliminar Empleado");
            Console.WriteLine("5. Salir");
            Console.Write("Seleccione una opción: ");

            string opcion = Console.ReadLine();

            switch (opcion)
            {
                case "1":
                    CrearEmpleado();
                    break;
                case "2":
                    MostrarEmpleados();
                    break;
                case "3":
                    ActualizarEmpleado();
                    break;
                case "4":
                    EliminarEmpleado();
                    break;
                case "5":
                    salir = true;
                    GuardarDatos();
                    break;
                default:
                    Console.WriteLine("Opción inválida.");
                    break;
            }
        }
    }

    

    private static void CrearEmpleado()
    {
        Console.Write("Nombre: ");
        string nombre = Console.ReadLine();

        Console.Write("Edad: ");
        if (!int.TryParse(Console.ReadLine(), out int edad))
        {
            Console.WriteLine("Edad inválida.");
            return;
        }

        Console.Write("Puesto: ");
        string puesto = Console.ReadLine();

        Console.Write("Salario: ");
        if (!double.TryParse(Console.ReadLine(), out double salario))
        {
            Console.WriteLine("Salario inválido.");
            return;
        }

        empleados.Add(new Empleado
        {
            Id = siguienteId++,
            Nombre = nombre,
            Edad = edad,
            Puesto = puesto,
            Salario = salario
        });

        Console.WriteLine("Empleado creado correctamente.");
        GuardarDatos();
    }

    private static void MostrarEmpleados()
    {
        if (empleados.Count == 0)
        {
            Console.WriteLine("No hay empleados registrados.");
            return;
        }

        Console.WriteLine("\n--- LISTA DE EMPLEADOS ---");
        foreach (var e in empleados)
        {
            Console.WriteLine(
                $"ID: {e.Id} | Nombre: {e.Nombre} | Edad: {e.Edad} | Puesto: {e.Puesto} | Salario: {e.Salario:C}"
            );
        }
    }

    private static void ActualizarEmpleado()
    {
        Console.Write("Ingrese el ID del empleado: ");
        if (!int.TryParse(Console.ReadLine(), out int id))
        {
            Console.WriteLine("ID inválido.");
            return;
        }

        var empleado = empleados.FirstOrDefault(e => e.Id == id);
        if (empleado == null)
        {
            Console.WriteLine("Empleado no encontrado.");
            return;
        }

        Console.Write("Nuevo nombre (ENTER para no cambiar): ");
        string nombre = Console.ReadLine();
        if (!string.IsNullOrEmpty(nombre))
            empleado.Nombre = nombre;

        Console.Write("Nueva edad (ENTER para no cambiar): ");
        string edadStr = Console.ReadLine();
        if (!string.IsNullOrEmpty(edadStr) && int.TryParse(edadStr, out int edad))
            empleado.Edad = edad;

        Console.Write("Nuevo puesto (ENTER para no cambiar): ");
        string puesto = Console.ReadLine();
        if (!string.IsNullOrEmpty(puesto))
            empleado.Puesto = puesto;

        Console.Write("Nuevo salario (ENTER para no cambiar): ");
        string salarioStr = Console.ReadLine();
        if (!string.IsNullOrEmpty(salarioStr) && double.TryParse(salarioStr, out double salario))
            empleado.Salario = salario;

        Console.WriteLine("Empleado actualizado correctamente.");
        GuardarDatos();
    }

    private static void EliminarEmpleado()
    {
        Console.Write("Ingrese el ID del empleado a eliminar: ");
        if (!int.TryParse(Console.ReadLine(), out int id))
        {
            Console.WriteLine("ID inválido.");
            return;
        }

        var empleado = empleados.FirstOrDefault(e => e.Id == id);
        if (empleado == null)
        {
            Console.WriteLine("Empleado no encontrado.");
            return;
        }

        empleados.Remove(empleado);
        Console.WriteLine("Empleado eliminado correctamente.");
        GuardarDatos();
    }

    

    private static void GuardarDatos()
    {
        string json = JsonSerializer.Serialize(
            empleados,
            new JsonSerializerOptions { WriteIndented = true }
        );
        File.WriteAllText(archivoDatos, json);
    }

    private static void CargarDatos()
    {
        if (File.Exists(archivoDatos))
        {
            string json = File.ReadAllText(archivoDatos);
            empleados = JsonSerializer.Deserialize<List<Empleado>>(json) ?? new List<Empleado>();

            if (empleados.Count > 0)
                siguienteId = empleados.Max(e => e.Id) + 1;
        }
    }
}
