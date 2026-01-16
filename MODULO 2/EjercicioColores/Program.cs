using System;

class Program
{
    static void Main()
    {
        string[] colores = { "azul", "rojo", "verde", "amarillo", "naranja", "negro" };
        Random random = new Random();
        string respuesta;

        do
        {
            Console.Clear();
            Console.WriteLine("=== Juego de Colores al Azar ===\n");

            
            string[] coloresAzar = (string[])colores.Clone();
            for (int i = 0; i < coloresAzar.Length; i++)
            {
                int indiceA = random.Next(coloresAzar.Length);
                string temp = coloresAzar[i];
                coloresAzar[i] = coloresAzar[indiceA];
                coloresAzar[indiceA] = temp;
            }

           
            for (int i = 0; i < coloresAzar.Length; i++)
            {
                Console.WriteLine($"{i}: {coloresAzar[i]}");
            }

            
            Console.Write("\nElige un número de índice (0 - 5): ");
            int indice;
            while (!int.TryParse(Console.ReadLine(), out indice) || indice < 0 || indice >= colores.Length)
            {
                Console.Write("Entrada inválida. Ingrese un número entre 0 y 5: ");
            }

            
            string colorAleatorio = colores[random.Next(colores.Length)];

            Console.WriteLine($"\nHas elegido el índice {indice}, que corresponde al color {coloresAzar[indice]}.");
            Console.WriteLine($"El color seleccionado al azar es: {colorAleatorio}");

            
            if (coloresAzar[indice].Equals(colorAleatorio, StringComparison.OrdinalIgnoreCase))
            {
                Console.WriteLine("¡Has acertado! ");
            }
            else
            {
                Console.WriteLine("No acertaste. ");
            }

            
            Console.Write("\n¿Quieres jugar de nuevo? (s/n): ");
            respuesta = Console.ReadLine().Trim().ToLower();

        } while (respuesta == "s");

        Console.WriteLine("\nGracias por jugar. ¡Hasta la próxima!");
    }
}