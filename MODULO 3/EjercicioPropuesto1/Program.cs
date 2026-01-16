using System;
namespace ProgramaFamilia
{
    public interface familia
    {
        void cuido();
    }

    public class Hijos : familia
    {
        public void cuido()
        {
            Console.WriteLine("Los hijos deberán cuidar de sus pertenecías y del aseo de sus habitaciones incluyendo su aseo personal");

        }
    }   
    public class Casa : familia
    {
        public void cuido()
        {
            Console.WriteLine("cuidar de limpieza general, pintura interna y externa , decoración , sembrar plantas y de podar arboles si los tienen, limpieza de piso y techo.");

            
        }
    }

    public class Carro : familia
    {
        public void cuido()
        {
            Console.WriteLine("cuidar del mantenimiento de la parte mecánica y pintura del vehículo, limpieza externa e interna.");

        }
    }

    public class Jardin : familia
    {
        public void cuido()
        {
            Console.WriteLine("cuidar de plantas ya existentes, poda de árbol, y compra de otras plantas ornamentales,para embellecer la casa"); 
            
    }
}
    class Program
    {
        static void Main(string[] args)
        {
            familia hijos = new Hijos();
            familia casa = new Casa();
            familia carro = new Carro();
            familia jardin = new Jardin();

            hijos.cuido();
            casa.cuido();
            carro.cuido();
            jardin.cuido();

            Console.ReadKey();
        }
    }
}


    
    
    


