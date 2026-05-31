using Microsoft.EntityFrameworkCore;
using GestionClientes.Models;

namespace GestionClientes.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Cliente> Clientes { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            
            // Configuraciones adicionales si son necesarias
            modelBuilder.Entity<Cliente>().ToTable("Clientes");
        }
    }
}
