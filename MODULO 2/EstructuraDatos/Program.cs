using System;

class PointTest
{
    public int x;
    public int y;
}
class Program
{
    static void Main(string[] args)
    {
        var p = new PointTest();
        p.x = 10;
        p.y = 15;

        Console.WriteLine($"x = {p.x},y = {p.y}");
    }
}