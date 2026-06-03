namespace ClubDeportivo.Models
{
    public enum MedioPago { Efectivo, Debito, Credito }

    public class Promocion
    {
        public int       Id           { get; set; }
        public string    Nombre       { get; set; } = string.Empty;
        public MedioPago MedioPago    { get; set; }
        public string    MarcaTarjeta { get; set; } = string.Empty;
        public int       Cuotas       { get; set; } = 1;
        public decimal   TasaInteres  { get; set; } = 0;   // % aplicado sobre el total
        public decimal   Descuento    { get; set; } = 0;   // % de descuento sobre el total
        public bool      Activa       { get; set; } = true;

        public bool EsTarjeta => MedioPago != MedioPago.Efectivo;

        public string Descripcion => MedioPago switch
        {
            MedioPago.Efectivo => $"Efectivo — {Descuento:N0}% descuento",
            MedioPago.Debito   => $"Débito {MarcaTarjeta}" +
                                   (Descuento > 0 ? $" — {Descuento:N0}% desc." : ""),
            MedioPago.Credito  => $"Crédito {MarcaTarjeta} {Cuotas} cuota{(Cuotas > 1 ? "s" : "")} " +
                                   (TasaInteres == 0 ? "sin interés" : $"c/{TasaInteres:N1}% interés"),
            _                  => Nombre,
        };
    }

    public class DetallePagoTarjeta
    {
        public int    Id                  { get; set; }
        public int    PagoId              { get; set; }
        public string Ultimos4            { get; set; } = string.Empty;  // últimos 4 dígitos
        public string NombreTitular       { get; set; } = string.Empty;
        public string VencimientoTarjeta  { get; set; } = string.Empty;  // MM/AA
        public string MarcaTarjeta        { get; set; } = string.Empty;
        public int    Cuotas              { get; set; } = 1;
    }
}
