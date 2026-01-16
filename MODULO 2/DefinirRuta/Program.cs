using System;
using System.IO;

public class Program
{
    public static void Main(string[] args)
    {
        string rutaArchivo = "discoDuro.txt";

        string parrafo1 = "Es un dispositivo de almacenamiento de datos no volátil que guarda información digital como el sistema operativo.";
        string parrafo2 = "Aplicaciones y archivos. Se compone de platos magnéticos giratorios y un cabezal de lectura/escritura.";
        string parrafo3 = "Los tipos principales son el disco duro mecánico (HDD).";
        string parrafo4 = "La unidad de estado sólido (SSD), siendo los SSD más rápidos, duraderos y eficientes energéticamente.";

        string contenido = parrafo1 + "\n" + parrafo2 + "\n" + parrafo3 + "\n" + parrafo4;

        File.WriteAllText(rutaArchivo, contenido);

        Console.WriteLine("Se ha creado el archivo exitosamente.");
    }
}
