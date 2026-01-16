namespace CalculadoraPro.Models
{
    public abstract class Calculo
    {

        // metodo abstracto para las subclases  e implementacion de logica
        public  abstract void Resultado();
        // metodo para la salida de datos
        protected  void ImprimirResultado(string operacion, double valor)
        {
            Console.WriteLine($"\n La Operacion Matematica {operacion} el resultado: {valor} ");
        }
    }
}