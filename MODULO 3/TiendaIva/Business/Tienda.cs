using TiendaIva.Models;
using TiendaIva.Services;

namespace TiendaIva.Business
{
    public class Tienda
    {
        private ImpuestoService impuestoService = new();

        public void EvaluarProducto()
        {
            Console.Write("Ingrese el nombre del producto: ");
            string nombre = Console.ReadLine()!;

            Producto producto = new(nombre);

            Console.WriteLine(
                impuestoService.EsExento(producto)
                ? "Resultado: PRODUCTO EXENTO DE IVA"
                : "Resultado: PRODUCTO CON IVA"
            );
        }
    }
}