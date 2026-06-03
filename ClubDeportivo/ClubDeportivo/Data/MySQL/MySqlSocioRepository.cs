using ClubDeportivo.Data.Interfaces;
using ClubDeportivo.Models;
using MySql.Data.MySqlClient;

namespace ClubDeportivo.Data.MySQL
{
    internal class MySqlSocioRepository : ISocioRepository
    {
        private MySqlConnection Conn() => Conexion.getInstancia().CrearConcexion();

        private static Socio Mapear(MySqlDataReader r) => new Socio
        {
            Id                    = r.GetInt32("id"),
            Nombre                = r.GetString("nombre"),
            Apellido              = r.GetString("apellido"),
            DNI                   = r.GetString("dni"),
            Telefono              = r.IsDBNull(r.GetOrdinal("telefono"))              ? "" : r.GetString("telefono"),
            Email                 = r.IsDBNull(r.GetOrdinal("email"))                 ? "" : r.GetString("email"),
            FechaNacimiento       = r.GetDateTime("fecha_nacimiento"),
            Domicilio             = r.IsDBNull(r.GetOrdinal("domicilio"))             ? "" : r.GetString("domicilio"),
            NumeroCarnet          = r.GetString("numero_carnet"),
            FechaInscripcion      = r.GetDateTime("fechaInscripcion"),
            CuotaMensual          = r.GetDecimal("cuota_mensual"),
            FechaVencimientoCuota = r.GetDateTime("fechaVencimientoCuota"),
            Estado                = (EstadoSocio)r.GetInt32("estado"),
            Foto                  = r.IsDBNull(r.GetOrdinal("foto"))                  ? "" : r.GetString("foto"),
            AptoMedico            = !r.IsDBNull(r.GetOrdinal("aptoMedico")) && r.GetBoolean("aptoMedico"),
        };

        public List<Socio> ObtenerTodos()
        {
            var lista = new List<Socio>();
            using var con = Conn();
            con.Open();
            using var cmd = new MySqlCommand(
                "SELECT * FROM socios where estadoActivo !=0 ORDER BY apellido, nombre", con);
            using var dr = cmd.ExecuteReader();
            while (dr.Read()) lista.Add(Mapear(dr));
            return lista;
        }

        public List<Socio> Buscar(string texto)
        {
            var lista = new List<Socio>();
            using var con = Conn();
            con.Open();
            const string sql = @"SELECT * FROM socios
                WHERE apellido LIKE @t OR nombre LIKE @t OR dni LIKE @t OR numero_carnet LIKE @t
                ORDER BY apellido, nombre";
            using var cmd = new MySqlCommand(sql, con);
            cmd.Parameters.AddWithValue("@t", $"%{texto}%");
            using var dr = cmd.ExecuteReader();
            while (dr.Read()) lista.Add(Mapear(dr));
            return lista;
        }

        public Socio? ObtenerPorId(int id)
        {
            using var con = Conn();
            con.Open();
            using var cmd = new MySqlCommand("SELECT * FROM socios WHERE id = @id", con);
            cmd.Parameters.AddWithValue("@id", id);
            using var dr = cmd.ExecuteReader();
            return dr.Read() ? Mapear(dr) : null;
        }

        public Socio? ObtenerPorDNI(string dni)
        {
            using var con = Conn();
            con.Open();
            using var cmd = new MySqlCommand("SELECT * FROM socios WHERE dni = @dni", con);
            cmd.Parameters.AddWithValue("@dni", dni);
            using var dr = cmd.ExecuteReader();
            return dr.Read() ? Mapear(dr) : null;
        }

        public Socio Agregar(Socio s)
        {
            using var con = Conn();
            con.Open();
            const string sql = @"INSERT INTO socios
                (nombre, apellido, dni, telefono, email, fecha_nacimiento, domicilio,
                 numero_carnet, fechaInscripcion, cuota_mensual, fechaVencimientoCuota, estado, foto, aptoMedico)
                VALUES (@nombre, @apellido, @dni, @telefono, @email, @fn, @domicilio,
                        @carnet, @finsc, @cuota, @fvenc, @estado, @foto, @aptoMedico);
                SELECT LAST_INSERT_ID();";
            using var cmd = new MySqlCommand(sql, con);
            AgregarParametros(cmd, s);
            s.Id = Convert.ToInt32(cmd.ExecuteScalar());
            return s;
        }

        public void Actualizar(Socio s)
        {
            using var con = Conn();
            con.Open();
            const string sql = @"UPDATE socios SET
                nombre=@nombre, apellido=@apellido, dni=@dni, telefono=@telefono,
                email=@email, fecha_nacimiento=@fn, domicilio=@domicilio,
                numero_carnet=@carnet, fechaInscripcion=@finsc, cuota_mensual=@cuota,
                fechaVencimientoCuota=@fvenc, estado=@estado, foto=@foto, aptoMedico=@aptoMedico
                WHERE id=@id";
            using var cmd = new MySqlCommand(sql, con);
            AgregarParametros(cmd, s);
            cmd.Parameters.AddWithValue("@id", s.Id);
            cmd.ExecuteNonQuery();
        }

        public void Eliminar(int id)
        {
            using var con = Conn();
            con.Open();
            using var cmd = new MySqlCommand("Update  socios  set estadoActivo = 0 WHERE id = @id", con);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
        }

        public List<Socio> SociosConCuotaVenceHoy()
        {
            var lista = new List<Socio>();
            using var con = Conn();
            con.Open();
            using var cmd = new MySqlCommand(
                "SELECT * FROM socios WHERE DATE(fechaVencimientoCuota) = CURDATE() ORDER BY apellido", con);
            using var dr = cmd.ExecuteReader();
            while (dr.Read()) lista.Add(Mapear(dr));
            return lista;
        }

        public List<Socio> SociosMorosos()
        {
            var lista = new List<Socio>();
            using var con = Conn();
            con.Open();
            using var cmd = new MySqlCommand(
                "SELECT * FROM socios WHERE DATE(fechaVencimientoCuota) < CURDATE() ORDER BY apellido", con);
            using var dr = cmd.ExecuteReader();
            while (dr.Read()) lista.Add(Mapear(dr));
            return lista;
        }

        public int ContarTodos()
        {
            using var con = Conn();
            con.Open();
            using var cmd = new MySqlCommand("SELECT COUNT(*) FROM socios", con);
            return Convert.ToInt32(cmd.ExecuteScalar());
        }

        private static void AgregarParametros(MySqlCommand cmd, Socio s)
        {
            cmd.Parameters.AddWithValue("@nombre",   s.Nombre);
            cmd.Parameters.AddWithValue("@apellido", s.Apellido);
            cmd.Parameters.AddWithValue("@dni",      s.DNI);
            cmd.Parameters.AddWithValue("@telefono", s.Telefono);
            cmd.Parameters.AddWithValue("@email",    s.Email);
            cmd.Parameters.AddWithValue("@fn",       s.FechaNacimiento);
            cmd.Parameters.AddWithValue("@domicilio",s.Domicilio);
            cmd.Parameters.AddWithValue("@carnet",   s.NumeroCarnet);
            cmd.Parameters.AddWithValue("@finsc",    s.FechaInscripcion);
            cmd.Parameters.AddWithValue("@cuota",    s.CuotaMensual);
            cmd.Parameters.AddWithValue("@fvenc",    s.FechaVencimientoCuota);
            cmd.Parameters.AddWithValue("@estado",   (int)s.Estado);
            cmd.Parameters.AddWithValue("@foto",       s.Foto);
            cmd.Parameters.AddWithValue("@aptoMedico", s.AptoMedico);
        }
    }
}
