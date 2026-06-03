using ClubDeportivo.Data;
using ClubDeportivo.Data.Interfaces;
using ClubDeportivo.Models;

namespace ClubDeportivo.Controllers
{
    public class InscripcionController
    {
        private const int MaxActividades = 3;

        private readonly IInscripcionRepository _repo;
        private readonly IActividadRepository   _actividades;
        private readonly ISocioRepository       _socios;

        public InscripcionController()
            : this(RepositoryFactory.Inscripciones,
                   RepositoryFactory.Actividades,
                   RepositoryFactory.Socios) { }

        public InscripcionController(
            IInscripcionRepository repo,
            IActividadRepository actividades,
            ISocioRepository socios)
        {
            _repo        = repo;
            _actividades = actividades;
            _socios      = socios;
        }

        public List<Inscripcion> ObtenerPorSocio(int socioId) =>
            _repo.ObtenerPorSocio(socioId);

        public int ContarPorSocio(int socioId) =>
            _repo.ContarPorSocio(socioId);

        // Devuelve las actividades activas en las que el socio aún NO está inscripto
        public List<Actividad> ObtenerDisponiblesParaSocio(int socioId)
        {
            var inscriptas = _repo.ObtenerPorSocio(socioId)
                                  .Select(i => i.ActividadId)
                                  .ToHashSet();

            return _actividades.ObtenerTodas()
                               .Where(a => a.Activa && !inscriptas.Contains(a.Id))
                               .OrderBy(a => a.Nombre)
                               .ToList();
        }

        public List<Socio> BuscarSocios(string texto) =>
            string.IsNullOrWhiteSpace(texto)
                ? _socios.ObtenerTodos()
                : _socios.Buscar(texto);

        // Valida sin insertar (para pre-chequear antes de abrir el formulario de pago)
        public (bool ok, string mensaje) VerificarPuedeInscribirse(int socioId, int actividadId)
        {
            if (_repo.ContarPorSocio(socioId) >= MaxActividades)
                return (false, $"El socio ya alcanzó el límite de {MaxActividades} actividades.");
            if (_repo.EstaInscripto(socioId, actividadId))
                return (false, "El socio ya está inscripto en esa actividad.");
            return (true, string.Empty);
        }

        public (bool ok, string mensaje) Inscribir(int socioId, int actividadId)
        {
            var check = VerificarPuedeInscribirse(socioId, actividadId);
            if (!check.ok) return check;

            _repo.Agregar(new Inscripcion
            {
                SocioId          = socioId,
                ActividadId      = actividadId,
                FechaInscripcion = DateTime.Today,
            });

            return (true, "Inscripción realizada correctamente.");
        }

        public void Desinscribir(int socioId, int actividadId) =>
            _repo.Eliminar(socioId, actividadId);
    }
}
