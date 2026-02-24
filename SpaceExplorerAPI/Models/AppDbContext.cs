using Microsoft.EntityFrameworkCore;

namespace SpaceExplorerAPI.Models
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<User> Users { get; set; }
        public DbSet<Galaxy> Galaxies { get; set; }
        public DbSet<Planet> Planets { get; set; }
        public DbSet<Expedition> Expeditions { get; set; }
    }
}