using ClubDeportivo.Data.Interfaces;
using ClubDeportivo.Models;
using MySql.Data.MySqlClient;

namespace ClubDeportivo.Data.MySQL
{
    internal class MySqlActividadRepository : IActividadRepository
    {
        private MySqlConnection Conn() => Conexion.getInstancia().CrearConcexion();

        private static Actividad Mapear(MySqlDataReader r) => new Actividad
        {
            Id             = r.GetInt32("id"),
            Nombre         = r.GetString("nombre"),
            Descripcion    = r.IsDBNull(r.GetOrdinal("descripcion"))     ? "" : r.GetString("descripcion"),
            Tipo           = (TipoActividad)r.GetInt32("tipo"),
            ProfesorId     = r.IsDBNull(r.GetOrdinal("profesor_id"))     ? (int?)null : r.GetInt32("profesor_id"),
            ProfesorNombre = r.IsDBNull(r.GetOrdinal("profesor_nombre")) ? "" : r.GetString("profesor_nombre"),
            Horario        = r.IsDBNull(r.GetOrdinal("horario"))         ? "" : r.GetString("horario"),
            CupoMaximo     = r.GetInt32("cupo_maximo"),
            AceptaNoSocios = r.GetBoolean("acepta_no_socios"),
            TarifaNoSocio  = r.IsDBNull(r.GetOrdinal("tarifa_no_socio")) ? (decimal?)null : r.GetDecimal("tarifa_no_socio"),
            Activa         = r.GetBoolean("activa"),
        };

        public List<Actividad> ObtenerTodas()
        {
            var lista = new List<Actividad>();
            using var con = Conn();
            con.Open();
            using var cmd = new MySqlCommand(
                "SELECT * FROM actividades ORDER BY nombre", con);
            using var dr = cmd.ExecuteReader();
            while (dr.Read()) lista.Add(Mapear(dr));
            return lista;
        }

        public Actividad? ObtenerPorId(int id)
        {
            using var con = Conn();
            con.Open();
            using var cmd = new MySqlCommand("SELECT * FROM actividades WHERE id = @id", con);
            cmd.Parameters.AddWithValue("@id", id);
            using var dr = cmd.ExecuteReader();
            return dr.Read() ? Mapear(dr) : null;
        }

        public Actividad Agregar(Actividad a)
        {
            using var con = Conn();
            con.Open();
            const string sql = @"INSERT INTO actividades
                (nombre, descripcion, tipo, profesor_id, profesor_nombre, horario,
                 cupo_maximo, acepta_no_socios, tarifa_no_socio, activa)
                VALUES (@nombre, @desc, @tipo, @pid, @pnombre, @horario,
                        @cupo, @acepta, @tarifa, @activa);
                SELECT LAST_INSERT_ID();";
            using var cmd = new MySqlCommand(sql, con);
            AgregarParametros(cmd, a);
            a.Id = Convert.ToInt32(cmd.ExecuteScalar());
            return a;
        }

        public void Actualizar(Actividad a)
        {
            using var con = Conn();
            con.Open();
            const string sql = @"UPDATE actividades SET
                nombre=@nombre, descripcion=@desc, tipo=@tipo, profesor_id=@pid,
                profesor_nombre=@pnombre, horario=@horario, cupo_maximo=@cupo,
                acepta_no_socios=@acepta, tarifa_no_socio=@tarifa, activa=@activa
                WHERE id=@id";
            using var cmd = new MySqlCommand(sql, con);
            AgregarParametros(cmd, a);
            cmd.Parameters.AddWithValue("@id", a.Id);
            cmd.ExecuteNonQuery();
        }

        public void Eliminar(int id)
        {
            using var con = Conn();
            con.Open();
            using var cmd = new MySqlCommand("DELETE FROM actividades WHERE id = @id", con);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
        }

        private static void AgregarParametros(MySqlCommand cmd, Actividad a)
        {
            cmd.Parameters.AddWithValue("@nombre",  a.Nombre);
            cmd.Parameters.AddWithValue("@desc",    a.Descripcion);
            cmd.Parameters.AddWithValue("@tipo",    (int)a.Tipo);
            cmd.Parameters.AddWithValue("@pid",     a.ProfesorId.HasValue ? (object)a.ProfesorId.Value : DBNull.Value);
            cmd.Parameters.AddWithValue("@pnombre", a.ProfesorNombre);
            cmd.Parameters.AddWithValue("@horario", a.Horario);
            cmd.Parameters.AddWithValue("@cupo",    a.CupoMaximo);
            cmd.Parameters.AddWithValue("@acepta",  a.AceptaNoSocios);
            cmd.Parameters.AddWithValue("@tarifa",  a.TarifaNoSocio.HasValue ? (object)a.TarifaNoSocio.Value : DBNull.Value);
            cmd.Parameters.AddWithValue("@activa",  a.Activa);
        }
    }
}
