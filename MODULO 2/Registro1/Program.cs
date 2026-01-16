public record Person(string FirstName, string LastName);

public static class Program
{
    public static void Main()
    {
        Person person = new("Katherine", "Manzano");
        Console.WriteLine(person);
        //output: Person {FirstName = Katherine, LastName = Manzano}
    }
}