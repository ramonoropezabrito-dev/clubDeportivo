using ClubDeportivo.Controllers;
using ClubDeportivo.Helpers;
using ClubDeportivo.Models;

namespace ClubDeportivo.Views
{
    public class PanelCuotas : UserControl
    {
        private readonly SocioController _ctrl = new();
        private DataGridView dgvVencen = null!, dgvMorosos = null!;
        private TabControl tabs = null!;

        public PanelCuotas()
        {
            this.Tag = "Cuotas y Pagos";
            Construir();
            Cargar();
        }

        private void Construir()
        {
            var lbl = UIHelper.CrearEtiquetaTitulo("Gestión de Cuotas");
            lbl.Location = new Point(0, 10);

            tabs = new TabControl
            {
                Location = new Point(0, 65),
                Size = new Size(this.Width, this.Height - 70),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom,
                Font = new Font("Segoe UI", 10f),
            };

            // Tab 1: Vencen hoy
            var tabHoy = new TabPage("📅 Vencen Hoy"){BackColor = UIHelper.ColorFondoPanel};
            tabHoy.Padding = new Padding(10);
            dgvVencen = UIHelper.CrearGrilla();
            dgvVencen.Dock = DockStyle.Fill;

            var pnlBtnHoy = new Panel { Dock = DockStyle.Top, Height = 44, Padding = new Padding(8) };
            var btnRecargar = UIHelper.CrearBoton("🔄 Actualizar", UIHelper.ColorSecundario, (_, _) => Cargar());
            btnRecargar.Bounds = new Rectangle(8, 6, 120, 32);
            var btnPagarHoy = UIHelper.CrearBoton("💰 Cobrar Cuota", UIHelper.ColorAcento, (_, _) => PagarCuota(dgvVencen));
            btnPagarHoy.Bounds = new Rectangle(138, 6, 140, 32);
            pnlBtnHoy.Controls.AddRange(new Control[] { btnRecargar, btnPagarHoy });
            tabHoy.Controls.AddRange(new Control[] { dgvVencen, pnlBtnHoy });

            // Tab 2: Morosos
            var tabMorosos = new TabPage("⚠ Morosos") { BackColor = UIHelper.ColorFondoPanel };
            dgvMorosos = UIHelper.CrearGrilla();
            dgvMorosos.Dock = DockStyle.Fill;

            var pnlBtnMor = new Panel { Dock = DockStyle.Top, Height = 44, Padding = new Padding(8) };
            var btnPagarMor = UIHelper.CrearBoton("💰 Cobrar Cuota", UIHelper.ColorAcento, (_, _) => PagarCuota(dgvMorosos));
            btnPagarMor.Bounds = new Rectangle(8, 6, 140, 32);
            var btnExportar = UIHelper.CrearBoton("📄 Exportar lista", UIHelper.ColorPrimario, (_, _) => ExportarMorosos());
            btnExportar.Bounds = new Rectangle(158, 6, 140, 32);
            pnlBtnMor.Controls.AddRange(new Control[] { btnPagarMor, btnExportar });
            tabMorosos.Controls.AddRange(new Control[] { dgvMorosos, pnlBtnMor });

            // Tab 3: Cobro rápido por carnet/DNI
            var tabCobro = new TabPage("⚡ Cobro Rápido");
            tabCobro.Controls.Add(CrearPanelCobroRapido());

            tabs.TabPages.AddRange(new[] { tabHoy, tabMorosos, tabCobro });
            this.Controls.AddRange(new Control[] { lbl, tabs });
        }

        private void Cargar()
        {
            // Vencen hoy
            var hoy = _ctrl.SociosConCuotaVenceHoy();
            dgvVencen.DataSource = hoy.Select(ProyectarSocio).ToList();
            if (dgvVencen.Columns.Contains("Id")) dgvVencen.Columns["Id"]!.Visible = false;

            // Morosos
            var morosos = _ctrl.SociosMorosos();
            dgvMorosos.DataSource = morosos.Select(s => new
            {
                Id = s.Id,
                Carnet = s.NumeroCarnet,
                Apellido = s.Apellido,
                Nombre = s.Nombre,
                DNI = s.DNI,
                Telefono = s.Telefono,
                Cuota = $"${s.CuotaMensual:N2}",
                VencioEl = s.FechaVencimientoCuota.ToString("dd/MM/yyyy"),
                DíasVencido = Math.Abs(s.DiasHastaVencimiento),
            }).ToList();
            if (dgvMorosos.Columns.Contains("Id")) dgvMorosos.Columns["Id"]!.Visible = false;

            // Actualizar tab headers con contadores
            tabs.TabPages[0].Text = $"📅 Vencen Hoy ({hoy.Count})";
            tabs.TabPages[1].Text = $"⚠ Morosos ({morosos.Count})";
        }

        private static object ProyectarSocio(Socio s) => new
        {
            Id = s.Id,
            Carnet = s.NumeroCarnet,
            Apellido = s.Apellido,
            Nombre = s.Nombre,
            DNI = s.DNI,
            Telefono = s.Telefono,
            Cuota = $"${s.CuotaMensual:N2}",
            Vencimiento = s.FechaVencimientoCuota.ToString("dd/MM/yyyy"),
        };

        private void PagarCuota(DataGridView dgv)
        {
            if (dgv.SelectedRows.Count == 0) { UIHelper.MostrarError("Seleccione un socio."); return; }
            var id = (int)dgv.SelectedRows[0].Cells["Id"].Value;
            var socio = _ctrl.ObtenerPorId(id);
            if (socio == null) return;
            using var frm = new FormPagoCuota(socio);
            if (frm.ShowDialog() == DialogResult.OK)
            {
                var (ok, msg) = _ctrl.PagarCuota(id, frm.MontoPagado);
                if (ok) UIHelper.MostrarExito(msg); else UIHelper.MostrarError(msg);
                Cargar();
            }
        }

        private void ExportarMorosos()
        {
            var morosos = _ctrl.SociosMorosos();
            if (morosos.Count == 0) { UIHelper.MostrarExito("No hay socios morosos."); return; }

            using var dlg = new SaveFileDialog
            {
                Title = "Exportar listado de morosos",
                Filter = "Archivo CSV (*.csv)|*.csv|Archivo de texto (*.txt)|*.txt",
                FileName = $"Morosos_{DateTime.Today:yyyyMMdd}",
            };
            if (dlg.ShowDialog() != DialogResult.OK) return;

            var lineas = new List<string> { "Carnet;Apellido;Nombre;DNI;Teléfono;Cuota;Venció el;Días vencido" };
            lineas.AddRange(morosos.Select(s =>
                $"{s.NumeroCarnet};{s.Apellido};{s.Nombre};{s.DNI};{s.Telefono};{s.CuotaMensual:N2};{s.FechaVencimientoCuota:dd/MM/yyyy};{Math.Abs(s.DiasHastaVencimiento)}"));

            File.WriteAllLines(dlg.FileName, lineas, System.Text.Encoding.UTF8);
            UIHelper.MostrarExito($"Exportado correctamente: {dlg.FileName}");
        }

        // ── Panel cobro rápido por número de carnet / DNI ────────────────────
        private Panel CrearPanelCobroRapido()
        {
            var pnl = new Panel { Dock = DockStyle.Fill, BackColor = UIHelper.ColorFondoPanel };

            var lbl = new Label
            {
                Text = "⚡ Cobro Rápido",
                Font = new Font("Segoe UI", 13f, FontStyle.Bold),
                ForeColor = UIHelper.ColorPrimario,
                Bounds = new Rectangle(20, 20, 400, 32),
            };

            var lblInstr = new Label
            {
                Text = "Ingrese el número de carnet o DNI del socio para buscar y cobrar la cuota:",
                Bounds = new Rectangle(20, 62, 560, 24),
                ForeColor = Color.Gray,
                Font = new Font("Segoe UI", 10f),
            };

            var txtBuscar = new TextBox
            {
                Bounds = new Rectangle(20, 96, 280, 34),
                Font = new Font("Segoe UI", 13f),
                PlaceholderText = "Carnet o DNI...",
            };

            var btnBuscar = UIHelper.CrearBoton("🔍 Buscar", UIHelper.ColorSecundario, null!);
            btnBuscar.Bounds = new Rectangle(312, 96, 100, 34);

            // Panel resultado
            var pnlResultado = new Panel
            {
                Bounds = new Rectangle(20, 148, 560, 160),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Visible = false,
            };
            var lblResultado = new Label
            {
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 10f),
                Padding = new Padding(12),
            };
            var btnCobrar = UIHelper.CrearBoton("💰 Cobrar Cuota", UIHelper.ColorAcento, null!);
            btnCobrar.Bounds = new Rectangle(12, 120, 160, 34);
            pnlResultado.Controls.AddRange(new Control[] { lblResultado, btnCobrar });

            Socio? socioEncontrado = null;

            btnBuscar.Click += (_, _) =>
            {
                var q = txtBuscar.Text.Trim();
                if (string.IsNullOrEmpty(q)) return;
                var socios = _ctrl.Buscar(q);
                if (socios.Count == 0)
                {
                    pnlResultado.Visible = true;
                    pnlResultado.BackColor = Color.FromArgb(255, 235, 235);
                    lblResultado.Text = "❌ No se encontró ningún socio con ese dato.";
                    btnCobrar.Visible = false;
                    socioEncontrado = null;
                }
                else
                {
                    socioEncontrado = socios[0];
                    pnlResultado.Visible = true;
                    pnlResultado.BackColor = socioEncontrado.PuedeRealizarActividades
                        ? Color.FromArgb(232, 255, 237) : Color.FromArgb(255, 243, 224);
                    lblResultado.Text =
                        $"👤 {socioEncontrado.NombreCompleto}\n" +
                        $"🪪 Carnet: {socioEncontrado.NumeroCarnet}  |  DNI: {socioEncontrado.DNI}\n" +
                        $"💰 Cuota: ${socioEncontrado.CuotaMensual:N2}  |  Vence: {socioEncontrado.FechaVencimientoCuota:dd/MM/yyyy}\n" +
                        $"Estado: {(socioEncontrado.PuedeRealizarActividades ? "✅ Al día" : "⚠ Cuota vencida o suspendido")}";
                    btnCobrar.Visible = true;
                }
            };

            txtBuscar.KeyDown += (_, e) => { if (e.KeyCode == Keys.Enter) btnBuscar.PerformClick(); };

            btnCobrar.Click += (_, _) =>
            {
                if (socioEncontrado == null) return;
                using var frm = new FormPagoCuota(socioEncontrado);
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    var (ok, msg) = _ctrl.PagarCuota(socioEncontrado.Id, frm.MontoPagado);
                    if (ok) { UIHelper.MostrarExito(msg); pnlResultado.Visible = false; txtBuscar.Clear(); }
                    else UIHelper.MostrarError(msg);
                }
            };

            pnl.Controls.AddRange(new Control[] { lbl, lblInstr, txtBuscar, btnBuscar, pnlResultado });
            return pnl;
        }
    }
}
