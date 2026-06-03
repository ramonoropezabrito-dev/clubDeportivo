using ClubDeportivo.Controllers;
using ClubDeportivo.Helpers;

namespace ClubDeportivo.Views
{
    public class PanelDashboard : UserControl
    {
        private readonly ReporteController _ctrl = new();
        private readonly SocioController _socioCtrl = new();

        public PanelDashboard()
        {
            this.Tag = "Dashboard";
            this.AutoScroll = true;
            Cargar();
        }

        private void Cargar()
        {
            this.Controls.Clear();
            var resumen = _ctrl.ObtenerResumen();

            // Título
            var lbl = UIHelper.CrearEtiquetaTitulo("Panel de Control");
            lbl.Location = new Point(0, 0);
            this.Controls.Add(lbl);

            // Tarjetas KPI
            var tarjetas = new (string titulo, string valor, Color color)[]
            {
                ("Total Socios", resumen.TotalSocios.ToString(), UIHelper.ColorSecundario),
                ("Socios Activos", resumen.SociosActivos.ToString(), UIHelper.ColorExito),
                ("Socios Morosos", resumen.SociosMorosos.ToString(), UIHelper.ColorPeligro),
                ("Vencen Hoy", resumen.SociosVencenHoy.ToString(), UIHelper.ColorAdvertencia),
                ("Profesores", resumen.TotalProfesores.ToString(), UIHelper.ColorPrimario),
                ("Recaudación Hoy", $"${resumen.RecaudacionHoy:N2}", UIHelper.ColorAcento),
                ("Recaudación Mes", $"${resumen.RecaudacionMes:N2}", Color.FromArgb(106, 27, 154)),
            };

            var panelTarjetas = new FlowLayoutPanel
            {
                Location = new Point(0, 50),
                Width = this.ClientSize.Width - 20,
                Height = 230,
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = true,
                AutoScroll = false
            };

            foreach (var (titulo, valor, color) in tarjetas)
            {
                var card = CrearTarjeta(titulo, valor, color);
                card.Margin = new Padding(0, 0, 12, 12);
                panelTarjetas.Controls.Add(card);
            }

            this.Controls.Add(panelTarjetas);

            // Socios que vencen hoy
            var lblVenc = UIHelper.CrearEtiquetaTitulo("Socios con cuota que vence HOY");
            lblVenc.Location = new Point(0, 300);
            this.Controls.Add(lblVenc);

            var dgv = UIHelper.CrearGrilla();

            dgv.Location = new Point(0, 335);
            dgv.Size = new Size(850, 280);
            dgv.Anchor = AnchorStyles.Top | AnchorStyles.Left;

            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv.ScrollBars = ScrollBars.Both;
            dgv.RowHeadersVisible = false;
            dgv.AllowUserToResizeColumns = true;
            dgv.AllowUserToResizeRows = false;

            var sociosHoy = _socioCtrl.SociosConCuotaVenceHoy();
            dgv.DataSource = sociosHoy.Select(s => new
            {
                Carnet = s.NumeroCarnet,
                Apellido = s.Apellido,
                Nombre = s.Nombre,
                DNI = s.DNI,
                Telefono = s.Telefono,
                Cuota = $"${s.CuotaMensual:N2}",
                Vencimiento = s.FechaVencimientoCuota.ToString("dd/MM/yyyy"),
            }).ToList();

            this.Controls.Add(dgv);
        }

        private static Panel CrearTarjeta(string titulo, string valor, Color color)
        {
            var pnl = new Panel
            {
                Size = new Size(168, 104),
                BackColor = Color.White,
                Padding = new Padding(12),
                Cursor = Cursors.Default,
            };
            pnl.Paint += (_, e) =>
            {
                e.Graphics.FillRectangle(new SolidBrush(color), 0, 0, 6, 104);
                ControlPaint.DrawBorder(e.Graphics, pnl.ClientRectangle,
                    Color.FromArgb(220, 220, 220), ButtonBorderStyle.Solid);
            };

            var lblTit = new Label
            {
                Text = titulo,
                ForeColor = Color.Gray,
                Font = new Font("Segoe UI", 8.5f),
                AutoSize = false,
                Bounds = new Rectangle(12, 14, 148, 20),
                TextAlign = ContentAlignment.MiddleLeft,
            };
            var lblVal = new Label
            {
                Text = valor,
                ForeColor = color,
                Font = new Font("Segoe UI", 20f, FontStyle.Bold),
                AutoSize = false,
                Bounds = new Rectangle(12, 40, 148, 40),
                TextAlign = ContentAlignment.MiddleLeft,
            };
            pnl.Controls.AddRange(new Control[] { lblTit, lblVal });
            return pnl;
        }
    }
}
