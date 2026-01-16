using System;

public class CalculadoraCostos
{
    public static decimal CalcularCostoTotal(decimal precioBase, decimal porcentajeImpuesto)
    {
        if (precioBase < 0 || porcentajeImpuesto < 0)
        {
            throw new ArgumentException("El precio base y el impuesto no pueden ser negativos.");
        }

        decimal impuesto = precioBase * (porcentajeImpuesto / 100);
        decimal costoFinal = precioBase + impuesto;
        return costoFinal;
    }
    public static void Main(string[] args)
    {
        decimal precioProducto = 150.75m;
        decimal tasaImpuesto = 16m;
        decimal costoTotal = CalcularCostoTotal(precioProducto, tasaImpuesto);


        Console.WriteLine($"Precio Base: {precioProducto}");
        Console.WriteLine($"Impuesto ({tasaImpuesto}%): {(costoTotal - precioProducto):C}");
        Console.WriteLine($"Costo Total: {costoTotal:C}");
    }
}


