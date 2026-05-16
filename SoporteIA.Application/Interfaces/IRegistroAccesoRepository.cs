using SoporteIA.Domain.Entities;

namespace SoporteIA.Application.Interfaces
{
    public interface IRegistroAccesoRepository
    {
        Task<RegistroAcceso?> ObtenerRegistroActivoAsync(Guid usuarioId);
        Task<IEnumerable<RegistroAcceso>> ObtenerPorUsuarioAsync(Guid usuarioId);
        Task<IEnumerable<RegistroAcceso>> ObtenerPorDepartamentoAsync(string departamento);
        Task<IEnumerable<RegistroAcceso>> ObtenerTodosHoyAsync();
        Task<RegistroAcceso> CrearAsync(RegistroAcceso registro);
        Task<RegistroAcceso> ActualizarAsync(RegistroAcceso registro);
    }
}