using ClubDeportivo.Controllers;
using ClubDeportivo.Helpers;

namespace ClubDeportivo.Views
{
    public class PanelReportes : UserControl
    {
        private readonly ReporteController _ctrl = new();
        private readonly SocioController _socioCtrl = new();
        private DataGridView dgvPagos = null!;
        private DateTimePicker dtpDesde = null!, dtpHasta = null!;
        private Label lblTotalPeriodo = null!;

        public PanelReportes()
        {
            this.Tag = "Reportes";
            Construir();
            CargarPagos();
        }

        private void Construir()
        {
            var lbl = UIHelper.CrearEtiquetaTitulo("Reportes del Club");
            lbl.Location = new Point(0, 10);

            var tabs = new TabControl
            {
                Bounds = new Rectangle(0, 60, this.Width, this.Height - 52),
                Anchor = AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Top | AnchorStyles.Bottom,
                Font = new Font("Segoe UI", 10f),
            };

            tabs.TabPages.Add(CrearTabPagos());
            tabs.TabPages.Add(CrearTabSocios());
            tabs.TabPages.Add(CrearTabVencimientos());

            this.Controls.AddRange(new Control[] { lbl, tabs });
        }

        // ── Tab: Movimientos de caja ─────────────────────────────────────────
        private TabPage CrearTabPagos()
        {
            var tab = new TabPage("💵 Movimientos de Caja") { BackColor = UIHelper.ColorFondoPanel };

            var pnlFiltro = new Panel { Dock = DockStyle.Top, Height = 52, BackColor = Color.White, Padding = new Padding(10, 10, 10, 8) };
            pnlFiltro.Controls.Add(new Label { Text = "Desde:", Bounds = new Rectangle(10, 14, 56, 22) });
            dtpDesde = new DateTimePicker { Format = DateTimePickerFormat.Short, Bounds = new Rectangle(70, 10, 130, 26), Value = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1) };
            pnlFiltro.Controls.Add(new Label { Text = "Hasta:", Bounds = new Rectangle(212, 14, 50, 22) });
            dtpHasta = new DateTimePicker { Format = DateTimePickerFormat.Short, Bounds = new Rectangle(266, 10, 130, 26), Value = DateTime.Today };
            var btnFiltrar = UIHelper.CrearBoton("🔍 Filtrar", UIHelper.ColorSecundario, (_, _) => CargarPagos());
            btnFiltrar.Bounds = new Rectangle(408, 10, 100, 32);
            var btnExportar = UIHelper.CrearBoton("📄 Exportar CSV", UIHelper.ColorPrimario, (_, _) => ExportarPagos());
            btnExportar.Bounds = new Rectangle(518, 10, 130, 32);
            pnlFiltro.Controls.AddRange(new Control[] { dtpDesde, dtpHasta, btnFiltrar, btnExportar });

            dgvPagos = UIHelper.CrearGrilla();
            dgvPagos.Dock = DockStyle.Fill;

            lblTotalPeriodo = new Label
            {
                Dock = DockStyle.Bottom,
                Height = 38,
                BackColor = UIHelper.ColorExito,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 11f, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter,
            };

            tab.Controls.AddRange(new Control[] { dgvPagos, lblTotalPeriodo, pnlFiltro });
            return tab;
        }

        // ── Tab: Estado de socios ────────────────────────────────────────────
        private TabPage CrearTabSocios()
        {
            var tab = new TabPage("👥 Estado de Socios") { BackColor = UIHelper.ColorFondoPanel };

            var dgv = UIHelper.CrearGrilla();
            dgv.Dock = DockStyle.Fill;

            var pnlTop = new Panel { Dock = DockStyle.Top, Height = 44, BackColor = Color.White, Padding = new Padding(8) };
            var btnCargar = UIHelper.CrearBoton("🔄 Cargar", UIHelper.ColorSecundario, (_, _) =>
            {
                var socios = _socioCtrl.ObtenerTodos();
                dgv.DataSource = socios.Select(s => new
                {
                    Carnet = s.NumeroCarnet,
                    Apellido = s.Apellido,
                    Nombre = s.Nombre,
                    DNI = s.DNI,
                    Cuota = $"${s.CuotaMensual:N2}",
                    Vencimiento = s.FechaVencimientoCuota.ToString("dd/MM/yyyy"),
                    Dias = s.DiasHastaVencimiento,
                    Estado = s.PuedeRealizarActividades ? "✅ Activo" : s.DiasHastaVencimiento < 0 ? "⚠ Moroso" : "❌ Inactivo",
                    FechaInscripcion = s.FechaInscripcion.ToString("dd/MM/yyyy"),
                }).ToList();
            });
            btnCargar.Bounds = new Rectangle(8, 6, 100, 32);
            pnlTop.Controls.Add(btnCargar);
            tab.Controls.AddRange(new Control[] { dgv, pnlTop });
            return tab;
        }

        // ── Tab: Vencimientos próximos ───────────────────────────────────────
        private TabPage CrearTabVencimientos()
        {
            var tab = new TabPage("📅 Próximos Vencimientos") { BackColor = UIHelper.ColorFondoPanel };

            var dgv = UIHelper.CrearGrilla();
            dgv.Dock = DockStyle.Fill;

            var pnlTop = new Panel { Dock = DockStyle.Top, Height = 50, BackColor = Color.White, Padding = new Padding(8) };
            pnlTop.Controls.Add(new Label { Text = "Vencimientos en los próximos", Bounds = new Rectangle(8, 14, 220, 22) });
            var nudDias = new NumericUpDown { Bounds = new Rectangle(228, 10, 70, 28), Minimum = 1, Maximum = 90, Value = 7 };
            pnlTop.Controls.Add(new Label { Text = "días", Bounds = new Rectangle(306, 14, 40, 22) });
            var btnBuscar = UIHelper.CrearBoton("🔍 Buscar", UIHelper.ColorSecundario, (_, _) =>
            {
                int dias = (int)nudDias.Value;
                var hasta = DateTime.Today.AddDays(dias);
                var socios = _socioCtrl.ObtenerTodos()
                    .Where(s => s.FechaVencimientoCuota >= DateTime.Today && s.FechaVencimientoCuota <= hasta)
                    .OrderBy(s => s.FechaVencimientoCuota)
                    .ToList();
                dgv.DataSource = socios.Select(s => new
                {
                    Carnet = s.NumeroCarnet,
                    Apellido = s.Apellido,
                    Nombre = s.Nombre,
                    Telefono = s.Telefono,
                    Cuota = $"${s.CuotaMensual:N2}",
                    Vencimiento = s.FechaVencimientoCuota.ToString("dd/MM/yyyy"),
                    EnDias = s.DiasHastaVencimiento,
                }).ToList();
            });
            btnBuscar.Bounds = new Rectangle(356, 10, 100, 32);
            pnlTop.Controls.AddRange(new Control[] { nudDias, btnBuscar });
            tab.Controls.AddRange(new Control[] { dgv, pnlTop });
            return tab;
        }

        private void CargarPagos()
        {
            var pagos = _ctrl.ObtenerPagosPorFecha(dtpDesde.Value, dtpHasta.Value);
            dgvPagos.DataSource = pagos.Select(p => new
            {
                Fecha = p.Fecha.ToString("dd/MM/yyyy"),
                Persona = p.PersonaNombre,
                Tipo = p.Tipo.ToString(),
                Monto = $"${p.Monto:N2}",
                Comprobante = p.Comprobante,
            }).ToList();

            decimal total = pagos.Sum(p => p.Monto);
            lblTotalPeriodo.Text = $"Total recaudado del período: ${total:N2}  ({pagos.Count} transacciones)";
        }

        private void ExportarPagos()
        {
            var pagos = _ctrl.ObtenerPagosPorFecha(dtpDesde.Value, dtpHasta.Value);
            if (pagos.Count == 0) { UIHelper.MostrarExito("No hay registros para exportar."); return; }

            using var dlg = new SaveFileDialog
            {
                Filter = "CSV (*.csv)|*.csv",
                FileName = $"Pagos_{dtpDesde.Value:yyyyMMdd}_{dtpHasta.Value:yyyyMMdd}",
            };
            if (dlg.ShowDialog() != DialogResult.OK) return;

            var lineas = new List<string> { "Fecha;Persona;Tipo;Monto;Comprobante" };
            lineas.AddRange(pagos.Select(p => $"{p.Fecha:dd/MM/yyyy};{p.PersonaNombre};{p.Tipo};{p.Monto:N2};{p.Comprobante}"));
            File.WriteAllLines(dlg.FileName, lineas, System.Text.Encoding.UTF8);
            UIHelper.MostrarExito($"Reporte exportado: {dlg.FileName}");
        }
    }
}
