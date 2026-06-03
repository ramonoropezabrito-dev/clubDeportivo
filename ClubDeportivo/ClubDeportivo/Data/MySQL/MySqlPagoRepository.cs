using ClubDeportivo.Data.Interfaces;
using ClubDeportivo.Models;
using MySql.Data.MySqlClient;

namespace ClubDeportivo.Data.MySQL
{
    internal class MySqlPagoRepository : IPagoRepository
    {
        private MySqlConnection Conn() => Conexion.getInstancia().CrearConcexion();

        private static Pago Mapear(MySqlDataReader r) => new Pago
        {
            Id            = r.GetInt32("id"),
            SocioId       = r.IsDBNull(r.GetOrdinal("socio_id"))      ? (int?)null    : r.GetInt32("socio_id"),
            NoSocioId     = r.IsDBNull(r.GetOrdinal("no_socio_id"))   ? (int?)null    : r.GetInt32("no_socio_id"),
            Tipo          = (TipoPago)r.GetInt32("tipo"),
            Monto         = r.GetDecimal("monto"),
            MontoBase     = r.IsDBNull(r.GetOrdinal("monto_base"))    ? 0m            : r.GetDecimal("monto_base"),
            PromocionId   = r.IsDBNull(r.GetOrdinal("promocion_id"))  ? (int?)null    : r.GetInt32("promocion_id"),
            Fecha         = r.GetDateTime("fecha"),
            Comprobante   = r.IsDBNull(r.GetOrdinal("comprobante"))   ? ""            : r.GetString("comprobante"),
            Observaciones = r.IsDBNull(r.GetOrdinal("observaciones")) ? ""            : r.GetString("observaciones"),
            PersonaNombre = r.IsDBNull(r.GetOrdinal("persona_nombre"))? ""            : r.GetString("persona_nombre"),
        };

        public Pago Agregar(Pago p)
        {
            using var con = Conn();
            con.Open();
            const string sql = @"INSERT INTO pagos
                (socio_id, no_socio_id, tipo, monto, monto_base, promocion_id, fecha, comprobante, observaciones, persona_nombre)
                VALUES (@sid, @nsid, @tipo, @monto, @montoBase, @promId, @fecha, @comp, @obs, @pnombre);
                SELECT LAST_INSERT_ID();";
            using var cmd = new MySqlCommand(sql, con);
            cmd.Parameters.AddWithValue("@sid",      p.SocioId.HasValue    ? (object)p.SocioId.Value    : DBNull.Value);
            cmd.Parameters.AddWithValue("@nsid",     p.NoSocioId.HasValue  ? (object)p.NoSocioId.Value  : DBNull.Value);
            cmd.Parameters.AddWithValue("@tipo",     (int)p.Tipo);
            cmd.Parameters.AddWithValue("@monto",    p.Monto);
            cmd.Parameters.AddWithValue("@montoBase",p.MontoBase);
            cmd.Parameters.AddWithValue("@promId",   p.PromocionId.HasValue ? (object)p.PromocionId.Value : DBNull.Value);
            cmd.Parameters.AddWithValue("@fecha",    p.Fecha);
            cmd.Parameters.AddWithValue("@comp",     p.Comprobante);
            cmd.Parameters.AddWithValue("@obs",      p.Observaciones);
            cmd.Parameters.AddWithValue("@pnombre",  p.PersonaNombre);
            p.Id = Convert.ToInt32(cmd.ExecuteScalar());
            return p;
        }

        public List<Pago> ObtenerPorFecha(DateTime desde, DateTime hasta)
        {
            var lista = new List<Pago>();
            using var con = Conn();
            con.Open();
            const string sql = @"SELECT * FROM pagos
                WHERE DATE(fecha) BETWEEN @desde AND @hasta
                ORDER BY fecha DESC";
            using var cmd = new MySqlCommand(sql, con);
            cmd.Parameters.AddWithValue("@desde", desde.Date);
            cmd.Parameters.AddWithValue("@hasta", hasta.Date);
            using var dr = cmd.ExecuteReader();
            while (dr.Read()) lista.Add(Mapear(dr));
            return lista;
        }

        public decimal SumarPorFecha(DateTime fecha)
        {
            using var con = Conn();
            con.Open();
            using var cmd = new MySqlCommand(
                "SELECT COALESCE(SUM(monto), 0) FROM pagos WHERE DATE(fecha) = @fecha", con);
            cmd.Parameters.AddWithValue("@fecha", fecha.Date);
            return Convert.ToDecimal(cmd.ExecuteScalar());
        }

        public decimal SumarPorMes(int mes, int anio)
        {
            using var con = Conn();
            con.Open();
            const string sql = @"SELECT COALESCE(SUM(monto), 0) FROM pagos
                WHERE MONTH(fecha) = @mes AND YEAR(fecha) = @anio";
            using var cmd = new MySqlCommand(sql, con);
            cmd.Parameters.AddWithValue("@mes",  mes);
            cmd.Parameters.AddWithValue("@anio", anio);
            return Convert.ToDecimal(cmd.ExecuteScalar());
        }
    }
}
