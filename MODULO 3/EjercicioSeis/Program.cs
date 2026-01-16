using System;
using System.IO;

namespace EjercicioSeis
{
    class Program
    {
        static void Main(string[] args)
        {
            
            string rutaArchivo = @"C:\Users\Grupo B\Documents\proyectos\MODULO 3\EjercicioSeis\notas.txt";
            
            string textoCicloVida = "Ciclo de vida de una variable: se define, se crea el tipo de variable, " +
                                    "se asigna un valor durante el programa se procesa y termina cuando " +
                                    "el programa deja de correr";

            Console.WriteLine("=== Ejercicio Manejo de archivos ===");

            
            try
            {
                
                string? carpeta = Path.GetDirectoryName(rutaArchivo);
                
                if (carpeta != null && !Directory.Exists(carpeta))
                {
                    Directory.CreateDirectory(carpeta);
                }

                // Escribimos el archivo
                File.WriteAllText(rutaArchivo, textoCicloVida);
                Console.WriteLine($"Archivo creado en: {rutaArchivo}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al crear el archivo: {ex.Message}");
            }

            Console.WriteLine("------------------------------------------");

            // 3. PROCESO DE LECTURA
            try
            {
                Console.WriteLine("Extrayendo contenido del archivo...");

                if (File.Exists(rutaArchivo))
                {
                    string contenido = File.ReadAllText(rutaArchivo);
                    Console.WriteLine($"Contenido leído: {contenido}");
                }
                else
                {
                    Console.WriteLine("El archivo no existe en la ruta especificada.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al leer el archivo: {ex.Message}");
            }

            Console.WriteLine("==========================================");
            Console.WriteLine("Presione una tecla para salir...");
            Console.ReadKey();
        }
    }
}