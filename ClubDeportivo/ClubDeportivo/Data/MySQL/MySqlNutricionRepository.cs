using ClubDeportivo.Data.Interfaces;
using ClubDeportivo.Models;
using MySql.Data.MySqlClient;

namespace ClubDeportivo.Data.MySQL
{
    internal class MySqlNutricionRepository : INutricionRepository
    {
        private MySqlConnection Conn() => Conexion.getInstancia().CrearConcexion();

        // ── Mappers ──────────────────────────────────────────────────────────

        private static TurnoNutricion MapearTurno(MySqlDataReader r) => new TurnoNutricion
        {
            Id            = r.GetInt32("id"),
            SocioId       = r.IsDBNull(r.GetOrdinal("socio_id"))  ? null : r.GetInt32("socio_id"),
            Fecha         = r.GetDateTime("fecha"),
            Hora          = r.GetTimeSpan("hora"),
            Estado        = Enum.Parse<EstadoTurno>(r.GetString("estado")),
            Observaciones = r.IsDBNull(r.GetOrdinal("observaciones")) ? "" : r.GetString("observaciones"),
            SocioNombre   = r.IsDBNull(r.GetOrdinal("socio_nombre"))   ? "" : r.GetString("socio_nombre"),
            SocioApellido = r.IsDBNull(r.GetOrdinal("socio_apellido")) ? "" : r.GetString("socio_apellido"),
            SocioDNI      = r.IsDBNull(r.GetOrdinal("socio_dni"))      ? "" : r.GetString("socio_dni"),
        };

        private static FichaNutricion MapearFicha(MySqlDataReader r) => new FichaNutricion
        {
            Id                   = r.GetInt32("id"),
            SocioId              = r.GetInt32("socio_id"),
            TurnoId              = r.IsDBNull(r.GetOrdinal("turno_id"))              ? null : r.GetInt32("turno_id"),
            FechaConsulta        = r.GetDateTime("fecha_consulta"),
            Peso                 = r.IsDBNull(r.GetOrdinal("peso"))                  ? null : r.GetDecimal("peso"),
            Talla                = r.IsDBNull(r.GetOrdinal("talla"))                 ? null : r.GetDecimal("talla"),
            IMC                  = r.IsDBNull(r.GetOrdinal("imc"))                   ? null : r.GetDecimal("imc"),
            Diagnostico          = r.IsDBNull(r.GetOrdinal("diagnostico"))           ? "" : r.GetString("diagnostico"),
            CargaActividadFisica = r.IsDBNull(r.GetOrdinal("carga_actividad_fisica"))? "" : r.GetString("carga_actividad_fisica"),
            Restricciones        = r.IsDBNull(r.GetOrdinal("restricciones"))         ? "" : r.GetString("restricciones"),
            Observaciones        = r.IsDBNull(r.GetOrdinal("observaciones"))         ? "" : r.GetString("observaciones"),
            ProximaConsulta      = r.IsDBNull(r.GetOrdinal("proxima_consulta"))      ? null : r.GetDateTime("proxima_consulta"),
            SocioNombre          = r.IsDBNull(r.GetOrdinal("socio_nombre"))          ? "" : r.GetString("socio_nombre"),
        };

        // ── Turnos ───────────────────────────────────────────────────────────

        public List<TurnoNutricion> ObtenerTurnosSemana(DateTime inicioSemana)
        {
            var lista = new List<TurnoNutricion>();
            using var con = Conn();
            con.Open();
            const string sql = @"
                SELECT t.*,
                    s.nombre   AS socio_nombre,
                    s.apellido AS socio_apellido,
                    s.dni      AS socio_dni
                FROM turnos_nutricion t
                LEFT JOIN socios s ON t.socio_id = s.id
                WHERE t.fecha BETWEEN @inicio AND @fin
                ORDER BY t.fecha, t.hora";
            using var cmd = new MySqlCommand(sql, con);
            cmd.Parameters.AddWithValue("@inicio", inicioSemana.Date);
            cmd.Parameters.AddWithValue("@fin",    inicioSemana.Date.AddDays(6));
            using var dr = cmd.ExecuteReader();
            while (dr.Read()) lista.Add(MapearTurno(dr));
            return lista;
        }

        public TurnoNutricion AgregarTurno(TurnoNutricion t)
        {
            using var con = Conn();
            con.Open();
            const string sql = @"INSERT INTO turnos_nutricion
                (socio_id, fecha, hora, estado, observaciones)
                VALUES (@sid, @fecha, @hora, @estado, @obs);
                SELECT LAST_INSERT_ID();";
            using var cmd = new MySqlCommand(sql, con);
            cmd.Parameters.AddWithValue("@sid",    t.SocioId.HasValue ? (object)t.SocioId.Value : DBNull.Value);
            cmd.Parameters.AddWithValue("@fecha",  t.Fecha);
            cmd.Parameters.AddWithValue("@hora",   t.Hora.ToString(@"hh\:mm\:ss"));
            cmd.Parameters.AddWithValue("@estado", t.Estado.ToString());
            cmd.Parameters.AddWithValue("@obs",    t.Observaciones);
            t.Id = Convert.ToInt32(cmd.ExecuteScalar());
            return t;
        }

        public void ActualizarTurno(TurnoNutricion t)
        {
            using var con = Conn();
            con.Open();
            const string sql = @"UPDATE turnos_nutricion SET
                socio_id=@sid, estado=@estado, observaciones=@obs
                WHERE id=@id";
            using var cmd = new MySqlCommand(sql, con);
            cmd.Parameters.AddWithValue("@sid",    t.SocioId.HasValue ? (object)t.SocioId.Value : DBNull.Value);
            cmd.Parameters.AddWithValue("@estado", t.Estado.ToString());
            cmd.Parameters.AddWithValue("@obs",    t.Observaciones);
            cmd.Parameters.AddWithValue("@id",     t.Id);
            cmd.ExecuteNonQuery();
        }

        public bool ExisteTurno(DateTime fecha, TimeSpan hora)
        {
            using var con = Conn();
            con.Open();
            const string sql = "SELECT COUNT(*) FROM turnos_nutricion WHERE fecha=@f AND hora=@h";
            using var cmd = new MySqlCommand(sql, con);
            cmd.Parameters.AddWithValue("@f", fecha.Date);
            cmd.Parameters.AddWithValue("@h", hora.ToString(@"hh\:mm\:ss"));
            return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
        }

        // ── Fichas ───────────────────────────────────────────────────────────

        public List<FichaNutricion> ObtenerFichasPorSocio(int socioId)
        {
            var lista = new List<FichaNutricion>();
            using var con = Conn();
            con.Open();
            const string sql = @"
                SELECT f.*, CONCAT(s.apellido, ', ', s.nombre) AS socio_nombre
                FROM fichas_nutricion f
                JOIN socios s ON f.socio_id = s.id
                WHERE f.socio_id = @sid
                ORDER BY f.fecha_consulta DESC";
            using var cmd = new MySqlCommand(sql, con);
            cmd.Parameters.AddWithValue("@sid", socioId);
            using var dr = cmd.ExecuteReader();
            while (dr.Read()) lista.Add(MapearFicha(dr));
            return lista;
        }

        public FichaNutricion GuardarFicha(FichaNutricion f)
        {
            using var con = Conn();
            con.Open();

            if (f.Id == 0)
            {
                const string sql = @"INSERT INTO fichas_nutricion
                    (socio_id, turno_id, fecha_consulta, peso, talla, imc,
                     diagnostico, carga_actividad_fisica, restricciones, observaciones, proxima_consulta)
                    VALUES (@sid, @tid, @fecha, @peso, @talla, @imc,
                            @diag, @carga, @rest, @obs, @proxima);
                    SELECT LAST_INSERT_ID();";
                using var cmd = new MySqlCommand(sql, con);
                AgregarParametrosFicha(cmd, f);
                f.Id = Convert.ToInt32(cmd.ExecuteScalar());
            }
            else
            {
                const string sql = @"UPDATE fichas_nutricion SET
                    fecha_consulta=@fecha, peso=@peso, talla=@talla, imc=@imc,
                    diagnostico=@diag, carga_actividad_fisica=@carga,
                    restricciones=@rest, observaciones=@obs, proxima_consulta=@proxima
                    WHERE id=@id";
                using var cmd = new MySqlCommand(sql, con);
                AgregarParametrosFicha(cmd, f);
                cmd.Parameters.AddWithValue("@id", f.Id);
                cmd.ExecuteNonQuery();
            }
            return f;
        }

        private static void AgregarParametrosFicha(MySqlCommand cmd, FichaNutricion f)
        {
            cmd.Parameters.AddWithValue("@sid",    f.SocioId);
            cmd.Parameters.AddWithValue("@tid",    f.TurnoId.HasValue ? (object)f.TurnoId.Value : DBNull.Value);
            cmd.Parameters.AddWithValue("@fecha",  f.FechaConsulta);
            cmd.Parameters.AddWithValue("@peso",   f.Peso.HasValue   ? (object)f.Peso.Value   : DBNull.Value);
            cmd.Parameters.AddWithValue("@talla",  f.Talla.HasValue  ? (object)f.Talla.Value  : DBNull.Value);
            cmd.Parameters.AddWithValue("@imc",    f.IMC.HasValue    ? (object)f.IMC.Value    : DBNull.Value);
            cmd.Parameters.AddWithValue("@diag",   f.Diagnostico);
            cmd.Parameters.AddWithValue("@carga",  f.CargaActividadFisica);
            cmd.Parameters.AddWithValue("@rest",   f.Restricciones);
            cmd.Parameters.AddWithValue("@obs",    f.Observaciones);
            cmd.Parameters.AddWithValue("@proxima",f.ProximaConsulta.HasValue ? (object)f.ProximaConsulta.Value : DBNull.Value);
        }
    }
}
