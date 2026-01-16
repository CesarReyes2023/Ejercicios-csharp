using System;

public class CuentaBancaria
{
    // 1. Campo privado: El estado interno (saldo esta oculto).
    private decimal _saldo;
    //2. Propiedad publica: Controla el acceso al campo privado
    public decimal Saldo
    {
        // 3. Getter: permite obtener el valor del saldo
        get { return _saldo; }
        //4. Setter: Permite modificar el saldo, con validacion.
        set
        {
            //Asegura que el saldo no sea negativo.
            if(value >= 0)
            {
                _saldo = value;
            }
            else
            {
                Console.WriteLine("El Saldo no puede ser negativo");
            }
        }
    }
    // Metodo para depositar (ejemplo de otro metodo que opera sobre los datos)
    public void Depositar (decimal cantidad)
    {
        if(cantidad > 0)
        {
            _saldo += cantidad;
        }
        else
        {
            Console.WriteLine ("La cantidad a depositar debe ser positiva.");
        }
    }
    // Metodo para retirar (Ejemplo de otro metodo que opera sobre los datos)
    public bool Retirar(decimal cantidad)
    {
        if (cantidad > 0 && _saldo >= cantidad)
        {
            _saldo -= cantidad;
            return true;
            
        }
        else
        {
            Console.WriteLine("Fondos insufiecientes o cantidad invalida");
            return false;
        }
    }
}
    public class Program
{
    public static void Main(string[] args)
    {
        CuentaBancaria miCuenta = new CuentaBancaria();
        //Usando la propiedad para establecer el saldo inicial ( el setter se ejecuta)
        miCuenta.Saldo = 1000m;
        Console.WriteLine($"Saldo inicial: {miCuenta.Saldo}"); // USando el Getter
        //Usando metodos para modificar el estado de forma controlada
        miCuenta.Depositar(500m);
        Console.WriteLine($"Saldo despues de depositar: {miCuenta.Saldo}");
        //Intentando establecer un valor invalido
        miCuenta.Saldo = -200m;
        Console.WriteLine ($"Saldo despues de retirar fondos insuficientes: {miCuenta.Saldo}");
        //Intentando Retirar fondos insuficientes
        miCuenta.Retirar(2000m);
        Console.WriteLine($"Saldo despues de retirar fondos insifuicientes: {miCuenta.Saldo}");
        // Retiro exitoso
        miCuenta.Retirar(300);
        Console.WriteLine($"Saldo despues de un retiro exitoso: {miCuenta.Saldo}");
    }
}