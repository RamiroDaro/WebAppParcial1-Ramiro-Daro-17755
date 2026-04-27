using Microsoft.EntityFrameworkCore;
using WebAppParcial1.Models;

namespace WebAppParcial1.Data
{
    public class AppDBcontext : DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder options)
        {
            options.UseSqlServer("Server=(localdb)\\MSSQLLocalDB;Database=ASD;Trusted_Connection=True;MultipleActiveResultSets=True");
        }

        public DbSet<Producto> producto { get; set; }
        public DbSet<Categoria> categoria { get; set; }

    }
}
