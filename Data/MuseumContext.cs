using Microsoft.EntityFrameworkCore;
using Museum_Management_System.Models;
namespace Museum_Management_System.Data
{
    public class MuseumContext : DbContext
    {
        public MuseumContext(DbContextOptions<MuseumContext> options)
            : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Artwork> Artworks { get; set; }
        public DbSet<Artist> Artists { get; set; }
        public DbSet<Gallery> Galleries { get; set; }
    }
}
