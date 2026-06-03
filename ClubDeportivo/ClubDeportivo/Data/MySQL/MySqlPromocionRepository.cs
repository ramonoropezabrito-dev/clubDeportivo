using ClubDeportivo.Data.Interfaces;
using ClubDeportivo.Models;
using MySql.Data.MySqlClient;

namespace ClubDeportivo.Data.MySQL
{
    internal class MySqlPromocionRepository : IPromocionRepository
    {
        private MySqlConnection Conn() => Conexion.getInstancia().CrearConcexion();

        private static Promocion Mapear(MySqlDataReader r) => new Promocion
        {
            Id           = r.GetInt32("id"),
            Nombre       = r.GetString("nombre"),
            MedioPago    = Enum.Parse<MedioPago>(r.GetString("medio_pago")),
            MarcaTarjeta = r.IsDBNull(r.GetOrdinal("marca_tarjeta")) ? "" : r.GetString("marca_tarjeta"),
            Cuotas       = r.GetInt32("cuotas"),
            TasaInteres  = r.GetDecimal("tasa_interes"),
            Descuento    = r.GetDecimal("descuento"),
            Activa       = r.GetBoolean("activa"),
        };

        public List<Promocion> ObtenerActivas()
        {
            var lista = new List<Promocion>();
            using var con = Conn();
            con.Open();
            using var cmd = new MySqlCommand(
                "SELECT * FROM promociones WHERE activa = 1 ORDER BY medio_pago, marca_tarjeta, cuotas", con);
            using var dr = cmd.ExecuteReader();
            while (dr.Read()) lista.Add(Mapear(dr));
            return lista;
        }

        public void GuardarDetalleTarjeta(DetallePagoTarjeta d)
        {
            using var con = Conn();
            con.Open();
            const string sql = @"INSERT INTO detalle_pago_tarjeta
                (pago_id, ultimos4, nombre_titular, vencimiento_tarjeta, marca_tarjeta, cuotas)
                VALUES (@pid, @ul4, @titular, @vto, @marca, @cuotas);
                SELECT LAST_INSERT_ID();";
            using var cmd = new MySqlCommand(sql, con);
            cmd.Parameters.AddWithValue("@pid",     d.PagoId);
            cmd.Parameters.AddWithValue("@ul4",     d.Ultimos4);
            cmd.Parameters.AddWithValue("@titular", d.NombreTitular);
            cmd.Parameters.AddWithValue("@vto",     d.VencimientoTarjeta);
            cmd.Parameters.AddWithValue("@marca",   d.MarcaTarjeta);
            cmd.Parameters.AddWithValue("@cuotas",  d.Cuotas);
            d.Id = Convert.ToInt32(cmd.ExecuteScalar());
        }
    }
}
