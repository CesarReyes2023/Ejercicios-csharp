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
    // Metodo para restar dos numeros enteros   
    public int Restar(int a, int b)
    {
        return a - b;
    }
    // Metodo para restar tres numeros enteros
    public int Restar(int a, int b, int c){
        return a - b - c;
    }
    
}
class Program
{
    static void Main(string[] args)
    {
        // Crear una instancia de la clase Calculadora
        Calculadora calc = new Calculadora();
        Console.Write("Ingrese el primer número: ");
        int num1 = int.Parse(Console.ReadLine());

        Console.Write("Ingrese el segundo número: ");
        int num2 = int.Parse(Console.ReadLine());

        Console.Write("Ingrese el tercer número: ");
        int num3 = int.Parse(Console.ReadLine());

        // USANDO LOS MISMOS VALORES

        // Suma de 2 números
        int sumaDos = calc.Sumar(num1, num2);
        //suma de 3 números
        int sumaTres = calc.Sumar(num1, num2, num3);
        // Resta de 2 números
        int restaDos = calc.Restar(num1, num2);
        // Resta de 3 números
        int restaTres = calc.Restar(num1, num2, num3);

        // RESULTADOS
        Console.WriteLine("\nRESULTADOS:");
        Console.WriteLine($"La suma de los dos primeros números es: {sumaDos} " );
        Console.WriteLine($"La suma de los tres números es: {sumaTres}" );
        Console.WriteLine($"La resta de los dos primeros números es: {restaDos} " );
        Console.WriteLine($"La resta de los tres números es: {restaTres}" );
    }
}
        
    
  


