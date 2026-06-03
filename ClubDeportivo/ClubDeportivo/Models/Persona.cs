namespace ClubDeportivo.Models
{
    public abstract class Persona
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Apellido { get; set; } = string.Empty;
        public string DNI { get; set; } = string.Empty;
        public string Telefono { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public DateTime FechaNacimiento { get; set; }
        public string Domicilio { get; set; } = string.Empty;

        public string NombreCompleto => $"{Apellido}, {Nombre}";
        public int Edad => DateTime.Today.Year - FechaNacimiento.Year -
            (DateTime.Today < FechaNacimiento.AddYears(DateTime.Today.Year - FechaNacimiento.Year) ? 1 : 0);
    }
}
