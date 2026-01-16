public struct Persona
{
    public string Nombre;
    public int Edad;
}
// 2. Crear y usar el arreglo de la estructura
public class Ejemplo
{
    public static void Main(string[] args)
    {
        // 3. Declarar e inicializar el arreglo
        Persona[] listaPersonas = new Persona[3];
        // 4.Asignar valores a los elementos del arreglo
        listaPersonas[0].Nombre = "Ana";
        listaPersonas[0].Edad = 25;

        listaPersonas[1].Nombre = "Luis";
        listaPersonas[1].Edad = 30;

        listaPersonas[2].Nombre = "Sofia";
        listaPersonas[2].Edad = 22;

        // 5. Iterar soble el arreglo para mostras los datos (opcional)
        for (int i = 0; i < listaPersonas.Length; i++)
        {
            Console.WriteLine($"Persona {i + 1}:");
            Console.WriteLine($" Nombre: {listaPersonas[i].Nombre}");
            Console.WriteLine($" Edad: {listaPersonas[i].Edad}");
        }
    }
}