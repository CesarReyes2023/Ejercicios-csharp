
using System;

class Agua
{
    static void Main(string[] args)
    {
        
        const double ALCALDIA = 7.50; // constante para el precion de la alcaldia
        const double MANTENIMIENTO = 6.00; // constante para el matenimiento
        double precioMetro = 0, totalPagar; // Total a pagar con las constantes y el precio de los metros cubivos


        Console.WriteLine("Programa para calcular el recibo del  agua");
        Console.WriteLine("DE 1 A 8 METROS CUBICOS  $ 0.35");
        Console.WriteLine("DE 9 A 15 METROS CUBICOS $ 0.42");
        Console.WriteLine("DE 15 A 21 METROS CUBICOS $0.55");
        Console.WriteLine("DE 22 METROS CUBIcOS A 30 METROS $ 0.75");
        Console.WriteLine("MAS DE 30 METROS CUBICOS A 0.92");
        
        Console.WriteLine("=== SISTEMA DE COBRO DE AGUA ===");
        Console.Write("Ingrese su nombre: ");
        string nombre = Console.ReadLine();

        Console.Write("Ingrese direccion: ");
        string direccion = Console.ReadLine();

        Console.Write("Ingrese la cantidad de metros cúbicos : ");
        double metrosCubicos = Convert.ToDouble(Console.ReadLine());


        if (metrosCubicos > 0 && metrosCubicos<= 8)
        {
            precioMetro = 0.35;
        }
        else if (metrosCubicos > 8 && metrosCubicos <= 15) 

        {
            precioMetro = 0.42;
        }
        else if (metrosCubicos > 15 && metrosCubicos<= 21)
        {
            precioMetro = 0.55;
        }
        else if (metrosCubicos > 21 && metrosCubicos<= 30)
        {
            precioMetro = 0.75;
        }
        else if(metrosCubicos >= 31)
        {
            precioMetro = 0.92;
        }
        else
        {
            precioMetro = 0.92;
        }

        double subtotal = metrosCubicos * precioMetro;
        totalPagar = subtotal + ALCALDIA + MANTENIMIENTO;

      
        Console.WriteLine("\n--- FACTURA DE AGUA ---");
        Console.WriteLine($"Nombre: " + nombre);
        Console.WriteLine("Dirección: " + direccion);
        Console.WriteLine("Consumo: " + metrosCubicos + " m³");
        Console.WriteLine("Precio por m³: $" + precioMetro);
        Console.WriteLine("Subtotal: $" + subtotal);
        Console.WriteLine("Alcaldía: $" + ALCALDIA);
        Console.WriteLine("Mantenimiento: $" + MANTENIMIENTO);
        Console.WriteLine("-------------------------");
        Console.WriteLine("TOTAL A PAGAR: $" + totalPagar);
    }
}