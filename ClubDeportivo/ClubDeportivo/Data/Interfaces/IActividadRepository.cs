using ClubDeportivo.Models;

namespace ClubDeportivo.Data.Interfaces
{
    public interface IActividadRepository
    {
        List<Actividad> ObtenerTodas();
        Actividad? ObtenerPorId(int id);
        Actividad Agregar(Actividad actividad);
        void Actualizar(Actividad actividad);
        void Eliminar(int id);
    }
}
