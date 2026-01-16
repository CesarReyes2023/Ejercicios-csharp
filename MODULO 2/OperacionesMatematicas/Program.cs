// Clase base (base class)
public abstract class OperacionMatematica
{
    // Metodo virtual que puede ser sobrescrito
    public virtual double Calcular(double a, double b)
    {
        return 0; // Implementacion por defecto o abstracta 
    }
}
// Clase Derivada 1 
public class Suma : OperacionMatematica
{
    //Sobre escribe el metodo pala suma
    public override double Calcular(double a, double b)
    {
        return a + b;
    }
}
// Clase  Derivada 2
public class Resta : OperacionMatematica
{
    // sobrescribe el metodo para la resta
    public override double Calcular(double a, double b)
    {
        return a - b;
    }
}
// Clase  Derivada 3
public class Multiplicacion : OperacionMatematica
{
    // sobrescribe el metodo para la resta
    public override double Calcular(double a, double b)
    {
        return a * b;
    }
}
// Clase Principal para demostracion 
public class Program
{
    public static void Main(string[] args)
    {
        // Creamos la lista de la clase base
        List<OperacionMatematica> operaciones = new List<OperacionMatematica>();
        //Añadimos instancias de las clases derivadas 
        operaciones.Add(new Suma());
        operaciones.Add(new Resta());
        operaciones.Add(new Multiplicacion());

        double num1 = 10;
        double num2 = 5;

        // Iteramos sobre la lista y llamamos al metodo Calcular.
        //el metodo correcto cuando se llama seguen el tipo de objeto en tiempo de ejecucion
        foreach(var op in operaciones)
        {
            //Aqui se demuestra el polimorfismo: "op puede ser suma,Resta o Multiplicacion 
            // Y se llamara la implementacion correcta de calcular de cada uno 
            Console.WriteLine($"El resultado es: {op.Calcular(num1, num2)}");
        }
    }
}