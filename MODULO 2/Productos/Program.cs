using System;

namespace Producto
{
    class Program
    {
        static void Main(string[] args)
        {
            // Crear una instancia del producto
            Producto producto1 = new Producto();
            producto1.Nombre = "Laptop Dell Inspiron";
            producto1.Caracteristica = "Procesador i7, 16GB RAM, SSD 512GB";
            producto1.Cantidad = 10;
            producto1.Precio = 750.99m;

            // Mostrar datos del producto con interpolación
            Console.WriteLine("=== INFORMACIÓN DEL PRODUCTO ===");
            Console.WriteLine($"Nombre: {producto1.Nombre}");
            Console.WriteLine($"Característica: {producto1.Caracteristica}");
            Console.WriteLine($"Cantidad disponible: {producto1.Cantidad}");
            Console.WriteLine($"Precio por unidad: ${producto1.Precio}");
            Console.WriteLine();

            // Llamar a los métodos
            producto1.Ventas();
            producto1.Compras();
            producto1.Inventario();

            Console.ReadLine();
        }
    }

    // Clase Producto
    class Producto
    {
        public string Nombre { get; set; }
        public string Caracteristica { get; set; }
        public int Cantidad { get; set; }
        public decimal Precio { get; set; }

        public void Ventas()
        {
            Console.WriteLine("Ventas(): Se registró una venta del producto en el sistema.");
        }

        public void Compras()
        {
            Console.WriteLine("Compras(): Se compraron nuevas unidades del producto para abastecer el inventario.");
        }

        public void Inventario()
        {
            Console.WriteLine("Inventario(): Se realizó una verificación del stock actual del producto.");
        }
    }
}
