namespace ClubDeportivo.Models
{
    public class Suplencia
    {
        public int      Id                  { get; set; }
        public int      ActividadId         { get; set; }
        public DateTime Fecha               { get; set; }
        public int      ProfesorTitularId   { get; set; }
        public int      ProfesorSuplenteId  { get; set; }
        public string   Motivo              { get; set; } = string.Empty;
        public string   Observaciones       { get; set; } = string.Empty;

        // Nav properties populated via JOIN
        public string   ActividadNombre     { get; set; } = string.Empty;
        public string   TitularNombre       { get; set; } = string.Empty;
        public string   SuplenteNombre      { get; set; } = string.Empty;
    }
}
