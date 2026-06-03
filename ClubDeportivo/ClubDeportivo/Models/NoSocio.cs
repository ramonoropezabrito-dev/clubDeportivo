using System.Runtime.CompilerServices;

namespace ClubDeportivo.Models
{
    public class NoSocio : Persona
    {
        public decimal TarifaDiaria { get; set; }
        public DateTime FechaUltimaVisita { get; set; }
        public int TotalVisitas { get; set; }

        public NoSocio()
        {
           
        }
    }
}
