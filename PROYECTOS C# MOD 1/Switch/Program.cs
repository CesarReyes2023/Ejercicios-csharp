using System;


class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("ingrese la opcion");
        var entrada = (Console.ReadLine());
        char letra = ' ';
        string salida = "";

        if (char.TryParse(entrada, out letra)) ;
        {
            switch (letra)
            {
                case 'a':
                    salida = " la opcion elegida corresponde a la letra A";
                    break;
                case 'p':
                    salida = " la opcion elegida corresponde a la letra P";
                    break;
                case 'm':
                    salida = " la opcion elegida corresponde a la letra M";
                    break;
                case 'r':
                    salida = " la opcion elegida corresponde a la letra R";
                    break;
                case 'w':
                    salida = " la opcion elegida corresponde a la letra W";
                    break;

                case 'x':
                    salida = " la opcion elegida corresponde a la letra X";
                    break;
                case 'y':
                    salida = " la opcion elegida corresponde a la letra Y";
                    break;
                case 'z':
                    salida = " la opcion elegida corresponde a la letra Z";
                    break;
            }

            Console.WriteLine(salida);


        }
        

        }
}
