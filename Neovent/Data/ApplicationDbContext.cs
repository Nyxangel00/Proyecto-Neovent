using Microsoft.EntityFrameworkCore;
using Neovent.Models;

namespace Neovent.Data
{
    // Contexto principal para la conexión y manejo de la base de datos.
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(
            DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // Tablas utilizadas por el sistema.
        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<Rol> Roles { get; set; }
        public DbSet<Espacio> Espacios { get; set; }
        public DbSet<Evento> Eventos { get; set; }
        public DbSet<Reserva> Reservas { get; set; }
    }
}