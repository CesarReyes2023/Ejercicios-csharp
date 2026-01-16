using System;

 class Program
{
    static void Main()
    {
         string[] alumnos = new string[5];
 int[] notasfinales = new int[5];
 for (int a=1;a<alumnos.Length;a++)
 {
 Console.WriteLine("Ingrese el nombre del {0}ª alumno",a);
 alumnos[a] = Console.ReadLine();
 Console.WriteLine("Ingrese su nota final");
 notasfinales[a] = int.Parse(Console.ReadLine());
 Console.WriteLine(" ");
 }
 Console.ReadKey();
    }
}
 

 
