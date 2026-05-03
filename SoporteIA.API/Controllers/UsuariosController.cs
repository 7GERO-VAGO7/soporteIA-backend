using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SoporteIA.Application.DTOs;
using SoporteIA.Application.Interfaces;

namespace SoporteIA.API.Controllers
{
    [ApiController]
    [Route("api/usuarios")]
    [Authorize]
    public class UsuariosController : ControllerBase
    {
        private readonly IUsuarioService _usuarioService;

        public UsuariosController(IUsuarioService usuarioService)
        {
            _usuarioService = usuarioService;
        }

        [HttpGet]
        [Authorize(Policy = "AdminOJefe")]
        public async Task<IActionResult> GetAll()
        {
            var usuarios = await _usuarioService.ObtenerTodosAsync();
            return Ok(usuarios);
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var usuario = await _usuarioService.ObtenerPorIdAsync(id);
            if (usuario == null) return NotFound();
            return Ok(usuario);
        }

        [HttpPost]
        [Authorize(Policy = "SoloAdmin")]
        public async Task<IActionResult> Create([FromBody] CrearUsuarioDto dto)
        {
            var usuario = await _usuarioService.CrearAsync(dto);
            return CreatedAtAction(nameof(GetById),
                new { id = usuario.Id }, usuario);
        }

        [HttpPut("{id:guid}")]
        [Authorize(Policy = "SoloAdmin")]
        public async Task<IActionResult> Update(
            Guid id, [FromBody] ActualizarUsuarioDto dto)
        {
            var usuario = await _usuarioService.ActualizarAsync(id, dto);
            if (usuario == null) return NotFound();
            return Ok(usuario);
        }

        [HttpDelete("{id:guid}")]
        [Authorize(Policy = "SoloAdmin")]
        public async Task<IActionResult> Delete(Guid id)
        {
            await _usuarioService.EliminarAsync(id);
            return NoContent();
        }
    }
}