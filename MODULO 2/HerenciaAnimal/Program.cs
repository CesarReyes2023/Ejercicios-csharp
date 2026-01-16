using System;
using System.Security.Cryptography.X509Certificates;



    public class Animal
    {
        //Inicializamos la variable tipo string nombre
        // Estos valores de la clase Animal, se pueden heredar por otros metodos
        public string Nombre { get; set; }

        // referenciamos el metodo comer
        public void Comer()
        {
            Console.WriteLine($"{Nombre} esta comiendo");
            Console.WriteLine($"{Nombre} esta ladrando y come");
            Console.WriteLine($"{Nombre} esta comiendo galletas");
            Console.WriteLine($"{Nombre} esta ladrando para y continua ladrando");
            Console.WriteLine($"{Nombre} esta comiendo y tiene sed");
            
        }
    }
        // Clase derivada (hija) que hereda animal
        // Esto significa que perro automaticamente tiene acceso a las propiedades y metodos animal
        // como Nombre y Comer, sin tener que definirlo de nuevo
         public class Perro : Animal
    {   
        public int Patas { get; set; }
        public string color {get; set; }
        public string tamaño {get; set; }
        public void Ladrar()
        {
            Console.WriteLine($"{Nombre} esta ladrando.");
            Console.WriteLine($"{Nombre} esta ladrando y tiene {Patas} patitas.");
            Console.WriteLine($"{Nombre} esta ladrando y tiene {color} patitas.");
            Console.WriteLine($"{Nombre} esta ladrando u tiene {tamaño} patitas.");
        }
        // Uso 
        // este es el cuerpo del programa,, con los objetos y las instancias de la clase
        public class Program
        {
            public static void Main(string[] args)
        {
            Perro miPerro = new Perro();
            miPerro.Nombre = "Buddy"; // Heredado de Animal
            miPerro.color = "Blanco y Negro";// Heredado de Animal
            miPerro.tamaño = "Pequeñito";// Heredado de Animal
            miPerro.Patas = 4;  // Propio de perro
            miPerro.Comer(); // Metodo heredado de animal
            miPerro.Ladrar(); // Metodo propio de perro
        }
            
        }
        
    }
