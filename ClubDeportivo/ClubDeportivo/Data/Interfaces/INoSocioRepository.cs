using ClubDeportivo.Models;

namespace ClubDeportivo.Data.Interfaces
{
    public interface INoSocioRepository
    {
        List<NoSocio> ObtenerTodos();
        List<NoSocio> Buscar(string texto);
        NoSocio? ObtenerPorId(int id);
        NoSocio Agregar(NoSocio noSocio);
        void Actualizar(NoSocio noSocio);
        void ActualizarIngreso(int id, DateTime fecha);
    }
}
