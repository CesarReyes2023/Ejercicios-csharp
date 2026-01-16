using System;

class Program
{
      public static void Main(string[] args)
    {
        //se inicia el proceso con una entrada de datos
        Console.WriteLine("======Programa para validar contraseña======");
        Console.WriteLine("Ingrese una contraseña:");
        // la contraseña debe tener al menos 12 caracteres 
        string contraseña = Console.ReadLine();
        // contener al menos una letra mayúscula
        bool tieneMayuscula = false;
        // contener al menos una letra minúscula
        bool tieneMinuscula = false;
        // contener al menos un número
        bool tieneNumero = false;
        // no contener la palabra "contraseña"
        bool contienePalabraProhibida = contraseña.ToLower().Contains("contraseña");
        // si la contraseña falla  el programa debe decir exactamente que regla no cumplió

        
        if (contraseña.Length >= 12)
        {
            foreach (char c in contraseña)
            {
                if (char.IsUpper(c)) tieneMayuscula = true;
                if (char.IsLower(c)) tieneMinuscula = true;
                if (char.IsDigit(c)) tieneNumero = true;
            }

            if (!tieneMayuscula)
            {
                Console.WriteLine("La contraseña debe contener al menos una letra mayúscula.");
            }
            if (!tieneMinuscula)
            {
                Console.WriteLine("La contraseña debe contener al menos una letra minúscula.");
            }
            if (!tieneNumero)
            {
                Console.WriteLine("La contraseña debe contener al menos un número.");
            }
            if (contienePalabraProhibida)
            {
                Console.WriteLine("La contraseña no debe contener la palabra 'contraseña'.");
            }

            if (tieneMayuscula && tieneMinuscula && tieneNumero && !contienePalabraProhibida)
            {
                Console.WriteLine("Contraseña válida.");
            }
        }
        else
        {
            Console.WriteLine("La contraseña debe tener al menos 12 caracteres.");
        }
        

    }
}