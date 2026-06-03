namespace ClubDeportivo.Helpers
{
    public static class UIHelper
    {
        // Colores del sistema
        public static readonly Color ColorPrimario = Color.FromArgb(13, 71, 161);       // Azul oscuro
        public static readonly Color ColorSecundario = Color.FromArgb(25, 118, 210);    // Azul medio
        public static readonly Color ColorAcento = Color.FromArgb(255, 152, 0);         // Naranja
        public static readonly Color ColorExito = Color.FromArgb(46, 125, 50);          // Verde
        public static readonly Color ColorPeligro = Color.FromArgb(198, 40, 40);        // Rojo
        public static readonly Color ColorAdvertencia = Color.FromArgb(245, 127, 23);   // Amarillo
        public static readonly Color ColorFondoPanel = Color.FromArgb(245, 247, 250);
        public static readonly Color ColorFondoTarjeta = Color.White;

        public static Button CrearBoton(string texto, Color color, EventHandler click)
        {
            var btn = new Button
            {
                Text = texto,
                BackColor = color,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9f, FontStyle.Bold),
                Height = 36,
                Cursor = Cursors.Hand,
                Padding = new Padding(8, 0, 8, 0),
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.Click += click;
            return btn;
        }

        public static Label CrearEtiquetaTitulo(string texto)
        {
            return new Label
            {
                Text = texto,
                Font = new Font("Segoe UI", 13f, FontStyle.Bold),
                ForeColor = ColorPrimario,
                AutoSize = true,
            };
        }

        public static DataGridView CrearGrilla()
        {
            var dgv = new DataGridView
            {
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                BorderStyle = BorderStyle.None,
                BackgroundColor = Color.White,
                RowHeadersVisible = false,
                Font = new Font("Segoe UI", 9f),
                GridColor = Color.FromArgb(224, 224, 224),
            };
            dgv.ColumnHeadersDefaultCellStyle.BackColor = ColorPrimario;
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
            dgv.ColumnHeadersHeight = 36;
            dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 249, 252);
            dgv.DefaultCellStyle.SelectionBackColor = ColorSecundario;
            dgv.DefaultCellStyle.SelectionForeColor = Color.White;
            return dgv;
        }

        public static void MostrarExito(string mensaje) =>
            MessageBox.Show(mensaje, "Operación exitosa", MessageBoxButtons.OK, MessageBoxIcon.Information);

        public static void MostrarError(string mensaje) =>
            MessageBox.Show(mensaje, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

        public static bool Confirmar(string mensaje) =>
            MessageBox.Show(mensaje, "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;
    }

    public static class Sesion
    {
        public static int Id { get; set; }
        public static string Usuario { get; set; } = "";
        public static string Nombre { get; set; } = "";
        public static string Perfil { get; set; } = "";

        public static void Limpiar()
        {
            Id = 0;
            Usuario = "";
            Nombre = "";
            Perfil = "";
        }
    }

    public static class Validaciones
    {
        public static bool EsDNIValido(string dni) =>
            !string.IsNullOrWhiteSpace(dni) && dni.All(char.IsDigit) && dni.Length >= 7 && dni.Length <= 8;

        public static bool EsEmailValido(string email) =>
            string.IsNullOrWhiteSpace(email) || email.Contains('@') && email.Contains('.');

        public static bool EsTelefonoValido(string tel) =>
            string.IsNullOrWhiteSpace(tel) || tel.Length >= 6;

        public static string? ValidarSocio(string nombre, string apellido, string dni, string email)
        {
            if (string.IsNullOrWhiteSpace(nombre)) return "El nombre es obligatorio.";
            if (string.IsNullOrWhiteSpace(apellido)) return "El apellido es obligatorio.";
            if (!EsDNIValido(dni)) return "El DNI ingresado no es válido (7-8 dígitos numéricos).";
            if (!EsEmailValido(email)) return "El email ingresado no es válido.";
            return null;
        }
    }
}
