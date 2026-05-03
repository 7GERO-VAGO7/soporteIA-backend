using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using SoporteIA.Application.DTOs;
using SoporteIA.Application.Interfaces;
using SoporteIA.Domain.Entities;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace SoporteIA.Application.Services
{
    public class UsuarioService : IUsuarioService
    {
        private readonly IUsuarioRepository _repo;
        private readonly IConfiguration _config;

        public UsuarioService(IUsuarioRepository repo, IConfiguration config)
        {
            _repo = repo;
            _config = config;
        }

        public async Task<IEnumerable<Usuario>> ObtenerTodosAsync()
            => await _repo.ObtenerTodosAsync();

        public async Task<Usuario?> ObtenerPorIdAsync(Guid id)
            => await _repo.ObtenerPorIdAsync(id);

        public async Task<Usuario?> ValidarCredencialesAsync(string email, string password)
        {
            var usuario = await _repo.ObtenerPorEmailAsync(email);
            if (usuario == null) return null;
            if (!BCrypt.Net.BCrypt.Verify(password, usuario.PasswordHash)) return null;
            return usuario;
        }

        public Task<string> GenerarJWTAsync(Usuario usuario)
        {
            var claims = new[]
            {
                new Claim("sub",          usuario.Id.ToString()),
                new Claim("nombre",       usuario.Nombre),
                new Claim("email",        usuario.Email),
                new Claim("departamento", usuario.Departamento),
                new Claim("rol",          usuario.Rol),
                new Claim("horario_ini",  usuario.HorarioInicio.ToString()),
                new Claim("horario_fin",  usuario.HorarioFin.ToString()),
                new Claim("dias_habiles", string.Join(",", usuario.DiasHabiles))
            };

            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(_config["Jwt:Secret"]!));

            var token = new JwtSecurityToken(
                claims: claims,
                expires: DateTime.UtcNow.AddHours(8),
                signingCredentials: new SigningCredentials(
                    key, SecurityAlgorithms.HmacSha256));

            return Task.FromResult(
                new JwtSecurityTokenHandler().WriteToken(token));
        }

        public async Task<Usuario> CrearAsync(CrearUsuarioDto dto)
        {
            var usuario = new Usuario
            {
                Id = Guid.NewGuid(),
                Nombre = dto.Nombre,
                Email = dto.Email,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
                Departamento = dto.Departamento,
                Rol = dto.Rol,
                HorarioInicio = dto.HorarioInicio,
                HorarioFin = dto.HorarioFin,
                DiasHabiles = dto.DiasHabiles,
                Activo = true,
                CreadoEn = DateTime.UtcNow
            };
            return await _repo.CrearAsync(usuario);
        }

        public async Task<Usuario?> ActualizarAsync(Guid id, ActualizarUsuarioDto dto)
        {
            var usuario = await _repo.ObtenerPorIdAsync(id);
            if (usuario == null) return null;

            if (dto.Nombre != null) usuario.Nombre = dto.Nombre;
            if (dto.Departamento != null) usuario.Departamento = dto.Departamento;
            if (dto.Rol != null) usuario.Rol = dto.Rol;
            if (dto.HorarioInicio != null) usuario.HorarioInicio = dto.HorarioInicio.Value;
            if (dto.HorarioFin != null) usuario.HorarioFin = dto.HorarioFin.Value;
            if (dto.DiasHabiles != null) usuario.DiasHabiles = dto.DiasHabiles;
            if (dto.Activo != null) usuario.Activo = dto.Activo.Value;

            return await _repo.ActualizarAsync(usuario);
        }

        public async Task EliminarAsync(Guid id)
            => await _repo.EliminarAsync(id);

        public async Task<bool> CambiarPasswordAsync(Guid id, string nuevaPassword)
        {
            var usuario = await _repo.ObtenerPorIdAsync(id);
            if (usuario == null) return false;
            usuario.PasswordHash = BCrypt.Net.BCrypt.HashPassword(nuevaPassword);
            await _repo.ActualizarAsync(usuario);
            return true;
        }
    }
}