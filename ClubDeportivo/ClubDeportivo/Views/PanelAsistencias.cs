using ClubDeportivo.Controllers;
using ClubDeportivo.Helpers;

namespace ClubDeportivo.Views
{
    public class PanelAsistencias : UserControl
    {
        private readonly ProfesorController _ctrl = new();
        private DataGridView dgv = null!;
        private ComboBox cboProfesores = null!;
        private NumericUpDown nudMes = null!, nudAnio = null!;
        private Label lblResumen = null!;

        public PanelAsistencias()
        {
            this.Tag = "Asistencia de Profesores";
            Construir();
            CargarProfesores();
        }

        private void Construir()
        {
            var lbl = UIHelper.CrearEtiquetaTitulo("Planilla de Asistencia — Profesores");
            lbl.Location = new Point(0, 10);

            // Barra de filtros
            var pnlFiltros = new Panel
            {
                Bounds = new Rectangle(0, 60, this.Width, 52),
                Anchor = AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Top,
                BackColor = Color.White,
                Padding = new Padding(10, 8, 10, 8),
            };
            pnlFiltros.Paint += (_, e) => ControlPaint.DrawBorder(e.Graphics, pnlFiltros.ClientRectangle,
                Color.FromArgb(220, 220, 230), ButtonBorderStyle.Solid);

            pnlFiltros.Controls.Add(new Label { Text = "Profesor:", Bounds = new Rectangle(10, 14, 70, 22) });
            cboProfesores = new ComboBox { Bounds = new Rectangle(84, 10, 250, 26), DropDownStyle = ComboBoxStyle.DropDownList };

            pnlFiltros.Controls.Add(new Label { Text = "Mes:", Bounds = new Rectangle(346, 14, 40, 22) });
            nudMes = new NumericUpDown { Bounds = new Rectangle(390, 10, 55, 26), Minimum = 1, Maximum = 12, Value = DateTime.Today.Month };

            pnlFiltros.Controls.Add(new Label { Text = "Año:", Bounds = new Rectangle(456, 14, 40, 22) });
            nudAnio = new NumericUpDown { Bounds = new Rectangle(500, 10, 80, 26), Minimum = 2020, Maximum = 2100, Value = DateTime.Today.Year };

            var btnVer = UIHelper.CrearBoton(" Ver Planilla", UIHelper.ColorSecundario, (_, _) => CargarPlanilla());
            btnVer.Bounds = new Rectangle(592, 8, 130, 32);

            var btnFirmar = UIHelper.CrearBoton("Registrar Entrada", UIHelper.ColorExito, (_, _) => RegistrarFirma());
            btnFirmar.Bounds = new Rectangle(732, 8, 160, 32);

            pnlFiltros.Controls.AddRange(new Control[] { cboProfesores, nudMes, nudAnio, btnVer, btnFirmar });

            // Grilla
            dgv = UIHelper.CrearGrilla();
            dgv.Bounds = new Rectangle(0, 130, this.Width - 10, this.Height - 180);
            dgv.Anchor = AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Top | AnchorStyles.Bottom;

            // Pie resumen
            lblResumen = new Label
            {
                Bounds = new Rectangle(0, this.Height - 45, this.Width, 36),
                Anchor = AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom,
                BackColor = UIHelper.ColorPrimario,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10f, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter,
                Text = "Seleccione un profesor y período para ver la planilla.",
            };

            this.Controls.AddRange(new Control[] { lbl, pnlFiltros, dgv, lblResumen });
        }

        private void CargarProfesores()
        {
            var profs = _ctrl.ObtenerTodos();
            cboProfesores.Items.Clear();
            foreach (var p in profs) cboProfesores.Items.Add(new ComboItem(p.Id, p.NombreCompleto));
            if (cboProfesores.Items.Count > 0) cboProfesores.SelectedIndex = 0;
        }

        private void CargarPlanilla()
        {
            if (cboProfesores.SelectedItem is not ComboItem item) return;
            var prof = _ctrl.ObtenerPorId(item.Id);
            if (prof == null) return;

            int mes = (int)nudMes.Value, anio = (int)nudAnio.Value;
            var asistencias = _ctrl.ObtenerAsistencias(item.Id, mes, anio);

            dgv.DataSource = asistencias.Select(a => new
            {
                Fecha = a.Fecha.ToString("dd/MM/yyyy"),
                DiaSemana = a.Fecha.ToString("dddd", new System.Globalization.CultureInfo("es-AR")).ToUpperInvariant(),
                HoraIngreso = a.HoraIngreso.ToString(@"hh\:mm"),
                Observaciones = a.Observaciones,
            }).ToList();

            int totalDias = asistencias.Count;
            int diasHabiles = ContarDiasHabilesDelMes(mes, anio);
            double porcentaje = diasHabiles > 0 ? (double)totalDias / diasHabiles * 100 : 0;

            lblResumen.Text = $"Prof. {prof.NombreCompleto}  |  Asistencias: {totalDias} / {diasHabiles} días hábiles " +
                              $"({porcentaje:N1}%)  |  Sueldo: ${prof.SueldoMensual:N2}  " +
                              $"|  Cobro: último día hábil del mes";
        }

        private void RegistrarFirma()
        {
            if (cboProfesores.SelectedItem is not ComboItem item)
            { UIHelper.MostrarError("Seleccione un profesor."); return; }

            using var frm = new FormRegistrarFirma(item.Id, item.Texto, _ctrl);
            if (frm.ShowDialog() == DialogResult.OK) CargarPlanilla();
        }

        private static int ContarDiasHabilesDelMes(int mes, int anio)
        {
            int dias = DateTime.DaysInMonth(anio, mes);
            int habiles = 0;
            for (int d = 1; d <= dias; d++)
            {
                var fecha = new DateTime(anio, mes, d);
                if (fecha.DayOfWeek != DayOfWeek.Saturday && fecha.DayOfWeek != DayOfWeek.Sunday)
                    habiles++;
            }
            return habiles;
        }
    }

    // ── Form para registrar firma de asistencia ───────────────────────────────
    public class FormRegistrarFirma : Form
    {
        private readonly int _profesorId;
        private readonly ProfesorController _ctrl;
        private TextBox txtObservaciones = null!;

        public FormRegistrarFirma(int profesorId, string nombreProfesor, ProfesorController ctrl)
        {
            _profesorId = profesorId;
            _ctrl = ctrl;

            this.Text = "Registrar Asistencia";
            this.Size = new Size(460, 300);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Font = new Font("Segoe UI", 10f);
            this.BackColor = UIHelper.ColorFondoPanel;

            var info = new Label
            {
                Text = $"👨‍🏫 Profesor: {nombreProfesor}\n📅 Fecha: {DateTime.Today:dddd dd/MM/yyyy}\n🕐 Hora: {DateTime.Now:HH:mm}",
                Bounds = new Rectangle(16, 16, 380, 72),
                Font = new Font("Segoe UI", 10f),
                ForeColor = UIHelper.ColorPrimario,
            };

            this.Controls.Add(new Label { Text = "Observaciones (opcional):", Bounds = new Rectangle(16, 96, 380, 22), ForeColor = Color.Gray });
            txtObservaciones = new TextBox
            {
                Bounds = new Rectangle(16, 120, 380, 60),
                Multiline = true,
                Font = new Font("Segoe UI", 9.5f),
            };

            var btnOk = UIHelper.CrearBoton("✍ Confirmar Asistencia", UIHelper.ColorExito, (_, _) =>
            {
                var (ok, msg) = _ctrl.RegistrarAsistencia(_profesorId, txtObservaciones.Text.Trim());
                if (ok) { UIHelper.MostrarExito(msg); DialogResult = DialogResult.OK; }
                else UIHelper.MostrarError(msg);
            });
            btnOk.Bounds = new Rectangle(16, 192, 200, 36);
            var btnCnl = UIHelper.CrearBoton("Cancelar", Color.Gray, (_, _) => DialogResult = DialogResult.Cancel);
            btnCnl.Bounds = new Rectangle(226, 192, 100, 36);

            this.Controls.AddRange(new Control[] { info, txtObservaciones, btnOk, btnCnl });
        }
    }
}
