using Microsoft.EntityFrameworkCore;
using SoporteIA.Application.Interfaces;
using SoporteIA.Domain.Entities;
using SoporteIA.Infrastructure.Persistence;

namespace SoporteIA.Infrastructure.Repositories
{
    public class RegistroAccesoRepository : IRegistroAccesoRepository
    {
        private readonly SoporteDbContext _context;

        public RegistroAccesoRepository(SoporteDbContext context)
        {
            _context = context;
        }

        public async Task<RegistroAcceso?> ObtenerRegistroActivoAsync(Guid usuarioId)
            => await _context.RegistrosAcceso
                .Include(r => r.Usuario)
                .FirstOrDefaultAsync(r => r.UsuarioId == usuarioId
                    && r.FechaSalida == null);

        public async Task<IEnumerable<RegistroAcceso>> ObtenerPorUsuarioAsync(Guid usuarioId)
            => await _context.RegistrosAcceso
                .Include(r => r.Usuario)
                .Where(r => r.UsuarioId == usuarioId)
                .OrderByDescending(r => r.FechaEntrada)
                .ToListAsync();

        public async Task<IEnumerable<RegistroAcceso>> ObtenerPorDepartamentoAsync(string departamento)
            => await _context.RegistrosAcceso
                .Include(r => r.Usuario)
                .Where(r => r.Departamento == departamento)
                .OrderByDescending(r => r.FechaEntrada)
                .ToListAsync();

        public async Task<IEnumerable<RegistroAcceso>> ObtenerTodosHoyAsync()
        {
            var hoy = DateTime.UtcNow.Date;
            return await _context.RegistrosAcceso
                .Include(r => r.Usuario)
                .Where(r => r.FechaEntrada.Date == hoy)
                .OrderByDescending(r => r.FechaEntrada)
                .ToListAsync();
        }

        public async Task<RegistroAcceso> CrearAsync(RegistroAcceso registro)
        {
            _context.RegistrosAcceso.Add(registro);
            await _context.SaveChangesAsync();
            return registro;
        }

        public async Task<RegistroAcceso> ActualizarAsync(RegistroAcceso registro)
        {
            _context.RegistrosAcceso.Update(registro);
            await _context.SaveChangesAsync();
            return registro;
        }
    }
}