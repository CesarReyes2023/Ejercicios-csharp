using System;

internal class Program()
{
    static void Main(string[] args)
    {
        string[] colores = new string[8];
        colores[0] = " Verde";
        colores[1] = " Azul";
        colores[2] = " Blanco";
        colores[3] = " Morado";
        colores[4] = " Rosado";
        colores[5] = " Amarillo";
        colores[6] = " Negro";
        colores[7] = " Cafe";
        for (int i = 0; i < 8; i++)
        {
            Console.WriteLine(colores[i]);
        }
        Console.ReadKey();
    }
    
    
}