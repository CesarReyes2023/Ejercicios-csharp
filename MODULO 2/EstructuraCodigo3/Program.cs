using System;

namespace arreglo
{
    public struct Producto
    {
        public string Nombre;
        public int Id;

        // En un metodo principal, Por Ejemplo:
        public static void Main(string[] args)
        {
            // 2. Declarar el arreglo de estructuras
            // declaracion de un arregloi con 3 elementos
            Producto[] inventario = new Producto[5];

            // 3. Inicializar los elementos del arreglo
            inventario[0] = new Producto { Nombre = "Teclado, Id =101" };
            inventario[1] = new Producto { Nombre = "Mouse, Id =102" };
            inventario[2] = new Producto { Nombre = "Monitor, Id =103" };
            inventario[3] = new Producto { Nombre = "CPU, Id =104" };
            inventario[4] = new Producto { Nombre = "Web Cam, Id =105" };

            // 4.  Acceder a los elementos del arreglo

            Console.WriteLine("Nombre del primer producto:" + inventario[0].Nombre);
            Console.WriteLine("ID del segundo producto:" + inventario[1].Id);
            // 5. Itinerar soblre el arreglo
            foreach (Producto p in inventario)
            {
                Console.WriteLine($"Producto: {p.Nombre}, ID: {p.Id}");    
            }
            


        }
    }
}