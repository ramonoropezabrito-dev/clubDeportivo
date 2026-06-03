using ClubDeportivo.Data;
using ClubDeportivo.Data.Interfaces;
using ClubDeportivo.Models;

namespace ClubDeportivo.Controllers
{
    public class ActividadController
    {
        private readonly IActividadRepository _repo;

        public ActividadController() : this(RepositoryFactory.Actividades) { }

        public ActividadController(IActividadRepository repo) => _repo = repo;

        public List<Actividad> ObtenerTodas() => _repo.ObtenerTodas();

        public Actividad? ObtenerPorId(int id) => _repo.ObtenerPorId(id);

        public (bool ok, string mensaje) Agregar(Actividad a)
        {
            _repo.Agregar(a);
            return (true, "Actividad registrada correctamente.");
        }

        public (bool ok, string mensaje) Actualizar(Actividad a)
        {
            _repo.Actualizar(a);
            return (true, "Actividad actualizada.");
        }

        public void Eliminar(int id) => _repo.Eliminar(id);
    }
}
