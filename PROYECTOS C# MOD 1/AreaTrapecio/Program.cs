using System;
class AreaTrapecio
{
    static void Main()
    {
        double baseMayor = 0;
        double baseMenor = 0;
        double altura = 0;
        double area = 0;

        Console.WriteLine("Ingrese base mayor");
        baseMayor = Convert.ToDouble(Console.ReadLine());
        Console.WriteLine("Ingrese base menor");
        baseMenor = Convert.ToDouble(Console.ReadLine());
        Console.WriteLine("ingrese la altura");
        altura = Convert.ToDouble(Console.ReadLine());

        area = (baseMayor + baseMenor) * altura / 2;

        Console.WriteLine("El area del trapecio es :" + area);

    }
    
    
}

