using ClubDeportivo.Controllers;
using ClubDeportivo.Helpers;
using ClubDeportivo.Models;

namespace ClubDeportivo.Views
{
    public class PanelInscripciones : UserControl
    {
        private readonly InscripcionController _ctrl     = new();
        private readonly ActividadController   _ctrlAct  = new();
        private readonly PromocionController   _ctrlPago = new();

        private TextBox      txtBuscar    = null!;
        private Label        lblSocio     = null!;
        private Label        lblContador  = null!;
        private DataGridView dgv          = null!;
        private ComboBox     cboActividad = null!;

        private Socio? _socioSeleccionado;

        public PanelInscripciones()
        {
            this.Tag = "Inscripción a Actividades";
            Construir();
        }

        private void Construir()
        {
            // ── Título ────────────────────────────────────────────────────────
            var lbl = UIHelper.CrearEtiquetaTitulo("Inscripción a Actividades");
            lbl.Location = new Point(0, 10);

            // ── Buscador de socio ─────────────────────────────────────────────
            var lblBuscar = new Label
            {
                Text      = "Buscar socio:",
                Location  = new Point(0, 56),
                AutoSize  = true,
                ForeColor = Color.FromArgb(55, 71, 79),
                Font      = new Font("Segoe UI", 9f, FontStyle.Bold),
            };

            txtBuscar = new TextBox
            {
                PlaceholderText = "Nombre, apellido o DNI...",
                Bounds          = new Rectangle(90, 52, 280, 28),
                Font            = new Font("Segoe UI", 10f),
            };

            var btnBuscar = UIHelper.CrearBoton("Buscar", UIHelper.ColorSecundario, BtnBuscar_Click);
            btnBuscar.Bounds = new Rectangle(380, 52, 80, 28);

            // ── Socio seleccionado ─────────────────────────────────────────────
            lblSocio = new Label
            {
                Text      = "Ningún socio seleccionado.",
                Location  = new Point(0, 92),
                AutoSize  = false,
                Size      = new Size(600, 22),
                ForeColor = Color.FromArgb(55, 71, 79),
                Font      = new Font("Segoe UI", 9.5f, FontStyle.Italic),
            };

            lblContador = new Label
            {
                Text      = "",
                Location  = new Point(610, 92),
                AutoSize  = true,
                Font      = new Font("Segoe UI", 9.5f, FontStyle.Bold),
            };

            // ── Grilla de inscripciones actuales ──────────────────────────────
            var lblGrid = new Label
            {
                Text      = "Actividades inscriptas:",
                Location  = new Point(0, 122),
                AutoSize  = true,
                ForeColor = Color.FromArgb(55, 71, 79),
                Font      = new Font("Segoe UI", 9f, FontStyle.Bold),
            };

            dgv = UIHelper.CrearGrilla();
            dgv.Bounds = new Rectangle(0, 142, this.Width - 10, this.Height - 210);
            dgv.Anchor = AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Top | AnchorStyles.Bottom;

            // ── Barra inferior: combo + botones ───────────────────────────────
            cboActividad = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font          = new Font("Segoe UI", 10f),
                Anchor        = AnchorStyles.Left | AnchorStyles.Bottom,
            };
            cboActividad.SizeChanged += (_, _) => { };

            var btnInscribir = UIHelper.CrearBoton("Inscribir", UIHelper.ColorExito, BtnInscribir_Click);
            var btnQuitar    = UIHelper.CrearBoton("Quitar inscripción", UIHelper.ColorPeligro, BtnQuitar_Click);

            // Posicionamos la barra inferior en Resize
            this.Resize += (_, _) => PosicionarBarraInferior(cboActividad, btnInscribir, btnQuitar);
            PosicionarBarraInferior(cboActividad, btnInscribir, btnQuitar);

            this.Controls.AddRange(new Control[]
            {
                lbl, lblBuscar, txtBuscar, btnBuscar,
                lblSocio, lblContador, lblGrid,
                dgv, cboActividad, btnInscribir, btnQuitar,
            });

            txtBuscar.KeyDown += (_, e) => { if (e.KeyCode == Keys.Enter) BtnBuscar_Click(null, EventArgs.Empty); };
        }

        private void PosicionarBarraInferior(ComboBox cbo, Button btnIns, Button btnQui)
        {
            int y = this.Height - 52;
            cbo.Bounds    = new Rectangle(0,   y, 420, 32);
            btnIns.Bounds = new Rectangle(430, y, 120, 32);
            btnQui.Bounds = new Rectangle(560, y, 150, 32);
        }

        // ── Buscar socio ──────────────────────────────────────────────────────
        private void BtnBuscar_Click(object? sender, EventArgs e)
        {
            var texto = txtBuscar.Text.Trim();
            if (string.IsNullOrWhiteSpace(texto))
            {
                UIHelper.MostrarError("Ingrese un nombre, apellido o DNI para buscar.");
                return;
            }

            var socios = _ctrl.BuscarSocios(texto);

            if (socios.Count == 0)
            {
                UIHelper.MostrarError("No se encontraron socios con ese criterio.");
                return;
            }

            if (socios.Count == 1)
            {
                SeleccionarSocio(socios[0]);
                return;
            }

            // Más de uno → mostrar selector
            using var selector = new FormSelectorSocio(socios);
            if (selector.ShowDialog() == DialogResult.OK && selector.SocioSeleccionado != null)
                SeleccionarSocio(selector.SocioSeleccionado);
        }

        private void SeleccionarSocio(Socio s)
        {
            _socioSeleccionado = s;
            ActualizarVista();
        }

        private void ActualizarVista()
        {
            if (_socioSeleccionado == null) return;

            var inscripciones = _ctrl.ObtenerPorSocio(_socioSeleccionado.Id);
            int total         = inscripciones.Count;

            lblSocio.Text    = $"Socio: {_socioSeleccionado.NombreCompleto}  |  DNI: {_socioSeleccionado.DNI}  |  Carnet: {_socioSeleccionado.NumeroCarnet}";
            lblContador.Text = $"Actividades: {total}/3";
            lblContador.ForeColor = total >= 3 ? UIHelper.ColorPeligro : UIHelper.ColorExito;

            dgv.DataSource = inscripciones.Select(i => new
            {
                ActividadId = i.ActividadId,
                Actividad   = i.ActividadNombre,
                Horario     = i.Horario,
                Inscripto   = i.FechaInscripcion.ToString("dd/MM/yyyy"),
            }).ToList();

            if (dgv.Columns.Contains("ActividadId"))
                dgv.Columns["ActividadId"]!.Visible = false;

            // Recargar combo con actividades disponibles
            cboActividad.Items.Clear();
            var disponibles = _ctrl.ObtenerDisponiblesParaSocio(_socioSeleccionado.Id);
            foreach (var a in disponibles)
                cboActividad.Items.Add(new ActividadItem(a));

            if (cboActividad.Items.Count > 0)
                cboActividad.SelectedIndex = 0;
        }

        // ── Inscribir ─────────────────────────────────────────────────────────
        private void BtnInscribir_Click(object? sender, EventArgs e)
        {
            if (_socioSeleccionado == null)
            { UIHelper.MostrarError("Primero seleccione un socio."); return; }

            if (cboActividad.SelectedItem is not ActividadItem item)
            { UIHelper.MostrarError("Seleccione una actividad del desplegable."); return; }

            // Pre-validar límite y duplicado antes de abrir el pago
            var (okCheck, msgCheck) = _ctrl.VerificarPuedeInscribirse(_socioSeleccionado.Id, item.Id);
            if (!okCheck) { UIHelper.MostrarError(msgCheck); return; }

            // Obtener actividad completa y promociones
            var actividad   = _ctrlAct.ObtenerPorId(item.Id);
            var promociones = _ctrlPago.ObtenerActivas();

            if (actividad == null) { UIHelper.MostrarError("Actividad no encontrada."); return; }
            if (promociones.Count == 0)
            { UIHelper.MostrarError("No hay formas de pago configuradas. Agregue promociones en la base de datos."); return; }

            // Abrir formulario de pago
            using var frmPago = new FormPago(_socioSeleccionado, actividad, promociones);
            if (frmPago.ShowDialog() != DialogResult.OK) return;

            // Inscribir al socio
            var (okInsc, msgInsc) = _ctrl.Inscribir(_socioSeleccionado.Id, item.Id);
            if (!okInsc) { UIHelper.MostrarError(msgInsc); return; }

            // Registrar el pago
            _ctrlPago.RegistrarPagoInscripcion(
                socioId:       _socioSeleccionado.Id,
                noSocioId:     null,
                montoBase:     frmPago.MontoBase,
                montoFinal:    frmPago.MontoFinal,
                promocionId:   frmPago.PromocionSeleccionada?.Id,
                personaNombre: _socioSeleccionado.NombreCompleto,
                tarjeta:       frmPago.Tarjeta);

            UIHelper.MostrarExito(
                $"Inscripción y pago registrados correctamente.\n" +
                $"Total cobrado: ${frmPago.MontoFinal:N2}");

            ActualizarVista();
        }

        // ── Quitar inscripción ────────────────────────────────────────────────
        private void BtnQuitar_Click(object? sender, EventArgs e)
        {
            if (_socioSeleccionado == null) { UIHelper.MostrarError("Seleccione un socio."); return; }
            if (dgv.SelectedRows.Count == 0) { UIHelper.MostrarError("Seleccione una actividad de la lista."); return; }
            if (!UIHelper.Confirmar("¿Quitar la inscripción seleccionada?")) return;

            int actividadId = (int)dgv.SelectedRows[0].Cells["ActividadId"].Value;
            _ctrl.Desinscribir(_socioSeleccionado.Id, actividadId);
            ActualizarVista();
        }

        // ── Clase auxiliar para el ComboBox ──────────────────────────────────
        private sealed class ActividadItem
        {
            public int    Id     { get; }
            private string Texto { get; }

            public ActividadItem(Actividad a)
            {
                Id    = a.Id;
                Texto = $"{a.Nombre}  |  {a.Tipo}  |  {a.Horario}";
            }

            public override string ToString() => Texto;
        }
    }

    // ── Selector de socio cuando la búsqueda devuelve varios resultados ───────
    internal class FormSelectorSocio : Form
    {
        public Socio? SocioSeleccionado { get; private set; }
        private DataGridView dgv = null!;
        private List<Socio>  _socios;

        public FormSelectorSocio(List<Socio> socios)
        {
            _socios = socios;
            this.Text            = "Seleccionar Socio";
            this.Size            = new Size(700, 400);
            this.StartPosition   = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox     = false;
            this.Font            = new Font("Segoe UI", 9.5f);
            this.BackColor       = UIHelper.ColorFondoPanel;

            var lbl = new Label
            {
                Text      = "Se encontraron varios socios. Haga doble clic para seleccionar:",
                Dock      = DockStyle.Top,
                Height    = 36,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding   = new Padding(8, 0, 0, 0),
                Font      = new Font("Segoe UI", 9.5f),
                ForeColor = Color.FromArgb(55, 71, 79),
            };

            dgv = UIHelper.CrearGrilla();
            dgv.Dock           = DockStyle.Fill;
            dgv.DataSource     = socios.Select(s => new
            {
                Id       = s.Id,
                Carnet   = s.NumeroCarnet,
                Apellido = s.Apellido,
                Nombre   = s.Nombre,
                DNI      = s.DNI,
            }).ToList();

            if (dgv.Columns.Contains("Id")) dgv.Columns["Id"]!.Visible = false;

            dgv.CellDoubleClick += (_, _) => Seleccionar();

            var btnSeleccionar = UIHelper.CrearBoton("Seleccionar", UIHelper.ColorPrimario, (_, _) => Seleccionar());
            btnSeleccionar.Dock = DockStyle.Bottom;
            btnSeleccionar.Height = 36;

            this.Controls.AddRange(new Control[] { dgv, lbl, btnSeleccionar });
        }

        private void Seleccionar()
        {
            if (dgv.SelectedRows.Count == 0) return;
            int id = (int)dgv.SelectedRows[0].Cells["Id"].Value;
            SocioSeleccionado = _socios.FirstOrDefault(s => s.Id == id);
            this.DialogResult = DialogResult.OK;
        }
    }
}
