using System;


class Program
{
    static void Main(string[] args)
    {
        string[] cliente1 = new string[3];
        string[] cliente2 = new string[3];

        Console.WriteLine("=== Comparador de clientes=== \n");
        Console.WriteLine("→ ESCENARIO 1: CLIENTES iGUALES \n") ;
        cliente1[0] = "Cesar Reyes";
        cliente1[1] = "San Salvador";
        cliente1[2] = "61076602";

        cliente2[0] = "Cesar Reyes";
        cliente2[1] = "San Salvador";   
        cliente2[2] = "61076602";
        
        MostrarClientes(cliente1, cliente2);
        CompararClientes(cliente1, cliente2);

        Console.WriteLine("\n→ ESCENARIO 2: CLIENTES DIFERENTES \n") ;
        cliente1[0] = "Cesar Reyes";
        cliente1[1] = "San Salvador";
        cliente1[2] = "61076602";

        cliente2[0] = "Douglas Reyes";
        cliente2[1] = "La Libertad";
        cliente2[2] = "70520334";

        MostrarClientes(cliente1, cliente2);
        CompararClientes(cliente1, cliente2);

        }
        static void MostrarClientes(string[] c1, string[] c2)
    {
        Console.WriteLine($"Cliente 1 → Nombre: {c1[0]}, Direccion {c1[1]},Telefono {c1[2]}");
        Console.WriteLine($"Cliente 2 → Nombre: {c2[0]}, Direccion {c2[1]},Telefono {c2[2]}");

    }
    static void CompararClientes(string[] c1, string[] c2)
    {
        bool iguales = true;
        for(int i = 0; i < c1.Length; i++)
        {
            if(!c1[i].Equals(c2[i], StringComparison.OrdinalIgnoreCase))
            {
                iguales = false;
                break;
            }
        }
        if (iguales)
        
            Console.WriteLine("\n LOS CLIENTES SON IGUALES (TRUE)");
            else
            
                Console.WriteLine("\n LOS CLIENTES SON DIFERENTES");
            
        }
        
    }

