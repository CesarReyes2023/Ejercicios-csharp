using System;

public struct Empleado
{
    public string Nombre;
    public string Apellido;
    public int Edad;
    public string EstadoCivil;
    public string AreaLabores;
}

public class Programa
{
    public static void Main(string[] args)
    {
        
        Empleado[] listaEmpleados = new Empleado[6];

        
        listaEmpleados[0].Nombre = "Carlos";
        listaEmpleados[0].Apellido = "Ramírez";
        listaEmpleados[0].Edad = 28;
        listaEmpleados[0].EstadoCivil = "Soltero";
        listaEmpleados[0].AreaLabores = "Contabilidad";

        listaEmpleados[1].Nombre = "María";
        listaEmpleados[1].Apellido = "Lopez";
        listaEmpleados[1].Edad = 34;
        listaEmpleados[1].EstadoCivil = "Casada";
        listaEmpleados[1].AreaLabores = "Recursos Humanos";

        listaEmpleados[2].Nombre = "José";
        listaEmpleados[2].Apellido = "Hernández";
        listaEmpleados[2].Edad = 40;
        listaEmpleados[2].EstadoCivil = "Soltero";
        listaEmpleados[2].AreaLabores = "Sistemas";

        listaEmpleados[3].Nombre = "Ana";
        listaEmpleados[3].Apellido = "Martínez";
        listaEmpleados[3].Edad = 29;
        listaEmpleados[3].EstadoCivil = "Casada";
        listaEmpleados[3].AreaLabores = "Ventas";

        listaEmpleados[4].Nombre = "Luis";
        listaEmpleados[4].Apellido = "Pérez";
        listaEmpleados[4].Edad = 31;
        listaEmpleados[4].EstadoCivil = "Soltero";
        listaEmpleados[4].AreaLabores = "Bodega";

        listaEmpleados[5].Nombre = "Sofía";
        listaEmpleados[5].Apellido = "Gómez";
        listaEmpleados[5].Edad = 26;
        listaEmpleados[5].EstadoCivil = "Soltera";
        listaEmpleados[5].AreaLabores = "Atención al cliente";

        
        for (int i = 0; i < listaEmpleados.Length; i++)
        {
            Console.WriteLine($"Empleado {i + 1}:");
            Console.WriteLine($" Nombre: {listaEmpleados[i].Nombre}");
            Console.WriteLine($" Apellido: {listaEmpleados[i].Apellido}");
            Console.WriteLine($" Edad: {listaEmpleados[i].Edad}");
            Console.WriteLine($" Estado Civil: {listaEmpleados[i].EstadoCivil}");
            Console.WriteLine($" Área de Labores: {listaEmpleados[i].AreaLabores}");
            Console.WriteLine("--------------------------------------------");
        }
    }
}