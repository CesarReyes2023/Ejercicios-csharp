using System.Collections.Generic;
using System.Linq;

namespace Ferreteria.Domain
{
    public class TicketVenta
    {
        public string NombreFerreteria => "Ferretería Bendición de Dios";
        public string AreaSeleccionada { get; set; }
        public List<Producto> Productos { get; set; } = new List<Producto>();
        
        public double Subtotal => Productos.Sum(p => p.Total);
        public double Iva => Subtotal * 0.13;
        public double TotalConIva => Subtotal + Iva;
    }
}