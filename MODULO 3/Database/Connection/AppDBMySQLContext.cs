using System;
using Microsoft.EntityFrameworkCore;
using Pomelo.EntityFrameworkCore.MySql.Infrastructure;

public class AppDBMySQLContext : DbContext
{
    private string Host = "localhost";
    private string Port = "3306";
    private string Database = "user";
    private string Username = "root";
    private string Password = "";

    public DbSet<Users> Users { get; set; }
    public DbSet<Orders> Orders { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        var serverVersion = new MySqlServerVersion(new Version(8, 0, 32));
        string connectionString = @$"Server={Host};
Port={Port};
Database={Database};
Uid={Username};
Pwd={Password};";

        optionsBuilder.UseMySql(connectionString, serverVersion);
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Users>().ToTable("users");
        modelBuilder.Entity<Orders>().ToTable("orders");
    }

    public void CloseConnection()
    {
        Console.WriteLine("Cerrando base de datos");
        base.Dispose();
        Console.WriteLine("La conexión fue cerrada");
    }
}
