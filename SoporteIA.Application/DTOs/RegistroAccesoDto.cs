namespace SoporteIA.Application.DTOs
{
    public class RegistroAccesoDto
    {
        public Guid Id { get; set; }
        public Guid UsuarioId { get; set; }
        public string NombreUsuario { get; set; } = string.Empty;
        public string Departamento { get; set; } = string.Empty;
        public DateTime FechaEntrada { get; set; }
        public DateTime? FechaSalida { get; set; }
        public bool AccesoBloqueado { get; set; }
        public string? MotivoBloqueado { get; set; }
        public string TipoRegistro { get; set; } = string.Empty;
        public string? Duracion { get; set; }
    }

    public class BloquearAccesoDto
    {
        public Guid UsuarioId { get; set; }
        public string Motivo { get; set; } = string.Empty;
    }
}