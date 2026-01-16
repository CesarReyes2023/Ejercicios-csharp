
using System;

class CompararNumeros
{
    static void Main()
    {

        int A, B, C;

        Console.WriteLine("Ingrese A:");
        A = int.Parse(Console.ReadLine());

        Console.WriteLine("Ingrese B:");
        B = int.Parse(Console.ReadLine());

        Console.WriteLine("Ingrese C:");
        C = int.Parse(Console.ReadLine());

       
        if (A == B && B == C)
        {
            Console.WriteLine("A igual a B igual a C");
        }
            else if (A == B || A == C || B == C)
        {
            if (A == B && A > C) Console.WriteLine("A igual a B y son mayores que C");
            else if (A == C && A > B) Console.WriteLine("A igual a C y son mayores que B");
            else if (B == C && B > A) Console.WriteLine("B igual a C y son mayores que A");
            else if (A == B && C > A) Console.WriteLine("C es mayor que A y B que son iguales");
            else if (A == C && B > A) Console.WriteLine("B es mayor que A y C que son iguales");
            else if (B == C && A > B) Console.WriteLine("A es mayor que B y C que son iguales");
        }
        
        else
        {
            if (A > B && B > C) Console.WriteLine("A mayor a B mayor a C");
            else if (A > C && C > B) Console.WriteLine("A mayor a C mayor a B");
            else if (B > A && A > C) Console.WriteLine("B mayor a A mayor a C");
            else if (B > C && C > A) Console.WriteLine("B mayor a C mayor a A");
            else if (C > A && A > B) Console.WriteLine("C mayor a A mayor a B");
            else if (C > B && B > A) Console.WriteLine("C mayor a B mayor a A");
        }
    }
}
