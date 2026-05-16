using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SoporteIA.Application.DTOs;
using SoporteIA.Application.Interfaces;
using System.Security.Claims;

namespace SoporteIA.API.Controllers
{
    [ApiController]
    [Route("api/registros")]
    [Authorize]
    public class RegistroAccesoController : ControllerBase
    {
        private readonly IRegistroAccesoService _service;

        public RegistroAccesoController(IRegistroAccesoService service)
        {
            _service = service;
        }

        [HttpPost("entrada")]
        public async Task<IActionResult> RegistrarEntrada()
        {
            var usuarioId = Guid.Parse(User.FindFirst("sub")!.Value);
            var registro = await _service.RegistrarEntradaAsync(usuarioId);
            return Ok(registro);
        }

        [HttpPost("salida")]
        public async Task<IActionResult> RegistrarSalida()
        {
            var usuarioId = Guid.Parse(User.FindFirst("sub")!.Value);
            var registro = await _service.RegistrarSalidaAsync(usuarioId);
            return Ok(registro);
        }

        [HttpGet("activo")]
        public async Task<IActionResult> ObtenerActivo()
        {
            var usuarioId = Guid.Parse(User.FindFirst("sub")!.Value);
            var registro = await _service.ObtenerRegistroActivoAsync(usuarioId);
            return Ok(registro);
        }

        [HttpGet("mis-registros")]
        public async Task<IActionResult> ObtenerMisRegistros()
        {
            var usuarioId = Guid.Parse(User.FindFirst("sub")!.Value);
            var registros = await _service.ObtenerPorUsuarioAsync(usuarioId);
            return Ok(registros);
        }

        [HttpGet("departamento/{departamento}")]
        [Authorize(Policy = "AdminOJefe")]
        public async Task<IActionResult> ObtenerPorDepartamento(string departamento)
        {
            var registros = await _service.ObtenerPorDepartamentoAsync(departamento);
            return Ok(registros);
        }

        [HttpGet("hoy")]
        [Authorize(Policy = "AdminOJefe")]
        public async Task<IActionResult> ObtenerHoy()
        {
            var registros = await _service.ObtenerTodosHoyAsync();
            return Ok(registros);
        }

        [HttpGet("verificar-acceso")]
        public async Task<IActionResult> VerificarAcceso()
        {
            var usuarioId = Guid.Parse(User.FindFirst("sub")!.Value);
            var tieneAcceso = await _service.VerificarAccesoHorarioAsync(usuarioId);
            return Ok(new { tieneAcceso });
        }

        [HttpPost("bloquear")]
        [Authorize(Policy = "SoloAgente")]
        public async Task<IActionResult> BloquearAcceso([FromBody] BloquearAccesoDto dto)
        {
            var registro = await _service.BloquearAccesoAsync(dto);
            return Ok(registro);
        }
    }
}