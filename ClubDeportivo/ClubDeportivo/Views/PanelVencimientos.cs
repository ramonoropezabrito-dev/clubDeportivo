using ClubDeportivo.Controllers;
using ClubDeportivo.Helpers;

namespace ClubDeportivo.Views
{
    public class PanelVencimientos : UserControl
    {
        private readonly SocioController _ctrl = new();
        private DataGridView dgvHoy     = null!;
        private DataGridView dgvMorosos = null!;
        private Label        lblResumen = null!;

        public PanelVencimientos()
        {
            this.Tag = "Vencimientos del Día";
            Construir();
            Cargar();
        }

        private void Construir()
        {
            var lbl = UIHelper.CrearEtiquetaTitulo(
                $"Listado de Vencimientos — {DateTime.Today:dd 'de' MMMM 'de' yyyy}");
            lbl.Location = new Point(0, 10);
            lbl.Font     = new Font("Segoe UI", 12f, FontStyle.Bold);

            var btnActualizar = UIHelper.CrearBoton("Actualizar", UIHelper.ColorSecundario,
                (_, _) => Cargar());
            btnActualizar.Bounds = new Rectangle(0, 44, 120, 32);

            lblResumen = new Label
            {
                Location  = new Point(134, 52),
                AutoSize  = true,
                Font      = new Font("Segoe UI", 9f),
                ForeColor = Color.Gray,
            };

            // ── Sección: Vencen hoy ───────────────────────────────────────
            var lblHoy = new Label
            {
                Text      = "Cuotas que vencen HOY",
                Location  = new Point(0, 90),
                AutoSize  = true,
                Font      = new Font("Segoe UI", 10f, FontStyle.Bold),
                ForeColor = UIHelper.ColorAdvertencia,
            };

            dgvHoy = UIHelper.CrearGrilla();
            dgvHoy.Bounds = new Rectangle(0, 115, 900, 190);
            dgvHoy.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

            // ── Sección: Morosos ──────────────────────────────────────────
            var lblMor = new Label
            {
                Text      = "Socios con cuota vencida (morosos)",
                Location  = new Point(0, 320),
                AutoSize  = true,
                Font      = new Font("Segoe UI", 10f, FontStyle.Bold),
                ForeColor = UIHelper.ColorPeligro,
            };

            dgvMorosos = UIHelper.CrearGrilla();
            dgvMorosos.Bounds = new Rectangle(0, 346, 900, 190);
            dgvMorosos.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom;

            this.Controls.AddRange(new Control[]
            {
                lbl, btnActualizar, lblResumen,
                lblHoy, dgvHoy,
                lblMor, dgvMorosos
            });
        }

        private void Cargar()
        {
            var hoy     = _ctrl.SociosConCuotaVenceHoy();
            var morosos = _ctrl.SociosMorosos();

            dgvHoy.DataSource = hoy.Select(s => new
            {
                Carnet    = s.NumeroCarnet,
                Apellido  = s.Apellido,
                Nombre    = s.Nombre,
                DNI       = s.DNI,
                Telefono  = s.Telefono,
                Cuota     = $"${s.CuotaMensual:N2}",
                Vencimiento = s.FechaVencimientoCuota.ToString("dd/MM/yyyy"),
            }).ToList();

            dgvMorosos.DataSource = morosos.Select(s => new
            {
                Carnet      = s.NumeroCarnet,
                Apellido    = s.Apellido,
                Nombre      = s.Nombre,
                DNI         = s.DNI,
                Telefono    = s.Telefono,
                Cuota       = $"${s.CuotaMensual:N2}",
                VencioEl    = s.FechaVencimientoCuota.ToString("dd/MM/yyyy"),
                DiasVencido = Math.Abs(s.DiasHastaVencimiento),
            }).ToList();

            lblResumen.Text =
                $"Vencen hoy: {hoy.Count}  |  Morosos: {morosos.Count}  |  " +
                $"Actualizado: {DateTime.Now:HH:mm}";
        }
    }
}
