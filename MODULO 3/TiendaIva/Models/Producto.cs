namespace TiendaIva.Models
{
    public class Producto
    {
        public string Nombre { get; private set; }

        public Producto(string nombre)
        {
            Nombre = nombre.ToLower().Trim();
        }
    }
}