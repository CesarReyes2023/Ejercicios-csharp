namespace CapaEntidad {

    
    public class Usuario
    {
        public string Id { get; set;}
        public string Username { get; set;}
        public string PasswordHash { get; set;}
        public string Rol { get; set;}

        public bool Activo { get; set;}
        
    }
}