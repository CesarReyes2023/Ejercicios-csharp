using System;
namespace Listas
{
    internal class Listas
    {
        static void Main(string[] args)
        {
            List<string> mascotas = new List<string>();
            // esta opcion es para agregar una datos a la lista

            mascotas.Add("gatos");
            mascotas.Add("perros");
            mascotas.Add("conejos");
            mascotas.Add("lagartos");
            mascotas.Add("hipopotamos");
            mascotas.Add("jirafas");
            mascotas.Add("monos");
            mascotas.Add("gorilas");
            mascotas.Add("elefantes");
            mascotas.Add("jaguares");
            mascotas.Add("venados");
            mascotas.Add("osos");
            mascotas.Add("guacamayas");
            Console.WriteLine(mascotas.Count);

            foreach (string mascota in mascotas)
            {
                Console.WriteLine(mascota);

            }
        }
    }
}