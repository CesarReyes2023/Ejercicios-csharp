// clase abstracta
abstract class Animal
{
    // metodo abstracto
    public abstract void animalSound();
    // metodo Regular
    public void Sleep(){
        Console.WriteLine("Zzzzz...");
    }
}
// clase derivada (inerencia de clase Animal)
class Pig : Animal
{
    // implementacion del metodo abstracto
    public override void animalSound()
    {
        Console.WriteLine("Oink Oink");
    }
}
class Program
{
    static void Main(string[] args)
    {
        Pig myPig = new Pig(); // crear un objeto de la clase Pig
        myPig.animalSound(); // llamar al metodo abstracto
        myPig.Sleep (); // llamar al metodo regular
    }
}