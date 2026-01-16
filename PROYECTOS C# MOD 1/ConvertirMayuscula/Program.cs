using System;

namespace Mayuscula
{
    internal class Program
    {
        private static void Main(string[] args)
        {
            string nombre, apellido, nomMay, apellMay;
            string articulo = "SMARTV";
            string marca = "PANASONIC";
            string modelo = "ULTRASLIM ";
            string articulo1 = articulo.ToLower();
            string marca1 = marca.ToLower();
            string modelo1 = modelo.ToLower();
            Console.WriteLine("//////////////////////////////////////////////////////");
            Console.WriteLine("convertir a minusculas");
            Console.Write("el articulo es" + articulo1);
            Console.WriteLine("");
            Console.WriteLine("la marca es:" + marca1);
            Console.WriteLine("");
            Console.WriteLine("el modelo es" + modelo1);
            Console.WriteLine("");
            Console.WriteLine("//////////////////////////////////////////////////////");
            

            Console.WriteLine("ingrese su nombre en minuscula");
            nombre = Console.ReadLine();
            Console.WriteLine("ingrese su apellido en minuscula");
            apellido = Console.ReadLine();
            Console.WriteLine("*****************************************");
            Console.WriteLine("nombre y apellido en mayuscula");

            nomMay = nombre.ToUpper();
            apellMay = apellido.ToUpper();

            Console.WriteLine("********************************************");
            Console.WriteLine("NOMBRE Y APELLIDO EN MAYUSCULA");
            Console.WriteLine(nomMay);
            Console.WriteLine(apellMay);

            




        }
    }
}

    
    
        