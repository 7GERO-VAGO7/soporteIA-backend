namespace SoporteIA.Application.DTOs
{
    public class ActualizarUsuarioDto
    {
        public string? Nombre { get; set; }
        public string? Departamento { get; set; }
        public string? Rol { get; set; }
        public TimeSpan? HorarioInicio { get; set; }
        public TimeSpan? HorarioFin { get; set; }
        public string[]? DiasHabiles { get; set; }
        public bool? Activo { get; set; }
    }
}