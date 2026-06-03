using ClubDeportivo.Data;
using ClubDeportivo.Data.Interfaces;
using ClubDeportivo.Models;

namespace ClubDeportivo.Controllers
{
    public class ReporteController
    {
        private readonly ISocioRepository _socios;
        private readonly IProfesorRepository _profesores;
        private readonly IPagoRepository _pagos;

        public ReporteController()
            : this(RepositoryFactory.Socios, RepositoryFactory.Profesores, RepositoryFactory.Pagos) { }

        public ReporteController(ISocioRepository socios, IProfesorRepository profesores, IPagoRepository pagos)
        {
            _socios = socios;
            _profesores = profesores;
            _pagos = pagos;
        }

        public record ResumenDashboard(
            int TotalSocios,
            int SociosActivos,
            int SociosMorosos,
            int SociosVencenHoy,
            int TotalProfesores,
            decimal RecaudacionHoy,
            decimal RecaudacionMes
        );

        public ResumenDashboard ObtenerResumen()
        {
            var todosSocios = _socios.ObtenerTodos();
            return new ResumenDashboard(
                TotalSocios: todosSocios.Count,
                SociosActivos: todosSocios.Count(s => s.PuedeRealizarActividades),
                SociosMorosos: _socios.SociosMorosos().Count,
                SociosVencenHoy: _socios.SociosConCuotaVenceHoy().Count,
                TotalProfesores: _profesores.ObtenerTodos(true).Count,
                RecaudacionHoy: _pagos.SumarPorFecha(DateTime.Today),
                RecaudacionMes: _pagos.SumarPorMes(DateTime.Today.Month, DateTime.Today.Year)
            );
        }

        public List<Pago> ObtenerPagosPorFecha(DateTime desde, DateTime hasta) =>
            _pagos.ObtenerPorFecha(desde, hasta);
    }
}
