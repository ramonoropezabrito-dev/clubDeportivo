using ClubDeportivo.Controllers;
using ClubDeportivo.Helpers;
using ClubDeportivo.Models;

namespace ClubDeportivo.Views
{
    public class PanelNutricion : UserControl
    {
        private readonly NutricionController _ctrl     = new();
        private readonly SocioController     _ctrlSoc  = new();

        private DateTime     _semanaBase;
        private Label        lblSemana    = null!;
        private DataGridView dgvTurnos    = null!;
        private Button       btnAsignar   = null!, btnFicha = null!,
                             btnRealizado = null!, btnCancelar = null!;

        private List<TurnoNutricion> _turnos = new();

        public PanelNutricion()
        {
            this.Tag = "Nutrición";
            _semanaBase = InicioSemana(DateTime.Today);
            Construir();
            CargarTurnos();
        }

        // ── Construcción UI ───────────────────────────────────────────────────
        private void Construir()
        {
            var lbl = UIHelper.CrearEtiquetaTitulo("Servicio de Nutrición");
            lbl.Location = new Point(0, 10);

            // ── Barra de navegación de semana ─────────────────────────────────
            var btnPrev = UIHelper.CrearBoton("← Anterior", UIHelper.ColorSecundario, (_, _) => NavSemana(-7));
            btnPrev.Bounds = new Rectangle(0, 54, 110, 28);

            lblSemana = new Label
            {
                Bounds    = new Rectangle(118, 58, 360, 22),
                Font      = new Font("Segoe UI", 10f, FontStyle.Bold),
                ForeColor = UIHelper.ColorPrimario,
            };

            var btnNext = UIHelper.CrearBoton("Siguiente →", UIHelper.ColorSecundario, (_, _) => NavSemana(7));
            btnNext.Bounds = new Rectangle(486, 54, 110, 28);

            var btnHoy = UIHelper.CrearBoton("Semana actual", Color.Gray, (_, _) => {
                _semanaBase = InicioSemana(DateTime.Today);
                CargarTurnos();
            });
            btnHoy.Bounds = new Rectangle(606, 54, 120, 28);

            var btnGenerar = UIHelper.CrearBoton("+ Generar Turnos", UIHelper.ColorExito, (_, _) => GenerarTurnos());
            btnGenerar.Bounds = new Rectangle(736, 54, 150, 28);

            // ── Grilla de turnos ──────────────────────────────────────────────
            dgvTurnos = UIHelper.CrearGrilla();
            dgvTurnos.Bounds = new Rectangle(0, 94, this.Width - 10, this.Height - 190);
            dgvTurnos.Anchor = AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Top | AnchorStyles.Bottom;
            dgvTurnos.SelectionChanged += (_, _) => ActualizarBotones();
            dgvTurnos.CellFormatting   += DgvTurnos_CellFormatting;

            // ── Botones de acción ─────────────────────────────────────────────
            btnAsignar   = UIHelper.CrearBoton("Asignar Socio",     UIHelper.ColorPrimario, (_, _) => AsignarSocio());
            btnFicha     = UIHelper.CrearBoton("Ver / Nueva Ficha", Color.FromArgb(0, 105, 92), (_, _) => VerFicha());
            btnRealizado = UIHelper.CrearBoton("Marcar Realizado",  UIHelper.ColorExito, (_, _) => MarcarRealizado());
            btnCancelar  = UIHelper.CrearBoton("Cancelar Turno",    UIHelper.ColorPeligro, (_, _) => CancelarTurno());

            this.Resize += (_, _) => PosicionarBotones();
            PosicionarBotones();

            this.Controls.AddRange(new Control[]
            {
                lbl, btnPrev, lblSemana, btnNext, btnHoy, btnGenerar,
                dgvTurnos, btnAsignar, btnFicha, btnRealizado, btnCancelar,
            });
        }

        private void PosicionarBotones()
        {
            int y = this.Height - 60;

            btnAsignar.Bounds = new Rectangle(10, y, 150, 36);
            btnFicha.Bounds = new Rectangle(170, y, 180, 36);
            btnRealizado.Bounds = new Rectangle(360, y, 160, 36);
            btnCancelar.Bounds = new Rectangle(530, y, 150, 36);
        }

        // ── Carga de datos ────────────────────────────────────────────────────
        private void CargarTurnos()
        {
            ActualizarLabelSemana();
            _turnos = _ctrl.ObtenerTurnosSemana(_semanaBase);

            dgvTurnos.DataSource = _turnos.Select(t => new
            {
                Id           = t.Id,
                Fecha        = t.Fecha.ToString("dd/MM/yyyy (ddd)"),
                Hora         = t.Hora.ToString(@"hh\:mm"),
                Socio        = t.NombreCompleto,
                DNI          = t.SocioDNI,
                Estado       = t.Estado.ToString(),
                Observaciones = t.Observaciones,
            }).ToList();

            if (dgvTurnos.Columns.Contains("Id")) dgvTurnos.Columns["Id"]!.Visible = false;
            ActualizarBotones();
        }

        private void ActualizarLabelSemana()
        {
            var fin = _semanaBase.AddDays(6);
            lblSemana.Text = $"Semana: {_semanaBase:dd/MM/yyyy} — {fin:dd/MM/yyyy}";
        }

        private void ActualizarBotones()
        {
            var t = TurnoSeleccionado();
            bool hay = t != null;
            btnAsignar.Enabled   = hay && t!.Estado == EstadoTurno.Disponible;
            btnFicha.Enabled     = hay && t!.SocioId.HasValue;
            btnRealizado.Enabled = hay && t!.Estado == EstadoTurno.Pendiente;
            btnCancelar.Enabled  = hay && t!.Estado != EstadoTurno.Cancelado;
        }

        // ── Color por estado ──────────────────────────────────────────────────
        private void DgvTurnos_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= dgvTurnos.Rows.Count) return;
            var estadoCell = dgvTurnos.Rows[e.RowIndex].Cells["Estado"];
            var estado = estadoCell.Value?.ToString();
            var color = estado switch
            {
                "Disponible" => Color.FromArgb(232, 255, 237),
                "Pendiente"  => Color.FromArgb(227, 242, 253),
                "Realizado"  => Color.FromArgb(245, 245, 245),
                "Cancelado"  => Color.FromArgb(255, 235, 238),
                _            => Color.White,
            };
            dgvTurnos.Rows[e.RowIndex].DefaultCellStyle.BackColor = color;
        }

        // ── Helpers ───────────────────────────────────────────────────────────
        private void NavSemana(int dias)
        {
            _semanaBase = _semanaBase.AddDays(dias);
            CargarTurnos();
        }

        private TurnoNutricion? TurnoSeleccionado()
        {
            if (dgvTurnos.SelectedRows.Count == 0) return null;
            int id = (int)dgvTurnos.SelectedRows[0].Cells["Id"].Value;
            return _turnos.FirstOrDefault(t => t.Id == id);
        }

        // ── Acciones ──────────────────────────────────────────────────────────
        private void GenerarTurnos()
        {
            using var frm = new FormGenerarTurnos();
            if (frm.ShowDialog() != DialogResult.OK) return;

            var (ok, msg) = _ctrl.GenerarTurnos(
                frm.FechaSeleccionada,
                frm.HoraInicio,
                frm.HoraFin,
                frm.DuracionMinutos);

            if (ok)
            {
                _semanaBase = InicioSemana(frm.FechaSeleccionada);
                UIHelper.MostrarExito(msg);
                CargarTurnos();
            }
            else UIHelper.MostrarError(msg);
        }

        private void AsignarSocio()
        {
            var turno = TurnoSeleccionado();
            if (turno == null) return;

            using var frm = new FormAsignarSocioTurno(turno, _ctrlSoc);
            if (frm.ShowDialog() != DialogResult.OK) return;

            var (ok, msg) = _ctrl.AsignarSocio(turno, frm.SocioSeleccionado!.Id);
            if (ok) { UIHelper.MostrarExito(msg); CargarTurnos(); }
            else UIHelper.MostrarError(msg);
        }

        private void VerFicha()
        {
            var turno = TurnoSeleccionado();
            if (turno?.SocioId == null) return;

            var socio = _ctrlSoc.ObtenerPorId(turno.SocioId.Value);
            if (socio == null) return;

            var fichas = _ctrl.ObtenerFichasPorSocio(socio.Id);
            using var frm = new FormFichaNutricion(socio, turno, fichas, _ctrl);
            frm.ShowDialog();
            CargarTurnos();
        }

        private void MarcarRealizado()
        {
            var turno = TurnoSeleccionado();
            if (turno == null) return;
            if (!UIHelper.Confirmar($"¿Marcar como realizado el turno de las {turno.Hora:hh\\:mm}?")) return;
            var (ok, msg) = _ctrl.MarcarRealizado(turno);
            if (ok) { UIHelper.MostrarExito(msg); CargarTurnos(); }
            else UIHelper.MostrarError(msg);
        }

        private void CancelarTurno()
        {
            var turno = TurnoSeleccionado();
            if (turno == null) return;
            if (!UIHelper.Confirmar("¿Cancelar este turno? El socio quedará desasignado.")) return;
            var (ok, msg) = _ctrl.CancelarTurno(turno);
            if (ok) { UIHelper.MostrarExito(msg); CargarTurnos(); }
            else UIHelper.MostrarError(msg);
        }

        private static DateTime InicioSemana(DateTime fecha)
        {
            int diff = (int)fecha.DayOfWeek - (int)DayOfWeek.Monday;
            if (diff < 0) diff += 7;
            return fecha.AddDays(-diff).Date;
        }
    }

    // ── Formulario: generar turnos de la semana ───────────────────────────────
    internal class FormGenerarTurnos : Form
    {
        public DateTime FechaSeleccionada { get; private set; }
        public TimeSpan HoraInicio        { get; private set; }
        public TimeSpan HoraFin           { get; private set; }
        public int      DuracionMinutos   { get; private set; }

        private DateTimePicker dtpFecha   = null!;
        private ComboBox       cboInicio  = null!, cboFin = null!, cboDuracion = null!;
        private Label          lblPreview = null!;

        public FormGenerarTurnos()
        {
            this.Text            = "Generar Turnos de Nutrición";
            this.ClientSize = new Size(460, 420);
            this.AutoScroll      = false;
            this.StartPosition   = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox     = false;
            this.Font            = new Font("Segoe UI", 9.5f);
            this.BackColor       = UIHelper.ColorFondoPanel;
            Construir();
        }

        private void Construir()
        {
            var pnlHdr = new Panel
            {
                Bounds = new Rectangle(0, 0, this.ClientSize.Width, 48),
                BackColor = Color.FromArgb(0, 105, 92)
            };
            pnlHdr.Controls.Add(new Label
            {
                Text = "  Generar agenda semanal de nutrición",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10.5f, FontStyle.Bold),
                Bounds = new Rectangle(10, 12, 400, 24),
            });
            this.Controls.Add(pnlHdr);

            int x = 20, y = 62;

            Etiqueta("Día de atención:", x, y);  y += 22;
            dtpFecha = new DateTimePicker
            {
                Bounds = new Rectangle(x, y, 200, 26),
                Format = DateTimePickerFormat.Short,
                Value  = DateTime.Today,
            };
            this.Controls.Add(dtpFecha);
            y += 38;

            var slots = GenerarSlots();

            Etiqueta("Hora de inicio:", x, y);  y += 22;
            cboInicio = Combo(x, y, 140, slots);
            cboInicio.SelectedIndex = slots.IndexOf("09:00");
            cboInicio.SelectedIndexChanged += (_, _) => ActualizarPreview();
            this.Controls.Add(cboInicio);
            y += 38;

            Etiqueta("Hora de fin:", x, y);  y += 22;
            cboFin = Combo(x, y, 140, slots);
            cboFin.SelectedIndex = slots.IndexOf("13:00");
            cboFin.SelectedIndexChanged += (_, _) => ActualizarPreview();
            this.Controls.Add(cboFin);
            y += 38;

            Etiqueta("Duración por turno:", x, y);  y += 22;
            cboDuracion = new ComboBox
            {
                Bounds = new Rectangle(x, y, 140, 26),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 9.5f),
            };
            cboDuracion.Items.AddRange(new object[] { "20 minutos", "30 minutos", "45 minutos", "60 minutos" });
            cboDuracion.SelectedIndex = 1;
            cboDuracion.SelectedIndexChanged += (_, _) => ActualizarPreview();
            this.Controls.Add(cboDuracion);
            y += 38;

            lblPreview = new Label
            {
                Bounds    = new Rectangle(x, y, 380, 22),
                Font      = new Font("Segoe UI", 9f, FontStyle.Bold),
                ForeColor = UIHelper.ColorExito,
            };
            this.Controls.Add(lblPreview);
            ActualizarPreview();
            y += 20;

            var btnOk = UIHelper.CrearBoton("Generar Turnos", UIHelper.ColorExito, BtnOk_Click);
            btnOk.Bounds = new Rectangle(90, y + 20, 170, 36);
            var btnCnl = UIHelper.CrearBoton("Cancelar", Color.Gray, (_, _) => DialogResult = DialogResult.Cancel);
            btnCnl.Bounds = new Rectangle(270, y + 20, 110, 36);
            this.Controls.AddRange(new Control[] { btnOk, btnCnl });   
        }

        private void ActualizarPreview()
        {
            if (cboInicio.SelectedItem == null || cboFin.SelectedItem == null) return;
            var ini  = TimeSpan.Parse(cboInicio.SelectedItem.ToString()!);
            var fin  = TimeSpan.Parse(cboFin.SelectedItem.ToString()!);
            int dur  = ParseDuracion();
            if (dur <= 0 || ini >= fin) { lblPreview.Text = ""; return; }
            int cant = (int)((fin - ini).TotalMinutes / dur);
            lblPreview.Text = $"→ Se generarán {cant} turno(s) de {dur} min.";
        }

        private void BtnOk_Click(object? sender, EventArgs e)
        {
            if (cboInicio.SelectedItem == null || cboFin.SelectedItem == null)
            { UIHelper.MostrarError("Seleccione hora de inicio y fin."); return; }

            FechaSeleccionada = dtpFecha.Value.Date;
            HoraInicio        = TimeSpan.Parse(cboInicio.SelectedItem.ToString()!);
            HoraFin           = TimeSpan.Parse(cboFin.SelectedItem.ToString()!);
            DuracionMinutos   = ParseDuracion();

            if (HoraInicio >= HoraFin)
            { UIHelper.MostrarError("La hora de inicio debe ser anterior a la de fin."); return; }

            DialogResult = DialogResult.OK;
        }

        private int ParseDuracion() =>
            cboDuracion.SelectedIndex switch { 0 => 20, 1 => 30, 2 => 45, 3 => 60, _ => 30 };

        private static List<string> GenerarSlots()
        {
            var lista = new List<string>();
            var t = new TimeSpan(7, 0, 0);
            while (t <= new TimeSpan(20, 0, 0))
            {
                lista.Add(t.ToString(@"hh\:mm"));
                t = t.Add(TimeSpan.FromMinutes(30));
            }
            return lista;
        }

        private static ComboBox Combo(int x, int y, int w, List<string> items)
        {
            var cbo = new ComboBox
            {
                Bounds        = new Rectangle(x, y, w, 26),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font          = new Font("Segoe UI", 9.5f),
            };
            foreach (var i in items) cbo.Items.Add(i);
            return cbo;
        }

        private void Etiqueta(string texto, int x, int y) =>
            this.Controls.Add(new Label
            {
                Text = texto, Location = new Point(x, y), AutoSize = true,
                Font = new Font("Segoe UI", 9f, FontStyle.Bold),
                ForeColor = Color.FromArgb(55, 71, 79),
            });
    }

    // ── Formulario: asignar socio a un turno disponible ───────────────────────
    internal class FormAsignarSocioTurno : Form
    {
        public Socio? SocioSeleccionado { get; private set; }

        private readonly TurnoNutricion _turno;
        private readonly SocioController _ctrl;
        private TextBox      txtBuscar = null!;
        private DataGridView dgv       = null!;
        private List<Socio>  _lista    = new();

        public FormAsignarSocioTurno(TurnoNutricion turno, SocioController ctrl)
        {
            _turno = turno;
            _ctrl  = ctrl;
            this.Text            = $"Asignar Socio — Turno {turno.Hora:hh\\:mm}  ({turno.Fecha:dd/MM/yyyy})";
            this.Size            = new Size(700, 440);
            this.StartPosition   = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox     = false;
            this.Font            = new Font("Segoe UI", 9.5f);
            this.BackColor       = UIHelper.ColorFondoPanel;
            Construir();
        }

        private void Construir()
        {
            var pnlHdr = new Panel { Bounds = new Rectangle(0, 0, 700, 52), BackColor = UIHelper.ColorPrimario };
            pnlHdr.Controls.Add(new Label
            {
                Text      = $"  Turno disponible: {_turno.Fecha:dd/MM/yyyy} a las {_turno.Hora:hh\\:mm}",
                ForeColor = Color.White,
                Font      = new Font("Segoe UI", 10.5f, FontStyle.Bold),
                Bounds    = new Rectangle(10, 14, 680, 24),
            });
            this.Controls.Add(pnlHdr);

            var lblBuscar = new Label { Text = "Buscar socio:", Location = new Point(16, 68), AutoSize = true };
            txtBuscar = new TextBox { Bounds = new Rectangle(110, 64, 280, 26), Font = new Font("Segoe UI", 10f) };
            var btnBuscar = UIHelper.CrearBoton("Buscar", UIHelper.ColorSecundario, (_, _) => Buscar());
            btnBuscar.Bounds = new Rectangle(400, 63, 90, 28);
            txtBuscar.KeyDown += (_, e) => { if (e.KeyCode == Keys.Enter) Buscar(); };

            dgv = UIHelper.CrearGrilla();
            dgv.Bounds = new Rectangle(16, 102, 660, 220);
            dgv.CellDoubleClick += (_, _) => Seleccionar();

            var btnOk = UIHelper.CrearBoton("Asignar al turno", UIHelper.ColorExito, (_, _) => Seleccionar());
            btnOk.Bounds = new Rectangle(250, 340, 170, 36);
            var btnCnl = UIHelper.CrearBoton("Cancelar", Color.Gray, (_, _) => DialogResult = DialogResult.Cancel);
            btnCnl.Bounds = new Rectangle(430, 340, 100, 36);

            this.Controls.AddRange(new Control[] { pnlHdr, lblBuscar, txtBuscar, btnBuscar, dgv, btnOk, btnCnl });

            // Cargar todos al abrir
            _lista = _ctrl.ObtenerTodos();
            MostrarLista(_lista);
        }

        private void Buscar()
        {
            var q = txtBuscar.Text.Trim();
            _lista = string.IsNullOrWhiteSpace(q) ? _ctrl.ObtenerTodos() : _ctrl.Buscar(q);
            MostrarLista(_lista);
        }

        private void MostrarLista(List<Socio> lista)
        {
            dgv.DataSource = lista.Select(s => new
            {
                Id       = s.Id,
                Carnet   = s.NumeroCarnet,
                Apellido = s.Apellido,
                Nombre   = s.Nombre,
                DNI      = s.DNI,
                Estado   = s.PuedeRealizarActividades ? "Activo" : "Inactivo",
            }).ToList();
            if (dgv.Columns.Contains("Id")) dgv.Columns["Id"]!.Visible = false;
        }

        private void Seleccionar()
        {
            if (dgv.SelectedRows.Count == 0) { UIHelper.MostrarError("Seleccione un socio."); return; }
            int id = (int)dgv.SelectedRows[0].Cells["Id"].Value;
            SocioSeleccionado = _lista.FirstOrDefault(s => s.Id == id);
            DialogResult      = DialogResult.OK;
        }
    }

    // ── Formulario: ficha de nutrición ────────────────────────────────────────
    internal class FormFichaNutricion : Form
    {
        private readonly Socio               _socio;
        private readonly TurnoNutricion?     _turno;
        private readonly NutricionController _ctrl;

        private NumericUpDown  nudPeso   = null!, nudTalla = null!;
        private Label          lblIMC    = null!;
        private TextBox        txtDiag   = null!, txtCarga = null!,
                               txtRest   = null!, txtObs   = null!;
        private DateTimePicker dtpFecha  = null!, dtpProxima = null!;
        private CheckBox       chkProxima = null!;
        private DataGridView   dgvHist   = null!;

        public FormFichaNutricion(
            Socio               socio,
            TurnoNutricion?     turno,
            List<FichaNutricion> historial,
            NutricionController ctrl)
        {
            _socio = socio;
            _turno = turno;
            _ctrl = ctrl;

            this.Text = $"Ficha de Nutrición — {socio.NombreCompleto}";
            this.ClientSize = new Size(850, 650);
            this.MinimumSize = new Size(850, 650);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.Sizable;
            this.MaximizeBox = true;
            this.Font = new Font("Segoe UI", 9.5f);
            this.BackColor = UIHelper.ColorFondoPanel;

            Construir(historial);
        }

        private void Construir(List<FichaNutricion> historial)
        {
            // Header
            var pnlHdr = new Panel { Bounds = new Rectangle(0, 0, 820, 56), BackColor = Color.FromArgb(0, 105, 92) };
            pnlHdr.Controls.Add(new Label
            {
                Text      = $"  {_socio.NombreCompleto}   |   DNI: {_socio.DNI}",
                ForeColor = Color.White,
                Font      = new Font("Segoe UI", 11f, FontStyle.Bold),
                Bounds    = new Rectangle(10, 8, 600, 24),
            });
            string turnoInfo = _turno != null
                ? $"  Turno: {_turno.Fecha:dd/MM/yyyy} — {_turno.Hora:hh\\:mm}"
                : "  Sin turno asociado";
            pnlHdr.Controls.Add(new Label
            {
                Text = turnoInfo, ForeColor = Color.FromArgb(200, 240, 220),
                Font = new Font("Segoe UI", 9f), Bounds = new Rectangle(10, 33, 600, 18),
            });
            this.Controls.Add(pnlHdr);

            // ── Nueva ficha (izquierda) ────────────────────────────────────────
            int x = 16, y = 68, lw = 380;

            Etiqueta("Fecha de consulta:", x, y);
            dtpFecha = new DateTimePicker { Bounds = new Rectangle(x, y + 20, 180, 26), Format = DateTimePickerFormat.Short, Value = DateTime.Today };
            this.Controls.Add(dtpFecha);
            y += 54;

            // Peso y Talla en la misma fila
            Etiqueta("Peso (kg):", x, y);
            nudPeso = new NumericUpDown
            {
                Bounds = new Rectangle(x, y + 20, 100, 26),
                Minimum = 0, Maximum = 300, DecimalPlaces = 1,
            };
            nudPeso.ValueChanged += (_, _) => RecalcularIMC();
            this.Controls.Add(nudPeso);

            Etiqueta("Talla (cm):", x + 120, y);
            nudTalla = new NumericUpDown
            {
                Bounds = new Rectangle(x + 120, y + 20, 100, 26),
                Minimum = 0, Maximum = 250, DecimalPlaces = 0,
            };
            nudTalla.ValueChanged += (_, _) => RecalcularIMC();
            this.Controls.Add(nudTalla);

            lblIMC = new Label
            {
                Bounds    = new Rectangle(x + 238, y + 20, 140, 26),
                Font      = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                ForeColor = UIHelper.ColorPrimario,
                TextAlign = ContentAlignment.MiddleLeft,
            };
            this.Controls.Add(lblIMC);
            y += 54;

            Etiqueta("Diagnóstico:", x, y);
            txtDiag = TextoMultilinea(x, y + 20, lw, 56);
            this.Controls.Add(txtDiag);
            y += 84;

            Etiqueta("Carga de actividad física permitida:", x, y);
            txtCarga = TextoMultilinea(x, y + 20, lw, 70);
            txtCarga.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            this.Controls.Add(txtCarga);
            y += 98;

            Etiqueta("Restricciones:", x, y);
            txtRest = TextoMultilinea(x, y + 20, lw, 52);
            this.Controls.Add(txtRest);
            y += 78;

            Etiqueta("Observaciones:", x, y);
            txtObs = TextoMultilinea(x, y + 20, lw, 44);
            this.Controls.Add(txtObs);
            y += 70;

            // Próxima consulta
            chkProxima = new CheckBox
            {
                Text   = "Programar próxima consulta:",
                Bounds = new Rectangle(x, y, 240, 22),
                Font   = new Font("Segoe UI", 9f, FontStyle.Bold),
            };
            dtpProxima = new DateTimePicker
            {
                Bounds  = new Rectangle(x + 250, y - 2, 140, 26),
                Format  = DateTimePickerFormat.Short,
                Value   = DateTime.Today.AddDays(7),
                Enabled = false,
            };
            chkProxima.CheckedChanged += (_, _) => dtpProxima.Enabled = chkProxima.Checked;
            this.Controls.AddRange(new Control[] { chkProxima, dtpProxima });
            y += 34;

            // Botones guardar
            var btnGuardar = UIHelper.CrearBoton("Guardar Ficha", UIHelper.ColorExito, BtnGuardar_Click);
            btnGuardar.Bounds = new Rectangle(x, y, 150, 36);
            var btnCerrar = UIHelper.CrearBoton("Cerrar", Color.Gray, (_, _) => this.Close());
            btnCerrar.Bounds = new Rectangle(x + 158, y, 90, 36);
            this.Controls.AddRange(new Control[] { btnGuardar, btnCerrar });

            // ── Historial (derecha) ───────────────────────────────────────────
            int xh = 420;
            Etiqueta("Consultas anteriores:", xh, 68);

            dgvHist = UIHelper.CrearGrilla();
            dgvHist.Bounds = new Rectangle(xh, 90, 380, 420);
            dgvHist.SelectionChanged += DgvHist_SelectionChanged;
            this.Controls.Add(dgvHist);

            PoblarHistorial(historial);
        }

        private void PoblarHistorial(List<FichaNutricion> historial)
        {
            dgvHist.DataSource = historial.Select(f => new
            {
                Id     = f.Id,
                Fecha  = f.FechaConsulta.ToString("dd/MM/yyyy"),
                Peso   = f.Peso.HasValue  ? $"{f.Peso:N1} kg" : "—",
                Talla  = f.Talla.HasValue ? $"{f.Talla:N0} cm" : "—",
                IMC    = f.IMC.HasValue   ? $"{f.IMC:N1}" : "—",
                Carga  = TruncarTexto(f.CargaActividadFisica, 30),
                Proxima = f.ProximaConsulta.HasValue ? f.ProximaConsulta.Value.ToString("dd/MM/yyyy") : "—",
            }).ToList();
            if (dgvHist.Columns.Contains("Id")) dgvHist.Columns["Id"]!.Visible = false;
        }

        private void DgvHist_SelectionChanged(object? sender, EventArgs e)
        {
            // Al seleccionar una ficha del historial, cargar sus datos
        }

        private void RecalcularIMC()
        {
            if (nudPeso.Value > 0 && nudTalla.Value > 0)
            {
                decimal imc = nudPeso.Value / (decimal)Math.Pow((double)(nudTalla.Value / 100m), 2);
                imc = Math.Round(imc, 1);
                string cat = imc < 18.5m ? "Bajo peso"
                    : imc < 25m ? "Normal"
                    : imc < 30m ? "Sobrepeso"
                    : "Obesidad";
                lblIMC.Text      = $"IMC: {imc:N1} ({cat})";
                lblIMC.ForeColor = imc < 18.5m || imc >= 30m ? UIHelper.ColorPeligro
                    : imc < 25m ? UIHelper.ColorExito
                    : UIHelper.ColorAdvertencia;
            }
            else
            {
                lblIMC.Text      = "IMC: —";
                lblIMC.ForeColor = Color.Gray;
            }
        }

        private void BtnGuardar_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCarga.Text))
            { UIHelper.MostrarError("La carga de actividad física es obligatoria."); return; }

            decimal? imc = nudPeso.Value > 0 && nudTalla.Value > 0
                ? Math.Round(nudPeso.Value / (decimal)Math.Pow((double)(nudTalla.Value / 100m), 2), 2)
                : null;

            var ficha = new FichaNutricion
            {
                SocioId              = _socio.Id,
                TurnoId              = _turno?.Id,
                FechaConsulta        = dtpFecha.Value.Date,
                Peso                 = nudPeso.Value  > 0 ? nudPeso.Value  : null,
                Talla                = nudTalla.Value > 0 ? nudTalla.Value : null,
                IMC                  = imc,
                Diagnostico          = txtDiag.Text.Trim(),
                CargaActividadFisica = txtCarga.Text.Trim(),
                Restricciones        = txtRest.Text.Trim(),
                Observaciones        = txtObs.Text.Trim(),
                ProximaConsulta      = chkProxima.Checked ? dtpProxima.Value.Date : null,
            };

            var (ok, msg) = _ctrl.GuardarFicha(ficha);
            if (ok)
            {
                UIHelper.MostrarExito(msg);
                var historial = _ctrl.ObtenerFichasPorSocio(_socio.Id);
                PoblarHistorial(historial);
                LimpiarFormulario();
            }
            else UIHelper.MostrarError(msg);
        }

        private void LimpiarFormulario()
        {
            nudPeso.Value = 0; nudTalla.Value = 0;
            lblIMC.Text   = "IMC: —";
            txtDiag.Clear(); txtCarga.Clear(); txtRest.Clear(); txtObs.Clear();
            chkProxima.Checked = false;
            dtpFecha.Value     = DateTime.Today;
        }

        private void Etiqueta(string texto, int x, int y) =>
            this.Controls.Add(new Label
            {
                Text = texto, Location = new Point(x, y), AutoSize = true,
                Font = new Font("Segoe UI", 8.5f, FontStyle.Bold),
                ForeColor = Color.FromArgb(55, 71, 79),
            });

        private static TextBox TextoMultilinea(int x, int y, int w, int h) => new TextBox
        {
            Bounds    = new Rectangle(x, y, w, h),
            Multiline = true,
            ScrollBars = ScrollBars.Vertical,
            Font      = new Font("Segoe UI", 9.5f),
        };

        private static string TruncarTexto(string t, int max) =>
            t.Length > max ? t[..max] + "…" : t;
    }
}
