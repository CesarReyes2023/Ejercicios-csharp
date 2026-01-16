using System;

namespace VolumenFiguras
{
    
    // Interfaz que obliga a las figuras a implementar un método para calcular volumen.
    
    public interface IVolumen
    {
        double Calcular();
    }

  
    // Representa un cubo y permite calcular su volumen.
   
    public class Cubo : IVolumen
    {
        private double lado;

        
        // Constructor del cubo que recibe el valor del lado.
        
        public Cubo(double lado)
        {
            this.lado = lado;
        }

        
        // Calcula el volumen del cubo: lado^3
        
        public double Calcular()
        {
            return Math.Pow(lado, 3);
        }
    }

   
    // Representa un cilindro y permite calcular su volumen.
   
    public class Cilindro : IVolumen
    {
        private double radio;
        private double altura;

        
        // Constructor del cilindro que recibe radio y altura.
        
        public Cilindro(double radio, double altura)
        {
            this.radio = radio;
            this.altura = altura;
        }

       
        // Calcula el volumen del cilindro: π * r^2 * h
        
        public double Calcular()
        {
            return Math.PI * Math.Pow(radio, 2) * altura;
        }
    }

   
    // Representa una esfera y permite calcular su volumen.
    
    public class Esfera : IVolumen
    {
        private double radio;

       
        // Constructor de la esfera que recibe el radio.
        
        public Esfera(double radio)
        {
            this.radio = radio;
        }

        
        // Calcula el volumen de la esfera: (4/3) * π * r^3
        
        public double Calcular()
        {
            return (4.0 / 3.0) * Math.PI * Math.Pow(radio, 3);
        }
    }

    
    //   PROGRAMA PRINCIPAL
    

    class Program
    {
        
        // Método que solicita un número al usuario y valida la entrada.
        
        private static double LeerDouble(string mensaje)
        {
            double valor;

            // Ciclo para obligar al usuario a ingresar un número válido
            while (true)
            {
                Console.Write(mensaje);

                if (double.TryParse(Console.ReadLine(), out valor) && valor > 0)
                {
                    return valor;
                }

                Console.WriteLine("Valor inválido. Intente nuevamente.\n");
            }
        }

        
        // Método principal del programa: crea figuras y calcula sus volúmenes.
        
        public static void Main(string[] args)
        {
            Console.WriteLine("============= CÁLCULO DE VOLÚMENES =============\n");

            // *** CUBO ***
            Console.WriteLine("=========== Cubo ===========");
            double lado = LeerDouble("Ingrese el lado del cubo: ");
            IVolumen cubo = new Cubo(lado);
            Console.WriteLine($"Volumen del cubo: {cubo.Calcular()}\n");

            // *** CILINDRO ***
            Console.WriteLine("=========== Cilindro ===========");
            double radioC = LeerDouble("Ingrese el radio del cilindro: ");
            double alturaC = LeerDouble("Ingrese la altura del cilindro: ");
            IVolumen cilindro = new Cilindro(radioC, alturaC);
            Console.WriteLine($"Volumen del cilindro: {cilindro.Calcular()}\n");

            // *** ESFERA ***
            Console.WriteLine("=========== Esfera ===========");
            double radioE = LeerDouble("Ingrese el radio de la esfera: ");
            IVolumen esfera = new Esfera(radioE);
            Console.WriteLine($"Volumen de la esfera: {esfera.Calcular()}\n");

            Console.WriteLine("==================================");
            Console.WriteLine("Gracias por usar el programa.");

            
        }
    }
}

