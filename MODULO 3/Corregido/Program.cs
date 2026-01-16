using System;

internal class Program
{
    public static void Main(string[] args)
    {
        // Declaracion de la variable para el tamaño del arreglo
        int cantidad;

        Console.WriteLine("ingrese el tamaño del vector ");
        // captura del tamaño y la conversion de texto a entero
        cantidad = int.Parse(Console.ReadLine());
        Console.WriteLine("***********************************************");
        // Inicializacion del arreglo  de strings  con el tamaño definido
        string[] carnes = new string[cantidad];

        // ciclo para llenar el arreglo
        for (int i = 0; i < cantidad; i++)
        {
            Console.WriteLine($"Ingrese el valor para la posicion {i}");
            // Se guarda el texto ingresado
            carnes[i] = Console.ReadLine();
        }

        Console.WriteLine("***************************************************");
        Console.WriteLine("VALORES DEL ARREGLO");

        // impresion del contenido
        for (int i = 0; i < cantidad; ++i)
        {
            Console.WriteLine($"{carnes[i]}");
        }

        // Pausa para que el usuario vea el resultado antes de cerrar
        Console.ReadKey();
    }
}
