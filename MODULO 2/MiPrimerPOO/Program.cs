using System;

namespace Mi_Primer_POO
{
    class Program
    {
        static void Main(string[] args)
        {
            // se crean las instancias la clase Auto que permitan dar salida

            Auto vocho1=  new Auto();
            vocho1.color = "verde";
            vocho1.modelo=2015;
            vocho1.marca="vocho";
            // dar salida a los atributos de la clase Auto Vocho
            Console.WriteLine(vocho1.color);
            Console.WriteLine(vocho1.modelo);
            Console.WriteLine(vocho1.marca);
            // INVOCAMOS AL METODO ENCIENDE,ACELERA,FRENA
            vocho1.enciende();
            vocho1.acelara();
            vocho1.frena();
            // se desea crear otro tipo de vehiculo con sus atributos , y sus metodos
             Auto Toyota=  new Auto();
            Toyota.color = "azul";
            Toyota.modelo=2020;
            Toyota.marca="Yaris";
            // dar salida a los atributos de la clase Auto Toyota
            Console.WriteLine(Toyota.color);
            Console.WriteLine(Toyota.modelo);
            Console.WriteLine(Toyota.marca);

            Console.Read();
        }
    }
            // Crearemos nuestra clase Auto esta debe estar fuera de la clase principal
        class Auto
    {
        public string color="";
        public int modelo=0;
        
        public string marca="";
        // crearemos los tres metodos de la clase y devolveran nada con el metodo void
        public void enciende()
        {
            Console.WriteLine(" se encendio el auto de mi clase");
        }
        public void acelara()
        {
            Console.WriteLine("El auto esta acelerando a medio motor");
        }
        public void frena()
        {
            Console.WriteLine("El auto esta frenando");
        }
    }
}

