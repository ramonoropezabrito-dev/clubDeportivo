using ClubDeportivo.Data.Interfaces;
using ClubDeportivo.Data.MySQL;

namespace ClubDeportivo.Data
{
    public static class RepositoryFactory
    {
        public static ISocioRepository        Socios        { get; } = new MySqlSocioRepository();
        public static INoSocioRepository      NoSocios      { get; } = new MySqlNoSocioRepository();
        public static IProfesorRepository     Profesores    { get; } = new MySqlProfesorRepository();
        public static IActividadRepository    Actividades   { get; } = new MySqlActividadRepository();
        public static IPagoRepository         Pagos         { get; } = new MySqlPagoRepository();
        public static IInscripcionRepository  Inscripciones { get; } = new MySqlInscripcionRepository();
        public static IPromocionRepository    Promociones   { get; } = new MySqlPromocionRepository();
        public static INutricionRepository    Nutricion     { get; } = new MySqlNutricionRepository();
    }
}
