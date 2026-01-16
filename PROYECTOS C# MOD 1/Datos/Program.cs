using System;

class Datos()
{
    static void Main(string[] args)
    {

        int edad, telefono;
        string nombre, apellido, direccion;

        Console.WriteLine("Datos de un empleado");
        Console.WriteLine("");
        Console.WriteLine("ingrese el nombre");
        nombre = Console.ReadLine();
        Console.WriteLine("ingrese apellido");
        apellido = Console.ReadLine();
        Console.WriteLine("ingrese edad");
        edad = int.Parse(Console.ReadLine());
        Console.WriteLine("Ingrese direccion");
        direccion = Console.ReadLine();
        Console.WriteLine("Ingrese numero de telefono");
        telefono = int.Parse(Console.ReadLine());
        Console.WriteLine("");
        Console.WriteLine("DATOS DEL EMPLEADO");
        Console.WriteLine("");
        Console.WriteLine("EL NOMBRE Y APELLIDO ES:" + nombre + apellido);
        Console.WriteLine("");
        Console.WriteLine("LA DIRECCION ES:" + direccion);
        Console.WriteLine("");
        Console.WriteLine("EL NUMERO DE TELEFONO ES:" + telefono);
        


    }
}
