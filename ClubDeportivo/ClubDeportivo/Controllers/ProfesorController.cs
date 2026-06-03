using ClubDeportivo.Data;
using ClubDeportivo.Data.Interfaces;
using ClubDeportivo.Models;

namespace ClubDeportivo.Controllers
{
    public class ProfesorController
    {
        private readonly IProfesorRepository _repo;

        public ProfesorController() : this(RepositoryFactory.Profesores) { }

        public ProfesorController(IProfesorRepository repo) => _repo = repo;

        public List<Profesor> ObtenerTodos(bool soloActivos = true) => _repo.ObtenerTodos(soloActivos);

        public Profesor? ObtenerPorId(int id) => _repo.ObtenerPorId(id);

        public (bool ok, string mensaje) Agregar(Profesor p)
        {
            _repo.Agregar(p);
            return (true, "Profesor registrado correctamente.");
        }

        public (bool ok, string mensaje) Actualizar(Profesor p)
        {
            _repo.Actualizar(p);
            return (true, "Profesor actualizado.");
        }

        public (bool ok, string mensaje) RegistrarAsistencia(int profesorId, string observaciones = "")
        {
            if (_repo.YaFirmoAsistenciaHoy(profesorId))
                return (false, "El profesor ya registro asistencia hoy.");

            _repo.RegistrarAsistencia(new AsistenciaProfesor
            {
                ProfesorId = profesorId,
                Fecha = DateTime.Today,
                HoraIngreso = DateTime.Now.TimeOfDay,
                Observaciones = observaciones,
            });

            return (true, $"Asistencia registrada a las {DateTime.Now:HH:mm}.");
        }

        public List<AsistenciaProfesor> ObtenerAsistencias(int profesorId, int mes, int anio) =>
            _repo.ObtenerAsistencias(profesorId, mes, anio);

        public (bool ok, string mensaje) GuardarRutina(Rutina rutina)
        {
            _repo.GuardarRutina(rutina);
            return (true, "Rutina guardada correctamente.");
        }

        public List<Rutina> ObtenerRutinasDeSocio(int socioId) =>
            _repo.ObtenerRutinasDeSocio(socioId);

        public List<Profesor> ObtenerSuplentes() => _repo.ObtenerSuplentes();

        public (bool ok, string mensaje) RegistrarSuplencia(Suplencia s)
        {
            _repo.RegistrarSuplencia(s);
            return (true, "Suplencia registrada correctamente.");
        }

        public List<Suplencia> ObtenerSuplencias(int? mes = null, int? anio = null) =>
            _repo.ObtenerSuplencias(mes, anio);
    }
}
