using ClubDeportivo.Controllers;
using ClubDeportivo.Helpers;
using ClubDeportivo.Models;

namespace ClubDeportivo.Views
{
    public class PanelNoSocios : UserControl
    {
        private readonly NoSocioController  _ctrl     = new();
        private readonly ActividadController _ctrlAct  = new();
        private readonly PromocionController _ctrlPago = new();

        private DataGridView dgv      = null!;
        private TextBox      txtBuscar = null!;

        public PanelNoSocios()
        {
            this.Tag = "No Socios";
            Construir();
            CargarGrilla();
        }

        private void Construir()
        {
            var lbl = UIHelper.CrearEtiquetaTitulo("No Socios — Visitas Diarias");
            lbl.Location = new Point(0, 10);

            txtBuscar = new TextBox
            {
                PlaceholderText = "Buscar...",
                Bounds          = new Rectangle(0, 60, 280, 30),
                Font            = new Font("Segoe UI", 10f),
            };
            txtBuscar.TextChanged += (_, _) => CargarGrilla(txtBuscar.Text);

            var btnNuevo = UIHelper.CrearBoton("+ Registrar No Socio", UIHelper.ColorExito, (_, _) => AbrirForm(null));
            btnNuevo.Bounds = new Rectangle(290, 60, 160, 32);

            var btnIngreso = UIHelper.CrearBoton("Registrar Visita", UIHelper.ColorAcento, (_, _) => RegistrarVisita());
            btnIngreso.Bounds = new Rectangle(460, 60, 150, 32);

            var btnEditar = UIHelper.CrearBoton("Editar", UIHelper.ColorSecundario, (_, _) => Editar());
            btnEditar.Bounds = new Rectangle(620, 60, 90, 32);

            dgv = UIHelper.CrearGrilla();
            dgv.Bounds = new Rectangle(0, 110, this.Width - 10, this.Height - 120);
            dgv.Anchor = AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Top | AnchorStyles.Bottom;
            dgv.CellDoubleClick += (_, _) => Editar();

            this.Controls.AddRange(new Control[] { lbl, txtBuscar, btnNuevo, btnIngreso, btnEditar, dgv });
        }

        private void CargarGrilla(string buscar = "")
        {
            var lista = string.IsNullOrWhiteSpace(buscar) ? _ctrl.ObtenerTodos() : _ctrl.Buscar(buscar);
            dgv.DataSource = lista.Select(n => new
            {
                Id           = n.Id,
                Apellido     = n.Apellido,
                Nombre       = n.Nombre,
                DNI          = n.DNI,
                Telefono     = n.Telefono,
                TarifaDiaria = $"${n.TarifaDiaria:N2}",
                TotalVisitas = n.TotalVisitas,
                UltimaVisita = n.FechaUltimaVisita == default ? "—" : n.FechaUltimaVisita.ToString("dd/MM/yyyy"),
            }).ToList();
            if (dgv.Columns.Contains("Id")) dgv.Columns["Id"]!.Visible = false;
        }

        private int? IdSeleccionado() =>
            dgv.SelectedRows.Count == 0 ? null : (int)dgv.SelectedRows[0].Cells["Id"].Value;

        private void AbrirForm(NoSocio? ns)
        {
            using var frm = new FormNoSocio(ns);
            if (frm.ShowDialog() == DialogResult.OK)
                CargarGrilla();
        }

        private void Editar()
        {
            var id = IdSeleccionado();
            if (id == null) return;
            AbrirForm(_ctrl.ObtenerPorId(id.Value));
        }

        // ── Registrar visita con cobro de actividad ───────────────────────────
        private void RegistrarVisita()
        {
            var id = IdSeleccionado();
            if (id == null) { UIHelper.MostrarError("Seleccione un no socio de la lista."); return; }

            var ns = _ctrl.ObtenerPorId(id.Value);
            if (ns == null) return;

            // 1) Selección de actividad
            var actividades = _ctrlAct.ObtenerTodas().Where(a => a.Activa).ToList();
            if (actividades.Count == 0)
            { UIHelper.MostrarError("No hay actividades activas configuradas."); return; }

            using var frmAct = new FormVisitaActividad(ns, actividades);
            if (frmAct.ShowDialog() != DialogResult.OK) return;

            var actividad = frmAct.ActividadSeleccionada!;
            var tarifa    = frmAct.TarifaSeleccionada;

            // 2) Selección de forma de pago
            var promociones = _ctrlPago.ObtenerActivas();
            if (promociones.Count == 0)
            { UIHelper.MostrarError("No hay formas de pago configuradas. Agregue promociones en la base de datos."); return; }

            using var frmPago = new FormPago(ns, actividad, promociones, tarifa, "Visita Diaria");
            if (frmPago.ShowDialog() != DialogResult.OK) return;

            // 3) Actualizar contador de visitas
            var (ok, msg) = _ctrl.RegistrarIngreso(ns.Id);
            if (!ok) { UIHelper.MostrarError(msg); return; }

            // 4) Registrar pago con promoción
            _ctrlPago.RegistrarPagoVisita(
                noSocioId:     ns.Id,
                montoBase:     frmPago.MontoBase,
                montoFinal:    frmPago.MontoFinal,
                promocionId:   frmPago.PromocionSeleccionada?.Id,
                personaNombre: ns.NombreCompleto,
                tarjeta:       frmPago.Tarjeta);

            UIHelper.MostrarExito(
                $"Visita registrada correctamente.\n" +
                $"Actividad: {actividad.Nombre}\n" +
                $"Total cobrado: ${frmPago.MontoFinal:N2}");

            CargarGrilla();
        }
    }

    // ── Formulario de selección de actividad para la visita ───────────────────
    internal class FormVisitaActividad : Form
    {
        public Actividad?  ActividadSeleccionada { get; private set; }
        public decimal     TarifaSeleccionada    { get; private set; }

        private readonly NoSocio         _ns;
        private readonly List<Actividad> _actividades;
        private ComboBox  cboActividad = null!;
        private Label     lblTarifa    = null!;

        public FormVisitaActividad(NoSocio ns, List<Actividad> actividades)
        {
            _ns          = ns;
            _actividades = actividades;

            this.Text            = "Seleccionar Actividad del Día";
            this.ClientSize      = new Size(480, 280);
            this.StartPosition   = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox     = false;
            this.Font            = new Font("Segoe UI", 9.5f);
            this.BackColor       = UIHelper.ColorFondoPanel;

            Construir();
        }

        private void Construir()
        {
            // Header
            var pnlHeader = new Panel
            {
                Bounds    = new Rectangle(0, 0, 480, 56),
                BackColor = UIHelper.ColorPrimario,
            };
            pnlHeader.Controls.Add(new Label
            {
                Text      = $"  {_ns.NombreCompleto}",
                ForeColor = Color.White,
                Font      = new Font("Segoe UI", 11f, FontStyle.Bold),
                Bounds    = new Rectangle(10, 8, 460, 22),
            });
            pnlHeader.Controls.Add(new Label
            {
                Text      = $"  DNI: {_ns.DNI}   |   Visitas anteriores: {_ns.TotalVisitas}",
                ForeColor = Color.FromArgb(200, 230, 255),
                Font      = new Font("Segoe UI", 9f),
                Bounds    = new Rectangle(10, 33, 460, 18),
            });
            this.Controls.Add(pnlHeader);

            int x = 20, y = 72;

            // Actividad
            this.Controls.Add(new Label
            {
                Text      = "Actividad del día:",
                Bounds    = new Rectangle(x, y, 440, 20),
                ForeColor = Color.FromArgb(55, 71, 79),
                Font      = new Font("Segoe UI", 9f, FontStyle.Bold),
            });
            y += 22;

            cboActividad = new ComboBox
            {
                Bounds        = new Rectangle(x, y, 440, 28),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font          = new Font("Segoe UI", 10f),
            };
            foreach (var a in _actividades)
                cboActividad.Items.Add(new ActividadItem(a, _ns.TarifaDiaria));

            if (cboActividad.Items.Count > 0) cboActividad.SelectedIndex = 0;
            cboActividad.SelectedIndexChanged += (_, _) => ActualizarTarifa();
            this.Controls.Add(cboActividad);
            y += 40;

            // Tarifa
            lblTarifa = new Label
            {
                Bounds    = new Rectangle(x, y, 440, 28),
                Font      = new Font("Segoe UI", 11f, FontStyle.Bold),
                ForeColor = UIHelper.ColorPrimario,
            };
            this.Controls.Add(lblTarifa);
            ActualizarTarifa();
            y += 40;

            // Nota tarifa general
            var lblNota = new Label
            {
                Text      = "* Si la actividad no tiene tarifa propia, se usa la tarifa diaria del visitante.",
                Bounds    = new Rectangle(x, y, 440, 18),
                Font      = new Font("Segoe UI", 8f),
                ForeColor = Color.Gray,
            };
            this.Controls.Add(lblNota);

            // Botones
            var btnOk = UIHelper.CrearBoton("Continuar al pago", UIHelper.ColorExito, BtnOk_Click);
            btnOk.Bounds = new Rectangle(240, 220, 150, 36);
            var btnCnl = UIHelper.CrearBoton("Cancelar", Color.Gray, (_, _) => DialogResult = DialogResult.Cancel);
            btnCnl.Bounds = new Rectangle(400, 220, 60, 36);
            this.Controls.AddRange(new Control[] { btnOk, btnCnl });
        }

        private void ActualizarTarifa()
        {
            if (cboActividad.SelectedItem is not ActividadItem item)
            {
                lblTarifa.Text = "";
                return;
            }
            lblTarifa.Text = $"Tarifa de visita:  ${item.Tarifa:N2}";
        }

        private void BtnOk_Click(object? sender, EventArgs e)
        {
            if (cboActividad.SelectedItem is not ActividadItem item)
            { UIHelper.MostrarError("Seleccione una actividad."); return; }

            ActividadSeleccionada = item.Actividad;
            TarifaSeleccionada    = item.Tarifa;
            DialogResult          = DialogResult.OK;
        }

        private sealed class ActividadItem
        {
            public Actividad Actividad { get; }
            public decimal   Tarifa    { get; }

            public ActividadItem(Actividad a, decimal tarifaGeneral)
            {
                Actividad = a;
                Tarifa    = a.TarifaNoSocio ?? tarifaGeneral;
            }

            public override string ToString()
            {
                var tarifa = Actividad.TarifaNoSocio.HasValue
                    ? $"${Actividad.TarifaNoSocio:N2}"
                    : "tarifa general";
                return $"{Actividad.Nombre}  |  {Actividad.Horario}  |  {tarifa}";
            }
        }
    }

    // ── Formulario alta/edición de no socio ───────────────────────────────────
    public class FormNoSocio : Form
    {
        private readonly NoSocioController _ctrl = new();
        private readonly NoSocio? _ns;
        private TextBox txtNombre = null!, txtApellido = null!, txtDNI = null!,
                        txtTelefono = null!, txtEmail = null!, txtDomicilio = null!;
        private NumericUpDown nudTarifa = null!;

        public FormNoSocio(NoSocio? ns)
        {
            _ns = ns;
            this.Text            = ns == null ? "Nuevo No Socio" : "Editar No Socio";
            this.ClientSize      = new Size(450, 560);
            this.StartPosition   = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox     = false;
            this.MinimizeBox     = false;
            this.Font            = new Font("Segoe UI", 9.5f);
            this.BackColor       = UIHelper.ColorFondoPanel;

            int x = 20, y = 20;
            Campo("Nombre *",   ref txtNombre,    x, ref y);
            Campo("Apellido *", ref txtApellido,  x, ref y);
            Campo("DNI",        ref txtDNI,       x, ref y);
            Campo("Teléfono",   ref txtTelefono,  x, ref y);
            Campo("Email",      ref txtEmail,     x, ref y);
            Campo("Domicilio",  ref txtDomicilio, x, ref y);

            this.Controls.Add(new Label
            {
                Text     = "Tarifa Diaria ($)  (usada cuando la actividad no tiene tarifa propia)",
                Bounds   = new Rectangle(x, y, 400, 20),
                ForeColor = Color.Gray,
            });
            y += 20;
            nudTarifa = new NumericUpDown
            {
                Bounds        = new Rectangle(x, y, 150, 26),
                Minimum       = 0,
                Maximum       = 999999,
                DecimalPlaces = 2,
            };
            this.Controls.Add(nudTarifa);

            var btnOk  = UIHelper.CrearBoton("Guardar", UIHelper.ColorExito, Guardar);
            btnOk.Bounds = new Rectangle(230, 500, 100, 38);
            var btnCnl = UIHelper.CrearBoton("Cancelar", Color.Gray, (_, _) => DialogResult = DialogResult.Cancel);
            btnCnl.Bounds = new Rectangle(340, 500, 90, 38);
            this.Controls.AddRange(new Control[] { btnOk, btnCnl });

            if (ns != null) Cargar(ns);
        }

        private void Campo(string lbl, ref TextBox txt, int x, ref int y)
        {
            this.Controls.Add(new Label { Text = lbl, Bounds = new Rectangle(x, y, 360, 20), ForeColor = Color.Gray });
            y += 20;
            txt = new TextBox { Bounds = new Rectangle(x, y, 360, 26) };
            this.Controls.Add(txt);
            y += 34;
        }

        private void Cargar(NoSocio ns)
        {
            txtNombre.Text    = ns.Nombre;
            txtApellido.Text  = ns.Apellido;
            txtDNI.Text       = ns.DNI;
            txtTelefono.Text  = ns.Telefono;
            txtEmail.Text     = ns.Email;
            txtDomicilio.Text = ns.Domicilio;
            nudTarifa.Value   = ns.TarifaDiaria;
        }

        private void Guardar(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNombre.Text) || string.IsNullOrWhiteSpace(txtApellido.Text))
            { UIHelper.MostrarError("Nombre y apellido son obligatorios."); return; }

            var ns = _ns ?? new NoSocio();
            ns.Nombre     = txtNombre.Text.Trim();
            ns.Apellido   = txtApellido.Text.Trim();
            ns.DNI        = txtDNI.Text.Trim();
            ns.Telefono   = txtTelefono.Text.Trim();
            ns.Email      = txtEmail.Text.Trim();
            ns.Domicilio  = txtDomicilio.Text.Trim();
            ns.TarifaDiaria = nudTarifa.Value;

            var (ok, msg) = _ns == null ? _ctrl.Agregar(ns) : _ctrl.Actualizar(ns);
            if (ok) { UIHelper.MostrarExito(msg); DialogResult = DialogResult.OK; }
            else UIHelper.MostrarError(msg);
        }
    }
}
