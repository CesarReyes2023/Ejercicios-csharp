// <summary>

// Interface for user services

using System.Reflection.Metadata;

public interface IUserService
{
    // Method to list all users
    void ListUsers();
    // method to create a new user

    void CreateNewUser(Users newUser);

    void ListOrders();

    Users GetUserById( int userId );

    // method to Update a record

    bool UpdateUserMail(int userId, string newEmail);

    bool DeleteUser(int userId);

    
}