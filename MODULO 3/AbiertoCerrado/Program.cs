using System;
using System.Globalization;

// Interfaz para métodos de pago
public interface ImetodoPago
{
    void Pay(decimal amount);
    decimal amount { get; set; }
}

// Implementación de pago con tarjeta de crédito
public class CreditCardPaymenttarjetadeCredito : ImetodoPago
{
    public decimal amount { get; set; }

    public void Pay(decimal amount)
    {
        // Especificamos la cultura en-US para mostrar dólares
        Console.WriteLine($"Pagando {amount.ToString("C", CultureInfo.GetCultureInfo("en-US"))} con tarjeta de crédito.");
    }
}

// Implementación de pago con PayPal
public class PayPalPayment : ImetodoPago
{
    public decimal amount { get; set; }

    public void Pay(decimal amount)
    {
        Console.WriteLine($"Pagando {amount.ToString("C", CultureInfo.GetCultureInfo("en-US"))} con PayPal.");
    }
}

// Clase que procesa los pagos
public class PaymentProcessor
{
    private readonly ImetodoPago _ImetodoPago;

    public PaymentProcessor(ImetodoPago ImetodoPago)
    {
        _ImetodoPago = ImetodoPago;
    }

    public void ProcessPayment(decimal amount)
    {
        _ImetodoPago.Pay(amount); // Usa la implementación recibida
    }
}

// Programa principal
public class Program
{
    public static void Main(string[] args)
    {
        Console.WriteLine("Ingrese el valor de pago:");
        decimal amount = decimal.Parse(Console.ReadLine());

        Console.WriteLine("Seleccione método de pago: 1 = Tarjeta, 2 = PayPal");
        string opcion = Console.ReadLine();

        ImetodoPago metodoPago;

        if (opcion == "1")
        {
            metodoPago = new CreditCardPaymenttarjetadeCredito();
        }
        else if (opcion == "2")
        {
            metodoPago = new PayPalPayment();
        }
        else
        {
            Console.WriteLine("Opción inválida. Se usará tarjeta de crédito por defecto.");
            metodoPago = new CreditCardPaymenttarjetadeCredito();
        }

        metodoPago.amount = amount;

        PaymentProcessor processor = new PaymentProcessor(metodoPago);
        processor.ProcessPayment(amount);
    }
}
