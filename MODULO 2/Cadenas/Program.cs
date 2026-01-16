using System;

class letras 
{
    static void Main(string[] args)
    {
        string animal = " la gallina ";
        string animal1 = " el gallo";
        string animal2 = " pollito";
        
        
        Console.WriteLine("la granja se ve muy bien con:" + animal + animal1 + animal2);
        Console.WriteLine("***********************************");

        
        // Contar letras
            
            string texto;
            int cantidad;
            
            Console.Clear(); 
            
           
            Console.Write("Ingrese una frase u oración: ");
            
           
            texto = Console.ReadLine();
            
            
            cantidad = texto.Length;
            
           
            Console.WriteLine($"\nLa cantidad total de caracteres (incluyendo espacios) es: {cantidad} caracteres.");

        // contar palabras en vertical
        int longitud1;
        string palabra;
        
        
        palabra = "Programación";
        
       
        longitud1 = palabra.Length;
        Console.WriteLine($"\n--- 1. Longitud de la palabra ---");
        Console.WriteLine(longitud1); 
        
        
        char primeraLetra = palabra[0];
        char segundaaLetra = palabra[1];
        char tLetra = palabra[2];
        char cLetra = palabra[3];
        char traLetra = palabra[4];
        char qLetra = palabra[5];
        char sLetra = palabra[6];
        char sepLetra = palabra[7];
        
        Console.WriteLine(primeraLetra);
        Console.WriteLine(segundaaLetra);
        Console.WriteLine(tLetra);
        Console.WriteLine(cLetra);
        Console.WriteLine(qLetra);
        Console.WriteLine(sLetra);
        Console.WriteLine(sepLetra);


        // Contador de Palanras
        string textodePrueba = "Este es un ejemplo para la clase de hoy";
        int TotalPalabras = contarPalabras(textodePrueba);
        
        Console.WriteLine("\n--- Conteo de Palabras ---");
        Console.WriteLine($"El texto original es: \"{textodePrueba}\"");
        Console.WriteLine($"El número total de palabras es: {TotalPalabras}"); 
        
        string textoCompleto = " En esta clase faltaron algunos jovenes";
        int totalPalabrasCompleto = contarPalabras(textoCompleto);
        
        Console.WriteLine("\n--- Segundo Ejemplo (con espacio inicial) ---");
        Console.WriteLine($"El texto completo es: \"{textoCompleto}\"");
        Console.WriteLine($"El número total de palabras es: {totalPalabrasCompleto}"); // Output: 6
    }
    
  
    public static int contarPalabras(string texto)
    {
        
        if (string.IsNullOrEmpty(texto))
        {
            return 0;
        }
        
    
        char[] delimitadores = { ' ', ',', '.', ';', ':', '!', '?' };
        
       
        string[] palabras = texto.Split(delimitadores, StringSplitOptions.RemoveEmptyEntries);

       
        return palabras.Length;
            
        }
    }
    
    

        
    
