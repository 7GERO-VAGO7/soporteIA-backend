using Microsoft.EntityFrameworkCore;
using SoporteIA.Domain.Entities;

namespace SoporteIA.Infrastructure.Persistence
{
    public class SoporteDbContext : DbContext
    {
        public SoporteDbContext(DbContextOptions<SoporteDbContext> options)
            : base(options) { }

        public DbSet<Usuario> Usuarios => Set<Usuario>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Usuario>(entity =>
            {
                entity.HasKey(u => u.Id);
                entity.HasIndex(u => u.Email).IsUnique();
                entity.Property(u => u.Nombre).IsRequired().HasMaxLength(100);
                entity.Property(u => u.Email).IsRequired().HasMaxLength(150);
                entity.Property(u => u.PasswordHash).IsRequired();
                entity.Property(u => u.Departamento).IsRequired().HasMaxLength(80);
                entity.Property(u => u.Rol).IsRequired().HasMaxLength(40);
            });
        }
    }
}