namespace ClubDeportivo.Models
{
    public enum TipoActividad { Clase, MusculacionAparatos, Libre }

    public class Actividad
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Descripcion { get; set; } = string.Empty;
        public TipoActividad Tipo { get; set; }
        public int? ProfesorId { get; set; }
        public string ProfesorNombre { get; set; } = string.Empty;
        public string Horario { get; set; } = string.Empty;  // "Lunes y Miércoles 18:00-19:00"
        public int CupoMaximo { get; set; }
        public bool AceptaNoSocios { get; set; }
        public decimal? TarifaNoSocio { get; set; }
        public bool Activa { get; set; } = true;
    }
}
