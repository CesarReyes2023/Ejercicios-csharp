public record Person(string Marca, string Modelo, string [] PhoneNumbers);

public static class Program
{
    public static void Main()
    {
        var phoneNumbers = new string[2];
        Person person1 = new("Nancy", "Martinez", phoneNumbers);
        Person person2 = new("Nancy", "Martinez", phoneNumbers);
        Console.WriteLine(person1 == person2); // output: true

        person1.PhoneNumbers[0] = "555-1234";
        Console.WriteLine(person1 == person2);// output: true

        Console.WriteLine(ReferenceEquals(person1, person2)); // output: false
    }
}