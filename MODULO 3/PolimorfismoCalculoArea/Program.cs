using System;

// clase base abstracta

public abstract class Forma
{
    public abstract double CalcularArea();
}
// Clase circulo que hereda de forma
public class Circulo : Forma
{
    public double Radio { get; set; }

    public Circulo(double radio)
    {
        Radio = radio;
    }

    // Implementación del método abstracto para el area del circulo
    public override double CalcularArea()
    {
        /** Área = π * r^2 */
        return Math.PI * Radio * Radio;
    }
}
class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Ingrese el radio del círculo:");
        double radio = Convert.ToDouble(Console.ReadLine());
        // Crear una instancia de Circulo
        Circulo micirculo = new Circulo(radio);
        // Calcular y mostrar el área
        double area = micirculo.CalcularArea();
        Console.WriteLine($"El area del circulo es: {area}" );
    }
}