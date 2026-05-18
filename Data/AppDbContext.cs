using Microsoft.EntityFrameworkCore;
using GestionCafeterias.Models;

namespace GestionCafeterias.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Producto> Productos { get; set; } = null!;
    }
}