using System;

public class EjemploAlcance
{
   
    public static int variableGlobal = 10;

    public static void Main(string[] args)
    {
    
        int variableLocalMain = 20;

        
        int variableLocalBloque;

        {
           
            variableLocalBloque = 30;

            Console.WriteLine("Dentro del bloque:");
            Console.WriteLine("Variable global: " + variableGlobal);
            Console.WriteLine("Variable local Main: " + variableLocalMain);
            Console.WriteLine("Variable local Bloque: " + variableLocalBloque);
        }

        Console.WriteLine("\nFuera del bloque:");
        Console.WriteLine("Variable global: " + variableGlobal);
        Console.WriteLine("Variable local Main: " + variableLocalMain);
        Console.WriteLine("Variable local Bloque: " + variableLocalBloque);

        OtroMetodo();
    }

    public static void OtroMetodo()
    {
        
        int variableLocalOtroMetodo = 40;

        Console.WriteLine("\nDentro de OtroMetodo:");
        Console.WriteLine("Variable global: " + variableGlobal);
        Console.WriteLine("Variable local de OtroMetodo: " + variableLocalOtroMetodo);

}

}

