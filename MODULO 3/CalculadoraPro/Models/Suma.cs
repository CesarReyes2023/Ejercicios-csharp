namespace CalculadoraPro.Models
{
    public class Suma : Calculo
    {
        // Uso de de get y set
        public int Numero1 { get; set; }
        public int Numero2 { get; set; }
        public int Numero3 { get; set; }

        public override void Resultado()
        {
         int suma =    Numero1 + Numero2 + Numero3;
         ImprimirResultado("Suma", + suma);
        }

    }
}