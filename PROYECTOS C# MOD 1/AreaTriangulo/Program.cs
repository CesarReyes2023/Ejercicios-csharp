using System;

class AreaTriangulo
{
    static void Main()
    {
       
        double baseTriangulo;
        double alturaTriangulo;
        double areaTriangulo;
        
        Console.WriteLine("Ingrese la base del triángulo: ");
        
        baseTriangulo = Convert.ToDouble(Console.ReadLine());

        Console.WriteLine("Ingrese la altura del triángulo: ");
        alturaTriangulo = Convert.ToDouble(Console.ReadLine());

        areaTriangulo = (baseTriangulo * alturaTriangulo) / 2;
        
        Console.WriteLine("El área del triángulo es: " + areaTriangulo); 
    }
}