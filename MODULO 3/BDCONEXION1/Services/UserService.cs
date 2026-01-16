/// <summary>
/// Implementation of user services
/// </summary>
public class UserService : IUserService
{
    // Instance of OutputService to style output
    OutputService output = new OutputService();

    // Method to list all users
    public void ListUsers()
    {
        // Styling the output
        output.styleOutput();
        Console.WriteLine("Listing all users...");
        output.styleOutput();

        // Fetching users and their orders from the database
        using (var db = new AppDbContextMySqlContext())
        {
            var users = db.Users.ToList();
            var orders = db.Orders.ToList();

            // Displaying user details
            foreach (var item in orders)
            {
                Console.WriteLine($"Date: {item.OrderDate}");
                Console.WriteLine($"User: {item.User?.Username}");
                Console.WriteLine($"Email: {item.User?.UserEmail}");
                output.styleOutput();
            }
        }
    }
}
