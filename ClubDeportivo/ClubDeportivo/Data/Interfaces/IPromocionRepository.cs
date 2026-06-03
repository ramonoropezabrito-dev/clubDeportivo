using ClubDeportivo.Models;

namespace ClubDeportivo.Data.Interfaces
{
    public interface IPromocionRepository
    {
        List<Promocion> ObtenerActivas();
        void GuardarDetalleTarjeta(DetallePagoTarjeta detalle);
    }
}
