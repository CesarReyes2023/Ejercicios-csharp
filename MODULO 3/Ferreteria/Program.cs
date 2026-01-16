using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Ferreteria.Business;
using Ferreteria.Domain;

namespace Ferreteria
{
    class Program
    {
        static List<TicketVenta> historialVentas = new List<TicketVenta>();

        static void Main(string[] args)
        {
            // Forzar símbolo de dólar $
            CultureInfo.DefaultThreadCurrentCulture = new CultureInfo("en-US");

            while (true)
            {
                Console.Clear();
                ImprimirBanner("MENÚ PRINCIPAL");
                Console.WriteLine(" 1. Obra Gris");
                Console.WriteLine(" 2. Jardinería");
                Console.WriteLine(" 3. Hogar");
                Console.WriteLine(" 4. Estructura Metálica");
                Console.WriteLine(" 5. Ver Historial de Ventas");
                Console.WriteLine(" 0. Salir");
                Console.Write("\n Seleccione una opción: ");

                string opcion = Console.ReadLine();
                if (opcion == "0") break;

                if (opcion == "5") { MostrarHistorial(); continue; }

                AreaVenta area = opcion switch
                {
                    "1" => new ObraGris(),
                    "2" => new Jardineria(),
                    "3" => new Lacteos(),
                    "4" => new Vegetales(),
                    _ => null
                };

                if (area != null)
                {
                    TicketVenta t = area.ProcesarVenta();
                    historialVentas.Add(t);
                    ImprimirRecibo(t);
                }
                else
                {
                    Console.WriteLine("\n [!] Opción no válida.");
                    Console.ReadKey();
                }
            }
        }

        static void ImprimirBanner(string texto)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("==================================================");
            Console.WriteLine(" FERRETERÍA BENDICIÓN DE DIOS");
            Console.WriteLine($" {texto}");
            Console.WriteLine("==================================================");
            Console.ResetColor();
        }

        static void ImprimirRecibo(TicketVenta t)
        {
            Console.Clear();
            ImprimirBanner("RECIBO DE COMPRA");
            Console.WriteLine($" ÁREA: {t.AreaSeleccionada.ToUpper()}");
            Console.WriteLine("--------------------------------------------------");
            Console.WriteLine("{0,-20} {1,10} {2,15}", "MATERIAL", "CANT.", "TOTAL");
            Console.WriteLine("--------------------------------------------------");

            foreach (var p in t.Productos)
                Console.WriteLine("{0,-20} {1,10} {2,15:C2}", p.Nombre, p.Cantidad, p.Total);

            Console.WriteLine("--------------------------------------------------");
            Console.WriteLine("{0,-31} {1,15:C2}", "SUBTOTAL:", t.Subtotal);
            Console.WriteLine("{0,-31} {1,15:C2}", "IVA (13%):", t.Iva);
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("{0,-31} {1,15:C2}", "TOTAL A PAGAR:", t.TotalConIva);
            Console.ResetColor();
            Console.WriteLine("==================================================");
            Console.WriteLine("\n Presione una tecla para continuar...");
            Console.ReadKey();
        }

        static void MostrarHistorial()
        {
            Console.Clear();
            ImprimirBanner("HISTORIAL DE CAJA");
            if (!historialVentas.Any()) Console.WriteLine("\n No hay ventas registradas.");
            else
            {
                foreach (var v in historialVentas)
                    Console.WriteLine($" - {v.AreaSeleccionada,-15} | Total: {v.TotalConIva:C2}");
                
                Console.WriteLine("--------------------------------------------------");
                Console.WriteLine($" INGRESOS TOTALES: {historialVentas.Sum(x => x.TotalConIva):C2}");
            }
            Console.WriteLine("\n Presione una tecla para volver...");
            Console.ReadKey();
        }
    }
}