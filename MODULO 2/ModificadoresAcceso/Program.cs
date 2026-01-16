using System;

public class ClaseBase
{
    //Miembro publico: Soy Juan y tengo acceso desde cualquier lugar
    public string mensajePublico = "¡Hola soy Juan y soy miembro de la clase publico!";

    // Miembro Protegido: Accesible desde ClaseBase y sus clases derivada
    protected string mensajeProtegido = "¡Hola soy MARTA y tengo acceso protegido en la clase base!";

    // Miembro privado: solo accesible dentro de ClaseBase

    private string mensajePrivado = "Hola soy TELMA y soy miembro de la clase privada de esta clase";

    public void MostrarMensajePrivado()
    {
        Console.WriteLine("Metodo de la clase base que puede acceder al miembro privado");
        Console.WriteLine(mensajePrivado);
    }
}
// La ClaseDerivada es heredera de metodos de la ClaseBase que funge como principal.
public class ClaseDerivada : ClaseBase
{
    public void AccederMiembros()
    {
        Console.WriteLine("Acceso desde la clase derivada");
        Console.WriteLine(mensajePublico);// Accesible
        Console.WriteLine(mensajeProtegido);// Accesible
        //Console.WriteLine(mensajePrivado); ¡Error! no es accesible
        MostrarMensajePrivado();
    }
}
public class Program
{
    public static void Main(string[] args)
    {
        // Accediendo a la instancia objetoBase de la CLaseBase
        ClaseBase objetoBase = new ClaseBase();
        //Accediendo a la instancia objetoDerivada de la ClaseDerivada
        ClaseDerivada objetoDerivada = new ClaseDerivada();
        Console.WriteLine("=== Acceso desde la clase principal (Programa)===");

        Console.WriteLine(objetoBase.mensajePublico); // Accesible
        //Console.WriteLine(objetoBase.mensajeProtegido); // ¡Error!
        //Console.WriteLine(objetoBase.mensajePrivado); // ¡Error!
        objetoBase.MostrarMensajePrivado();

        Console.WriteLine("\n===== Acceso desde la clase derivada =====");
        //Console.WriteLine(objetoDerivada.mensajePublico);// Accesible , pero es mejor unsar un metodo
        objetoDerivada.AccederMiembros();
    }
}