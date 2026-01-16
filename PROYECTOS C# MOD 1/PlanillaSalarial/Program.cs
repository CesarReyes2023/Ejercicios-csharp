using System;
using System.IO.IsolatedStorage;

class PlanillaSalarial
{
    public static void Main(string[] args)
    {
        Console.WriteLine("INGRESE PLANILLA -- EL BARATIO \n");
        Console.WriteLine("Ingrese la cantidad de empleados que quiere ingresar");
        int n = int.Parse(Console.ReadLine());

        string[] nombre = new string[n];
        string[] puesto = new string[n];
        double[] salario = new double[n];
        double[] afp = new double[n];
        double[] isss = new double[n];
        double[] renta = new double[n];
        double[] total = new double[n];

        for (int i = 0; i < n; i++)
        {
            Console.WriteLine($"Empleado #{i + 1}");

            Console.WriteLine("Ingrese el nombre del empleado:   ");
            nombre[i] = Console.ReadLine();

            Console.WriteLine("Seleccione el puesto del empLeado");
            Console.WriteLine("1. Gerente");
            Console.WriteLine("2. Sub Gerente");
            Console.WriteLine("3. Contador");
            Console.WriteLine("4. Tecnicos");
            Console.WriteLine("5. Servicio de mantenimiento");
            Console.WriteLine("6. Seguridad");

            int opcionPuesto = int.Parse(Console.ReadLine());

            double referenciaSalarial = 0;
            switch (opcionPuesto)
            {
                case 1:
                    puesto[i] = "Gerente";
                    referenciaSalarial = 1500.00;
                    break;
                case 2:
                    puesto[i] = "Sub Gerente";
                    referenciaSalarial = 1200.00;
                    break;
                case 3:
                    puesto[i] = "Contador";
                    referenciaSalarial = 1000.00;
                    break;
                case 4:
                    puesto[i] = "Tecnicos";
                    referenciaSalarial = 800.00;
                    break;
                case 5:
                    puesto[i] = "Servicio de mantenimiento";
                    referenciaSalarial = 550.00;
                    break;
                case 6:
                    puesto[i] = "Seguridad";
                    referenciaSalarial = 600.00;
                    break;
                default:
                    Console.WriteLine("Opcion no valida");
                    i--; ;
                    continue;
            }

            Console.WriteLine($"Ingrese el salario de {nombre[i]} (referencia: $ {referenciaSalarial})");
            salario[i] = double.Parse(Console.ReadLine());

            if (salario[i] < referenciaSalarial)
            {
                Console.WriteLine($"Error en el salario ingresado es menor que la referencia para el puesto {puesto[i]} (${referenciaSalarial})");
                i--; 
                continue;
            }

            afp[i] = salario[i] * 0.0725;
            isss[i] = salario[i] * 0.03;
            double salarioNeto = salario[i] - afp[i] - isss[i];
            renta[i] = salarioNeto > 550 ? salarioNeto * 0.10 : 0;
            total[i] = salarioNeto - renta[i];

        }
        Console.WriteLine("\n =======PLANILLA COMPLETA=======");
            for (int i = 0; i < n; i++)
        {
            Console.WriteLine($"\nEmpleado # {i + 1}");
            Console.WriteLine($"Nombre: {nombre[i]}");
            Console.WriteLine($"Puesto: {puesto[i]}");
            Console.WriteLine($"Salario mensual: {salario[i]:F2}");
            Console.WriteLine($"Descuentos:");
            Console.WriteLine($" AFP (7.25%) {afp[i]:F2}:");
            Console.WriteLine($"ISSS (3%) {isss[i]:F2}:");
            Console.WriteLine($"RENTA: {renta[i]:F2}:");
            Console.WriteLine($"Total a pagar (salario liquido): ${total[i]:F2}");
            Console.WriteLine($"Total quincena: ${total[i]/2:F2}");
        }
            
            
            }
        }
    