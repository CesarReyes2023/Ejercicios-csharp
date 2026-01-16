public class Program
{
    public static void Main(string[] args)
    {
        IUserService userService = new UserService();
        userService.ListUsers();

        // close the database connection

        using (var db = new AppDbContextMySqlContext())
        {
            db.CloseConnection();
        }
    }
}