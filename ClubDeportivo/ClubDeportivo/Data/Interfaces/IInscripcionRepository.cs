using ClubDeportivo.Models;

namespace ClubDeportivo.Data.Interfaces
{
    public interface IInscripcionRepository
    {
        List<Inscripcion> ObtenerPorSocio(int socioId);
        int ContarPorSocio(int socioId);
        bool EstaInscripto(int socioId, int actividadId);
        Inscripcion Agregar(Inscripcion inscripcion);
        void Eliminar(int socioId, int actividadId);
    }
}
