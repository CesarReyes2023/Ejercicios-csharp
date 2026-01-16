
using System;

class Program
{
    static void Main()
    {
        
        int opcion = 0;
        int a = 0, b = 0, c = 0;
        int x = 0, y = 0, z = 0;
        double numero = 0, num = 0;
        double n1 = 0, n2 = 0, n3 = 0;
        double valor = 0;

        while (opcion != 6)
        {
            Console.WriteLine("\n==== MENÚ DE OPERACIONES ====");
            Console.WriteLine("1. Suma de 3 números enteros");
            Console.WriteLine("2. Multiplicación de 3 números enteros");
            Console.WriteLine("3. Elevar un número al cubo");
            Console.WriteLine("4. Suma de 3 números decimales");
            Console.WriteLine("5. Calcular el 30% de un número");
            Console.WriteLine("6. Salir");
            Console.WriteLine("=============================");
            Console.Write("Elige una opción (1-6): ");

            
            opcion = int.Parse(Console.ReadLine());
            Console.WriteLine(); 

            
            if (opcion == 1)
            {
                Console.Write("Ingrese el primer número: ");
                a = int.Parse(Console.ReadLine());
                Console.Write("Ingrese el segundo número: ");
                b = int.Parse(Console.ReadLine());
                Console.Write("Ingrese el tercer número: ");
                c = int.Parse(Console.ReadLine());

                int suma = a + b + c;
                Console.WriteLine($"La suma de los tres números es: {suma}");
            }
            else if (opcion == 2)
            {
                Console.Write("Ingrese el primer número: ");
                x = int.Parse(Console.ReadLine());
                Console.Write("Ingrese el segundo número: ");
                y = int.Parse(Console.ReadLine());
                Console.Write("Ingrese el tercer número: ");
                z = int.Parse(Console.ReadLine());

                int multiplicacion = x * y * z;
                Console.WriteLine($"El resultado de la multiplicación es: {multiplicacion}");
            }
            else if (opcion == 3)
            {
                Console.Write("Ingrese el número a elevar al cubo: ");
                num = double.Parse(Console.ReadLine());

                double cubo = Math.Pow(num, 3);
                Console.WriteLine($"El número elevado al cubo es: {cubo}");
            }
            else if (opcion == 4)
            {
                Console.Write("Ingrese el primer número decimal: ");
                n1 = double.Parse(Console.ReadLine());
                Console.Write("Ingrese el segundo número decimal: ");
                n2 = double.Parse(Console.ReadLine());
                Console.Write("Ingrese el tercer número decimal: ");
                n3 = double.Parse(Console.ReadLine());

                double sumaDecimal = n1 + n2 + n3;
                Console.WriteLine($"La suma de los tres números decimales es: {sumaDecimal}");
            }
            else if (opcion == 5)
            {
                Console.Write("Ingrese el número para calcular el 30%: ");
                valor = double.Parse(Console.ReadLine());

                double porcentaje = valor * 0.30;
                Console.WriteLine($"El 30% de {valor} es: {porcentaje}");
            }
            else if (opcion == 6)
            {
                Console.WriteLine("Saliendo del programa... ¡Hasta luego lucas!");
            }
            else
            {
                Console.WriteLine("Opción no válida. Por favor elige un número del 1 al 6.");
            }

           
            if (opcion != 6)
            {
                Console.WriteLine("\nPresiona ENTER para continuar...");
                Console.ReadLine();
            }
        }
    }
}
