using System;
//1. Declarar la recor struct con los parametros en el constructor

public readonly record struct Cliente(int Id,string Nombre)
{
    public class Program
    {
        public static void Main(string[] args)
        {
            // 2. Crear una instancia usando el constructor posicional
            Cliente cliente1 = new(1, "Juan Perez");
            Console.WriteLine($"Cliente 1: {cliente1}"); // Salida cliente 1: Cliente {Id= 1,Nombre = Juan Perez}

            // 3. Acceder a los miembros
            int idCliente = cliente1.Id;
            string nombreCliente = cliente1.Nombre;
            Console.WriteLine($"TD : {idCliente}, Nombre: {nombreCliente}");

            //4. Crear una nueva instancia usando 'with': para crear una copia con un cambio
            Cliente cliente2 = cliente1 with { Nombre ="Ana Garcia"}; 
            Console.WriteLine($"Cliente 2: {cliente2}");// Salida cliente 2: Cliente {Id= 1,Nombre = Ana Garcia}
            Console.WriteLine($"Cliente 1 despues de 'with': {cliente1}");
            //Salida: Cliente despues de  'with': Cliente {id=1, Nombre = Juam Perez} (es inmutable)

            // 5. Comprobar la igualdad del valor 
            Cliente cliente1Duplicado = new(1,"Juan Perez");
            bool sonIguales = cliente1 == cliente1Duplicado;
            Console.WriteLine($"¿Son Iguales? {sonIguales}"); // Salida: ¿Son Iguales? True
            bool clientesDiferentes = cliente1 == cliente2;
            Console.WriteLine($"¿Son diferentes? {clientesDiferentes}"); // Salida Son diferentes? False
            
        }
    }
}