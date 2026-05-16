using Microsoft.EntityFrameworkCore;
using SoporteIA.Domain.Entities;

namespace SoporteIA.Infrastructure.Persistence
{
    public class SoporteDbContext : DbContext
    {
        public SoporteDbContext(DbContextOptions<SoporteDbContext> options)
            : base(options) { }

        public DbSet<Usuario> Usuarios => Set<Usuario>();
        public DbSet<RegistroAcceso> RegistrosAcceso => Set<RegistroAcceso>();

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
                entity.Property(u => u.DiasHabiles).HasConversion(
                    v => string.Join(",", v),
                    v => v.Split(",", StringSplitOptions.RemoveEmptyEntries));
            });

            modelBuilder.Entity<RegistroAcceso>(entity =>
            {
                entity.HasKey(r => r.Id);
                entity.Property(r => r.Departamento).IsRequired().HasMaxLength(80);
                entity.Property(r => r.TipoRegistro).IsRequired().HasMaxLength(20);
                entity.Property(r => r.MotivoBloqueado).HasMaxLength(200);
                entity.HasOne(r => r.Usuario)
                    .WithMany()
                    .HasForeignKey(r => r.UsuarioId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // Seed Admin
            modelBuilder.Entity<Usuario>().HasData(new Usuario
            {
                Id = Guid.Parse("00000000-0000-0000-0000-000000000001"),
                Nombre = "Administrador",
                Email = "admin@soporteia.com",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin123!"),
                Departamento = "TI",
                Rol = "Administrador",
                HorarioInicio = new TimeSpan(8, 0, 0),
                HorarioFin = new TimeSpan(17, 0, 0),
                DiasHabiles = ["Lunes", "Martes", "Miercoles", "Jueves", "Viernes"],
                Activo = true,
                CreadoEn = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc)
            });
        }
    }
}