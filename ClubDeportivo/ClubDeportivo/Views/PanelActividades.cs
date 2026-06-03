using ClubDeportivo.Controllers;
using ClubDeportivo.Helpers;
using ClubDeportivo.Models;

namespace ClubDeportivo.Views
{
    public class PanelActividades : UserControl
    {
        private readonly ActividadController _ctrl = new();
        private DataGridView dgv = null!;

        public PanelActividades()
        {
            this.Tag = "Actividades";
            Construir();
            Cargar();
        }

        private void Construir()
        {
            var lbl = UIHelper.CrearEtiquetaTitulo("Actividades del Club");
            lbl.Location = new Point(0, 10);

            var btnNueva = UIHelper.CrearBoton("+ Nueva Actividad", UIHelper.ColorExito, (_, _) => AbrirForm(null));
            btnNueva.Bounds = new Rectangle(0, 60, 150, 32);
            var btnEditar = UIHelper.CrearBoton(" Editar", UIHelper.ColorSecundario, (_, _) => Editar());
            btnEditar.Bounds = new Rectangle(160, 60, 90, 32);
            var btnEliminar = UIHelper.CrearBoton(" Eliminar", UIHelper.ColorPeligro, (_, _) => Eliminar());
            btnEliminar.Bounds = new Rectangle(260, 60, 100, 32);

            dgv = UIHelper.CrearGrilla();
            dgv.Bounds = new Rectangle(0, 110, this.Width - 10, this.Height - 120);
            dgv.Anchor = AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Top | AnchorStyles.Bottom;
            dgv.CellDoubleClick += (_, _) => Editar();

            this.Controls.AddRange(new Control[] { lbl, btnNueva, btnEditar, btnEliminar, dgv });
        }

        private void Cargar()
        {
            dgv.DataSource = _ctrl.ObtenerTodas().Select(a => new
            {
                Id = a.Id,
                Nombre = a.Nombre,
                Tipo = a.Tipo.ToString(),
                Profesor = a.ProfesorNombre,
                Horario = a.Horario,
                Cupo = a.CupoMaximo == 0 ? "Sin límite" : a.CupoMaximo.ToString(),
                NoSocios = a.AceptaNoSocios ? "v" : "x",
                Tarifa = a.TarifaNoSocio.HasValue ? $"${a.TarifaNoSocio:N2}" : "—",
                Estado = a.Activa ? "Activa" : " Inactiva",
            }).ToList();
            if (dgv.Columns.Contains("Id")) dgv.Columns["Id"]!.Visible = false;
        }

        private int? IdSeleccionado() => dgv.SelectedRows.Count == 0 ? null : (int)dgv.SelectedRows[0].Cells["Id"].Value;

        private void AbrirForm(Actividad? a)
        {
            using var frm = new FormActividad(a);
            if (frm.ShowDialog() == DialogResult.OK) Cargar();
        }

        private void Editar()
        {
            var id = IdSeleccionado();
            if (id == null) return;
            AbrirForm(_ctrl.ObtenerPorId(id.Value));
        }

        private void Eliminar()
        {
            var id = IdSeleccionado();
            if (id == null) return;
            if (!UIHelper.Confirmar("¿Eliminar la actividad seleccionada?")) return;
            _ctrl.Eliminar(id.Value);
            Cargar();
        }
    }

    // ── Form Actividad ────────────────────────────────────────────────────────
    public class FormActividad : Form
    {
        private readonly ActividadController _ctrl = new();
        private readonly ProfesorController _profCtrl = new();
        private readonly Actividad? _act;

        private TextBox txtNombre = null!, txtDescripcion = null!, txtHorario = null!;
        private ComboBox cboTipo = null!, cboProfesor = null!;
        private NumericUpDown nudCupo = null!, nudTarifa = null!;
        private CheckBox chkNoSocios = null!, chkActiva = null!;

        public FormActividad(Actividad? act)
        {
            _act = act;
            InicializarComponentes();
            if (act != null) CargarDatos(act);
        }

        private void InicializarComponentes()
        {
            this.Text = _act == null ? "Nueva Actividad" : "Editar Actividad";
            this.Size = new Size(500, 500);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Font = new Font("Segoe UI", 9.5f);
            this.BackColor = UIHelper.ColorFondoPanel;

            int x = 20, y = 20, w = 420;

            this.Controls.Add(new Label { Text = "Nombre *", Bounds = new Rectangle(x, y, w, 20), ForeColor = Color.Gray });
            y += 20; txtNombre = new TextBox { Bounds = new Rectangle(x, y, w, 26) }; this.Controls.Add(txtNombre); y += 36;

            this.Controls.Add(new Label { Text = "Descripción", Bounds = new Rectangle(x, y, w, 20), ForeColor = Color.Gray });
            y += 20; txtDescripcion = new TextBox { Bounds = new Rectangle(x, y, w, 56), Multiline = true }; this.Controls.Add(txtDescripcion); y += 64;

            this.Controls.Add(new Label { Text = "Tipo *", Bounds = new Rectangle(x, y, 190, 20), ForeColor = Color.Gray });
            this.Controls.Add(new Label { Text = "Profesor a cargo", Bounds = new Rectangle(230, y, 210, 20), ForeColor = Color.Gray });
            y += 20;
            cboTipo = new ComboBox { Bounds = new Rectangle(x, y, 190, 26), DropDownStyle = ComboBoxStyle.DropDownList };
            cboTipo.Items.AddRange(Enum.GetNames<TipoActividad>());
            cboTipo.SelectedIndex = 0;
            cboProfesor = new ComboBox { Bounds = new Rectangle(230, y, 210, 26), DropDownStyle = ComboBoxStyle.DropDownList };
            cboProfesor.Items.Add(new ComboItem(0, "(Sin profesor)"));
            foreach (var p in _profCtrl.ObtenerTodos()) cboProfesor.Items.Add(new ComboItem(p.Id, p.NombreCompleto));
            cboProfesor.SelectedIndex = 0;
            this.Controls.AddRange(new Control[] { cboTipo, cboProfesor }); y += 38;

            this.Controls.Add(new Label { Text = "Horario (ej: Lunes y Miércoles 18:00-19:00)", Bounds = new Rectangle(x, y, w, 20), ForeColor = Color.Gray });
            y += 20; txtHorario = new TextBox { Bounds = new Rectangle(x, y, w, 26) }; this.Controls.Add(txtHorario); y += 36;

            this.Controls.Add(new Label { Text = "Cupo máximo (0 = sin límite)", Bounds = new Rectangle(x, y, 200, 20), ForeColor = Color.Gray });
            y += 20; nudCupo = new NumericUpDown { Bounds = new Rectangle(x, y, 100, 26), Minimum = 0, Maximum = 9999 }; this.Controls.Add(nudCupo); y += 38;

            chkNoSocios = new CheckBox { Text = "Acepta no socios", Bounds = new Rectangle(x, y, 180, 26) };
            chkNoSocios.CheckedChanged += (_, _) => nudTarifa.Enabled = chkNoSocios.Checked;
            this.Controls.Add(new Label
            {
                Text = "Tarifa no socio ($)",
                Bounds = new Rectangle(250, y - 18, 180, 20),
                ForeColor = Color.Gray
            });

            nudTarifa = new NumericUpDown
            {
                Bounds = new Rectangle(250, y + 4, 120, 26),
                Minimum = 0,
                Maximum = 999999,
                DecimalPlaces = 2,
                Enabled = false
            };
            this.Controls.AddRange(new Control[] { chkNoSocios, nudTarifa }); y += 38;

            chkActiva = new CheckBox { Text = "Actividad activa", Bounds = new Rectangle(x, y, 180, 26), Checked = true };
            this.Controls.Add(chkActiva);

            var btnOk = UIHelper.CrearBoton("💾 Guardar", UIHelper.ColorExito, Guardar);
            btnOk.Bounds = new Rectangle(230, 390, 120, 36);
            var btnCnl = UIHelper.CrearBoton("Cancelar", Color.Gray, (_, _) => DialogResult = DialogResult.Cancel);
            btnCnl.Bounds = new Rectangle(360, 390, 110, 36);
            this.Controls.AddRange(new Control[] { btnOk, btnCnl });
        }

        private void CargarDatos(Actividad a)
        {
            txtNombre.Text = a.Nombre; txtDescripcion.Text = a.Descripcion; txtHorario.Text = a.Horario;
            cboTipo.SelectedIndex = (int)a.Tipo;
            nudCupo.Value = a.CupoMaximo; chkNoSocios.Checked = a.AceptaNoSocios;
            if (a.TarifaNoSocio.HasValue) nudTarifa.Value = a.TarifaNoSocio.Value;
            chkActiva.Checked = a.Activa;
            if (a.ProfesorId.HasValue)
                for (int i = 0; i < cboProfesor.Items.Count; i++)
                    if (cboProfesor.Items[i] is ComboItem ci && ci.Id == a.ProfesorId.Value) { cboProfesor.SelectedIndex = i; break; }
        }

        private void Guardar(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNombre.Text)) { UIHelper.MostrarError("El nombre es obligatorio."); return; }
            var a = _act ?? new Actividad();
            a.Nombre = txtNombre.Text.Trim(); a.Descripcion = txtDescripcion.Text.Trim();
            a.Tipo = (TipoActividad)cboTipo.SelectedIndex; a.Horario = txtHorario.Text.Trim();
            a.CupoMaximo = (int)nudCupo.Value; a.AceptaNoSocios = chkNoSocios.Checked;
            a.TarifaNoSocio = chkNoSocios.Checked ? nudTarifa.Value : null;
            a.Activa = chkActiva.Checked;
            if (cboProfesor.SelectedItem is ComboItem ci && ci.Id > 0) a.ProfesorId = ci.Id;

            var (ok, msg) = _act == null ? _ctrl.Agregar(a) : _ctrl.Actualizar(a);
            if (ok) { UIHelper.MostrarExito(msg); DialogResult = DialogResult.OK; }
            else UIHelper.MostrarError(msg);
        }
    }
}
