using System;

class Program
{
    static void Main(string[] args)
    {
        // =====================================================================
        //                          CADENA 1 – INSERTAR
        // =====================================================================
        
        Console.WriteLine("=============== FUNCIÓN INSERTAR ===============\n");
        string cadena1 =
        "En la historia, un maestro mata la única vaca de una familia pobre para obligarlos a superar su estancamiento y, eventualmente, prosperan al tener que buscar nuevas oportunidades.";
        Console.WriteLine("CADENA 1 ORIGINAL:\n" + cadena1 + "\n");
        // Insertar al final → posición fija porque siempre es el final
        cadena1 = cadena1 + " escrito por Camilo Cruz";
        Console.WriteLine("CADENA 1 CON INSERCIÓN:\n" + cadena1 + "\n");
        // =====================================================================
        //                          CADENA 1 – BORRAR
        // =====================================================================
        Console.WriteLine("=============== FUNCIÓN BORRAR ===============\n");
        Console.WriteLine("ANTES DE BORRAR 'estancamiento':\n" + cadena1 + "\n");
        cadena1 = cadena1.Remove(98, 15);
        Console.WriteLine("DESPUÉS DE BORRAR 'estancamiento':\n" + cadena1 + "\n");
        
        // =====================================================================
        //                          CADENA 2 – CAMBIAR
        // =====================================================================
        Console.WriteLine("=============== FUNCIÓN CAMBIAR ===============\n");
        string cadena2 =
        "La lección central es que debemos deshacernos de estas \"vacas\" mentales para liberarnos de las limitaciones autoimpuestas y vivir una vida de éxito.";
        Console.WriteLine("CADENA 2 ORIGINAL:\n" + cadena2 + "\n");
        cadena2 = cadena2.Remove(55, 5);
        cadena2 = cadena2.Insert(55, "el toro");
        Console.WriteLine("CADENA 2 DESPUÉS DE REEMPLAZO:\n" + cadena2 + "\n");
        cadena2 = cadena2.Remove(98, 12);
        Console.WriteLine("CADENA 2 FINAL:\n" + cadena2 + "\n");
        Console.WriteLine("============================================================");
    }
}
