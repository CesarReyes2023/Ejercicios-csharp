using System;
class Program()
{
    static void Main(string[] args)
    {
        Console.WriteLine("tabla de suma del 1");
        for (int i = 0; i <= 10; i++)
            Console.WriteLine($"1 + {i} = {i + 1}");

        Console.WriteLine("table de suma del dos");
        for (int i = 0; i <= 10; i++)
            Console.WriteLine($"2 + {i} = {i + 2} ");

        Console.WriteLine("tabla de suma del 3");
        for (int i = 0; i <= 10; i++)
            Console.WriteLine($"3 + {i} = {i + 3}");

        Console.WriteLine("tabla de suma del 4");
        for (int i = 0; i <= 10; i++)
            Console.WriteLine($"4 + {i} = {i + 4}");

        Console.WriteLine("tabla de suma del 5");
        for (int i = 0; i <= 10; i++)
            Console.WriteLine($"5 + {i} = {i + 5}");

        Console.WriteLine("tabla de suma del 6");
        for (int i = 0; i <= 10; i++)
            Console.WriteLine($"6 + {i} = {i + 6}");

        Console.WriteLine("tabla de multiplicacion del 1");
        for (int m = 0; m <= 10; m++)
            Console.WriteLine($"1 * {m} = {1 * m}");
        Console.WriteLine("tabla de multiplicacion del 2");

        Console.WriteLine("tabla del numero 2");
        for (int m = 0; m <= 10; m++)
            Console.WriteLine($"2 * {m} = {2 * m}");
        
          Console.WriteLine("disminuir un valor");
        for (double d = 20; d > 10; d-=2)
            Console.WriteLine(d);

        

        

    }
    
}