using System;

class Program
{
    static void Main(string[] args)
    {
        int[] array1 = {0,0};
        int[] array2 = {0,0};

        try
        {
            Array.Copy(array1, array2, array1.Length-1);
            Console.Write("hola");
        }
        catch (ArgumentOutOfRangeException e)
        {
            Console.WriteLine($"Error: {e}");
            throw;
        }
        finally
        {
            Console.WriteLine("This statement is always executed");
        }
    }
}
