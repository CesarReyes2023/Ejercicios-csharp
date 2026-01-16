// 1. Clase base con metodo virtual

public class Animal
{
    public virtual void HacerSonido()
    {
        Console.WriteLine("El Animal hace un sonido generico");
    }
}
// 2. Clase derivada que sobrescribe el metodo virtual
public class Perro : Animal
{
    public override void HacerSonido()
    {
        Console.WriteLine("El Perro ladra");
    }
}
// 3. Otra clase derivada que sobrescribre el metodo
public class Gato : Animal
{
    public override void HacerSonido()
    {
        Console.WriteLine("El Gato Maulla");
    }
} 
//4. Demostracion de polimorfismo 
public class Program
{
    public static void Main(string[] args)
    {
        // Una Referencia de tipo Animal puede apuntar a objetos Perro y Gato
        Animal miAnimal1 = new Perro();
        Animal miAnimal2 = new Gato();
        // Al Llamar a HacerSonido, se ejecuta la implementacion de la clase derivada
        miAnimal1.HacerSonido();// Salida: El Perro ladra
        miAnimal2.HacerSonido();// Salida: El gato maulla
    }
}