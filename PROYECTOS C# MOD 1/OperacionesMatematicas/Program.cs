using System;


class  OperacionesMatematicas
{
     static void Main(string[]args)
    {
        Console.WriteLine("===== Menú de Operaciones =====");
        Console.WriteLine("1. Suma de 3 números enteros");
        Console.WriteLine("2. Multiplicación de 3 números enteros");
        Console.WriteLine("3. Elevar un número al cubo");
        Console.WriteLine("4. Suma de 3 números decimales");
        Console.WriteLine("5. Calcular el 30% de un valor");
        Console.Write("Seleccione una opción (1-    5): ");

        bool parseSuccess = int.TryParse(Console.ReadLine(), out int opcion);

        if (!parseSuccess)
        {
            Console.WriteLine("Opción inválida. Debe ingresar un número.");
        }
        else if (opcion == 1)
        {
            Console.WriteLine("Suma de 3 números:");
            int a = LeerEntero("Ingrese el primer número: ");
            int b = LeerEntero("Ingrese el segundo número: ");
            int c = LeerEntero("Ingrese el tercer número: ");

            int suma = a + b + c;
            Console.WriteLine("La suma es: " + suma);
        }
        else if (opcion == 2)
        {
            Console.WriteLine("Multiplicación de 3 números:");
            int a = LeerEntero("Ingrese el primer número: ");
            int b = LeerEntero("Ingrese el segundo número: ");
            int c = LeerEntero("Ingrese el tercer número: ");

            int resultado = a * b * c;
            Console.WriteLine("El resultado es: " + resultado);
        }
        else if (opcion == 3)
        {
            Console.WriteLine("Elevar un número al cubo:");
            int numero = LeerEntero("Ingrese el número: ");

            int potencia = numero * numero * numero;
            Console.WriteLine("El resultado es: " + potencia);
        }
        else if (opcion == 4)
        {
            Console.WriteLine("Suma de 3 números decimales:");
            double a = LeerDecimal("Ingrese el primer número: ");
            double b = LeerDecimal("Ingrese el segundo número: ");
            double c = LeerDecimal("Ingrese el tercer número: ");

            double suma = a + b + c;
            Console.WriteLine("La suma es: " + suma);
        }
        else if (opcion == 5)
        {
            Console.WriteLine("Cálculo del 30% de un valor:");
            double valor = LeerDecimal("Ingrese el valor: ");

            double porcentaje = valor * 0.30;
            Console.WriteLine("El 30% del valor es: " + porcentaje);
        }
        else
        {
            Console.WriteLine("Opción no válida.");
        }

        Console.WriteLine("Fin del programa.");
    }


     static int LeerEntero(string mensaje)
    {
        int numero;
        while (true)
        {
            Console.Write(mensaje);
            if (int.TryParse(Console.ReadLine(), out numero))
                return numero;

            Console.WriteLine("Entrada no válida. Intente de nuevo.");
        }
    }

     static double LeerDecimal(string mensaje)
    {
        double numero;
        while (true)
        {
            Console.Write(mensaje);
            if (double.TryParse(Console.ReadLine(), out numero))
                return numero;

            Console.WriteLine("Entrada no válida. Intente de nuevo.");
        }
    }
}
