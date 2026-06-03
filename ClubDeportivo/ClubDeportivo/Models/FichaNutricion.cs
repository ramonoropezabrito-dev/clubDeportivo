namespace ClubDeportivo.Models
{
    public class FichaNutricion
    {
        public int       Id                   { get; set; }
        public int       SocioId              { get; set; }
        public int?      TurnoId              { get; set; }
        public DateTime  FechaConsulta        { get; set; }
        public decimal?  Peso                 { get; set; }   // kg
        public decimal?  Talla                { get; set; }   // cm
        public decimal?  IMC                  { get; set; }
        public string    Diagnostico          { get; set; } = string.Empty;
        public string    CargaActividadFisica { get; set; } = string.Empty;
        public string    Restricciones        { get; set; } = string.Empty;
        public string    Observaciones        { get; set; } = string.Empty;
        public DateTime? ProximaConsulta      { get; set; }

        // Nav
        public string SocioNombre { get; set; } = string.Empty;

        public decimal? CalcularIMC() =>
            Peso.HasValue && Talla.HasValue && Talla.Value > 0
                ? Math.Round(Peso.Value / (decimal)Math.Pow((double)(Talla.Value / 100m), 2), 2)
                : null;
    }
}
