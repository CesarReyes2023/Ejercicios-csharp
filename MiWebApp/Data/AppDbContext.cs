using Microsoft.EntityFrameworkCore;
using MiWebApp.Models;
using Microsoft.Extensions.Options;
namespace MiWebApp.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext>options) : base(options)
    
        {

        }
        public DbSet<Producto> Productos { get; set; }
    }
    
}