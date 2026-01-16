using System;

class ValidarContraseña
{
    public static void Main(string[] args)
    {
        Console.WriteLine("======Programa para validar contraseña======");
        Console.WriteLine("Ingrese una contraseña:");
        string contraseña = Console.ReadLine();
        bool tieneMayuscula = false;
        bool tieneMinuscula = false;
        bool tieneNumero = false;
        bool contienePalabraProhibida = contraseña.ToLower().Contains("contraseña");
        bool contieneNumeroProhibidaProhibida = contraseña.Contains("1234") || contraseña.Contains("0000");
        

        while (contraseña.Length < 12 || !tieneMayuscula || !tieneMayuscula || !tieneMinuscula)
        {
            // una vez que se ingresa la contraseña se valida pedir que se ingrese nuevamente
            foreach (char c in contraseña)
            {
                if (char.IsUpper(c))
                {
                    tieneMayuscula = true;
                }
                else if (char.IsLower(c))
                {
                    tieneMinuscula = true;
                }
                else if (char.IsDigit(c))
                {
                    tieneNumero = true;
                }
            }
        }

        if (tieneMayuscula){
            Console.WriteLine("La contraseña es válida.");
        } else if (!tieneMayuscula){
            Console.WriteLine("La contraseña no es válida. Debe contener al menos una letra mayúscula.");
            

        }
        else if (!tieneMinuscula){
            Console.WriteLine("La contraseña no es válida. Debe contener al menos una letra minúscula.");

        }
        else if (!tieneNumero){
            Console.WriteLine("La contraseña no es válida. Debe contener al menos un número.");

        }
        else if (contienePalabraProhibida){
            Console.WriteLine("La contraseña no es válida. No debe contener la palabra 'contraseña'.");

        }
        else if (contieneNumeroProhibidaProhibida){
            Console.WriteLine("La contraseña no es válida. No debe contener secuencias numéricas comunes como '1234' o '0000'.");

        }
        // si la contraseña ingresada es invalida, mostrar un mensaje indicando el error        
         Console.WriteLine("La contraseña ingresada no cumple con los requisitos.");   

        // si la contraseña es invalida, se vuelve a pedir la contraseña
        Console.WriteLine("Ingrese una contraseña válida:");
        contraseña = Console.ReadLine();
        // si la contraseña es valida, que pida repetir la contraseña y luego mostrar un mensaje de éxito       
        Console.WriteLine("Contraseña válida ingresada: " + contraseña);
        

        
        

    }
}