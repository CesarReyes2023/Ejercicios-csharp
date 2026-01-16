using System;

class Program
{
    static void Main(string[] args)
    {
        
        string[] alumnos = new string[5];
        int[] notasfinales = new int[5];

     
        for (int a = 0; a < alumnos.Length; a++)
        {
            
            Console.WriteLine("Ingrese el nombre del {0}º alumno", a + 1); 
            alumnos[a] = Console.ReadLine(); 

            
            Console.WriteLine("Ingrese su nota final");
           
            notasfinales[a] = int.Parse(Console.ReadLine()); 
        }

        
        Console.WriteLine("\n--- Notas finales de cada alumno ---");
        for (int i = 0; i < alumnos.Length; i++)
        {
            Console.WriteLine("{0}: {1}", alumnos[i], notasfinales[i]);
        }

        Console.WriteLine("\nPresione cualquier tecla para salir...");
        Console.ReadKey(); 
    }
}


