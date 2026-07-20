using Microsoft.EntityFrameworkCore;
using API_ANDAMOVA_TEC.models;

namespace API_ANDAMOVA_TEC.data
{
    public class appDBcontext : DbContext
    {
        public appDBcontext(DbContextOptions<appDBcontext> options) : base(options)
        {
        }

        public DbSet<producto> Productos { get; set; }
        public DbSet<clientes> Clientes { get; set; }
        public DbSet<ventas> Ventas { get; set; }
        public DbSet<detalleventa> DetallesVentas { get; set; }
    }
}