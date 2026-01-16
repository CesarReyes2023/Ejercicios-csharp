// ejemplo de uso en el metodo main

public class Animal
{
    public virtual void HacerPresencia()
    {
        Console.WriteLine("El animal ruge para llamar a la manada");
    }
}

// Clase derivada que anula el metodo
public class Perro : Animal
{
    public override void HacerPresencia()
    {
        Console.WriteLine("El perro ladra para advertir presencia o intruzo");
    }
}
// Otra clase derivada que anula el metodo
public class Gato : Animal
{
    public override void HacerPresencia()
    {
        Console.WriteLine("El gato aunque lo quiera perder vuelve a casa, no se como le hace");
    }
}
public class Program
{
    public static void Main(string[] args)
    {
        // Se crea una lista de la clase base Animal
        List<Animal> animales = new List<Animal>();
        // se agregan objetos de las clases derivadas
        animales.Add(new Perro());
        animales.Add(new Gato());
        animales.Add(new Animal()); // Incluye tambien un objeto de la clase base

        // se itera sobre la lista. cada llamada a HacerSonido()Ejecutara la version
        //correcta segun el tipo de objeto en tiempo de ejecucion.
        foreach (Animal a in animales)
        {
            a.HacerPresencia();
        }
        // Salida:
        // El perro ladra ¡Guau!
        // El gato maulla ¡Miau!
        // El animal hace un sonido
    }
}