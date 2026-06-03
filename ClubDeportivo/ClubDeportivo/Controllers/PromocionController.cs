using ClubDeportivo.Data;
using ClubDeportivo.Data.Interfaces;
using ClubDeportivo.Models;

namespace ClubDeportivo.Controllers
{
    public class PromocionController
    {
        private readonly IPromocionRepository _repo;
        private readonly IPagoRepository      _pagos;

        public PromocionController()
            : this(RepositoryFactory.Promociones, RepositoryFactory.Pagos) { }

        public PromocionController(IPromocionRepository repo, IPagoRepository pagos)
        {
            _repo  = repo;
            _pagos = pagos;
        }

        public List<Promocion> ObtenerActivas() => _repo.ObtenerActivas();

        // Aplica descuento e interés y devuelve el monto final
        public decimal CalcularTotal(decimal montoBase, Promocion p)
        {
            decimal total = montoBase;
            if (p.Descuento    > 0) total = total * (1m - p.Descuento    / 100m);
            if (p.TasaInteres  > 0) total = total * (1m + p.TasaInteres  / 100m);
            return Math.Round(total, 2);
        }

        public decimal MontoPorCuota(decimal total, int cuotas) =>
            Math.Round(total / Math.Max(cuotas, 1), 2);

        // Registra el pago de visita de un no socio
        public Pago RegistrarPagoVisita(
            int                noSocioId,
            decimal            montoBase,
            decimal            montoFinal,
            int?               promocionId,
            string             personaNombre,
            DetallePagoTarjeta? tarjeta)
        {
            var pago = _pagos.Agregar(new Pago
            {
                NoSocioId     = noSocioId,
                Tipo          = TipoPago.IngresoNoSocio,
                Monto         = montoFinal,
                MontoBase     = montoBase,
                Fecha         = DateTime.Today,
                Comprobante   = $"VIS-{DateTime.Now:yyyyMMddHHmm}",
                PromocionId   = promocionId,
                PersonaNombre = personaNombre,
            });

            if (tarjeta != null)
            {
                tarjeta.PagoId = pago.Id;
                _repo.GuardarDetalleTarjeta(tarjeta);
            }

            return pago;
        }

        // Registra el pago de una inscripción y, si hubo tarjeta, guarda el detalle
        public Pago RegistrarPagoInscripcion(
            int?               socioId,
            int?               noSocioId,
            decimal            montoBase,
            decimal            montoFinal,
            int?               promocionId,
            string             personaNombre,
            DetallePagoTarjeta? tarjeta)
        {
            var pago = _pagos.Agregar(new Pago
            {
                SocioId       = socioId,
                NoSocioId     = noSocioId,
                Tipo          = TipoPago.Inscripcion,
                Monto         = montoFinal,
                MontoBase     = montoBase,
                Fecha         = DateTime.Today,
                Comprobante   = $"INS-{DateTime.Now:yyyyMMddHHmm}",
                PromocionId   = promocionId,
                PersonaNombre = personaNombre,
            });

            if (tarjeta != null)
            {
                tarjeta.PagoId = pago.Id;
                _repo.GuardarDetalleTarjeta(tarjeta);
            }

            return pago;
        }
    }
}
