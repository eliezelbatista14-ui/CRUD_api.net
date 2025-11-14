using GestorAlquiler.API.Models;
using Microsoft.EntityFrameworkCore;

namespace GestorAlquiler.API.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options) { }

        public DbSet<Equipo> Equipos { get; set; }
    }
}
