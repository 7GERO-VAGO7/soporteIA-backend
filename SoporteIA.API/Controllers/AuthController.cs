using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SoporteIA.Application.DTOs;
using SoporteIA.Application.Interfaces;

namespace SoporteIA.API.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        private readonly IUsuarioService _usuarioService;

        public AuthController(IUsuarioService usuarioService)
        {
            _usuarioService = usuarioService;
        }

        [HttpPost("login")]
        [AllowAnonymous]
        public async Task<IActionResult> Login([FromBody] LoginDto dto)
        {
            var usuario = await _usuarioService.ValidarCredencialesAsync(
                              dto.Email, dto.Password);

            if (usuario == null)
                return Unauthorized(new { mensaje = "Credenciales incorrectas" });

            var token = await _usuarioService.GenerarJWTAsync(usuario);

            return Ok(new
            {
                token,
                usuario.Nombre,
                usuario.Email,
                usuario.Rol,
                usuario.Departamento
            });
        }

        [HttpPost("register")]
        [AllowAnonymous]
        public async Task<IActionResult> Register([FromBody] CrearUsuarioDto dto)
        {
            var usuario = await _usuarioService.CrearAsync(dto);
            return CreatedAtAction(nameof(Login),
                new { id = usuario.Id },
                new { mensaje = "Usuario creado", usuario.Id });
        }
    }
}