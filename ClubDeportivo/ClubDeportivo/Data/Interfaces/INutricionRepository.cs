using ClubDeportivo.Models;

namespace ClubDeportivo.Data.Interfaces
{
    public interface INutricionRepository
    {
        // Turnos
        List<TurnoNutricion> ObtenerTurnosSemana(DateTime inicioSemana);
        TurnoNutricion       AgregarTurno(TurnoNutricion t);
        void                 ActualizarTurno(TurnoNutricion t);
        bool                 ExisteTurno(DateTime fecha, TimeSpan hora);

        // Fichas
        List<FichaNutricion> ObtenerFichasPorSocio(int socioId);
        FichaNutricion       GuardarFicha(FichaNutricion f);
    }
}
