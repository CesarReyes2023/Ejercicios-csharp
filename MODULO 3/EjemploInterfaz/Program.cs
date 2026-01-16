// definicion de la interfaz
// ejemplo de interfaz vehiculo

public interface IVehiculo
{
    void Conducir();

    // Implementacion de la interfaz en una clase

    public class Carro : IVehiculo
    {
        public void Conducir()
        {
            Console.WriteLine("El carro se esta conduciendo.");
        }
    }

    // Otra implementacion

    public class Motocicleta : IVehiculo
    {
        public void Conducir()
        {
            Console.WriteLine("La motocicleta se esta conduciendo");
        }
    }
    // uso
    public class Program
    {
        public static void Main(string[] args)
        {
            IVehiculo mivehiculo = new Carro();
            mivehiculo.Conducir(); // Salida  : El carro esta siendo conducido

            mivehiculo = new Motocicleta();
            mivehiculo.Conducir();// Salida: La motocicleta esta siendo conducida.
        }
    }
}