using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== RECIBO DE PAGO DE CRÉDITO HIPOTECARIO DEL BANCO VIVIENDA FELIZ ===\n");

        
        Console.Write("Ingrese el ID del cliente : ");
        string idCliente = Console.ReadLine();

        
        double montoPrestamo = 0;
        double cuota = 0;

        
        if (idCliente == "98704941")
        {
            montoPrestamo = 15000;
            cuota = 250;
        }
        else if (idCliente == "98704942")
        {
            montoPrestamo = 25000;
            cuota = 417;
        }
        else if (idCliente == "98704943")
        {
            montoPrestamo = 17500;
            cuota = 292;
        }
        else if (idCliente == "98704944")
        {
            montoPrestamo = 28000;
            cuota = 466;
        }
        else
        {
            Console.WriteLine("\n EL ID INGRESADO NO ES VALIDO. POR FAVOR INGRESE EL ID NUEVAMENTE.");
            return;
        }

        
        Console.Write("Ingrese el nombre completo del cliente: ");
        string nombre = Console.ReadLine();

        Console.Write("Ingrese el número de DUI: ");
        string dui = Console.ReadLine();

        Console.Write("Ingrese la dirección: ");
        string direccion = Console.ReadLine();

        Console.Write("Ingrese el teléfono: ");
        string telefono = Console.ReadLine();

        Console.Write("Ingrese el saldo pendiente: $");
        double saldo = double.Parse(Console.ReadLine());

        Console.Write("Ingrese la fecha de pago (dd/mm/aaaa): ");
        string fecha = Console.ReadLine();

        
        double seguros = cuota * 0.0470;
        double intereses = cuota * 0.7242;
        double abonoCapital = cuota * 0.2288;

        
        Console.Clear();
        Console.WriteLine("==============================================");
        Console.WriteLine(" RECIBO DE PAGO HIPOTECARIO DEL BANCO LA VIVIENDA FELIZ ");
        Console.WriteLine("==============================================");
        Console.WriteLine($"ID Cliente: {idCliente}");
        Console.WriteLine($"Nombre: {nombre}");
        Console.WriteLine($"DUI: {dui}");
        Console.WriteLine($"Dirección: {direccion}");
        Console.WriteLine($"Teléfono: {telefono}");
        Console.WriteLine($"Monto del préstamo: ${montoPrestamo:N2}");
        Console.WriteLine("----------------------------------------------");
        Console.WriteLine($"Cuota mensual asignada: ${cuota:N2}");
        Console.WriteLine($"Seguros y otros (4.70%): ${seguros:N2}");
        Console.WriteLine($"Abono a intereses (72.42%): ${intereses:N2}");
        Console.WriteLine($"Abono a capital (22.88%): ${abonoCapital:N2}");
        Console.WriteLine("----------------------------------------------");
        Console.WriteLine($"Saldo pendiente: ${saldo:N2}");
        Console.WriteLine($"Fecha de pago: {fecha}");
        Console.WriteLine("==============================================");
        Console.WriteLine("¡Gracias por su pago puntual! el banco de los estafadores esta contento de que pertenezcas a nuestra familia");
    }
}