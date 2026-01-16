public class Usuario
{
    public string Nombre { get; set; }
    public string Email { get; set; }

    public bool GuardarUsuario(Usuario usuario)
    {
        // Lógica de validación
        if (string.IsNullOrEmpty(usuario.Nombre) || string.IsNullOrEmpty(this.Email))
        {
            // ... código de validación
            return false;
        }

        // Lógica de persistencia en la base de datos
        // ... código para guardar en la base de datos

        Console.WriteLine($"Usuario {usuario.Nombre} guardado en la base de datos");
        return true;
    }
}

public class Program
{
    public static void Main(string[] args)
    {
        var usuario = new Usuario { Nombre = "Cesar", Email = "cesar@example.com" };
        usuario.GuardarUsuario(usuario);
    }
}
