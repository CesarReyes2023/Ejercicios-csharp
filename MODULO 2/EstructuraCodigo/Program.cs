

namespace LanguajeKeywords
{
    public abstract class Vehicle
    {
        protected string _brand;
        public Vehicle(string brand) => _brand = brand;
        public string GetInfo() => $"This is a {_brand} vehicle.";
        public virtual void StartEngine() => Console.WriteLine($"{_brand} engine is starting...");
        public abstract void Move();

        public abstract int MaxSpeed { get; }
    }
    public class Car : Vehicle
    {
        public Car(string brand) : base(brand) {}
        public override void Move() => Console.WriteLine($"{_brand} car is driving on the road");
        public override int MaxSpeed => 200;
    }
    public class Boat : Vehicle
    {
        public Boat(string brand) : base(brand) {}
        public override void Move() => Console.WriteLine($"{_brand} boat is sailing on the water");
        public override int MaxSpeed =>  50;
    }
    public class abstractExample
    {
        public static void Examples()
        {
            Car car = new Car("Toyota");
            Boat boat= new Boat("Yamaha");

            Console.WriteLine(car.GetInfo());
            car.StartEngine();
            car.Move();
            Console.WriteLine($"Max speed: {car.MaxSpeed} km/h");
        }
    }
    class Program
    {
        static void Main()
        {
            abstractExample.Examples();
        }
    }
}