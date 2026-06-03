using ClubDeportivo.Models;

namespace ClubDeportivo.Data.Interfaces
{
    public interface IProfesorRepository
    {
        List<Profesor> ObtenerTodos(bool soloActivos = true);
        Profesor? ObtenerPorId(int id);
        Profesor Agregar(Profesor profesor);
        void Actualizar(Profesor profesor);
        bool YaFirmoAsistenciaHoy(int profesorId);
        void RegistrarAsistencia(AsistenciaProfesor asistencia);
        List<AsistenciaProfesor> ObtenerAsistencias(int profesorId, int mes, int anio);
        Rutina GuardarRutina(Rutina rutina);
        List<Rutina> ObtenerRutinasDeSocio(int socioId);
        List<Profesor> ObtenerSuplentes();
        Suplencia RegistrarSuplencia(Suplencia s);
        List<Suplencia> ObtenerSuplencias(int? mes, int? anio);
    }
}
