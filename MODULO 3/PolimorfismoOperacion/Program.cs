public class Calculadora
{
    // Metodo para sumar dos numeros enteros
    public int Sumar(int a, int b)
    {
        return a + b;
}
// Metodo para suma de tres enteros
    public int Sumar(int a, int b, int c)
    {
        return a + b + c;
    }
}
class Program
{
    static void Main(string[] args)
    {
        Calculadora calc = new Calculadora();

        int resultado1 = calc.Sumar(5, 10);
        Console.WriteLine("Suma de dos numeros: " + resultado1);

        int resultado2 = calc.Sumar(5, 10, 15);
        Console.WriteLine("Suma de tres numeros: " + resultado2);
    }
}    


