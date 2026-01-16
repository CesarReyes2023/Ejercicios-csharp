internal class Program
{
    static void Main(string[] args)
    {
        int a = 10;
        int b = 0;

        Console.WriteLine("Iniciando cálculo...");
        int resultado = Dividir(a, b);

        Console.WriteLine($"Resultado: {resultado}");
    }

    static int Dividir(int x, int y)
    {
        int division = x / y; // ← Aquí ocurrirá una excepción
        return division;
    }
}
