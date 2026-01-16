using System;

namespace CalculadoraPro.Models
{
    public class Potencia : Calculo
    {
        public double BaseNumero { get; set; }
        public double Exponente { get; set; }

        public override void Resultado()
        {
            double resultado = Math.Pow(BaseNumero, Exponente);
            ImprimirResultado($"Potencia", resultado);
        }
    }
}
