namespace SoporteIA.Domain.Entities
{
    public class RegistroAcceso
    {
        public Guid Id { get; set; }
        public Guid UsuarioId { get; set; }
        public Usuario Usuario { get; set; } = null!;
        public DateTime FechaEntrada { get; set; }
        public DateTime? FechaSalida { get; set; }
        public string Departamento { get; set; } = string.Empty;
        public bool AccesoBloqueado { get; set; } = false;
        public string? MotivoBloqueado { get; set; }
        public string TipoRegistro { get; set; } = "Manual";
    }
}