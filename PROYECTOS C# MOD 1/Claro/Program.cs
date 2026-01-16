using System;

class Claro
{
    static void Main(string[] args)
    {
        string nombre, dui, direccion, telefono;
        double precio = 0;
        string plan = "";

        Console.WriteLine("====PLANES CLARO====");
        Console.WriteLine("A: 50 MEGAS + CABLE 200 , 25 CANALES HD PRECIO: $26.99");
        Console.WriteLine("B:100 MEGAS + CABLE+ CANALES HBO , 15 CANALES HD PRECIO: $30.99");
        Console.WriteLine("C: 200 MEGAS + CABLE + VIX Y MAX , 25 CANALES HD PRECIO: $36.99");
        Console.WriteLine("D:SOLO INTERNET : 100 MEGAS,PRECIO 28.99");
        Console.WriteLine("=============================");

        Console.WriteLine("Ingrese el nombre del cliente");
        nombre = Console.ReadLine();
        Console.WriteLine("ingrese el numero de dui del cliente");
        dui = Console.ReadLine();
        Console.WriteLine("ingrese direccion del cliente");
        direccion = Console.ReadLine();
        Console.WriteLine("ingrese numero de telefono del cliente");
        telefono = Console.ReadLine();
        Console.WriteLine("\n Elija  el plan que desea contratar (A, B, C, D)");

        char planElegido = char.ToUpper(Console.ReadKey().KeyChar);
        Console.WriteLine("");

        switch (planElegido)
        {
            case 'A':
                plan = "50 MEGAS + CABLE 200 , 25 CANALES HD PRECIO: $26.99";
                precio = 26.99;
                break;
            case 'B':
                plan = "100 MEGAS + CABLE+ CANALES HBO , 15 CANALES HD PRECIO: $30.99";
                precio = 30.99;
                break;
            case 'C':
                plan = "200 MEGAS + CABLE + VIX Y MAX , 25 CANALES HD PRECIO: $36.99";
                precio = 36.99;
                break;
            case 'D':
                plan = "SOLO INTERNET : 100 MEGAS,PRECIO 28.99";
                precio = 28.99;
                break;
            default:
                Console.WriteLine("Ingrese una opcion valida.");
                return;
        }
        Console.WriteLine("\n====DATOS DEL CLIENTE====");
        Console.WriteLine($"Nombre: {nombre} " );
        Console.WriteLine($"DUI: {dui}");
        Console.WriteLine($"Direccion: {direccion}");
        Console.WriteLine($"Telefono: {telefono}");
        Console.WriteLine($"Plan contratado: {plan}");
        Console.WriteLine($"Precio Mensual: ${precio}");
        Console.WriteLine("==================================");








    }
}