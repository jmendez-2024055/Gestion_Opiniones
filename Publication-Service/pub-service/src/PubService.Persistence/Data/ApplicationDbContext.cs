using Microsoft.EntityFrameworkCore;
using PubService.Domain.Entities;

namespace PubService.Persistence.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

    public DbSet<Publicacion> Publicaciones { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Publicacion>(e =>
        {
            e.HasKey(p => p.Id);
            e.Property(p => p.Titulo).IsRequired().HasMaxLength(100);
            e.Property(p => p.Categoria).IsRequired().HasMaxLength(50);
            e.Property(p => p.Contenido).IsRequired().HasMaxLength(5000);
            e.Property(p => p.UserId).IsRequired().HasMaxLength(16);
        });
    }
}