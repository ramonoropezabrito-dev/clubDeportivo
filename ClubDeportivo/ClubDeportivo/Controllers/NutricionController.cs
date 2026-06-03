using ClubDeportivo.Data;
using ClubDeportivo.Data.Interfaces;
using ClubDeportivo.Models;

namespace ClubDeportivo.Controllers
{
    public class NutricionController
    {
        private readonly INutricionRepository _repo;

        public NutricionController() : this(RepositoryFactory.Nutricion) { }

        public NutricionController(INutricionRepository repo) => _repo = repo;

        // ── Turnos ────────────────────────────────────────────────────────────

        public List<TurnoNutricion> ObtenerTurnosSemana(DateTime inicioSemana) =>
            _repo.ObtenerTurnosSemana(inicioSemana);

        public (bool ok, string mensaje) GenerarTurnos(
            DateTime fecha, TimeSpan horaInicio, TimeSpan horaFin, int duracionMinutos)
        {
            if (horaInicio >= horaFin)
                return (false, "La hora de inicio debe ser anterior a la hora de fin.");
            if (duracionMinutos <= 0)
                return (false, "La duración debe ser mayor a 0 minutos.");

            int generados = 0;
            int omitidos  = 0;
            var hora      = horaInicio;

            while (hora + TimeSpan.FromMinutes(duracionMinutos) <= horaFin)
            {
                if (_repo.ExisteTurno(fecha, hora))
                    omitidos++;
                else
                {
                    _repo.AgregarTurno(new TurnoNutricion
                    {
                        Fecha  = fecha.Date,
                        Hora   = hora,
                        Estado = EstadoTurno.Disponible,
                    });
                    generados++;
                }
                hora = hora.Add(TimeSpan.FromMinutes(duracionMinutos));
            }

            string msg = $"Se generaron {generados} turno(s).";
            if (omitidos > 0) msg += $" Se omitieron {omitidos} ya existentes.";
            return (true, msg);
        }

        public (bool ok, string mensaje) AsignarSocio(TurnoNutricion turno, int socioId)
        {
            if (turno.Estado != EstadoTurno.Disponible)
                return (false, "El turno no está disponible para asignar.");
            turno.SocioId = socioId;
            turno.Estado  = EstadoTurno.Pendiente;
            _repo.ActualizarTurno(turno);
            return (true, "Socio asignado al turno correctamente.");
        }

        public (bool ok, string mensaje) MarcarRealizado(TurnoNutricion turno)
        {
            if (turno.Estado != EstadoTurno.Pendiente)
                return (false, "Solo pueden marcarse como realizados los turnos Pendientes.");
            turno.Estado = EstadoTurno.Realizado;
            _repo.ActualizarTurno(turno);
            return (true, "Turno marcado como realizado.");
        }

        public (bool ok, string mensaje) CancelarTurno(TurnoNutricion turno)
        {
            if (turno.Estado == EstadoTurno.Cancelado)
                return (false, "El turno ya está cancelado.");
            turno.Estado  = EstadoTurno.Cancelado;
            turno.SocioId = null;
            _repo.ActualizarTurno(turno);
            return (true, "Turno cancelado.");
        }

        // ── Fichas ────────────────────────────────────────────────────────────

        public List<FichaNutricion> ObtenerFichasPorSocio(int socioId) =>
            _repo.ObtenerFichasPorSocio(socioId);

        public (bool ok, string mensaje) GuardarFicha(FichaNutricion f)
        {
            f.IMC = f.CalcularIMC();
            _repo.GuardarFicha(f);
            return (true, "Ficha guardada correctamente.");
        }
    }
}
