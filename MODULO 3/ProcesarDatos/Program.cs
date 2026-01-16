// clase base (abstracta o no) con un metodo virtual

public abstract class ProcesadorDatos
{
    // el metodo 'procesar' puede ser implementado de forma diferente en las clases derivadas.
    // abstract hace que sea obligarorio sobreescribirlo. virtual permite que sea sobrescrito
    public abstract void Procesar(string dato);

    // clase derivada para procesamiento de entrada (ej. un string)

    public class ProcesadorEntrada : ProcesadorDatos
    {
        // sobrescribe el metodo 'procesar' para manejar datos de entrada
        public override void Procesar(string dato)
        {
            // logica para procesar datos de entrada
            Console.WriteLine($"Recibido como entrada: {dato}");
        }
        
    }

    // clase derivada para procesamiento de salida (ej. un string o un objeto)
    public class ProcesadorSalida : ProcesadorDatos
    {
        // sobrescribe el metodo 'procesar' para manejar datos de salida
        public override void Procesar(string dato)
        {
            // logica para procesar datos de salida
            Console.WriteLine($"Procesando como salida: {dato.ToUpper()}");
        }
    }
    // ejemplo de uso en el metodo main o en otro metodo de una clase
    public class Program
    {
        public static void Main(string[] args)
        {
            ProcesadorDatos entrada = new ProcesadorEntrada();
            entrada.Procesar("datos de entrada");

            ProcesadorDatos salida = new ProcesadorSalida();
            salida.Procesar("datos de salida");

            // se utiliza el mismo metodo 'procesar' con diferentes objetos

            entrada.Procesar("se espera la comprension de este modelo de codigo, aplica polimorfismo y abstraction");
            salida.Procesar("identifica la clase padre y la clase heredera");

            // se puede usar una lista de la clase base para almacenar y procesar ambos tipos de objetos
            List<ProcesadorDatos> procesadores = new List<ProcesadorDatos>
            {
                entrada,
                salida
            };

            foreach (var procesador in procesadores)
            {
                // El mismo metodo 'Procesar' se comporta de manera diferente segun el objeto
                procesador.Procesar("en este momento se vera la salida del procesado de salida");
            }
        }
    }
}