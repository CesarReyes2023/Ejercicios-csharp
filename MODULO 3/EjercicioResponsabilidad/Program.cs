using System;

public class Marca
{
    public string Modelo { get; set; }
    public string Tecnologia { get; set; }
    public string Generacion { get; set; }

    // Método para guardar tecnología
    public bool GuardarTecnologia(Marca marca)
    {
        // Validación: marca y generación no deben ser nulas o vacías
        if (string.IsNullOrEmpty(marca.Modelo) || string.IsNullOrEmpty(marca.Generacion))
        {
            return false;
        }

        // Aquí iría la lógica de persistencia en base de datos si existiera
        Console.WriteLine($"Tecnología {marca.Tecnologia} del modelo {marca.Modelo} guardada correctamente.");
        return true;
    }
}

public class Program
{
    public static void Main(string[] args)
    {
        // Variables de entrada
        string modelo = "IBM";
        string tecnologia = "Pentium i9";
        string generacion = "12th generación";

        // Crear objeto Marca
        Marca miMarca = new Marca
        {
            Modelo = modelo,
            Tecnologia = tecnologia,
            Generacion = generacion
        };

        // Variable de salida: validar y guardar
        bool exito = miMarca.GuardarTecnologia(miMarca);

        if (exito)
        {
            // Mostrar datos
            Console.WriteLine("Datos guardados:");
            Console.WriteLine($"Modelo: {miMarca.Modelo}");
            Console.WriteLine($"Tecnología: {miMarca.Tecnologia}");
            Console.WriteLine($"Generación: {miMarca.Generacion}");
        }
        else
        {
            Console.WriteLine("No se pudo guardar la tecnología. Verifique los datos.");
        }
    }
}
