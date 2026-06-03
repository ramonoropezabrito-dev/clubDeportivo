using ClubDeportivo.Models;

namespace ClubDeportivo.Data.Interfaces
{
    public interface ISocioRepository
    {
        List<Socio> ObtenerTodos();
        List<Socio> Buscar(string texto);
        Socio? ObtenerPorId(int id);
        Socio? ObtenerPorDNI(string dni);
        Socio Agregar(Socio socio);
        void Actualizar(Socio socio);
        void Eliminar(int id);
        List<Socio> SociosConCuotaVenceHoy();
        List<Socio> SociosMorosos();
        int ContarTodos();
    }
}
