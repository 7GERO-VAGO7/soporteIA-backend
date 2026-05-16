using SoporteIA.Application.DTOs;

namespace SoporteIA.Application.Interfaces
{
    public interface IRegistroAccesoService
    {
        Task<RegistroAccesoDto> RegistrarEntradaAsync(Guid usuarioId);
        Task<RegistroAccesoDto> RegistrarSalidaAsync(Guid usuarioId);
        Task<RegistroAccesoDto?> ObtenerRegistroActivoAsync(Guid usuarioId);
        Task<IEnumerable<RegistroAccesoDto>> ObtenerPorUsuarioAsync(Guid usuarioId);
        Task<IEnumerable<RegistroAccesoDto>> ObtenerPorDepartamentoAsync(string departamento);
        Task<IEnumerable<RegistroAccesoDto>> ObtenerTodosHoyAsync();
        Task<bool> VerificarAccesoHorarioAsync(Guid usuarioId);
        Task<RegistroAccesoDto> BloquearAccesoAsync(BloquearAccesoDto dto);
    }
}