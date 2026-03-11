using Microsoft.EntityFrameworkCore;
using MedithorCRUD.Models;

namespace MedithorCRUD.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }
        public DbSet<Cliente> Clientes { get; set; }
    }
}