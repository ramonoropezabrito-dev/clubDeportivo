using ClubDeportivo.Controllers;
using ClubDeportivo.Helpers;

namespace ClubDeportivo.Views
{
    public class FormPrincipal : Form
    {
        private Panel pnlSidebar = null!;
        private Panel pnlContenido = null!;
        private Panel pnlHeader = null!;
        private Label lblTitulo = null!;

        public FormPrincipal()
        {
            InicializarComponentes();
            this.FormClosed += FormPrincipal_FormClosed;
        }

        private void InicializarComponentes()
        {
            this.Text = "Club Deportivo - Sistema de Gestión";
            this.Size = new Size(1280, 800);
            this.MinimumSize = new Size(1024, 600);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = UIHelper.ColorFondoPanel;
            this.Font = new Font("Segoe UI", 9f);

            ConstruirHeader();
            ConstruirContenido();
            ConstruirSidebar();

            // Mostrar dashboard al iniciar
            MostrarPanel(new PanelDashboard());
            MarcarBotonActivo((Button)pnlSidebar.Controls[0]);
        }

        private void ConstruirHeader()
        {
            pnlHeader = new Panel
            {
                Dock = DockStyle.Top,
                Height = 58,
                BackColor = UIHelper.ColorPrimario,
                Padding = new Padding(16, 0, 16, 0),
            };

            var lblNombre = new Label
            {
                Text = "⚽  CLUB DEPORTIVO",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 15f, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(16, 14),
            };

            lblTitulo = new Label
            {
                Text = "",
                ForeColor = Color.FromArgb(200, 230, 255),
                Font = new Font("Segoe UI", 10f),
                AutoSize = true,
                Location = new Point(260, 20),
            };

            var lblFecha = new Label
            {
                Text = DateTime.Today.ToString("dddd dd 'de' MMMM 'de' yyyy", new System.Globalization.CultureInfo("es-AR")),
                ForeColor = Color.FromArgb(180, 210, 255),
                Font = new Font("Segoe UI", 9f),
                AutoSize = true,
                Anchor = AnchorStyles.Right | AnchorStyles.Top,
            };
            lblFecha.Location = new Point(pnlHeader.Width - lblFecha.PreferredWidth - 20, 20);

            var lblUsuario = new Label
            {
                Text = $"{Sesion.Perfil} · {Sesion.Nombre}",
                ForeColor = Color.FromArgb(220, 235, 255),
                Font = new Font("Segoe UI", 9f, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(680, 18)
            };
            pnlHeader.Controls.AddRange(new Control[]
                {
                    lblNombre,
                    lblTitulo,
                    lblFecha,
                    lblUsuario
                });

            this.Controls.Add(pnlHeader);
        }

        private void FormPrincipal_FormClosed(object? sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }

        private void ConstruirSidebar()
        {
            pnlSidebar = new Panel
            {
                Dock = DockStyle.Left,
                Width = 210,
                BackColor = Color.FromArgb(21, 50, 100),
                Padding = new Padding(0, 8, 0, 0),
            };

            var opciones = new (string icono, string texto, Action accion)[]
            {
                ("", "Dashboard",              () => MostrarPanel(new PanelDashboard())),
                ("", "Registro Socios",        () => MostrarPanel(new PanelSocios())),
                ("", "Registro No Socios",     () => MostrarPanel(new PanelNoSocios())),
                ("", "Cobro de Cuota",         () => MostrarPanel(new PanelCuotas())),
               // ("", "Emisión de Carnet",      () => MostrarPanel(new PanelCarnet())),
                ("", "Vencimientos del Día",   () => MostrarPanel(new PanelVencimientos())),
                ("", "Inscripción Actividades",() => MostrarPanel(new PanelInscripciones())),
                ("", "Profesores",             () => MostrarPanel(new PanelProfesores())),
                ("", "Actividades",            () => MostrarPanel(new PanelActividades())),
                ("", "Asistencia",             () => MostrarPanel(new PanelAsistencias())),
                ("", "Nutrición",              () => MostrarPanel(new PanelNutricion())),
                ("", "Reportes",               () => MostrarPanel(new PanelReportes())),
            };

            int y = 20;
            foreach (var (icono, texto, accion) in opciones)
            {
                var btn = new Button
                {
                    Text = $"  {icono}  {texto}",
                    Bounds = new Rectangle(0, y, 210, 44),
                    TextAlign = ContentAlignment.MiddleLeft,
                    FlatStyle = FlatStyle.Flat,
                    BackColor = Color.Transparent,
                    ForeColor = Color.FromArgb(200, 225, 255),
                    Font = new Font("Segoe UI", 10f),
                    Cursor = Cursors.Hand,
                    Padding = new Padding(10, 0, 0, 0),
                };
                btn.FlatAppearance.BorderSize = 0;
                btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(40, 80, 150);
                var capturedAccion = accion;
                btn.Click += (_, _) =>{MarcarBotonActivo(btn);capturedAccion();};
                pnlSidebar.Controls.Add(btn);
                y += 46;
            }

            // Versión al pie
            var lblVer = new Label
            {
                Text = "v1.0.0 — 2026",
                ForeColor = Color.FromArgb(120, 150, 210),
                Font = new Font("Segoe UI", 8f),
                Dock = DockStyle.Bottom,
                TextAlign = ContentAlignment.MiddleCenter,
                Height = 35,
            };

            var btnCerrarSesion = new Button
            {
                Text = "Cerrar sesión",
                Dock = DockStyle.Bottom,
                Height = 48,
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(25, 50, 100),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10f),
                Cursor = Cursors.Hand,
            };

            btnCerrarSesion.FlatAppearance.BorderSize = 0;
            btnCerrarSesion.FlatAppearance.MouseOverBackColor = Color.FromArgb(40, 80, 150);

            btnCerrarSesion.Click += (_, _) => CerrarSesion();

            pnlSidebar.Controls.Add(btnCerrarSesion);
            pnlSidebar.Controls.Add(lblVer);

            this.Controls.Add(pnlSidebar);
        }

        private void ConstruirContenido()
        {
            pnlContenido = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = UIHelper.ColorFondoPanel,
                Padding = new Padding(16),
                AutoScroll = true
            };
            this.Controls.Add(pnlContenido);
        }

        private void InitializeComponent()
        {
            SuspendLayout();
            // 
            // FormPrincipal
            // 
            ClientSize = new Size(282, 253);
            Name = "FormPrincipal";
            ResumeLayout(false);

        }

        private void MostrarPanel(UserControl panel)
        {
            pnlContenido.Controls.Clear();
            panel.Dock = DockStyle.Fill;
            pnlContenido.Controls.Add(panel);
            lblTitulo.Text = "›  " + panel.Tag?.ToString();
        }

        private void MarcarBotonActivo(Button botonActivo)
        {
            foreach (Control control in pnlSidebar.Controls)
            {
                if (control is Button btn)
                {
                    btn.BackColor = Color.Transparent;
                    btn.ForeColor = Color.FromArgb(200, 225, 255);
                }
            }

            botonActivo.BackColor = Color.FromArgb(40, 80, 150);
            botonActivo.ForeColor = Color.White;
        }

        private void CerrarSesion()
        {
            if (MessageBox.Show(
                "¿Desea cerrar sesión?",
                "Cerrar sesión",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question) == DialogResult.Yes)
            {
                this.FormClosed -= FormPrincipal_FormClosed;

                Owner?.Show();

                this.Close();
            }
        }
    }
}
