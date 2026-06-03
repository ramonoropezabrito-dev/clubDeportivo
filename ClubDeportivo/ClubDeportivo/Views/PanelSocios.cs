using ClubDeportivo.Controllers;
using ClubDeportivo.Helpers;
using ClubDeportivo.Models;
using System.Diagnostics;

namespace ClubDeportivo.Views
{
    public class PanelSocios : UserControl
    {
        private readonly SocioController _ctrl = new();
        private DataGridView dgv = null!;
        private TextBox txtBuscar = null!;

        public PanelSocios()
        {
            this.Tag = "Gestión de Socios";
            Construir();
            CargarGrilla();
        }

        private void Construir()
        {
            var lbl = UIHelper.CrearEtiquetaTitulo("Gestión de Socios");
            lbl.Location = new Point(0, 10);

            // Barra de herramientas
            txtBuscar = new TextBox
            {
                PlaceholderText = "Buscar por nombre, apellido, DNI o carnet...",
                Bounds = new Rectangle(0, 60, 320, 30),
                Font = new Font("Segoe UI", 10f),
            };
            txtBuscar.TextChanged += (_, _) => CargarGrilla(txtBuscar.Text);

            var btnNuevo = UIHelper.CrearBoton("+ Nuevo Socio", UIHelper.ColorExito, (_, _) => AbrirFormSocio(null));
            btnNuevo.Bounds = new Rectangle(330, 60, 130, 32);

            var btnEditar = UIHelper.CrearBoton(" Editar", UIHelper.ColorSecundario, (_, _) => EditarSeleccionado());
            btnEditar.Bounds = new Rectangle(470, 60, 100, 32);

            var btnEliminar = UIHelper.CrearBoton(" Eliminar", UIHelper.ColorPeligro, (_, _) => EliminarSeleccionado());
            btnEliminar.Bounds = new Rectangle(580, 60, 100, 32);

            var btnCuota = UIHelper.CrearBoton(" Pagar Cuota", UIHelper.ColorAcento, (_, _) => PagarCuota());
            btnCuota.Bounds = new Rectangle(690, 60, 130, 32);

            var btnMorosos = UIHelper.CrearBoton(" Ver Morosos", Color.FromArgb(180, 60, 60), (_, _) => VerMorosos());
            btnMorosos.Bounds = new Rectangle(830, 60, 130, 32);

            var btnCarnet = UIHelper.CrearBoton("Carnet PDF", Color.FromArgb(74, 20, 140), (_, _) => DescargarCarnet());
            btnCarnet.Bounds = new Rectangle(970, 60, 120, 32);

            dgv = UIHelper.CrearGrilla();
            dgv.Bounds = new Rectangle(0, 110, this.Width - 10, this.Height - 120);
            dgv.Anchor = AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Top | AnchorStyles.Bottom;
            dgv.CellDoubleClick += (_, _) => EditarSeleccionado();

            this.Controls.AddRange(new Control[] { lbl, txtBuscar, btnNuevo, btnEditar, btnEliminar, btnCuota, btnMorosos, btnCarnet, dgv });
        }

        private void CargarGrilla(string buscar = "")
        {
            var socios = string.IsNullOrWhiteSpace(buscar) ? _ctrl.ObtenerTodos() : _ctrl.Buscar(buscar);
            dgv.DataSource = socios.Select(s => new
            {
                Id = s.Id,
                Carnet = s.NumeroCarnet,
                Apellido = s.Apellido,
                Nombre = s.Nombre,
                DNI = s.DNI,
                Telefono = s.Telefono,
                Email = s.Email,
                Cuota = $"${s.CuotaMensual:N2}",
                Vencimiento = s.FechaVencimientoCuota.ToString("dd/MM/yyyy"),
                Estado = s.PuedeRealizarActividades ? " Activo" : " Inactivo",
                DiasVto = s.DiasHastaVencimiento,
            }).ToList();

            // Ocultar Id
            if (dgv.Columns.Contains("Id")) dgv.Columns["Id"]!.Visible = false;
        }

        private int? ObtenerIdSeleccionado()
        {
            if (dgv.SelectedRows.Count == 0) return null;
            return (int)dgv.SelectedRows[0].Cells["Id"].Value;
        }

        private void AbrirFormSocio(Socio? socio)
        {
            using var frm = new FormSocio(socio);
            if (frm.ShowDialog() == DialogResult.OK)
                CargarGrilla();
        }

        private void EditarSeleccionado()
        {
            var id = ObtenerIdSeleccionado();
            if (id == null) { UIHelper.MostrarError("Seleccione un socio de la lista."); return; }
            AbrirFormSocio(_ctrl.ObtenerPorId(id.Value));
        }

        private void EliminarSeleccionado()
        {
            var id = ObtenerIdSeleccionado();
            if (id == null) { UIHelper.MostrarError("Seleccione un socio."); return; }
            if (!UIHelper.Confirmar("¿Eliminar el socio seleccionado? Esta acción no se puede deshacer.")) return;
            _ctrl.Eliminar(id.Value);
            CargarGrilla();
        }

        private void PagarCuota()
        {
            var id = ObtenerIdSeleccionado();
            if (id == null) { UIHelper.MostrarError("Seleccione un socio."); return; }
            var socio = _ctrl.ObtenerPorId(id.Value);
            if (socio == null) return;

            using var frm = new FormPagoCuota(socio);
            if (frm.ShowDialog() == DialogResult.OK)
            {
                var (ok, msg) = _ctrl.PagarCuota(id.Value, frm.MontoPagado);
                if (ok) UIHelper.MostrarExito(msg); else UIHelper.MostrarError(msg);
                CargarGrilla();
            }
        }

        private void VerMorosos()
        {
            var morosos = _ctrl.SociosMorosos();
            using var frm = new FormListaMorosos(morosos);
            frm.ShowDialog();
        }

        private void DescargarCarnet()
        {
            var id = ObtenerIdSeleccionado();
            if (id == null) { UIHelper.MostrarError("Seleccione un socio de la lista."); return; }

            var socio = _ctrl.ObtenerPorId(id.Value);
            if (socio == null) return;

            try
            {
                var rutaTmp = CarnetPdfGenerator.Generar(socio);

                using var dlg = new SaveFileDialog
                {
                    Title            = "Guardar carnet PDF",
                    FileName         = $"Carnet_{socio.NumeroCarnet}.pdf",
                    Filter           = "Archivo PDF (*.pdf)|*.pdf",
                    DefaultExt       = "pdf",
                    InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.Desktop),
                };

                if (dlg.ShowDialog() == DialogResult.OK)
                    File.Copy(rutaTmp, dlg.FileName, overwrite: true);

                Process.Start(new ProcessStartInfo(rutaTmp) { UseShellExecute = true });
            }
            catch (Exception ex)
            {
                UIHelper.MostrarError($"No se pudo generar el PDF:\n{ex.Message}");
            }
        }
    }
}
