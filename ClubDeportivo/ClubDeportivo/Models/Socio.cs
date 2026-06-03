namespace ClubDeportivo.Models
{
    public enum EstadoSocio { Activo, Inactivo, Suspendido }

    public class Socio : Persona
    {
        public string     NumeroCarnet          { get; set; } = string.Empty;
        public DateTime   FechaInscripcion      { get; set; }
        public decimal    CuotaMensual          { get; set; }
        public DateTime   FechaVencimientoCuota { get; set; }
        public EstadoSocio Estado               { get; set; }
        public string     Foto                  { get; set; } = string.Empty;
        public bool       AptoMedico            { get; set; }

        /// <summary>
        /// Determina si el socio puede realizar actividades (cuota vigente)
        /// </summary>
        public bool PuedeRealizarActividades =>
            Estado == EstadoSocio.Activo && FechaVencimientoCuota >= DateTime.Today;

        /// <summary>
        /// Indica si la cuota vence hoy
        /// </summary>
        public bool VenceHoy => FechaVencimientoCuota.Date == DateTime.Today;

        /// <summary>
        /// Días hasta el vencimiento (negativo si ya venció)
        /// </summary>
        public int DiasHastaVencimiento => (FechaVencimientoCuota.Date - DateTime.Today).Days;

        /// <summary>
        /// Al pagar la cuota, el próximo vencimiento corre desde el día siguiente al vencimiento anterior
        /// </summary>
        public void PagarCuota(decimal monto)
        {
            DateTime inicioNuevoPeriodo = FechaVencimientoCuota.AddDays(1);
            FechaVencimientoCuota = inicioNuevoPeriodo.AddMonths(1);
            Estado = EstadoSocio.Activo;
            CuotaMensual = monto;
        }
    }
}
