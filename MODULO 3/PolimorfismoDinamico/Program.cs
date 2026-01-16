using System;
using System.Diagnostics.Contracts;

public abstract class Forma{
    public abstract double Area();
    public abstract double Perimetro();
}

public class Circulo : Forma{
    
    public double Radio { get; set; }

    public Circulo(double radio){
        Radio = radio;
    }

    public override double Area(){
        return Math.PI * Radio * Radio;
    }

    public override double Perimetro(){
        return 2 * Math.PI * Radio;
    }
}

public class Rectangulo : Forma{
    
    public double Ancho { get; set; }
    public double Alto { get; set; }

    public Rectangulo(double ancho, double alto){
        Ancho = ancho;
        Alto = alto;
    }

    public override double Area(){
        return Ancho * Alto;
    }

    public override double Perimetro(){
        return 2 * (Ancho + Alto);
    }
}

public class Triangulo : Forma
{
    public double Base { get; set;}
    public double Altura { get; set; }

    public Triangulo(double baseTriangulo, double altura)
    {
        Base = baseTriangulo;
        Altura = altura;
    }

    public override double Area()
    {
        return 0.5 * Base * Altura;
    }

    public override double Perimetro()
    {
        // No se puede calcular el perimetro sin conocer los otros dos lados del triangulo.
        throw new NotImplementedException();
    }
}

class Program
{
    static void Main(string[] args)
    {
        Forma[] formas = new Forma[3];
        formas[0] = new Circulo(5);
        formas[1] = new Rectangulo(4, 6);
        formas[2] = new Triangulo(3, 4);

        foreach (Forma forma in formas)
        {
            Console.WriteLine(forma.Area());

            try
            {
                Console.WriteLine($"Perimetro: {forma.Perimetro()}");
            }
            catch (NotImplementedException)
            {
                Console.WriteLine("Perímetro no disponible para esta forma.");
            }

            Console.WriteLine();
        }
    }
}
