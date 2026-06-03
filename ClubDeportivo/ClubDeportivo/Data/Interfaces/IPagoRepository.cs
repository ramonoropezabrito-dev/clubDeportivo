using ClubDeportivo.Models;

namespace ClubDeportivo.Data.Interfaces
{
    public interface IPagoRepository
    {
        Pago Agregar(Pago pago);
        List<Pago> ObtenerPorFecha(DateTime desde, DateTime hasta);
        decimal SumarPorFecha(DateTime fecha);
        decimal SumarPorMes(int mes, int anio);
    }
}
