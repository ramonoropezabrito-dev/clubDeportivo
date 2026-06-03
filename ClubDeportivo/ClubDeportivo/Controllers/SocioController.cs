using ClubDeportivo.Data;
using ClubDeportivo.Data.Interfaces;
using ClubDeportivo.Models;

namespace ClubDeportivo.Controllers
{
    public class SocioController
    {
        private readonly ISocioRepository _repo;
        private readonly IPagoRepository _pagos;

        public SocioController() : this(RepositoryFactory.Socios, RepositoryFactory.Pagos) { }

        public SocioController(ISocioRepository repo, IPagoRepository pagos)
        {
            _repo = repo;
            _pagos = pagos;
        }

        public List<Socio> ObtenerTodos() => _repo.ObtenerTodos();

        public List<Socio> Buscar(string texto) => _repo.Buscar(texto);

        public Socio? ObtenerPorId(int id) => _repo.ObtenerPorId(id);

        public (bool ok, string mensaje) Agregar(Socio s)
        {
            if (_repo.ObtenerPorDNI(s.DNI) != null)
                return (false, "Ya existe un socio con ese DNI.");

            s.NumeroCarnet = $"SOC-{(_repo.ContarTodos() + 1):D5}";
            s.FechaInscripcion = DateTime.Today;
            s.Estado = EstadoSocio.Activo;
            _repo.Agregar(s);
            return (true, $"Socio registrado. Carnet: {s.NumeroCarnet}");
        }

        public (bool ok, string mensaje) Actualizar(Socio s)
        {
            _repo.Actualizar(s);
            return (true, "Socio actualizado correctamente.");
        }

        public void Eliminar(int id) => _repo.Eliminar(id);

        public List<Socio> SociosConCuotaVenceHoy() => _repo.SociosConCuotaVenceHoy();

        public List<Socio> SociosMorosos() => _repo.SociosMorosos();

        public (bool ok, string mensaje) PagarCuota(int socioId, decimal monto)
        {
            var socio = _repo.ObtenerPorId(socioId);
            if (socio == null) return (false, "Socio no encontrado.");

            socio.PagarCuota(monto);
            _repo.Actualizar(socio);

            _pagos.Agregar(new Pago
            {
                SocioId = socioId,
                Tipo = TipoPago.CuotaMensual,
                Monto = monto,
                Fecha = DateTime.Today,
                Comprobante = $"CUO-{DateTime.Now:yyyyMMddHHmm}",
                PersonaNombre = socio.NombreCompleto,
            });

            return (true, $"Cuota pagada. Nuevo vencimiento: {socio.FechaVencimientoCuota:dd/MM/yyyy}");
        }
    }
}
