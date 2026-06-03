namespace ClubDeportivo.Models
{
    public enum TipoPago { CuotaMensual, IngresoNoSocio, Inscripcion, Carnet }

    public class Pago
    {
        public int Id { get; set; }
        public int? SocioId { get; set; }
        public int? NoSocioId { get; set; }
        public TipoPago Tipo { get; set; }
        public decimal Monto { get; set; }
        public DateTime Fecha { get; set; }
        public string  Comprobante   { get; set; } = string.Empty;
        public string  Observaciones { get; set; } = string.Empty;
        public int?    PromocionId   { get; set; }
        public decimal MontoBase     { get; set; }

        // Nav
        public string PersonaNombre { get; set; } = string.Empty;
    }

    public class AsistenciaProfesor
    {
        public int Id { get; set; }
        public int ProfesorId { get; set; }
        public DateTime Fecha { get; set; }
        public TimeSpan HoraIngreso { get; set; }
        public string Observaciones { get; set; } = string.Empty;
    }

    public class Rutina
    {
        public int Id { get; set; }
        public int SocioId { get; set; }
        public int ProfesorId { get; set; }
        public string SocioNombre { get; set; } = string.Empty;
        public string ProfesorNombre { get; set; } = string.Empty;
        public string Descripcion { get; set; } = string.Empty;
        public DateTime FechaCreacion { get; set; }
        public DateTime? FechaVencimiento { get; set; }
        public bool Activa { get; set; } = true;
    }
}
