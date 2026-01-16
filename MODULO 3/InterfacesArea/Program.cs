using System;

namespace CsharpInterface
{
    interface IPolygon
    {
        // method without body

        void calculateArea(int l, int b);
       
    }
    class Rectangle : IPolygon
    {
        public void calculateArea(int l, int b)
        {
            int area = l * b;
            Console.WriteLine("Area del rectangulo" + area);
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Rectangle r1 = new Rectangle();

            r1.calculateArea(18, 15);
        }
    }
}