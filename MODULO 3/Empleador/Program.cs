

public class Empleador
{
    // procedemos a crear los metodos publicos
    public string Nombres;
    public string Apellidos;
    public int Edad;

    // se procede a crear los metodos privados 
    private double SalarioProgramador;

    // se procede a crear los metodos protegidos
    protected string Oficina;
    protected string Direccion;

    //continuamos con el constrictor
    public Empleador()
    {
        
        Nombres = "César Enrique";
        Apellidos = "Reyes Melendez";
        Edad = 30;

        SalarioProgramador = 1200.00; 
        Oficina = "Dpto. de Desarrollo"; 
        Direccion = "San Salvador."; 
    }

    // Método superior  muestra solo variables privadas y protegidas
    public void Superior()
    {
        Console.WriteLine("=== Datos superiores (privados y protegidos) ===");
        Console.WriteLine($"Salario Programador: {SalarioProgramador}");
        Console.WriteLine($"Oficina asignada: {Oficina}");
        Console.WriteLine($"Dirección: {Direccion} " );
    }
}

// Clase hija: RRHH hereda de Empleador
public class RRHH : Empleador
{
    // Método para mostrar variables PÚBLICAS y PROTEGIDAS
    public void Datos()
    {
        Console.WriteLine("=== Datos visibles desde RRHH (públicos + protegidos) ===");
        Console.WriteLine($"Nombre: {Nombres} " );
        Console.WriteLine($"Apellido: {Apellidos}" );
        Console.WriteLine($"Edad: {Edad}");

        // accesibles porque son protegidos
        Console.WriteLine($"Oficina: {Oficina} ");
        Console.WriteLine($"Dirección: {Direccion} " );
    }
}

// Programa principal
public class Program
{
    public static void Main(string[] args)
    {
        // Instancias solicitadas
        Empleador emp = new Empleador();
        RRHH rrhh = new RRHH();

        // Llamadas a los métodos
        rrhh.Datos(); // públicos + protegidos (herencia)
        emp.Superior(); // privados + protegidos
    }
}