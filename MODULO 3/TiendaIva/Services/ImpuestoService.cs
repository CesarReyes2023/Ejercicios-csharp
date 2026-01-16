using TiendaIva.Models;

namespace TiendaIva.Services
{
    public class ImpuestoService
    {
        private List<string> productosExentos = new()
        {
            "pan","azúcar","panela","sal","manteca",
            "margarina","avena","maicena","macarela"
        };

        public bool EsExento(Producto producto)
        {
            return productosExentos.Contains(producto.Nombre);
        }
    }
}
