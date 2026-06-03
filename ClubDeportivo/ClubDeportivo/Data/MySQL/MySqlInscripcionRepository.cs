using ClubDeportivo.Data.Interfaces;
using ClubDeportivo.Models;
using MySql.Data.MySqlClient;

namespace ClubDeportivo.Data.MySQL
{
    internal class MySqlInscripcionRepository : IInscripcionRepository
    {
        private MySqlConnection Conn() => Conexion.getInstancia().CrearConcexion();

        private static Inscripcion Mapear(MySqlDataReader r) => new Inscripcion
        {
            Id               = r.GetInt32("id"),
            SocioId          = r.GetInt32("socio_id"),
            ActividadId      = r.GetInt32("actividad_id"),
            SocioNombre      = r.IsDBNull(r.GetOrdinal("socio_nombre"))     ? "" : r.GetString("socio_nombre"),
            ActividadNombre  = r.IsDBNull(r.GetOrdinal("actividad_nombre")) ? "" : r.GetString("actividad_nombre"),
            Horario          = r.IsDBNull(r.GetOrdinal("horario"))          ? "" : r.GetString("horario"),
            FechaInscripcion = r.GetDateTime("fecha_inscripcion"),
        };

        public List<Inscripcion> ObtenerPorSocio(int socioId)
        {
            var lista = new List<Inscripcion>();
            using var con = Conn();
            con.Open();
            const string sql = @"
                SELECT i.id, i.socio_id, i.actividad_id, i.fecha_inscripcion,
                       CONCAT(s.apellido, ', ', s.nombre) AS socio_nombre,
                       a.nombre  AS actividad_nombre,
                       a.horario AS horario
                FROM   inscripciones i
                JOIN   socios      s ON s.id = i.socio_id
                JOIN   actividades a ON a.id = i.actividad_id
                WHERE  i.socio_id = @sid
                ORDER  BY a.nombre";
            using var cmd = new MySqlCommand(sql, con);
            cmd.Parameters.AddWithValue("@sid", socioId);
            using var dr = cmd.ExecuteReader();
            while (dr.Read()) lista.Add(Mapear(dr));
            return lista;
        }

        public int ContarPorSocio(int socioId)
        {
            using var con = Conn();
            con.Open();
            using var cmd = new MySqlCommand(
                "SELECT COUNT(*) FROM inscripciones WHERE socio_id = @sid", con);
            cmd.Parameters.AddWithValue("@sid", socioId);
            return Convert.ToInt32(cmd.ExecuteScalar());
        }

        public bool EstaInscripto(int socioId, int actividadId)
        {
            using var con = Conn();
            con.Open();
            using var cmd = new MySqlCommand(
                "SELECT COUNT(*) FROM inscripciones WHERE socio_id = @sid AND actividad_id = @aid", con);
            cmd.Parameters.AddWithValue("@sid", socioId);
            cmd.Parameters.AddWithValue("@aid", actividadId);
            return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
        }

        public Inscripcion Agregar(Inscripcion i)
        {
            using var con = Conn();
            con.Open();
            const string sql = @"
                INSERT INTO inscripciones (socio_id, actividad_id, fecha_inscripcion)
                VALUES (@sid, @aid, @fecha);
                SELECT LAST_INSERT_ID();";
            using var cmd = new MySqlCommand(sql, con);
            cmd.Parameters.AddWithValue("@sid",   i.SocioId);
            cmd.Parameters.AddWithValue("@aid",   i.ActividadId);
            cmd.Parameters.AddWithValue("@fecha", i.FechaInscripcion);
            i.Id = Convert.ToInt32(cmd.ExecuteScalar());
            return i;
        }

        public void Eliminar(int socioId, int actividadId)
        {
            using var con = Conn();
            con.Open();
            using var cmd = new MySqlCommand(
                "DELETE FROM inscripciones WHERE socio_id = @sid AND actividad_id = @aid", con);
            cmd.Parameters.AddWithValue("@sid", socioId);
            cmd.Parameters.AddWithValue("@aid", actividadId);
            cmd.ExecuteNonQuery();
        }
    }
}
