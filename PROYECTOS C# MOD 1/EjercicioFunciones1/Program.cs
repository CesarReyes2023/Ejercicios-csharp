using System;

namespace OperacionesGeometricas
{
    class Program
    {
        static void Main(string[] args)
        {
            int opcion;
            do
            {
                Console.Clear();
                Console.WriteLine("===== OPERACIONES GEOMÉTRICAS =====");
                Console.WriteLine("1. PERÍMETRO DE UN HEXÁGONO");
                Console.WriteLine("2. ÁREA DE UN TRAPECIO");
                Console.WriteLine("3. VOLUMEN DE UN PRISMA");
                Console.WriteLine("4. VOLUMEN DE UN CILINDRO");
                Console.WriteLine("5. VOLUMEN DE UN CONO");
                Console.WriteLine("0. SALIR");
                Console.Write("\nSeleccione una opción: ");
                opcion = int.Parse(Console.ReadLine());

                double resultado = 0; 

                switch (opcion)
                {
                    case 1:
                        resultado = CalcularPerimetroHexagono();
                        Console.WriteLine($"El perímetro del hexágono es: {resultado:F2} centimetros o metros");
                        break;

                    case 2:
                        resultado = CalcularAreaTrapecio();
                        Console.WriteLine($"El área del trapecio es: {resultado:F2}metros cuadrados");
                        break;

                    case 3:
                        resultado = CalcularVolumenPrisma();
                        Console.WriteLine($"El volumen del prisma es: {resultado:F2}metros cubicos");
                        break;

                    case 4:
                        resultado = CalcularVolumenCilindro();
                        Console.WriteLine($"El volumen del cilindro es: {resultado:F2}metros cubicos");
                        break;

                    case 5:
                        resultado = CalcularVolumenCono();
                        Console.WriteLine($"El volumen del cono es: {resultado:F2}metros cubicos");
                        break;

                    case 0:
                        Console.WriteLine("Saliendo del programa...");
                        break;

                    default:
                        Console.WriteLine("Opción no válida. Intente nuevamente.");
                        break;
                }

                if (opcion != 0)
                {
                    Console.WriteLine("\nPresione una tecla para continuar...");
                    Console.ReadKey();
                }

            } while (opcion != 0);
        }

        
        static double CalcularPerimetroHexagono()
        {
            Console.Write("Ingrese la longitud de un lado del hexágono: ");
            double lado = double.Parse(Console.ReadLine());
            double perimetro = 6 * lado;
            return perimetro;
        }

        
        static double CalcularAreaTrapecio()
        {
            Console.Write("Ingrese la base mayor: ");
            double baseMayor = double.Parse(Console.ReadLine());
            Console.Write("Ingrese la base menor: ");
            double baseMenor = double.Parse(Console.ReadLine());
            Console.Write("Ingrese la altura: ");
            double altura = double.Parse(Console.ReadLine());

            double area = ((baseMayor + baseMenor) * altura) / 2;
            return area;
        }

        
        static double CalcularVolumenPrisma()
        {
            Console.Write("Ingrese la longitud: ");
            double longitud = double.Parse(Console.ReadLine());
            Console.Write("Ingrese el ancho: ");
            double ancho = double.Parse(Console.ReadLine());
            Console.Write("Ingrese la altura: ");
            double altura = double.Parse(Console.ReadLine());

            double volumen = longitud * ancho * altura;
            return volumen;
        }

        static double CalcularVolumenCilindro()
        {
            Console.Write("Ingrese el radio de la base: ");
            double radio = double.Parse(Console.ReadLine());
            Console.Write("Ingrese la altura: ");
            double altura = double.Parse(Console.ReadLine());

            double volumen = Math.PI * Math.Pow(radio, 2) * altura;
            return volumen;
        }

       
        static double CalcularVolumenCono()
        {
            Console.Write("Ingrese el radio de la base: ");
            double radio = double.Parse(Console.ReadLine());
            Console.Write("Ingrese la altura: ");
            double altura = double.Parse(Console.ReadLine());

            double volumen = (Math.PI * Math.Pow(radio, 2) * altura) / 3;
            return volumen;
        }
    }
}
