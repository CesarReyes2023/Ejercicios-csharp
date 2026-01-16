using System;
using Ferreteria.Domain;

namespace Ferreteria.Business
{
    // CLASE PADRE (Base)
    public abstract class AreaVenta
    {
        public abstract string NombreArea { get; }
        public abstract TicketVenta ProcesarVenta();

        protected int LeerCantidad(string nombreProducto)
        {
            int cantidad;
            while (true)
            {
                Console.Write($"  > Cantidad de {nombreProducto}: ");
                if (int.TryParse(Console.ReadLine(), out cantidad) && cantidad >= 0)
                    return cantidad;

                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("    [Error] Ingrese un número entero válido.");
                Console.ResetColor();
            }
        }
    }

    // CLASES HIJAS (Implementaciones)
    public class ObraGris : AreaVenta
    {
        public override string NombreArea => "Obra Gris";
        public override TicketVenta ProcesarVenta()
        {
            var ticket = new TicketVenta { AreaSeleccionada = this.NombreArea };
            ticket.Productos.Add(new Producto("Bolsas de Cemento", 8.20, LeerCantidad("Cemento")));
            ticket.Productos.Add(new Producto("Bloque 10x20x40", 0.57, LeerCantidad("Bloques")));
            ticket.Productos.Add(new Producto("Galones de Pintura", 7.50, LeerCantidad("Pintura")));
            return ticket;
        }
    }

    public class Jardineria : AreaVenta
    {
        public override string NombreArea => "Jardinería";
        public override TicketVenta ProcesarVenta()
        {
            var ticket = new TicketVenta { AreaSeleccionada = this.NombreArea };
            ticket.Productos.Add(new Producto("Tierra preparada 5lb", 1.25, LeerCantidad("Tierra")));
            ticket.Productos.Add(new Producto("Rosas", 3.00, LeerCantidad("Rosas")));
            ticket.Productos.Add(new Producto("Mango Panades", 4.00, LeerCantidad("Mangos")));
            return ticket;
        }
    }

    public class Hogar : AreaVenta
    {
        public override string NombreArea => "Hogar";
        public override TicketVenta ProcesarVenta()
        {
            var ticket = new TicketVenta { AreaSeleccionada = this.NombreArea };
            ticket.Productos.Add(new Producto("Licuadora", 30.00, LeerCantidad("Licuadoras")));
            ticket.Productos.Add(new Producto("Platos", 2.50, LeerCantidad("Platos")));
            ticket.Productos.Add(new Producto("Basurero", 3.00, LeerCantidad("Basureros")));
            return ticket;
        }
    }

    public class EstructuraMetalica : AreaVenta
    {
        public override string NombreArea => "Estructura Metálica";
        public override TicketVenta ProcesarVenta()
        {
            var ticket = new TicketVenta { AreaSeleccionada = this.NombreArea };
            ticket.Productos.Add(new Producto("Polin C 4x2", 18.00, LeerCantidad("Polines")));
            ticket.Productos.Add(new Producto("Tabla 3 metros", 15.00, LeerCantidad("Tablas")));
            ticket.Productos.Add(new Producto("Clavo acero (lb)", 2.50, LeerCantidad("Clavos")));
            return ticket;
        }
    }
}