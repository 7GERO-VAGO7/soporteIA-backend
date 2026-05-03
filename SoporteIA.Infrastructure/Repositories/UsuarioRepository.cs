using Microsoft.EntityFrameworkCore;
using SoporteIA.Application.Interfaces;
using SoporteIA.Domain.Entities;
using SoporteIA.Infrastructure.Persistence;

namespace SoporteIA.Infrastructure.Repositories
{
    public class UsuarioRepository : IUsuarioRepository
    {
        private readonly SoporteDbContext _context;

        public UsuarioRepository(SoporteDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Usuario>> ObtenerTodosAsync()
            => await _context.Usuarios.Where(u => u.Activo).ToListAsync();

        public async Task<Usuario?> ObtenerPorIdAsync(Guid id)
            => await _context.Usuarios.FindAsync(id);

        public async Task<Usuario?> ObtenerPorEmailAsync(string email)
            => await _context.Usuarios
                   .FirstOrDefaultAsync(u => u.Email == email && u.Activo);

        public async Task<Usuario> CrearAsync(Usuario usuario)
        {
            _context.Usuarios.Add(usuario);
            await _context.SaveChangesAsync();
            return usuario;
        }

        public async Task<Usuario> ActualizarAsync(Usuario usuario)
        {
            _context.Usuarios.Update(usuario);
            await _context.SaveChangesAsync();
            return usuario;
        }

        public async Task EliminarAsync(Guid id)
        {
            var usuario = await _context.Usuarios.FindAsync(id);
            if (usuario != null)
            {
                usuario.Activo = false;
                await _context.SaveChangesAsync();
            }
        }
    }
}