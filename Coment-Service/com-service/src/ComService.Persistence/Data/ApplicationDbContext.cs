using Microsoft.EntityFrameworkCore;
using ComService.Domain.Entities;

namespace ComService.Persistence.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        // Definimos la tabla de comentarios
        public DbSet<Comment> Comments { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configuraciones adicionales (opcional)
            modelBuilder.Entity<Comment>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Content).IsRequired().HasMaxLength(500);
                
                // Si tuvieras las entidades User/Post en este proyecto, 
                // aquí configurarías las llaves foráneas.
            });
        }
    }
}