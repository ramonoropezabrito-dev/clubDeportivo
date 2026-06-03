using ClubDeportivo.Data.Interfaces;
using ClubDeportivo.Models;
using MySql.Data.MySqlClient;

namespace ClubDeportivo.Data.MySQL
{
    internal class MySqlNoSocioRepository : INoSocioRepository
    {
        private MySqlConnection Conn() => Conexion.getInstancia().CrearConcexion();

        private static NoSocio Mapear(MySqlDataReader r) => new NoSocio
        {
            Id               = r.GetInt32("id"),
            Nombre           = r.GetString("nombre"),
            Apellido         = r.GetString("apellido"),
            DNI              = r.GetString("dni"),
            Telefono         = r.IsDBNull(r.GetOrdinal("telefono"))        ? "" : r.GetString("telefono"),
            Email            = r.IsDBNull(r.GetOrdinal("email"))           ? "" : r.GetString("email"),
            FechaUltimaVisita= r.IsDBNull(r.GetOrdinal("fecha_ultima_visita"))
                                   ? DateTime.MinValue
                                   : r.GetDateTime("fecha_ultima_visita"),
            TotalVisitas     = r.GetInt32("total_visitas"),
        };

        public List<NoSocio> ObtenerTodos()
        {
            var lista = new List<NoSocio>();
            using var con = Conn();
            con.Open();
            using var cmd = new MySqlCommand(
                "SELECT * FROM no_socios ORDER BY apellido, nombre", con);
            using var dr = cmd.ExecuteReader();
            while (dr.Read()) lista.Add(Mapear(dr));
            return lista;
        }

        public List<NoSocio> Buscar(string texto)
        {
            var lista = new List<NoSocio>();
            using var con = Conn();
            con.Open();
            const string sql = @"SELECT * FROM no_socios
                WHERE apellido LIKE @t OR nombre LIKE @t OR dni LIKE @t
                ORDER BY apellido, nombre";
            using var cmd = new MySqlCommand(sql, con);
            cmd.Parameters.AddWithValue("@t", $"%{texto}%");
            using var dr = cmd.ExecuteReader();
            while (dr.Read()) lista.Add(Mapear(dr));
            return lista;
        }

        public NoSocio? ObtenerPorId(int id)
        {
            using var con = Conn();
            con.Open();
            using var cmd = new MySqlCommand("SELECT * FROM no_socios WHERE id = @id", con);
            cmd.Parameters.AddWithValue("@id", id);
            using var dr = cmd.ExecuteReader();
            return dr.Read() ? Mapear(dr) : null;
        }

        public NoSocio Agregar(NoSocio ns)
        {
            using var con = Conn();
            con.Open();
            const string sql = @"INSERT INTO no_socios
                (nombre, apellido, dni, telefono, email,   
                  fecha_ultima_visita, total_visitas)
                VALUES (@nombre, @apellido, @dni, @telefono, @email,  @fvisita, @visitas);
                SELECT LAST_INSERT_ID();";
            using var cmd = new MySqlCommand(sql, con);
            AgregarParametros(cmd, ns);
            ns.Id = Convert.ToInt32(cmd.ExecuteScalar());
            return ns;
        }

        public void Actualizar(NoSocio ns)
        {
            using var con = Conn();
            con.Open();
            const string sql = @"UPDATE no_socios SET
                nombre=@nombre, apellido=@apellido, dni=@dni, telefono=@telefono,
                email=@email,  fecha_ultima_visita=@fvisita, total_visitas=@visitas
                WHERE id=@id";
            using var cmd = new MySqlCommand(sql, con);
            AgregarParametros(cmd, ns);
            cmd.Parameters.AddWithValue("@id", ns.Id);
            cmd.ExecuteNonQuery();
        }

        public void ActualizarIngreso(int id, DateTime fecha)
        {
            using var con = Conn();
            con.Open();
            const string sql = @"UPDATE no_socios
                SET fecha_ultima_visita = @fecha, total_visitas = total_visitas + 1
                WHERE id = @id";
            using var cmd = new MySqlCommand(sql, con);
            cmd.Parameters.AddWithValue("@fecha", fecha);
            cmd.Parameters.AddWithValue("@id",    id);
            cmd.ExecuteNonQuery();
        }

        private static void AgregarParametros(MySqlCommand cmd, NoSocio ns)
        {
            cmd.Parameters.AddWithValue("@nombre",   ns.Nombre);
            cmd.Parameters.AddWithValue("@apellido", ns.Apellido);
            cmd.Parameters.AddWithValue("@dni",      ns.DNI);
            cmd.Parameters.AddWithValue("@telefono", ns.Telefono);
            cmd.Parameters.AddWithValue("@email",    ns.Email); 
            cmd.Parameters.AddWithValue("@fvisita",  ns.FechaUltimaVisita == DateTime.MinValue
                                                         ? (object)DBNull.Value
                                                         : ns.FechaUltimaVisita);
            cmd.Parameters.AddWithValue("@visitas",  ns.TotalVisitas);
        }
    }
}
