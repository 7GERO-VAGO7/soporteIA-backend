using SoporteIA.Application.DTOs;
using SoporteIA.Application.Interfaces;
using SoporteIA.Domain.Entities;

namespace SoporteIA.Application.Services
{
    public class RegistroAccesoService : IRegistroAccesoService
    {
        private readonly IRegistroAccesoRepository _repo;
        private readonly IUsuarioRepository _usuarioRepo;

        public RegistroAccesoService(
            IRegistroAccesoRepository repo,
            IUsuarioRepository usuarioRepo)
        {
            _repo = repo;
            _usuarioRepo = usuarioRepo;
        }

        public async Task<RegistroAccesoDto> RegistrarEntradaAsync(Guid usuarioId)
        {
            var usuario = await _usuarioRepo.ObtenerPorIdAsync(usuarioId)
                ?? throw new KeyNotFoundException("Usuario no encontrado");

            // Verificar si ya tiene un registro activo
            var registroActivo = await _repo.ObtenerRegistroActivoAsync(usuarioId);
            if (registroActivo != null)
                throw new ArgumentException("El usuario ya tiene una entrada registrada");

            // Verificar horario
            var ahora = DateTime.UtcNow.TimeOfDay;
            var bloqueado = ahora < usuario.HorarioInicio || ahora > usuario.HorarioFin;

            var registro = new RegistroAcceso
            {
                Id = Guid.NewGuid(),
                UsuarioId = usuarioId,
                FechaEntrada = DateTime.UtcNow,
                Departamento = usuario.Departamento,
                AccesoBloqueado = bloqueado,
                MotivoBloqueado = bloqueado ? "Acceso fuera de horario laboral" : null,
                TipoRegistro = "Manual"
            };

            var creado = await _repo.CrearAsync(registro);
            return MapearDto(creado, usuario.Nombre);
        }

        public async Task<RegistroAccesoDto> RegistrarSalidaAsync(Guid usuarioId)
        {
            var usuario = await _usuarioRepo.ObtenerPorIdAsync(usuarioId)
                ?? throw new KeyNotFoundException("Usuario no encontrado");

            var registro = await _repo.ObtenerRegistroActivoAsync(usuarioId)
                ?? throw new KeyNotFoundException("No hay entrada registrada");

            registro.FechaSalida = DateTime.UtcNow;
            var actualizado = await _repo.ActualizarAsync(registro);
            return MapearDto(actualizado, usuario.Nombre);
        }

        public async Task<RegistroAccesoDto?> ObtenerRegistroActivoAsync(Guid usuarioId)
        {
            var usuario = await _usuarioRepo.ObtenerPorIdAsync(usuarioId);
            var registro = await _repo.ObtenerRegistroActivoAsync(usuarioId);
            if (registro == null) return null;
            return MapearDto(registro, usuario?.Nombre ?? "");
        }

        public async Task<IEnumerable<RegistroAccesoDto>> ObtenerPorUsuarioAsync(Guid usuarioId)
        {
            var usuario = await _usuarioRepo.ObtenerPorIdAsync(usuarioId);
            var registros = await _repo.ObtenerPorUsuarioAsync(usuarioId);
            return registros.Select(r => MapearDto(r, usuario?.Nombre ?? ""));
        }

        public async Task<IEnumerable<RegistroAccesoDto>> ObtenerPorDepartamentoAsync(string departamento)
        {
            var registros = await _repo.ObtenerPorDepartamentoAsync(departamento);
            return registros.Select(r => MapearDto(r, r.Usuario?.Nombre ?? ""));
        }

        public async Task<IEnumerable<RegistroAccesoDto>> ObtenerTodosHoyAsync()
        {
            var registros = await _repo.ObtenerTodosHoyAsync();
            return registros.Select(r => MapearDto(r, r.Usuario?.Nombre ?? ""));
        }

        public async Task<bool> VerificarAccesoHorarioAsync(Guid usuarioId)
        {
            var usuario = await _usuarioRepo.ObtenerPorIdAsync(usuarioId);
            if (usuario == null) return false;
            var ahora = DateTime.UtcNow.TimeOfDay;
            return ahora >= usuario.HorarioInicio && ahora <= usuario.HorarioFin;
        }

        public async Task<RegistroAccesoDto> BloquearAccesoAsync(BloquearAccesoDto dto)
        {
            var usuario = await _usuarioRepo.ObtenerPorIdAsync(dto.UsuarioId)
                ?? throw new KeyNotFoundException("Usuario no encontrado");

            var registro = await _repo.ObtenerRegistroActivoAsync(dto.UsuarioId);

            if (registro == null)
            {
                registro = new RegistroAcceso
                {
                    Id = Guid.NewGuid(),
                    UsuarioId = dto.UsuarioId,
                    FechaEntrada = DateTime.UtcNow,
                    Departamento = usuario.Departamento,
                    AccesoBloqueado = true,
                    MotivoBloqueado = dto.Motivo,
                    TipoRegistro = "Bloqueo"
                };
                var creado = await _repo.CrearAsync(registro);
                return MapearDto(creado, usuario.Nombre);
            }

            registro.AccesoBloqueado = true;
            registro.MotivoBloqueado = dto.Motivo;
            var actualizado = await _repo.ActualizarAsync(registro);
            return MapearDto(actualizado, usuario.Nombre);
        }

        private static RegistroAccesoDto MapearDto(RegistroAcceso r, string nombreUsuario)
        {
            string? duracion = null;
            if (r.FechaSalida.HasValue)
            {
                var diff = r.FechaSalida.Value - r.FechaEntrada;
                duracion = $"{(int)diff.TotalHours}h {diff.Minutes}m";
            }

            return new RegistroAccesoDto
            {
                Id = r.Id,
                UsuarioId = r.UsuarioId,
                NombreUsuario = nombreUsuario,
                Departamento = r.Departamento,
                FechaEntrada = r.FechaEntrada,
                FechaSalida = r.FechaSalida,
                AccesoBloqueado = r.AccesoBloqueado,
                MotivoBloqueado = r.MotivoBloqueado,
                TipoRegistro = r.TipoRegistro,
                Duracion = duracion
            };
        }
    }
}