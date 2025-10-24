using Microsoft.EntityFrameworkCore;
using InterfazWPF.Models;

namespace InterfazWPF.Services
{
    public class DataService : DbContext
    {
        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<Producto> Productos { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(@"Server=ASUSZENBOOK\SQLEXPRESS;Database=RestauranteDB;Trusted_Connection=True;TrustServerCertificate=True;");

        }
    }
}
