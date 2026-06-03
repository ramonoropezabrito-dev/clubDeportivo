namespace ClubDeportivo.Models
{
    public enum EstadoTurno { Disponible, Pendiente, Realizado, Cancelado }

    public class TurnoNutricion
    {
        public int         Id            { get; set; }
        public int?        SocioId       { get; set; }
        public DateTime    Fecha         { get; set; }
        public TimeSpan    Hora          { get; set; }
        public EstadoTurno Estado        { get; set; } = EstadoTurno.Disponible;
        public string      Observaciones { get; set; } = string.Empty;

        // Nav (populated via JOIN)
        public string SocioNombre   { get; set; } = string.Empty;
        public string SocioApellido { get; set; } = string.Empty;
        public string SocioDNI      { get; set; } = string.Empty;

        public string NombreCompleto =>
            string.IsNullOrEmpty(SocioApellido) ? "— Disponible —" : $"{SocioApellido}, {SocioNombre}";
    }
}
