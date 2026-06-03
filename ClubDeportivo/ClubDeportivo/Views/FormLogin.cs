using ClubDeportivo.Data;
using ClubDeportivo.Helpers;
using MySql.Data.MySqlClient;
using System.Data;

namespace ClubDeportivo.Views
{
    public class FormLogin : Form
    {
        private TextBox  txtUsuario   = null!;
        private TextBox  txtContrasena = null!;
        private Button   btnIngresar  = null!;
        private Label    lblError     = null!;

        public FormLogin()
        {
            InicializarComponentes();
        }

        private void InicializarComponentes()
        {
            this.Text             = "Club Deportivo — Iniciar Sesión";
            this.Size             = new Size(430, 400);
            this.StartPosition    = FormStartPosition.CenterScreen;
            this.FormBorderStyle  = FormBorderStyle.FixedSingle;
            this.MaximizeBox      = false;
            this.BackColor        = UIHelper.ColorFondoPanel;
            this.Font             = new Font("Segoe UI", 9f);

            // ── Header azul ───────────────────────────────────────────────
            var pnlHeader = new Panel
            {
                Dock      = DockStyle.Top,
                Height    = 80,
                BackColor = UIHelper.ColorPrimario
            };

            var lblTitulo = new Label
            {
                Text      = "  CLUB DEPORTIVO",
                ForeColor = Color.White,
                Font      = new Font("Segoe UI", 16f, FontStyle.Bold),
                AutoSize  = true,
                Location  = new Point(16, 12)
            };
            var lblSub = new Label
            {
                Text      = "  Sistema de Gestión",
                ForeColor = Color.FromArgb(200, 230, 255),
                Font      = new Font("Segoe UI", 9f),
                AutoSize  = true,
                Location  = new Point(18, 48)
            };
            pnlHeader.Controls.AddRange(new Control[] { lblTitulo, lblSub });
            this.Controls.Add(pnlHeader);

            // ── Campos del formulario ─────────────────────────────────────
            const int xL = 40, wInput = 340;
            int y = 108;


            txtUsuario = AgregarTextBox(xL, y + 24, wInput);

            txtUsuario.Text = "Usuario";
            txtUsuario.ForeColor = Color.Gray;

            txtUsuario.Enter += (s, e) =>
            {
                if (txtUsuario.Text == "Usuario")
                {
                    txtUsuario.Text = "";
                    txtUsuario.ForeColor = Color.Black;
                }
            };

            txtUsuario.Leave += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(txtUsuario.Text))
                {
                    txtUsuario.Text = "Usuario";
                    txtUsuario.ForeColor = Color.Gray;
                }
            };
            y += 60;


            txtContrasena = AgregarTextBox(xL, y + 24, wInput);

            txtContrasena.Text = "Contraseña";
            txtContrasena.ForeColor = Color.Gray;
            txtContrasena.UseSystemPasswordChar = false;

            txtContrasena.Enter += (s, e) =>
            {
                if (txtContrasena.Text == "Contraseña")
                {
                    txtContrasena.Text = "";
                    txtContrasena.ForeColor = Color.Black;
                    txtContrasena.UseSystemPasswordChar = true;
                }
            };

            txtContrasena.Leave += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(txtContrasena.Text))
                {
                    txtContrasena.UseSystemPasswordChar = false;
                    txtContrasena.Text = "Contraseña";
                    txtContrasena.ForeColor = Color.Gray;
                }
            };
            y += 60;

            lblError = new Label
            {
                Text      = "",
                ForeColor = UIHelper.ColorPeligro,
                Font      = new Font("Segoe UI", 9f, FontStyle.Italic),
                Location  = new Point(xL, y),
                Size      = new Size(wInput, 22),
            };
            this.Controls.Add(lblError);
            y += 28;

            btnIngresar = UIHelper.CrearBoton("Ingresar", UIHelper.ColorPrimario, btnIngresar_Click);
            btnIngresar.Bounds = new Rectangle(xL, y, wInput, 40);
            this.Controls.Add(btnIngresar);

            this.AcceptButton = btnIngresar;
        }

        // ── Evento botón Ingresar ─────────────────────────────────────────────
        private void btnIngresar_Click(object? sender, EventArgs e)
        {
            lblError.Text = "";

            if (string.IsNullOrWhiteSpace(txtUsuario.Text) ||
                string.IsNullOrWhiteSpace(txtContrasena.Text) ||
                txtUsuario.Text == "Usuario" ||
                txtContrasena.Text == "Contraseña")
            {
                lblError.Text = "Complete el usuario y la contraseña.";
                return;
            }

            var con = Conexion.getInstancia().CrearConcexion();

            var cmd = new MySqlCommand("sp_ValidarLogin", con)
            {
                CommandType = CommandType.StoredProcedure
            };
            cmd.Parameters.AddWithValue("@p_usuario",    txtUsuario.Text.Trim());
            cmd.Parameters.AddWithValue("@p_contrasena", txtContrasena.Text);

            try
            {
                con.Open();
                var dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    Sesion.Usuario = dr["usuario"].ToString() ?? "";
                    Sesion.Nombre = dr["nombre"].ToString() ?? "";
                    Sesion.Perfil = dr["perfil"].ToString() ?? "";
                    dr.Close();
                    var menu = new FormPrincipal();
                    menu.Owner = this;
                    menu.Show();
                   // lblError.Text = "Error de conexión a la base de datos.";
                    MessageBox.Show("Inicio de sesion exitoso",
                        $"Inicio autorizado",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                    this.Hide(); 
                }
                else
                {
                    dr.Close();
                    lblError.Text = "Usuario o contraseña incorrectos.";
                    txtContrasena.UseSystemPasswordChar = false;
                    txtContrasena.Text = "Contraseña";
                    txtContrasena.ForeColor = Color.Gray;
                    txtContrasena.Focus();
                }
            }
            catch (MySqlException ex)
            {
                //lblError.Text = "Error de conexión a la base de datos.";
                MessageBox.Show(
                    $"No se pudo conectar a MySQL:\n{ex.Message}\n\n" +
                    "Verifique que el servidor MySQL esté activo y que los datos " +
                    "en Data/Conexion.cs sean correctos.",
                    "Error de conexión",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                con.Close();
            }
        }

        // ── Helpers de construcción ───────────────────────────────────────────
        private Label AgregarLabel(string texto, int x, int y)
        {
            var lbl = new Label
            {
                Text     = texto,
                Location = new Point(x, y),
                AutoSize = true,
                ForeColor = Color.FromArgb(55, 71, 79),
                Font      = new Font("Segoe UI", 9f, FontStyle.Bold),
            };
            this.Controls.Add(lbl);
            return lbl;
        }

        private TextBox AgregarTextBox(int x, int y, int ancho)
        {
            var txt = new TextBox
            {
                Location = new Point(x, y),
                Width    = ancho,
                Height   = 28,
                Font     = new Font("Segoe UI", 10f),
            };
            this.Controls.Add(txt);
            return txt;
        }
    }
}
