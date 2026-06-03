using ClubDeportivo.Controllers;
using ClubDeportivo.Helpers;
using ClubDeportivo.Models;

namespace ClubDeportivo.Views
{
    public class PanelProfesores : UserControl
    {
        private readonly ProfesorController _ctrl = new();
        private DataGridView dgv = null!;
        private TextBox txtBuscar = null!;

        public PanelProfesores()
        {
            this.Tag = "Gestión de Profesores";
            Construir();
            CargarGrilla();
        }

        private void Construir()
        {
            var lbl = UIHelper.CrearEtiquetaTitulo("Gestión de Profesores");
            lbl.Location = new Point(0, 10);

            txtBuscar = new TextBox
            {
                PlaceholderText = "Buscar por nombre, apellido o legajo...",
                Bounds = new Rectangle(0, 60, 300, 30),
                Font = new Font("Segoe UI", 10f),
            };
            txtBuscar.TextChanged += (_, _) => CargarGrilla(txtBuscar.Text);

            var btnNuevo = UIHelper.CrearBoton("+ Nuevo Profesor", UIHelper.ColorExito, (_, _) => AbrirForm(null));
            btnNuevo.Bounds = new Rectangle(310, 60, 140, 32);

            var btnEditar = UIHelper.CrearBoton(" Editar", UIHelper.ColorSecundario, (_, _) => Editar());
            btnEditar.Bounds = new Rectangle(460, 60, 90, 32);

            var btnAsistencia = UIHelper.CrearBoton("📋 Asistencia", UIHelper.ColorAcento, (_, _) => RegistrarAsistencia());
            btnAsistencia.Bounds = new Rectangle(560, 60, 120, 32);

            var btnVerAsistencias = UIHelper.CrearBoton("📅 Ver Planilla", UIHelper.ColorPrimario, (_, _) => VerPlanillaAsistencia());
            btnVerAsistencias.Bounds = new Rectangle(690, 60, 130, 32);

            var btnRutinas = UIHelper.CrearBoton("Rutinas", Color.FromArgb(106, 27, 154), (_, _) => GestionarRutinas());
            btnRutinas.Bounds = new Rectangle(830, 60, 110, 32);

            var btnSuplencias = UIHelper.CrearBoton("Suplencias", Color.FromArgb(0, 105, 92), (_, _) => GestionarSuplencias());
            btnSuplencias.Bounds = new Rectangle(950, 60, 120, 32);

            dgv = UIHelper.CrearGrilla();
            dgv.Bounds = new Rectangle(0, 110, this.Width - 10, this.Height - 120);
            dgv.Anchor = AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Top | AnchorStyles.Bottom;
            dgv.CellDoubleClick += (_, _) => Editar();

            this.Controls.AddRange(new Control[] { lbl, txtBuscar, btnNuevo, btnEditar, btnAsistencia, btnVerAsistencias, btnRutinas, btnSuplencias, dgv });
        }

        private void CargarGrilla(string buscar = "")
        {
            var lista = _ctrl.ObtenerTodos();
            if (!string.IsNullOrWhiteSpace(buscar))
                lista = lista.Where(p => p.NombreCompleto.Contains(buscar, StringComparison.OrdinalIgnoreCase)
                    || p.Legajo.Contains(buscar, StringComparison.OrdinalIgnoreCase)
                    || p.Especialidad.Contains(buscar, StringComparison.OrdinalIgnoreCase)).ToList();

            dgv.DataSource = lista.Select(p => new
            {
                Id           = p.Id,
                Legajo       = p.Legajo,
                Apellido     = p.Apellido,
                Nombre       = p.Nombre,
                Tipo         = p.EsSuplente ? "Suplente" : "Titular",
                Especialidad = p.Especialidad,
                Telefono     = p.Telefono,
                Email        = p.Email,
                Sueldo       = $"${p.SueldoMensual:N2}",
                Ingreso      = p.FechaIngreso.ToString("dd/MM/yyyy"),
                Estado       = p.Activo ? "Activo" : "Inactivo",
            }).ToList();

            if (dgv.Columns.Contains("Id")) dgv.Columns["Id"]!.Visible = false;
        }

        private int? IdSeleccionado() => dgv.SelectedRows.Count == 0 ? null : (int)dgv.SelectedRows[0].Cells["Id"].Value;

        private void AbrirForm(Profesor? p)
        {
            using var frm = new FormProfesor(p);
            if (frm.ShowDialog() == DialogResult.OK) CargarGrilla();
        }

        private void Editar()
        {
            var id = IdSeleccionado();
            if (id == null) { UIHelper.MostrarError("Seleccione un profesor."); return; }
            AbrirForm(_ctrl.ObtenerPorId(id.Value));
        }

        private void RegistrarAsistencia()
        {
            var id = IdSeleccionado();
            if (id == null) { UIHelper.MostrarError("Seleccione un profesor."); return; }
            var (ok, msg) = _ctrl.RegistrarAsistencia(id.Value);
            if (ok) UIHelper.MostrarExito(msg); else UIHelper.MostrarError(msg);
        }

        private void VerPlanillaAsistencia()
        {
            var id = IdSeleccionado();
            if (id == null) { UIHelper.MostrarError("Seleccione un profesor."); return; }
            var prof = _ctrl.ObtenerPorId(id.Value);
            if (prof == null) return;
            using var frm = new FormPlanillaAsistencia(prof, _ctrl);
            frm.ShowDialog();
        }

        private void GestionarRutinas()
        {
            var id = IdSeleccionado();
            if (id == null) { UIHelper.MostrarError("Seleccione un profesor."); return; }
            var prof = _ctrl.ObtenerPorId(id.Value);
            if (prof == null) return;
            using var frm = new FormRutinas(prof, _ctrl);
            frm.ShowDialog();
        }

        private void GestionarSuplencias()
        {
            using var frm = new FormGestionSuplencias(_ctrl);
            frm.ShowDialog();
        }
    }

    // ── Formulario Alta/Edición Profesor ─────────────────────────────────────
    public class FormProfesor : Form
    {
        private readonly ProfesorController _ctrl = new();
        private readonly Profesor? _prof;

        private TextBox txtNombre = null!, txtApellido = null!, txtDNI = null!,
            txtLegajo = null!, txtEspecialidad = null!, txtTelefono = null!,
            txtEmail = null!, txtDomicilio = null!;
        private NumericUpDown nudSueldo = null!;
        private DateTimePicker dtpFechaIngreso = null!, dtpNacimiento = null!;
        private CheckBox chkActivo = null!, chkEsSuplente = null!;

        public FormProfesor(Profesor? prof)
        {
            _prof = prof;
            InicializarComponentes();
            if (prof != null) CargarDatos(prof);
        }

        private void InicializarComponentes()
        {
            this.Text = _prof == null ? "Nuevo Profesor" : $"Editar — {_prof.NombreCompleto}";
            this.Size = new Size(560, 520);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Font = new Font("Segoe UI", 9.5f);
            this.BackColor = UIHelper.ColorFondoPanel;

            int x1 = 20, y1 = 20, x2 = 290, y2 = 20, w = 220;

            // Columna izquierda
            Campo("Nombre *", ref txtNombre, x1, ref y1, w);
            Campo("Apellido *", ref txtApellido, x1, ref y1, w);
            Campo("DNI *", ref txtDNI, x1, ref y1, w);
            Campo("Legajo *", ref txtLegajo, x1, ref y1, w);
            Campo("Especialidad", ref txtEspecialidad, x1, ref y1, w);

            // Columna derecha
            Campo("Teléfono", ref txtTelefono, x2, ref y2, w);
            Campo("Email", ref txtEmail, x2, ref y2, w);
            Campo("Domicilio", ref txtDomicilio, x2, ref y2, w);

            this.Controls.Add(new Label { Text = "Fecha de Ingreso", Bounds = new Rectangle(x2, y2, w, 20), ForeColor = Color.Gray });
            y2 += 20;
            dtpFechaIngreso = new DateTimePicker { Format = DateTimePickerFormat.Short, Bounds = new Rectangle(x2, y2, w, 26) };
            this.Controls.Add(dtpFechaIngreso);
            y2 += 38;

            this.Controls.Add(new Label { Text = "Fecha Nacimiento", Bounds = new Rectangle(x2, y2, w, 20), ForeColor = Color.Gray });
            y2 += 20;
            dtpNacimiento = new DateTimePicker { Format = DateTimePickerFormat.Short, Bounds = new Rectangle(x2, y2, w, 26) };
            this.Controls.Add(dtpNacimiento);
            y2 += 38;

            this.Controls.Add(new Label { Text = "Sueldo Mensual ($) *", Bounds = new Rectangle(x2, y2, w, 20), ForeColor = Color.Gray });
            y2 += 20;
            nudSueldo = new NumericUpDown { Bounds = new Rectangle(x2, y2, w, 26), Minimum = 0, Maximum = 9999999, DecimalPlaces = 2, Value = 100000 };
            this.Controls.Add(nudSueldo);
            y2 += 38;

            chkActivo = new CheckBox
            {
                Text    = "Profesor Activo",
                Bounds  = new Rectangle(x2, y2, w, 26),
                Checked = true,
                Font    = new Font("Segoe UI", 9.5f, FontStyle.Bold),
            };
            this.Controls.Add(chkActivo);
            y2 += 30;

            chkEsSuplente = new CheckBox
            {
                Text      = "Es Suplente",
                Bounds    = new Rectangle(x2, y2, w, 26),
                Font      = new Font("Segoe UI", 9.5f),
                ForeColor = Color.FromArgb(0, 105, 92),
            };
            this.Controls.Add(chkEsSuplente);

            // Botones
            var btnGuardar = UIHelper.CrearBoton("Guardar", UIHelper.ColorExito, Guardar);
            btnGuardar.Bounds = new Rectangle(340, 445, 100, 36);
            var btnCancelar = UIHelper.CrearBoton("Cancelar", Color.Gray, (_, _) => DialogResult = DialogResult.Cancel);
            btnCancelar.Bounds = new Rectangle(450, 445, 90, 36);
            this.Controls.AddRange(new Control[] { btnGuardar, btnCancelar });
        }

        private void Campo(string etiqueta, ref TextBox txt, int x, ref int y, int w)
        {
            this.Controls.Add(new Label { Text = etiqueta, Bounds = new Rectangle(x, y, w, 20), ForeColor = Color.Gray });
            y += 20;
            txt = new TextBox { Bounds = new Rectangle(x, y, w, 26), Font = new Font("Segoe UI", 10f) };
            this.Controls.Add(txt);
            y += 38;
        }

        private void CargarDatos(Profesor p)
        {
            txtNombre.Text = p.Nombre; txtApellido.Text = p.Apellido;
            txtDNI.Text = p.DNI; txtLegajo.Text = p.Legajo;
            txtEspecialidad.Text = p.Especialidad; txtTelefono.Text = p.Telefono;
            txtEmail.Text = p.Email; txtDomicilio.Text = p.Domicilio;
            nudSueldo.Value = p.SueldoMensual;
            dtpFechaIngreso.Value = p.FechaIngreso == default ? DateTime.Today : p.FechaIngreso;
            dtpNacimiento.Value   = p.FechaNacimiento == default ? DateTime.Today.AddYears(-25) : p.FechaNacimiento;
            chkActivo.Checked     = p.Activo;
            chkEsSuplente.Checked = p.EsSuplente;
        }

        private void Guardar(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNombre.Text) || string.IsNullOrWhiteSpace(txtApellido.Text))
            { UIHelper.MostrarError("Nombre y apellido son obligatorios."); return; }
            if (string.IsNullOrWhiteSpace(txtDNI.Text))
            { UIHelper.MostrarError("El DNI es obligatorio."); return; }
            if (string.IsNullOrWhiteSpace(txtLegajo.Text))
            { UIHelper.MostrarError("El legajo es obligatorio."); return; }

            var p = _prof ?? new Profesor();
            p.Nombre = txtNombre.Text.Trim(); p.Apellido = txtApellido.Text.Trim();
            p.DNI = txtDNI.Text.Trim(); p.Legajo = txtLegajo.Text.Trim();
            p.Especialidad = txtEspecialidad.Text.Trim(); p.Telefono = txtTelefono.Text.Trim();
            p.Email = txtEmail.Text.Trim(); p.Domicilio = txtDomicilio.Text.Trim();
            p.SueldoMensual = nudSueldo.Value;
            p.FechaIngreso    = dtpFechaIngreso.Value;
            p.FechaNacimiento = dtpNacimiento.Value;
            p.Activo          = chkActivo.Checked;
            p.EsSuplente      = chkEsSuplente.Checked;

            var (ok, msg) = _prof == null ? _ctrl.Agregar(p) : _ctrl.Actualizar(p);
            if (ok) { UIHelper.MostrarExito(msg); DialogResult = DialogResult.OK; }
            else UIHelper.MostrarError(msg);
        }
    }

    // ── Planilla de Asistencia mensual ───────────────────────────────────────
    public class FormPlanillaAsistencia : Form
    {
        private readonly Profesor _prof;
        private readonly ProfesorController _ctrl;
        private DataGridView dgv = null!;
        private NumericUpDown nudMes = null!, nudAnio = null!;

        public FormPlanillaAsistencia(Profesor prof, ProfesorController ctrl)
        {
            _prof = prof;
            _ctrl = ctrl;
            this.Text = $"Planilla de Asistencia — {prof.NombreCompleto}";
            this.Size = new Size(620, 500);
            this.StartPosition = FormStartPosition.CenterParent;
            this.Font = new Font("Segoe UI", 9.5f);
            this.BackColor = UIHelper.ColorFondoPanel;
            Construir();
        }

        private void Construir()
        {
            // Header
            var pnlTop = new Panel { Dock = DockStyle.Top, Height = 56, Padding = new Padding(8) };

            pnlTop.Controls.Add(new Label { Text = "Mes:", Bounds = new Rectangle(8, 18, 40, 22) });
            nudMes = new NumericUpDown { Bounds = new Rectangle(52, 16, 55, 26), Minimum = 1, Maximum = 12, Value = DateTime.Today.Month };
            nudAnio = new NumericUpDown { Bounds = new Rectangle(118, 16, 80, 26), Minimum = 2020, Maximum = 2100, Value = DateTime.Today.Year };
            pnlTop.Controls.Add(new Label { Text = "Año:", Bounds = new Rectangle(206, 18, 40, 22) });
            var btnVer = UIHelper.CrearBoton("Ver Planilla", UIHelper.ColorSecundario, (_, _) => Cargar());
            btnVer.Bounds = new Rectangle(256, 14, 120, 30);

            pnlTop.Controls.AddRange(new Control[] { nudMes, nudAnio, btnVer });

            dgv = UIHelper.CrearGrilla();
            dgv.Dock = DockStyle.Fill;

            // Resumen al pie
            var pnlFoot = new Panel { Dock = DockStyle.Bottom, Height = 42, BackColor = UIHelper.ColorPrimario };
            var lblResumen = new Label
            {
                Name = "lblResumen",
                Text = "",
                Dock = DockStyle.Fill,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10f, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter,
            };
            pnlFoot.Controls.Add(lblResumen);

            this.Controls.AddRange(new Control[] { pnlFoot, dgv, pnlTop });
            Cargar();
        }

        private void Cargar()
        {
            int mes = (int)nudMes.Value, anio = (int)nudAnio.Value;
            var asistencias = _ctrl.ObtenerAsistencias(_prof.Id, mes, anio);

            dgv.DataSource = asistencias.Select(a => new
            {
                Fecha = a.Fecha.ToString("dd/MM/yyyy"),
                DiaSemana = a.Fecha.ToString("dddd", new System.Globalization.CultureInfo("es-AR")),
                HoraIngreso = a.HoraIngreso.ToString(@"hh\:mm"),
                Observaciones = a.Observaciones,
            }).ToList();

            var lblResumen = this.Controls.Find("lblResumen", true).FirstOrDefault() as Label;
            if (lblResumen != null)
                lblResumen.Text = $"Total días trabajados: {asistencias.Count}  |  Sueldo: ${_prof.SueldoMensual:N2}";
        }
    }

    // ── Gestión de Rutinas ────────────────────────────────────────────────────
    public class FormRutinas : Form
    {
        private readonly Profesor _prof;
        private readonly ProfesorController _ctrl;
        private readonly SocioController _socioCtrl = new();
        private DataGridView dgv = null!;
        private ComboBox cboSocio = null!;

        public FormRutinas(Profesor prof, ProfesorController ctrl)
        {
            _prof = prof;
            _ctrl = ctrl;
            this.Text = $"Rutinas — Prof. {prof.NombreCompleto}";
            this.Size = new Size(820, 560);
            this.StartPosition = FormStartPosition.CenterParent;
            this.Font = new Font("Segoe UI", 9.5f);
            this.BackColor = UIHelper.ColorFondoPanel;
            Construir();
        }

        private void Construir()
        {
            var lbl = UIHelper.CrearEtiquetaTitulo($"Rutinas asignadas por Prof. {_prof.NombreCompleto}");
            lbl.Location = new Point(10, 10);

            // Selector de socio
            this.Controls.Add(new Label { Text = "Socio:", Bounds = new Rectangle(10, 50, 50, 22) });
            cboSocio = new ComboBox
            {
                Bounds = new Rectangle(65, 47, 280, 26),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 9.5f),
            };
            var socios = _socioCtrl.ObtenerTodos();
            foreach (var s in socios) cboSocio.Items.Add(new ComboItem(s.Id, s.NombreCompleto));

            var btnVer = UIHelper.CrearBoton("Ver Rutinas", UIHelper.ColorSecundario, (_, _) => CargarRutinas());
            btnVer.Bounds = new Rectangle(355, 45, 110, 30);

            var btnNueva = UIHelper.CrearBoton("+ Nueva Rutina", UIHelper.ColorExito, (_, _) => NuevaRutina());
            btnNueva.Bounds = new Rectangle(475, 45, 130, 30);

            dgv = UIHelper.CrearGrilla();
            dgv.Bounds = new Rectangle(10, 90, this.Width - 30, this.Height - 120);
            dgv.Anchor = AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Top | AnchorStyles.Bottom;

            this.Controls.AddRange(new Control[] { lbl, cboSocio, btnVer, btnNueva, dgv });
        }

        private void CargarRutinas()
        {
            if (cboSocio.SelectedItem is not ComboItem item) return;
            var rutinas = _ctrl.ObtenerRutinasDeSocio(item.Id);
            dgv.DataSource = rutinas.Select(r => new
            {
                Id = r.Id,
                Socio = r.SocioNombre,
                Descripcion = r.Descripcion,
                Creacion = r.FechaCreacion.ToString("dd/MM/yyyy"),
                Vencimiento = r.FechaVencimiento.HasValue ? r.FechaVencimiento.Value.ToString("dd/MM/yyyy") : "Sin vencimiento",
                Activa = r.Activa ? "✅" : "❌",
            }).ToList();
            if (dgv.Columns.Contains("Id")) dgv.Columns["Id"]!.Visible = false;
        }

        private void NuevaRutina()
        {
            if (cboSocio.SelectedItem is not ComboItem item)
            { UIHelper.MostrarError("Seleccione un socio primero."); return; }

            using var frm = new FormNuevaRutina(_prof.Id, item.Id, item.Texto);
            if (frm.ShowDialog() == DialogResult.OK)
            {
                var (ok, msg) = _ctrl.GuardarRutina(frm.RutinaGenerada);
                if (ok) { UIHelper.MostrarExito(msg); CargarRutinas(); }
                else UIHelper.MostrarError(msg);
            }
        }
    }

    public class FormNuevaRutina : Form
    {
        public Rutina RutinaGenerada { get; private set; } = null!;
        private TextBox txtDescripcion = null!;
        private DateTimePicker dtpVencimiento = null!;
        private CheckBox chkVence = null!;

        public FormNuevaRutina(int profesorId, int socioId, string socioNombre)
        {
            this.Text = $"Nueva Rutina para {socioNombre}";
            this.Size = new Size(480, 360);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Font = new Font("Segoe UI", 9.5f);
            this.BackColor = UIHelper.ColorFondoPanel;

            this.Controls.Add(new Label { Text = "Descripción de la rutina:", Bounds = new Rectangle(16, 16, 440, 22), ForeColor = Color.Gray });
            txtDescripcion = new TextBox
            {
                Multiline = true,
                ScrollBars = ScrollBars.Vertical,
                Bounds = new Rectangle(16, 40, 440, 180),
                Font = new Font("Segoe UI", 10f),
            };
            chkVence = new CheckBox { Text = "Tiene fecha de vencimiento", Bounds = new Rectangle(16, 232, 240, 24) };
            dtpVencimiento = new DateTimePicker
            {
                Format = DateTimePickerFormat.Short,
                Bounds = new Rectangle(16, 260, 200, 26),
                Value = DateTime.Today.AddMonths(1),
                Enabled = false,
            };
            chkVence.CheckedChanged += (_, _) => dtpVencimiento.Enabled = chkVence.Checked;

            var btnOk = UIHelper.CrearBoton("💾 Guardar Rutina", UIHelper.ColorExito, (_, _) =>
            {
                if (string.IsNullOrWhiteSpace(txtDescripcion.Text))
                { UIHelper.MostrarError("Ingrese la descripción de la rutina."); return; }
                RutinaGenerada = new Rutina
                {
                    SocioId = socioId,
                    ProfesorId = profesorId,
                    Descripcion = txtDescripcion.Text.Trim(),
                    FechaCreacion = DateTime.Today,
                    FechaVencimiento = chkVence.Checked ? dtpVencimiento.Value : null,
                    Activa = true,
                };
                DialogResult = DialogResult.OK;
            });
            btnOk.Bounds = new Rectangle(250, 272, 150, 36);

            this.Controls.AddRange(new Control[] { txtDescripcion, chkVence, dtpVencimiento, btnOk });
        }
    }

    // ── Auxiliar para ComboBox ────────────────────────────────────────────────
    public record ComboItem(int Id, string Texto)
    {
        public override string ToString() => Texto;
    }

    // ── Gestión de Suplencias ─────────────────────────────────────────────────
    internal class FormGestionSuplencias : Form
    {
        private readonly ProfesorController  _ctrl;
        private readonly ActividadController _ctrlAct = new();
        private DataGridView dgv  = null!;
        private NumericUpDown nudMes = null!, nudAnio = null!;

        public FormGestionSuplencias(ProfesorController ctrl)
        {
            _ctrl = ctrl;
            this.Text            = "Gestión de Suplencias";
            this.Size            = new Size(920, 560);
            this.StartPosition   = FormStartPosition.CenterParent;
            this.Font            = new Font("Segoe UI", 9.5f);
            this.BackColor       = UIHelper.ColorFondoPanel;
            Construir();
        }

        private void Construir()
        {
            var lbl = UIHelper.CrearEtiquetaTitulo("Suplencias registradas");
            lbl.Location = new Point(10, 10);

            // Filtros
            var lblMes = new Label { Text = "Mes:", Bounds = new Rectangle(10, 56, 36, 22) };
            nudMes = new NumericUpDown
            {
                Bounds = new Rectangle(50, 53, 55, 26),
                Minimum = 1, Maximum = 12,
                Value = DateTime.Today.Month,
            };
            var lblAnio = new Label { Text = "Año:", Bounds = new Rectangle(116, 56, 36, 22) };
            nudAnio = new NumericUpDown
            {
                Bounds = new Rectangle(156, 53, 80, 26),
                Minimum = 2020, Maximum = 2100,
                Value = DateTime.Today.Year,
            };
            var btnVer = UIHelper.CrearBoton("Filtrar", UIHelper.ColorSecundario, (_, _) => Cargar());
            btnVer.Bounds = new Rectangle(246, 51, 90, 28);

            var btnTodas = UIHelper.CrearBoton("Ver todas", Color.Gray, (_, _) => CargarTodas());
            btnTodas.Bounds = new Rectangle(346, 51, 90, 28);

            var btnNueva = UIHelper.CrearBoton("+ Registrar Suplencia", UIHelper.ColorExito, (_, _) => RegistrarSuplencia());
            btnNueva.Bounds = new Rectangle(700, 51, 190, 28);

            dgv = UIHelper.CrearGrilla();
            dgv.Bounds = new Rectangle(10, 92, this.Width - 30, this.Height - 110);
            dgv.Anchor = AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Top | AnchorStyles.Bottom;

            this.Controls.AddRange(new Control[]
            {
                lbl, lblMes, nudMes, lblAnio, nudAnio, btnVer, btnTodas, btnNueva, dgv,
            });

            Cargar();
        }

        private void Cargar()
        {
            var lista = _ctrl.ObtenerSuplencias((int)nudMes.Value, (int)nudAnio.Value);
            PoblarGrilla(lista);
        }

        private void CargarTodas()
        {
            var lista = _ctrl.ObtenerSuplencias(null, null);
            PoblarGrilla(lista);
        }

        private void PoblarGrilla(List<Suplencia> lista)
        {
            dgv.DataSource = lista.Select(s => new
            {
                Fecha      = s.Fecha.ToString("dd/MM/yyyy"),
                Actividad  = s.ActividadNombre,
                Titular    = s.TitularNombre,
                Suplente   = s.SuplenteNombre,
                Motivo     = s.Motivo,
                Observaciones = s.Observaciones,
            }).ToList();
        }

        private void RegistrarSuplencia()
        {
            var profesores  = _ctrl.ObtenerTodos(soloActivos: true);
            var suplentes   = _ctrl.ObtenerSuplentes();
            var actividades = _ctrlAct.ObtenerTodas().Where(a => a.Activa).ToList();

            if (suplentes.Count == 0)
            {
                UIHelper.MostrarError("No hay profesores suplentes registrados.\nMarque al menos un profesor como 'Es Suplente'.");
                return;
            }
            if (actividades.Count == 0)
            {
                UIHelper.MostrarError("No hay actividades activas.");
                return;
            }

            using var frm = new FormRegistrarSuplencia(profesores, suplentes, actividades);
            if (frm.ShowDialog() != DialogResult.OK) return;

            var (ok, msg) = _ctrl.RegistrarSuplencia(frm.SuplenciaGenerada);
            if (ok) { UIHelper.MostrarExito(msg); Cargar(); }
            else UIHelper.MostrarError(msg);
        }
    }

    // ── Formulario alta de suplencia ──────────────────────────────────────────
    internal class FormRegistrarSuplencia : Form
    {
        public Suplencia SuplenciaGenerada { get; private set; } = null!;

        private ComboBox       cboActividad = null!;
        private ComboBox       cboTitular   = null!;
        private ComboBox       cboSuplente  = null!;
        private ComboBox       cboMotivo    = null!;
        private DateTimePicker dtpFecha     = null!;
        private TextBox        txtObs       = null!;

        private readonly List<Profesor>  _titulares;
        private readonly List<Profesor>  _suplentes;
        private readonly List<Actividad> _actividades;

        public FormRegistrarSuplencia(
            List<Profesor>  titulares,
            List<Profesor>  suplentes,
            List<Actividad> actividades)
        {
            _titulares   = titulares;
            _suplentes   = suplentes;
            _actividades = actividades;

            this.Text            = "Registrar Suplencia";
            this.ClientSize = new Size(540, 470);
            this.StartPosition   = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox     = false;
            this.Font            = new Font("Segoe UI", 9.5f);
            this.BackColor       = UIHelper.ColorFondoPanel;

            Construir();
        }

        private void Construir()
        {
            int x = 20, y = 16, w = 460;

            // Header
            var pnlHdr = new Panel
            {
                Bounds = new Rectangle(0, 0, this.ClientSize.Width, 50),
                BackColor = Color.FromArgb(0, 105, 92)
            };
            pnlHdr.Controls.Add(new Label
            {
                Text      = "  Nueva suplencia",
                ForeColor = Color.White,
                Font      = new Font("Segoe UI", 11f, FontStyle.Bold),
                Bounds    = new Rectangle(10, 12, 480, 26),
            });
            this.Controls.Add(pnlHdr);
            y = 64;

            // Actividad
            Etiqueta("Actividad:", x, y, w);  y += 20;
            cboActividad = Combo(x, y, w);
            foreach (var a in _actividades)
                cboActividad.Items.Add(new ComboItem(a.Id, $"{a.Nombre}  |  {a.Horario}"));
            if (cboActividad.Items.Count > 0) cboActividad.SelectedIndex = 0;
            this.Controls.Add(cboActividad);
            y += 34;

            // Fecha
            Etiqueta("Fecha de la suplencia:", x, y, w);  y += 20;
            dtpFecha = new DateTimePicker
            {
                Format = DateTimePickerFormat.Short,
                Bounds = new Rectangle(x, y, 200, 26),
                Value  = DateTime.Today,
            };
            this.Controls.Add(dtpFecha);
            y += 34;

            // Titular ausente
            Etiqueta("Profesor titular (ausente):", x, y, w);  y += 20;
            cboTitular = Combo(x, y, w);
            foreach (var p in _titulares)
                cboTitular.Items.Add(new ComboItem(p.Id, p.NombreCompleto));
            if (cboTitular.Items.Count > 0) cboTitular.SelectedIndex = 0;
            this.Controls.Add(cboTitular);
            y += 34;

            // Suplente
            Etiqueta("Profesor suplente:", x, y, w);  y += 20;
            cboSuplente = Combo(x, y, w);
            foreach (var p in _suplentes)
                cboSuplente.Items.Add(new ComboItem(p.Id, p.NombreCompleto));
            if (cboSuplente.Items.Count > 0) cboSuplente.SelectedIndex = 0;
            this.Controls.Add(cboSuplente);
            y += 34;

            // Motivo
            Etiqueta("Motivo:", x, y, 200);  y += 20;
            cboMotivo = new ComboBox
            {
                Bounds = new Rectangle(x, y, 220, 26),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 9.5f),
            };
            cboMotivo.Items.AddRange(new[] { "Enfermedad", "Vacaciones", "Personal/Familiar", "Otro" });
            cboMotivo.SelectedIndex = 0;
            this.Controls.Add(cboMotivo);
            y += 34;

            // Observaciones
            Etiqueta("Observaciones (opcional):", x, y, w);  y += 20;
            txtObs = new TextBox { Bounds = new Rectangle(x, y, w, 26) };
            this.Controls.Add(txtObs);
            y += 40;

            // Botones
            var btnOk = UIHelper.CrearBoton("Registrar", UIHelper.ColorExito, BtnOk_Click);
            btnOk.Bounds = new Rectangle(x + 220, y, 120, 36);
            var btnCnl = UIHelper.CrearBoton("Cancelar", Color.Gray, (_, _) => DialogResult = DialogResult.Cancel);
            btnCnl.Bounds = new Rectangle(x + 350, y, 100, 36);
            this.Controls.AddRange(new Control[] { btnOk, btnCnl });
        }

        private void BtnOk_Click(object? sender, EventArgs e)
        {
            if (cboActividad.SelectedItem is not ComboItem act)
            { UIHelper.MostrarError("Seleccione una actividad."); return; }
            if (cboTitular.SelectedItem is not ComboItem tit)
            { UIHelper.MostrarError("Seleccione el profesor titular ausente."); return; }
            if (cboSuplente.SelectedItem is not ComboItem sup)
            { UIHelper.MostrarError("Seleccione el profesor suplente."); return; }
            if (tit.Id == sup.Id)
            { UIHelper.MostrarError("El titular y el suplente no pueden ser el mismo profesor."); return; }

            SuplenciaGenerada = new Suplencia
            {
                ActividadId        = act.Id,
                Fecha              = dtpFecha.Value.Date,
                ProfesorTitularId  = tit.Id,
                ProfesorSuplenteId = sup.Id,
                Motivo             = cboMotivo.SelectedItem?.ToString() ?? "",
                Observaciones      = txtObs.Text.Trim(),
            };
            DialogResult = DialogResult.OK;
        }

        private void Etiqueta(string texto, int x, int y, int w) =>
            this.Controls.Add(new Label
            {
                Text = texto, Bounds = new Rectangle(x, y, w, 20),
                ForeColor = Color.FromArgb(55, 71, 79),
                Font = new Font("Segoe UI", 9f, FontStyle.Bold),
            });

        private static ComboBox Combo(int x, int y, int w) => new ComboBox
        {
            Bounds = new Rectangle(x, y, w, 26),
            DropDownStyle = ComboBoxStyle.DropDownList,
            Font = new Font("Segoe UI", 9.5f),
        };
    }
}
