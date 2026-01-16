namespace Ferreteria.Domain
{
    public class Producto
    {
        public string Nombre { get; set; }
        public double Precio { get; set; }
        public int Cantidad { get; set; }
        public double Total => Precio * Cantidad;

        public Producto(string nombre, double precio,int cantidad)
        {
            Nombre = nombre;
            Precio = precio;
            Cantidad = cantidad;
            
        }
    }
}