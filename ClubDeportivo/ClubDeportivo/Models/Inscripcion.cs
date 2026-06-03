namespace ClubDeportivo.Models
{
    public class Inscripcion
    {
        public int Id { get; set; }
        public int SocioId { get; set; }
        public int ActividadId { get; set; }
        public string SocioNombre { get; set; } = string.Empty;
        public string ActividadNombre { get; set; } = string.Empty;
        public string Horario { get; set; } = string.Empty;
        public DateTime FechaInscripcion { get; set; }
    }
}
