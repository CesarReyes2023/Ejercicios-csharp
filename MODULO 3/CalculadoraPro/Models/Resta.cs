namespace CalculadoraPro.Models
{
    public class Resta : Calculo
    {
        // Uso de de get y set
        public int Numero1 { get; set; }
        public int Numero2 { get; set; }
    

        public override void Resultado()
        {
         int resta =    Numero1 - Numero2 ;
         ImprimirResultado("Resta", resta);
        }

    }
}