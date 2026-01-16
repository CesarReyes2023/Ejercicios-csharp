internal class Program
{
    private static void Main(string[] args)
    {
        Console.WriteLine("calculo del Area de un Circulo");
        Console.WriteLine("Ingrese el valor del radio del circulo en metros");
        string inputParam = Console.ReadLine();
        double radius = 0;
        double.TryParse(inputParam, out radius);
        Console.WriteLine($"Valor del radio ingresado: {radius} metros");
        double pi = 3.141592;
        double areaCirculo = pi * (Math.Pow(radius, 2));
        Console.WriteLine($"El vaol del area del circulo es : {Math.Round(areaCirculo)}");
    }
}
