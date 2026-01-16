using System;

class Cliente
{
    public int IdCliente;
    public string Nombre = "";
    public string Apellido = "";
    public string[] Productos = new string[3]; 
}

class Program
{
    static void Main()
    {
        Console.WriteLine("=== Registro de Supermercado ===\n");

        
        Cliente cliente1 = new Cliente();
        cliente1.IdCliente = 1;

        Console.WriteLine("Datos del Cliente 1:");
        Console.Write("Nombre: ");
        cliente1.Nombre = Console.ReadLine();

        Console.Write("Apellido: ");
        cliente1.Apellido = Console.ReadLine();

        Console.WriteLine("Ingrese 3 productos comestibles:");

        for (int i = 0; i < 3; i++)
        {
            string producto;
            do
            {
                Console.Write($"Producto con Id {i + 1}: ");
                producto = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(producto))
                    Console.WriteLine("El producto no puede estar vacío.");
                
            } while (string.IsNullOrWhiteSpace(producto));

            cliente1.Productos[i] = producto;
        }


        // ---------------- CLIENTE 2 ----------------
        Cliente cliente2 = new Cliente();
        cliente2.IdCliente = 2;

        Console.WriteLine("\nDatos del Cliente 2:");
        Console.Write("Nombre: ");
        cliente2.Nombre = Console.ReadLine();

        Console.Write("Apellido: ");
        cliente2.Apellido = Console.ReadLine();

        Console.WriteLine("Ingrese 3 productos comestibles:");

        for (int i = 0; i < 3; i++)
        {
            string producto;
            do
            {
                Console.Write($"Producto con Id {i + 1}: ");
                producto = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(producto))
                    Console.WriteLine("El producto no puede estar vacío.");

            } while (string.IsNullOrWhiteSpace(producto));

            cliente2.Productos[i] = producto;
        }


        
        bool iguales = true;

        for (int i = 0; i < 3; i++)
        {
            if (cliente1.Productos[i].ToLower() != cliente2.Productos[i].ToLower())
            {
                iguales = false;
                break;
            }
        }

        Console.WriteLine("\n=== RESULTADO ===");
        if (iguales)
        {
            Console.WriteLine("Los productos son los mismos de ambos clientes.");
        }
        else
        {
            Console.WriteLine("Los productos NO son los mismos de ambos clientes.");
        }
    }
}
