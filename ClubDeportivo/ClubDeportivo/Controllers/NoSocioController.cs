using ClubDeportivo.Data;
using ClubDeportivo.Data.Interfaces;
using ClubDeportivo.Models;

namespace ClubDeportivo.Controllers
{
    public class NoSocioController
    {
        private readonly INoSocioRepository _repo;
        private readonly IPagoRepository _pagos;

        public NoSocioController() : this(RepositoryFactory.NoSocios, RepositoryFactory.Pagos) { }

        public NoSocioController(INoSocioRepository repo, IPagoRepository pagos)
        {
            _repo = repo;
            _pagos = pagos;
        }

        public List<NoSocio> ObtenerTodos() => _repo.ObtenerTodos();

        public List<NoSocio> Buscar(string texto) => _repo.Buscar(texto);

        public NoSocio? ObtenerPorId(int id) => _repo.ObtenerPorId(id);

        public (bool ok, string mensaje) Agregar(NoSocio ns)
        {
            var nosocio = Buscar(ns.DNI);
            if (!nosocio.Any())
             _repo.Agregar(ns);
            else
            {
                var socio = nosocio.FirstOrDefault();
                socio.TotalVisitas++;
                Actualizar(socio);
            }
                return (true, "No socio registrado correctamente.");
        }

        public (bool ok, string mensaje) Actualizar(NoSocio ns)
        {
            _repo.Actualizar(ns);
            return (true, "Registro actualizado.");
        }

        public (bool ok, string mensaje) RegistrarIngreso(int noSocioId)
        {
            var ns = _repo.ObtenerPorId(noSocioId);
            if (ns == null) return (false, "No socio no encontrado.");
            _repo.ActualizarIngreso(noSocioId, DateTime.Today);
            return (true, "Ingreso registrado.");
        }
    }
}
