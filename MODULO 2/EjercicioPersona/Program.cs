public record Person(string FirstName,string LastName);

public class Program
{
    public static void Main(string[] args)
    {
        var person1 = new Person("Jose","Rivera");
        var person2 = new Person("Jose","Rivera");
        var person3 = new Person("Yaneth","Flores");

        Console.WriteLine($"person1 : {person1}");
        Console.WriteLine($"person2 : {person2}");
        Console.WriteLine($"person3 : {person3}");

        Console.WriteLine($"person1 == person2:{person1 == person2}");
        Console.WriteLine($"person1 == person3:{person1 == person3}");
        
    }
}
