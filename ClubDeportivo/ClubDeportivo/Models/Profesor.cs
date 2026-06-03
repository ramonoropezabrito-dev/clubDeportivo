namespace ClubDeportivo.Models
{
    public class Profesor : Persona
    {
        public string Legajo { get; set; } = string.Empty;
        public string Especialidad { get; set; } = string.Empty;
        public decimal SueldoMensual { get; set; }
        public DateTime FechaIngreso { get; set; }
        public bool Activo { get; set; } = true;
        public bool EsSuplente { get; set; }

        // Asistencias del mes actual
        public List<AsistenciaProfesor> Asistencias { get; set; } = new();

        public int AsistenciasMes(int mes, int anio) =>
            Asistencias.Count(a => a.Fecha.Month == mes && a.Fecha.Year == anio);
    }
}
