using ClubDeportivo.Data.Interfaces;
using ClubDeportivo.Models;
using MySql.Data.MySqlClient;

namespace ClubDeportivo.Data.MySQL
{
    internal class MySqlProfesorRepository : IProfesorRepository
    {
        private MySqlConnection Conn() => Conexion.getInstancia().CrearConcexion();

        private static Profesor MapearProfesor(MySqlDataReader r) => new Profesor
        {
            Id             = r.GetInt32("id"),
            Nombre         = r.GetString("nombre"),
            Apellido       = r.GetString("apellido"),
            DNI            = r.GetString("dni"),
            Telefono       = r.IsDBNull(r.GetOrdinal("telefono"))    ? "" : r.GetString("telefono"),
            Email          = r.IsDBNull(r.GetOrdinal("email"))       ? "" : r.GetString("email"),
            FechaNacimiento= r.GetDateTime("fecha_nacimiento"),
            Domicilio      = r.IsDBNull(r.GetOrdinal("domicilio"))   ? "" : r.GetString("domicilio"),
            Legajo         = r.GetString("legajo"),
            Especialidad   = r.IsDBNull(r.GetOrdinal("especialidad"))? "" : r.GetString("especialidad"),
            SueldoMensual  = r.GetDecimal("sueldo_mensual"),
            FechaIngreso   = r.GetDateTime("fecha_ingreso"),
            Activo         = r.GetBoolean("activo"),
            EsSuplente     = r.GetBoolean("es_suplente"),
        };

        private static AsistenciaProfesor MapearAsistencia(MySqlDataReader r) => new AsistenciaProfesor
        {
            Id           = r.GetInt32("id"),
            ProfesorId   = r.GetInt32("profesor_id"),
            Fecha        = r.GetDateTime("fecha"),
            HoraIngreso  = r.GetTimeSpan("hora_ingreso"),
            Observaciones= r.IsDBNull(r.GetOrdinal("observaciones")) ? "" : r.GetString("observaciones"),
        };

        private static Rutina MapearRutina(MySqlDataReader r) => new Rutina
        {
            Id              = r.GetInt32("id"),
            SocioId         = r.GetInt32("socio_id"),
            ProfesorId      = r.GetInt32("profesor_id"),
                         Descripcion     = r.IsDBNull(r.GetOrdinal("descripcion"))     ? "" : r.GetString("descripcion"),
            FechaCreacion   = r.GetDateTime("fecha_creacion"),
            
        };

        public List<Profesor> ObtenerTodos(bool soloActivos = true)
        {
            var lista = new List<Profesor>();
            using var con = Conn();
            con.Open();
            var sql = soloActivos
                ? "SELECT * FROM profesores WHERE activo = 1 ORDER BY apellido, nombre"
                : "SELECT * FROM profesores ORDER BY apellido, nombre";
            using var cmd = new MySqlCommand(sql, con);
            using var dr = cmd.ExecuteReader();
            while (dr.Read()) lista.Add(MapearProfesor(dr));
            return lista;
        }

        public Profesor? ObtenerPorId(int id)
        {
            using var con = Conn();
            con.Open();
            using var cmd = new MySqlCommand("SELECT * FROM profesores WHERE id = @id", con);
            cmd.Parameters.AddWithValue("@id", id);
            using var dr = cmd.ExecuteReader();
            return dr.Read() ? MapearProfesor(dr) : null;
        }

        public Profesor Agregar(Profesor p)
        {
            using var con = Conn();
            con.Open();
            const string sql = @"INSERT INTO profesores
                (nombre, apellido, dni, telefono, email, fecha_nacimiento, domicilio,
                 legajo, especialidad, sueldo_mensual, fecha_ingreso, activo, es_suplente)
                VALUES (@nombre, @apellido, @dni, @telefono, @email, @fn, @domicilio,
                        @legajo, @especialidad, @sueldo, @fingreso, @activo, @esSuplente);
                SELECT LAST_INSERT_ID();";
            using var cmd = new MySqlCommand(sql, con);
            AgregarParametros(cmd, p);
            p.Id = Convert.ToInt32(cmd.ExecuteScalar());
            return p;
        }

        public void Actualizar(Profesor p)
        {
            using var con = Conn();
            con.Open();
            const string sql = @"UPDATE profesores SET
                nombre=@nombre, apellido=@apellido, dni=@dni, telefono=@telefono,
                email=@email, fecha_nacimiento=@fn, domicilio=@domicilio,
                legajo=@legajo, especialidad=@especialidad, sueldo_mensual=@sueldo,
                fecha_ingreso=@fingreso, activo=@activo, es_suplente=@esSuplente
                WHERE id=@id";
            using var cmd = new MySqlCommand(sql, con);
            AgregarParametros(cmd, p);
            cmd.Parameters.AddWithValue("@id", p.Id);
            cmd.ExecuteNonQuery();
        }

        public bool YaFirmoAsistenciaHoy(int profesorId)
        {
            using var con = Conn();
            con.Open();
            const string sql = @"SELECT COUNT(*) FROM asistencias_profesores
                WHERE profesor_id = @pid AND DATE(fecha) = CURDATE()";
            using var cmd = new MySqlCommand(sql, con);
            cmd.Parameters.AddWithValue("@pid", profesorId);
            return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
        }

        public void RegistrarAsistencia(AsistenciaProfesor a)
        {
            using var con = Conn();
            con.Open();
            const string sql = @"INSERT INTO asistencias_profesores
                (profesor_id, fecha, hora_ingreso, observaciones)
                VALUES (@pid, @fecha, @hora, @obs);
                SELECT LAST_INSERT_ID();";
            using var cmd = new MySqlCommand(sql, con);
            cmd.Parameters.AddWithValue("@pid",   a.ProfesorId);
            cmd.Parameters.AddWithValue("@fecha", a.Fecha);
            cmd.Parameters.AddWithValue("@hora",  a.HoraIngreso.ToString(@"hh\:mm\:ss"));
            cmd.Parameters.AddWithValue("@obs",   a.Observaciones);
            a.Id = Convert.ToInt32(cmd.ExecuteScalar());
        }

        public List<AsistenciaProfesor> ObtenerAsistencias(int profesorId, int mes, int anio)
        {
            var lista = new List<AsistenciaProfesor>();
            using var con = Conn();
            con.Open();
            const string sql = @"SELECT * FROM asistencias_profesores
                WHERE profesor_id = @pid AND MONTH(fecha) = @mes AND YEAR(fecha) = @anio
                ORDER BY fecha";
            using var cmd = new MySqlCommand(sql, con);
            cmd.Parameters.AddWithValue("@pid",  profesorId);
            cmd.Parameters.AddWithValue("@mes",  mes);
            cmd.Parameters.AddWithValue("@anio", anio);
            using var dr = cmd.ExecuteReader();
            while (dr.Read()) lista.Add(MapearAsistencia(dr));
            return lista;
        }

        public Rutina GuardarRutina(Rutina r)
        {
            if (r.Id == 0)
            {
                using var con = Conn();
                con.Open();
                const string sql = @"INSERT INTO rutinas
                    (socio_id, profesor_id,   descripcion, fecha_creacion)
                    VALUES (@sid, @pid, @desc, @fcreacion );
                    SELECT LAST_INSERT_ID();";
                using var cmd = new MySqlCommand(sql, con);
                AgregarParametrosRutina(cmd, r);
                r.Id = Convert.ToInt32(cmd.ExecuteScalar());
            }
            else
            {
                using var con = Conn();
                con.Open();
                const string sql = @"UPDATE rutinas SET
                    socio_id=@sid, profesor_id=@pid, 
                    descripcion=@desc, fecha_creacion=@fcreacion 
                    WHERE id=@id";
                using var cmd = new MySqlCommand(sql, con);
                AgregarParametrosRutina(cmd, r);
                cmd.Parameters.AddWithValue("@id", r.Id);
                cmd.ExecuteNonQuery();
            }
            return r;
        }

        public List<Rutina> ObtenerRutinasDeSocio(int socioId)
        {
            var lista = new List<Rutina>();
            using var con = Conn();
            con.Open();
            const string sql = @"SELECT * FROM rutinas
                WHERE socio_id = @sid ORDER BY fecha_creacion DESC";
            using var cmd = new MySqlCommand(sql, con);
            cmd.Parameters.AddWithValue("@sid", socioId);
            using var dr = cmd.ExecuteReader();
            while (dr.Read()) lista.Add(MapearRutina(dr));
            return lista;
        }

        private static void AgregarParametros(MySqlCommand cmd, Profesor p)
        {
            cmd.Parameters.AddWithValue("@nombre",      p.Nombre);
            cmd.Parameters.AddWithValue("@apellido",    p.Apellido);
            cmd.Parameters.AddWithValue("@dni",         p.DNI);
            cmd.Parameters.AddWithValue("@telefono",    p.Telefono);
            cmd.Parameters.AddWithValue("@email",       p.Email);
            cmd.Parameters.AddWithValue("@fn",          p.FechaNacimiento);
            cmd.Parameters.AddWithValue("@domicilio",   p.Domicilio);
            cmd.Parameters.AddWithValue("@legajo",      p.Legajo);
            cmd.Parameters.AddWithValue("@especialidad",p.Especialidad);
            cmd.Parameters.AddWithValue("@sueldo",      p.SueldoMensual);
            cmd.Parameters.AddWithValue("@fingreso",    p.FechaIngreso);
            cmd.Parameters.AddWithValue("@activo",      p.Activo);
            cmd.Parameters.AddWithValue("@esSuplente",  p.EsSuplente);
        }

        public List<Profesor> ObtenerSuplentes()
        {
            var lista = new List<Profesor>();
            using var con = Conn();
            con.Open();
            using var cmd = new MySqlCommand(
                "SELECT * FROM profesores WHERE es_suplente = 1 AND activo = 1 ORDER BY apellido, nombre", con);
            using var dr = cmd.ExecuteReader();
            while (dr.Read()) lista.Add(MapearProfesor(dr));
            return lista;
        }

        public Suplencia RegistrarSuplencia(Suplencia s)
        {
            using var con = Conn();
            con.Open();
            const string sql = @"INSERT INTO suplencias
                (actividad_id, fecha, profesor_titular_id, profesor_suplente_id, motivo, observaciones)
                VALUES (@actId, @fecha, @titId, @supId, @motivo, @obs);
                SELECT LAST_INSERT_ID();";
            using var cmd = new MySqlCommand(sql, con);
            cmd.Parameters.AddWithValue("@actId",  s.ActividadId);
            cmd.Parameters.AddWithValue("@fecha",  s.Fecha);
            cmd.Parameters.AddWithValue("@titId",  s.ProfesorTitularId);
            cmd.Parameters.AddWithValue("@supId",  s.ProfesorSuplenteId);
            cmd.Parameters.AddWithValue("@motivo", s.Motivo);
            cmd.Parameters.AddWithValue("@obs",    s.Observaciones);
            s.Id = Convert.ToInt32(cmd.ExecuteScalar());
            return s;
        }

        public List<Suplencia> ObtenerSuplencias(int? mes, int? anio)
        {
            var lista = new List<Suplencia>();
            using var con = Conn();
            con.Open();
            const string sql = @"
                SELECT s.*,
                    a.nombre       AS actividad_nombre,
                    CONCAT(pt.apellido, ', ', pt.nombre) AS titular_nombre,
                    CONCAT(ps.apellido, ', ', ps.nombre) AS suplente_nombre
                FROM suplencias s
                JOIN actividades a  ON s.actividad_id          = a.id
                JOIN profesores pt  ON s.profesor_titular_id   = pt.id
                JOIN profesores ps  ON s.profesor_suplente_id  = ps.id
                WHERE (@mes  IS NULL OR MONTH(s.fecha) = @mes)
                  AND (@anio IS NULL OR YEAR(s.fecha)  = @anio)
                ORDER BY s.fecha DESC";
            using var cmd = new MySqlCommand(sql, con);
            cmd.Parameters.AddWithValue("@mes",  mes.HasValue  ? (object)mes.Value  : DBNull.Value);
            cmd.Parameters.AddWithValue("@anio", anio.HasValue ? (object)anio.Value : DBNull.Value);
            using var dr = cmd.ExecuteReader();
            while (dr.Read()) lista.Add(MapearSuplencia(dr));
            return lista;
        }

        private static Suplencia MapearSuplencia(MySqlDataReader r) => new Suplencia
        {
            Id                 = r.GetInt32("id"),
            ActividadId        = r.GetInt32("actividad_id"),
            Fecha              = r.GetDateTime("fecha"),
            ProfesorTitularId  = r.GetInt32("profesor_titular_id"),
            ProfesorSuplenteId = r.GetInt32("profesor_suplente_id"),
            Motivo             = r.IsDBNull(r.GetOrdinal("motivo"))        ? "" : r.GetString("motivo"),
            Observaciones      = r.IsDBNull(r.GetOrdinal("observaciones")) ? "" : r.GetString("observaciones"),
            ActividadNombre    = r.IsDBNull(r.GetOrdinal("actividad_nombre"))  ? "" : r.GetString("actividad_nombre"),
            TitularNombre      = r.IsDBNull(r.GetOrdinal("titular_nombre"))    ? "" : r.GetString("titular_nombre"),
            SuplenteNombre     = r.IsDBNull(r.GetOrdinal("suplente_nombre"))   ? "" : r.GetString("suplente_nombre"),
        };

        private static void AgregarParametrosRutina(MySqlCommand cmd, Rutina r)
        {
            cmd.Parameters.AddWithValue("@sid",      r.SocioId);
            cmd.Parameters.AddWithValue("@pid",      r.ProfesorId);
            cmd.Parameters.AddWithValue("@snombre",  r.SocioNombre);
            cmd.Parameters.AddWithValue("@pnombre",  r.ProfesorNombre);
            cmd.Parameters.AddWithValue("@desc",     r.Descripcion);
            cmd.Parameters.AddWithValue("@fcreacion",r.FechaCreacion);
            cmd.Parameters.AddWithValue("@fvenc",    r.FechaVencimiento.HasValue
                                                         ? (object)r.FechaVencimiento.Value
                                                         : DBNull.Value);
            cmd.Parameters.AddWithValue("@activa",   r.Activa);
        }
    }
}
