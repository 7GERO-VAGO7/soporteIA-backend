using SoporteIA.Application.DTOs;
using SoporteIA.Domain.Entities;

namespace SoporteIA.Application.Interfaces
{
    public interface IUsuarioService
    {
        Task<IEnumerable<Usuario>> ObtenerTodosAsync();
        Task<Usuario?> ObtenerPorIdAsync(Guid id);
        Task<Usuario?> ValidarCredencialesAsync(string email, string password);
        Task<string> GenerarJWTAsync(Usuario usuario);
        Task<Usuario> CrearAsync(CrearUsuarioDto dto);
        Task<Usuario?> ActualizarAsync(Guid id, ActualizarUsuarioDto dto);
        Task EliminarAsync(Guid id);
        Task<bool> CambiarPasswordAsync(Guid id, string nuevaPassword);
    }
}