using ClubDeportivo.Controllers;
using ClubDeportivo.Helpers;
using ClubDeportivo.Models;

namespace ClubDeportivo.Views
{
    public class PanelCarnet : UserControl
    {
        private readonly SocioController _ctrl = new();

        private TextBox      txtBuscar    = null!;
        private Panel        pnlResultado = null!;
        private Label        lblDatos     = null!;
        private Button       btnEmitir    = null!;
        private Button       btnVerPdf    = null!;
        private DataGridView dgvHistorial = null!;

        private Socio? _socioSeleccionado;
        private readonly List<object> _historial = new();

        public PanelCarnet()
        {
            this.Tag = "Emisión de Carnet";
            Construir();
        }

        private void Construir()
        {
            var lbl = UIHelper.CrearEtiquetaTitulo("Emisión de Carnet");
            lbl.Location = new Point(0, 10);

            var lblInstr = new Label
            {
                Text      = "Ingrese el DNI, nombre o número de carnet del socio:",
                Location  = new Point(0, 52),
                AutoSize  = true,
                ForeColor = Color.Gray,
                Font      = new Font("Segoe UI", 9f),
            };

            txtBuscar = new TextBox
            {
                Location        = new Point(0, 74),
                Width           = 300,
                Font            = new Font("Segoe UI", 11f),
                PlaceholderText = "DNI, nombre o N° Carnet...",
            };

            var btnBuscar = UIHelper.CrearBoton("Buscar", UIHelper.ColorSecundario, null!);
            btnBuscar.Bounds = new Rectangle(312, 74, 100, 32);
            btnBuscar.Click  += (_, _) => BuscarSocio();
            txtBuscar.KeyDown += (_, e) => { if (e.KeyCode == Keys.Enter) BuscarSocio(); };

            // ── Panel resultado ───────────────────────────────────────────────
            pnlResultado = new Panel
            {
                Bounds      = new Rectangle(0, 124, 720, 110),
                BackColor   = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Visible     = false,
            };

            lblDatos = new Label
            {
                Location = new Point(12, 10),
                Size     = new Size(480, 90),
                Font     = new Font("Segoe UI", 10f),
            };

            btnEmitir = UIHelper.CrearBoton("Emitir + PDF", UIHelper.ColorExito, null!);
            btnEmitir.Bounds = new Rectangle(510, 20, 120, 36);
            btnEmitir.Click += (_, _) => EmitirCarnet(guardar: false);

            btnVerPdf = UIHelper.CrearBoton("Solo ver PDF", UIHelper.ColorSecundario, null!);
            btnVerPdf.Bounds = new Rectangle(510, 62, 120, 36);
            btnVerPdf.Click += (_, _) => VerPdfDirecto();

            pnlResultado.Controls.AddRange(new Control[] { lblDatos, btnEmitir, btnVerPdf });

            // ── Historial de emisiones ────────────────────────────────────────
            var lblHist = new Label
            {
                Text      = "Historial de emisiones de la sesión",
                Location  = new Point(0, 250),
                AutoSize  = true,
                Font      = new Font("Segoe UI", 10f, FontStyle.Bold),
                ForeColor = UIHelper.ColorPrimario,
            };

            dgvHistorial = UIHelper.CrearGrilla();
            dgvHistorial.Bounds = new Rectangle(0, 276, 720, 220);
            dgvHistorial.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom;

            this.Controls.AddRange(new Control[]
            {
                lbl, lblInstr, txtBuscar, btnBuscar,
                pnlResultado,
                lblHist, dgvHistorial,
            });
        }

        // ── Búsqueda ──────────────────────────────────────────────────────────
        private void BuscarSocio()
        {
            var q = txtBuscar.Text.Trim();
            if (string.IsNullOrEmpty(q)) return;

            var lista = _ctrl.Buscar(q);
            _socioSeleccionado = lista.Count > 0 ? lista[0] : null;

            pnlResultado.Visible = true;

            if (_socioSeleccionado == null)
            {
                pnlResultado.BackColor = Color.FromArgb(255, 235, 235);
                lblDatos.Text          = "No se encontró ningún socio con ese criterio.";
                btnEmitir.Visible      = false;
                btnVerPdf.Visible      = false;
            }
            else
            {
                var s = _socioSeleccionado;
                pnlResultado.BackColor = Color.FromArgb(232, 255, 237);
                lblDatos.Text =
                    $"Socio: {s.NombreCompleto}\n" +
                    $"DNI: {s.DNI}   |   N° Carnet: {s.NumeroCarnet}\n" +
                    $"Estado: {s.Estado}   |   Cuota vence: {s.FechaVencimientoCuota:dd/MM/yyyy}\n" +
                    $"Apto médico: {(s.AptoMedico ? "Sí" : "No")}";
                btnEmitir.Visible = true;
                btnVerPdf.Visible = true;
            }
        }

        // ── Emitir carnet (genera PDF + pregunta guardar) ─────────────────────
        private void EmitirCarnet(bool guardar)
        {
            if (_socioSeleccionado == null) return;
            if (!UIHelper.Confirmar(
                    $"¿Emitir carnet para {_socioSeleccionado.NombreCompleto}?\n" +
                    $"N° Carnet: {_socioSeleccionado.NumeroCarnet}"))
                return;

            AbrirOGuardarPdf(guardarCopia: true);
            RegistrarEnHistorial(_socioSeleccionado);

            txtBuscar.Clear();
            pnlResultado.Visible = false;
            _socioSeleccionado   = null;
        }

        // ── Solo ver PDF sin confirmar emisión ────────────────────────────────
        private void VerPdfDirecto()
        {
            if (_socioSeleccionado == null) return;
            AbrirOGuardarPdf(guardarCopia: false);
        }

        // ── Genera el PDF y lo abre; opcionalmente muestra "Guardar como" ─────
        private void AbrirOGuardarPdf(bool guardarCopia)
        {
            if (_socioSeleccionado == null) return;

            try
            {
                var rutaTmp = CarnetPdfGenerator.Generar(_socioSeleccionado);

                if (guardarCopia)
                {
                    using var dlg = new SaveFileDialog
                    {
                        Title            = "Guardar carnet PDF",
                        FileName         = $"Carnet_{_socioSeleccionado.NumeroCarnet}.pdf",
                        Filter           = "Archivo PDF (*.pdf)|*.pdf",
                        DefaultExt       = "pdf",
                        InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.Desktop),
                    };

                    if (dlg.ShowDialog() == DialogResult.OK)
                        File.Copy(rutaTmp, dlg.FileName, overwrite: true);
                }

                // Abrir en visor PDF por defecto
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(rutaTmp)
                {
                    UseShellExecute = true,
                });
            }
            catch (Exception ex)
            {
                UIHelper.MostrarError($"No se pudo generar el PDF:\n{ex.Message}");
            }
        }

        private void RegistrarEnHistorial(Socio s)
        {
            _historial.Insert(0, new
            {
                NCarnet  = s.NumeroCarnet,
                Apellido = s.Apellido,
                Nombre   = s.Nombre,
                DNI      = s.DNI,
                Emision  = DateTime.Now.ToString("HH:mm"),
            });
            dgvHistorial.DataSource = null;
            dgvHistorial.DataSource = _historial;
        }
    }
}
