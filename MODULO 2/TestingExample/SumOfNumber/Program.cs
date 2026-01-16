internal class Program
{
    private static void Main(string[] args)
    {
        Console.WriteLine("Ingrese un número: ");
        int number1 = int.Parse(Console.ReadLine());

        Console.WriteLine("Ingrese el otro número: ");
        int number2 = int.Parse(Console.ReadLine());

        var calculator = new Calculator();

        Console.WriteLine($"Total de sumar {number1} + {number2} " +
                          $"es {calculator.Sum(number1, number2)}");
    }
}
