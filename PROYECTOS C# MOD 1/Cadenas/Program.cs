using System;

class Program
{
    static void Main(string[] args)
    {   // buscar el codigo ascii de una letra
        char letra = 'c';
        int codigoAscii = (int)letra;
        Console.WriteLine("El codigo ascii es" + codigoAscii);
        // concatenar con cadena de texto
        string animal, animal1, animal2;
        animal = "La Leona  ";
        animal1 = "Es mamifero  ";
        animal2 = "Vive en manada  ";

        Console.WriteLine("El cuento de " + animal + animal1 + animal2);

        // Metodo string para concatenar numeros
        string num1, num2, num3;
        num1 = "125";
        num2 = "20";
        num3 = "40";
        string resultado = num1 + num2 + num3;
        Console.WriteLine("la concatenacion de los tres numeros es" + resultado);

        // comparacion 

        string materia1, materia2;
        materia1 = "Ingles";
        materia2 = "Ingles";
        if (materia1 == materia2)
        {
            Console.WriteLine("El valor es verdadero");
        }
        else
        {
            Console.WriteLine("El valor no es verdadero");
        }
        string mensaje = "Tears of the dragon";
        int longitud = mensaje.Length;
        Console.WriteLine(longitud);

        // se manda a imprimir la primera letra
        string palabra = "Programacion";
        char primeraLetra = palabra[0];
        Console.WriteLine(primeraLetra);

    



    }
    
    
}

