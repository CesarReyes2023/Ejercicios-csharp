using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace Arreglos
{
 class Ejercicio2
 {
 static void Main()
 {
 string[] nombres = new string[5];
 string[] apellidos = new string[5];
 int []edad = new int[5];
 string[] genero = new string[5];
 int i;
 for (i = 0; i < 6; i++)
 {
 Console.WriteLine("Ingrese los datos del {0}º cliente \n", i + 1 );
 Console.Write("Nombre ==> ");
 nombres[i] = Console.ReadLine();
 Console.Write("Apellido ==> ");
 apellidos[i] = Console.ReadLine();
 Console.Write("Edad ==> ");
 edad[i] = int.Parse(Console.ReadLine());
 Console.Write("Genero ==> ");
 genero[i] = Console.ReadLine();
 Console.WriteLine(" ");
 }
 Console.Read();
 }
 }
}