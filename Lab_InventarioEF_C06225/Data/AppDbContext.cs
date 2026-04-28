using Lab_InventarioEF_C06225.Models;
using Microsoft.EntityFrameworkCore;

namespace Lab_InventarioEF_C06225.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Producto> Productos { get; set; }
    }
}