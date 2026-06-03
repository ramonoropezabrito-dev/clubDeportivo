using ClubDeportivo.Controllers;
using ClubDeportivo.Helpers;
using ClubDeportivo.Models;

namespace ClubDeportivo.Views
{
    public class FormSocio : Form
    {
        private readonly SocioController _ctrl = new();
        private readonly Socio? _socio;

        private TextBox txtNombre = null!, txtApellido = null!, txtDNI = null!,
            txtTelefono = null!, txtEmail = null!, txtDomicilio = null!;
        private DateTimePicker dtpNacimiento = null!, dtpVencimiento = null!;
        private NumericUpDown nudCuota = null!;
        private ComboBox cboEstado = null!;
        private CheckBox chkAptoMedico = null!;

        public FormSocio(Socio? socio)
        {
            _socio = socio;
            InicializarComponentes();
            if (socio != null) CargarDatos(socio);
        }

        private void InicializarComponentes()
        {
            this.Text = _socio == null ? "Nuevo Socio" : $"Editar Socio — {_socio.NombreCompleto}";
            this.ClientSize = new Size(560, 500);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Font = new Font("Segoe UI", 9.5f);
            this.BackColor = UIHelper.ColorFondoPanel;

            int x = 20, y = 20, w = 220, gap = 38;

            // Columna izquierda
            AgregarCampo("Nombre *", ref txtNombre, x, ref y, w);
            AgregarCampo("Apellido *", ref txtApellido, x, ref y, w);
            AgregarCampo("DNI *", ref txtDNI, x, ref y, w);
            AgregarCampo("Teléfono", ref txtTelefono, x, ref y, w);

            // Columna derecha
            int x2 = 265; int y2 = 20;
            AgregarCampo("Email", ref txtEmail, x2, ref y2, w);
            AgregarCampo("Domicilio", ref txtDomicilio, x2, ref y2, w);

            // Fecha Nacimiento
            this.Controls.Add(new Label { Text = "Fecha Nacimiento", Bounds = new Rectangle(x2, y2, w, 20), ForeColor = Color.Gray });
            y2 += 20;
            dtpNacimiento = new DateTimePicker { Format = DateTimePickerFormat.Short, Bounds = new Rectangle(x2, y2, w, 26) };
            this.Controls.Add(dtpNacimiento);
            y2 += gap;

            // Cuota
            this.Controls.Add(new Label { Text = "Cuota Mensual ($) *", Bounds = new Rectangle(x2, y2, w, 20), ForeColor = Color.Gray });
            y2 += 20;
            nudCuota = new NumericUpDown { Bounds = new Rectangle(x2, y2, w, 26), Minimum = 0, Maximum = 999999, DecimalPlaces = 2, Value = 5000 };
            this.Controls.Add(nudCuota);
            y2 += gap;

            // Vencimiento
            this.Controls.Add(new Label { Text = "Vencimiento Cuota", Bounds = new Rectangle(x2, y2, w, 20), ForeColor = Color.Gray });
            y2 += 20;
            dtpVencimiento = new DateTimePicker { Format = DateTimePickerFormat.Short, Bounds = new Rectangle(x2, y2, w, 26), Value = DateTime.Today.AddMonths(1).AddDays(-1) };
            this.Controls.Add(dtpVencimiento);
            y2 += gap;

            // Estado
            this.Controls.Add(new Label { Text = "Estado", Bounds = new Rectangle(x2, y2, w, 20), ForeColor = Color.Gray });
            y2 += 20;
            cboEstado = new ComboBox { Bounds = new Rectangle(x2, y2, w, 26), DropDownStyle = ComboBoxStyle.DropDownList };
            cboEstado.Items.AddRange(Enum.GetNames<EstadoSocio>());
            cboEstado.SelectedIndex = 0;
            this.Controls.Add(cboEstado);

            // Apto médico
            chkAptoMedico = new CheckBox
            {
                Text      = "Apto médico vigente",
                Bounds    = new Rectangle(x, y + 10, 240, 26),
                Font      = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                ForeColor = UIHelper.ColorExito,
            };
            this.Controls.Add(chkAptoMedico);

            // Botones
            var btnGuardar = UIHelper.CrearBoton("💾 Guardar", UIHelper.ColorExito, BtnGuardar_Click);
            btnGuardar.Bounds = new Rectangle(300, 420, 140, 38);
            var btnCancelar = UIHelper.CrearBoton("Cancelar", Color.Gray, (_, _) => this.DialogResult = DialogResult.Cancel);
            btnCancelar.Bounds = new Rectangle(450, 420, 90, 38);

            this.Controls.AddRange(new Control[] { btnGuardar, btnCancelar });
        }

        private void AgregarCampo(string etiqueta, ref TextBox txt, int x, ref int y, int w)
        {
            this.Controls.Add(new Label { Text = etiqueta, Bounds = new Rectangle(x, y, w, 20), ForeColor = Color.Gray });
            y += 20;
            txt = new TextBox { Bounds = new Rectangle(x, y, w, 26), Font = new Font("Segoe UI", 10f) };
            this.Controls.Add(txt);
            y += 38;
        }

        private void CargarDatos(Socio s)
        {
            txtNombre.Text = s.Nombre;
            txtApellido.Text = s.Apellido;
            txtDNI.Text = s.DNI;
            txtTelefono.Text = s.Telefono;
            txtEmail.Text = s.Email;
            txtDomicilio.Text = s.Domicilio;
            dtpNacimiento.Value = s.FechaNacimiento == default ? DateTime.Today.AddYears(-18) : s.FechaNacimiento;
            nudCuota.Value = s.CuotaMensual;
            dtpVencimiento.Value    = s.FechaVencimientoCuota;
            cboEstado.SelectedIndex = (int)s.Estado;
            chkAptoMedico.Checked   = s.AptoMedico;
        }

        private void BtnGuardar_Click(object? sender, EventArgs e)
        {
            var error = Validaciones.ValidarSocio(txtNombre.Text, txtApellido.Text, txtDNI.Text, txtEmail.Text);
            if (error != null) { UIHelper.MostrarError(error); return; }

            // Para nuevos socios el apto médico es obligatorio
            if (_socio == null && !chkAptoMedico.Checked)
            {
                UIHelper.MostrarError("El socio debe presentar apto médico vigente para registrarse.");
                return;
            }

            var s = _socio ?? new Socio();
            s.Nombre = txtNombre.Text.Trim();
            s.Apellido = txtApellido.Text.Trim();
            s.DNI = txtDNI.Text.Trim();
            s.Telefono = txtTelefono.Text.Trim();
            s.Email = txtEmail.Text.Trim();
            s.Domicilio = txtDomicilio.Text.Trim();
            s.FechaNacimiento = dtpNacimiento.Value;
            s.CuotaMensual = nudCuota.Value;
            s.FechaVencimientoCuota = dtpVencimiento.Value;
            s.Estado      = (EstadoSocio)cboEstado.SelectedIndex;
            s.AptoMedico  = chkAptoMedico.Checked;

            var (ok, msg) = _socio == null ? _ctrl.Agregar(s) : _ctrl.Actualizar(s);
            if (ok) { UIHelper.MostrarExito(msg); this.DialogResult = DialogResult.OK; }
            else UIHelper.MostrarError(msg);
        }
    }

    // ── Mini form para pago de cuota ──────────────────────────────────────────
    public class FormPagoCuota : Form
    {
        public decimal MontoPagado { get; private set; }
        private NumericUpDown nudMonto = null!;

        public FormPagoCuota(Socio socio)
        {
            this.Text = $"Pagar Cuota — {socio.NombreCompleto}";
            this.Size = new Size(360, 200);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Font = new Font("Segoe UI", 10f);

            var lbl = new Label
            {
                Text = $"Monto de la cuota para {socio.NombreCompleto}:\n(Vencimiento actual: {socio.FechaVencimientoCuota:dd/MM/yyyy})",
                Bounds = new Rectangle(16, 16, 320, 50),
                ForeColor = Color.FromArgb(50, 50, 80),
            };
            nudMonto = new NumericUpDown
            {
                Bounds = new Rectangle(16, 76, 200, 30),
                Minimum = 0, Maximum = 999999, DecimalPlaces = 2,
                Value = socio.CuotaMensual, Font = new Font("Segoe UI", 12f),
            };
            var btnOk = UIHelper.CrearBoton("✔ Confirmar Pago", UIHelper.ColorExito, (_, _) =>
            {
                MontoPagado = nudMonto.Value;
                this.DialogResult = DialogResult.OK;
            });
            btnOk.Bounds = new Rectangle(16, 120, 160, 36);
            var btnCancelar = UIHelper.CrearBoton("Cancelar", Color.Gray, (_, _) => this.DialogResult = DialogResult.Cancel);
            btnCancelar.Bounds = new Rectangle(186, 120, 100, 36);

            this.Controls.AddRange(new Control[] { lbl, nudMonto, btnOk, btnCancelar });
        }
    }

    // ── Form lista morosos ───────────────────────────────────────────────────
    public class FormListaMorosos : Form
    {
        public FormListaMorosos(List<Socio> morosos)
        {
            this.Text = $"Socios Morosos — {DateTime.Today:dd/MM/yyyy}";
            this.Size = new Size(760, 480);
            this.StartPosition = FormStartPosition.CenterParent;
            this.Font = new Font("Segoe UI", 9.5f);

            var dgv = UIHelper.CrearGrilla();
            dgv.Dock = DockStyle.Fill;
            dgv.DataSource = morosos.Select(s => new
            {
                Carnet = s.NumeroCarnet,
                Apellido = s.Apellido,
                Nombre = s.Nombre,
                DNI = s.DNI,
                Telefono = s.Telefono,
                VencioEl = s.FechaVencimientoCuota.ToString("dd/MM/yyyy"),
                DiasVencido = Math.Abs(s.DiasHastaVencimiento),
            }).ToList();

            var lbl = new Label
            {
                Text = $"⚠ {morosos.Count} socio(s) con cuota vencida al día de hoy",
                Dock = DockStyle.Top,
                Height = 36,
                BackColor = UIHelper.ColorPeligro,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10f, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter,
            };

            this.Controls.AddRange(new Control[] { dgv, lbl });
        }
    }
}
