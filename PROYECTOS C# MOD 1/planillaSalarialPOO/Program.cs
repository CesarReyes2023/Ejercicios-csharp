using System;
class Empleado
{
    public string Nombre { get; set; }
    public string Puesto { get; set; }
    public double Salario { get; set; }

    public double AFP { get; private set; }
    public double ISSS { get; private set; }
    public double RENTA { get; private set; }

    public double TOTAL { get; private set; }

    public Empleado(string nombre, string puesto, double salario)
    {
        Nombre = nombre;
        Puesto = puesto;
        Salario = salario;
        CalcularImpuestos();
    }
    private void CalcularImpuestos()
    {
        AFP = Salario * 0.0725;
        ISSS = Salario * 0.03;
        double salarioNeto = Salario - AFP - ISSS;
        RENTA = salarioNeto > 550 ? salarioNeto * 0.10 : 0;
        TOTAL = salarioNeto - RENTA;

    }
    public void MostrarInformacion()
    {

        Console.WriteLine($"\n Nombre: {Nombre}");
        Console.WriteLine($"Puesto: {Puesto}");
        Console.WriteLine($"Salario mensual: {Salario:F2}");
        Console.WriteLine($"Descuentos:");
        Console.WriteLine($" AFP (7.25%) {AFP:F2}:");
        Console.WriteLine($"ISSS (3%) {ISSS:F2}:");
        Console.WriteLine($"RENTA: {RENTA:F2}:");
        Console.WriteLine($"Total a pagar (salario liquido): ${TOTAL:F2}");
        Console.WriteLine($"Total quincena: ${TOTAL / 2:F2}");
    }
}
class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("======PLANILLA SALARIAL / EL BARATITO=======");
        Console.WriteLine("Ingrese la cantidad de empleados a procesar");
        int n = int.Parse(Console.ReadLine());

        List<Empleado> empleados = new List<Empleado>();
        for (int i = 0; i < n; i++)
        {
            Console.WriteLine($"\nEmpleado #{i + 1}");
            Console.WriteLine("Ingrese nombre del empleado");
            string nombre = Console.ReadLine();

            Console.WriteLine("Seleccione el puesto del empleado");
            Console.WriteLine("1. Gerente");
            Console.WriteLine("2. Sub Gerente");
            Console.WriteLine("3. Contador");
            Console.WriteLine("4. Tecnicos");
            Console.WriteLine("5. Servicio de mantenimiento");
            Console.WriteLine("6. Seguridad");
            int OpcionPuesto = int.Parse(Console.ReadLine());

            string puesto = "";
            double ReferenciaSalarial = 0;

            switch (OpcionPuesto)
            {
                case 1:
                    puesto = "Gerente";
                    ReferenciaSalarial = 1500.00;
                    break;
                case 2:
                    puesto= "Sub Gerente";
                    ReferenciaSalarial = 1200.00;
                    break;
                case 3:
                    puesto = "Contador";
                    ReferenciaSalarial = 1000.00;
                    break;
                case 4:
                    puesto = "Tecnicos";
                    ReferenciaSalarial = 800.00;
                    break;
                case 5:
                    puesto = "Servicio de mantenimiento";
                    ReferenciaSalarial = 550.00;
                    break;
                case 6:
                    puesto = "Seguridad";
                    ReferenciaSalarial = 600.00;
                    break;
                default:
                    Console.WriteLine("Opcion no valida");
                    i--; ;
                    continue;
             }
            Console.Write($"Ingrese el salario mensual de {nombre} (referencia: ${ReferenciaSalarial}) ");
            double salario = double.Parse(Console.ReadLine());

            if (salario < ReferenciaSalarial)
            {
                Console.WriteLine($"Error: el salario ingresado es menos que la referencia para el puesto");

                i--; continue;
            }
            empleados.Add(new Empleado(nombre, puesto, salario));
            Console.WriteLine("\n===PLANILLA COMPLETA===");
            foreach (var empleado in empleados)
            {
                empleado.MostrarInformacion();
            }


                
                
            }

        }
    }
