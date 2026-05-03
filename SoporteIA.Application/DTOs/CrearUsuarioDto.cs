namespace SoporteIA.Application.DTOs
{
    public class CrearUsuarioDto
    {
        public string Nombre { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string Departamento { get; set; } = string.Empty;
        public string Rol { get; set; } = "Agente";
        public TimeSpan HorarioInicio { get; set; }
        public TimeSpan HorarioFin { get; set; }
        public string[] DiasHabiles { get; set; } = ["Lunes", "Martes", "Miercoles", "Jueves", "Viernes"];
    }
}