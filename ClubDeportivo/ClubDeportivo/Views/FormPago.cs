using ClubDeportivo.Controllers;
using ClubDeportivo.Helpers;
using ClubDeportivo.Models;

namespace ClubDeportivo.Views
{
    public class FormPago : Form
    {
        // ── Resultado expuesto al llamador ────────────────────────────────────
        public Promocion?          PromocionSeleccionada { get; private set; }
        public decimal             MontoBase             { get; private set; }
        public decimal             MontoFinal            { get; private set; }
        public DetallePagoTarjeta? Tarjeta               { get; private set; }

        // ── Controles ─────────────────────────────────────────────────────────
        private NumericUpDown  nudMonto     = null!;
        private ComboBox       cboPromocion = null!;
        private Panel          pnlTarjeta   = null!;
        private TextBox        txtUltimos4  = null!;
        private TextBox        txtTitular   = null!;
        private TextBox        txtVto       = null!;
        private Label          lblMarcaVal  = null!;
        private Label          lblCuotasVal = null!;
        private Label          lblBase      = null!;
        private Label          lblAjuste    = null!;
        private Label          lblTotal     = null!;
        private Label          lblCuota     = null!;

        private readonly PromocionController _ctrl;
        private readonly List<Promocion>     _promociones;
        private readonly Persona             _persona;
        private readonly Actividad           _actividad;
        private readonly decimal             _montoInicial;
        private readonly string              _concepto;

        public FormPago(Persona persona, Actividad actividad, List<Promocion> promociones,
                        decimal montoInicial = 0, string concepto = "Inscripción")
        {
            _persona      = persona;
            _actividad    = actividad;
            _promociones  = promociones;
            _montoInicial = montoInicial;
            _concepto     = concepto;
            _ctrl         = new PromocionController();

            InicializarComponentes();
            RecalcularTotales();
        }

        private void InicializarComponentes()
        {
            this.Text            = $"Proceso de Pago — {_concepto}";
            this.ClientSize      = new Size(500, 500);
            this.StartPosition   = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox     = false;
            this.Font            = new Font("Segoe UI", 9.5f);
            this.BackColor       = UIHelper.ColorFondoPanel;

            int x = 20, y = 16, w = 460;

            // ── Header ────────────────────────────────────────────────────────
            var pnlHeader = new Panel
            {
                Bounds    = new Rectangle(0, 0, 500, 64),
                BackColor = UIHelper.ColorPrimario,
            };
            pnlHeader.Controls.Add(new Label
            {
                Text      = $"  {_persona.NombreCompleto}",
                ForeColor = Color.White,
                Font      = new Font("Segoe UI", 11f, FontStyle.Bold),
                Bounds    = new Rectangle(10, 8, 480, 24),
            });
            pnlHeader.Controls.Add(new Label
            {
                Text      = $"  Actividad: {_actividad.Nombre}  |  {_actividad.Horario}",
                ForeColor = Color.FromArgb(200, 230, 255),
                Font      = new Font("Segoe UI", 9f),
                Bounds    = new Rectangle(10, 36, 480, 20),
            });
            this.Controls.Add(pnlHeader);
            y = 80;

            // ── Monto base ────────────────────────────────────────────────────
            AgregarLabel("Monto inscripción ($):", x, y, 200);
            nudMonto = new NumericUpDown
            {
                Bounds       = new Rectangle(x, y + 22, 180, 28),
                Minimum      = 0,
                Maximum      = 9999999,
                DecimalPlaces= 2,
                Value        = _montoInicial > 0 ? _montoInicial : 5000,
                Font         = new Font("Segoe UI", 11f),
            };
            nudMonto.ValueChanged += (_, _) => RecalcularTotales();
            this.Controls.Add(nudMonto);
            y += 62;

            // ── Promoción ─────────────────────────────────────────────────────
            AgregarLabel("Forma de pago / Promoción:", x, y, w);
            cboPromocion = new ComboBox
            {
                Bounds        = new Rectangle(x, y + 22, w, 28),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font          = new Font("Segoe UI", 10f),
            };
            foreach (var p in _promociones)
                cboPromocion.Items.Add(new PromocionItem(p));
            if (cboPromocion.Items.Count > 0) cboPromocion.SelectedIndex = 0;
            cboPromocion.SelectedIndexChanged += (_, _) => { ActualizarPanelTarjeta(); RecalcularTotales(); };
            this.Controls.Add(cboPromocion);
            y += 62;

            // ── Panel tarjeta ─────────────────────────────────────────────────
            pnlTarjeta = new Panel
            {
                Bounds    = new Rectangle(x, y, w, 108),
                BackColor = Color.FromArgb(235, 240, 250),
                BorderStyle = BorderStyle.FixedSingle,
            };

            pnlTarjeta.Controls.Add(LabelPanel("Marca:", 10, 8, 80));
            lblMarcaVal = LabelPanel("—", 95, 8, 150);
            pnlTarjeta.Controls.Add(lblMarcaVal);

            pnlTarjeta.Controls.Add(LabelPanel("Cuotas:", 260, 8, 80));
            lblCuotasVal = LabelPanel("—", 340, 8, 100);
            pnlTarjeta.Controls.Add(lblCuotasVal);

            pnlTarjeta.Controls.Add(LabelPanel("Últimos 4 dígitos:", 10, 36, 140));
            txtUltimos4 = new TextBox { Bounds = new Rectangle(155, 32, 70, 24), MaxLength = 4 };
            pnlTarjeta.Controls.Add(txtUltimos4);

            pnlTarjeta.Controls.Add(LabelPanel("Vto. (MM/AA):", 240, 36, 110));
            txtVto = new TextBox { Bounds = new Rectangle(355, 32, 70, 24), MaxLength = 5, PlaceholderText = "MM/AA" };
            pnlTarjeta.Controls.Add(txtVto);

            pnlTarjeta.Controls.Add(LabelPanel("Titular:", 10, 72, 60));
            txtTitular = new TextBox { Bounds = new Rectangle(75, 68, 365, 24) };
            pnlTarjeta.Controls.Add(txtTitular);

            this.Controls.Add(pnlTarjeta);
            y += 120;

            // ── Resumen de pago ───────────────────────────────────────────────
            var pnlResumen = new Panel
            {
                Bounds      = new Rectangle(x, y, w, 100),
                BackColor   = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
            };

            lblBase   = ResumenLabel("Monto base:",   10, 10, 220, Color.DimGray);
            lblAjuste = ResumenLabel("Ajuste:",        10, 34, 220, Color.DimGray);
            lblTotal  = ResumenLabel("TOTAL:",         10, 58, 220, UIHelper.ColorPrimario, bold: true, fontSize: 12f);
            lblCuota  = ResumenLabel("Por cuota:",    10, 80, 220, UIHelper.ColorAcento);
            pnlResumen.Controls.AddRange(new Control[] { lblBase, lblAjuste, lblTotal, lblCuota });
            this.Controls.Add(pnlResumen);
            y += 112;

            // ── Botones ───────────────────────────────────────────────────────
            var btnOk = UIHelper.CrearBoton("Confirmar Pago", UIHelper.ColorExito, BtnConfirmar_Click);
            btnOk.Bounds = new Rectangle(240, y, 150, 38);
            var btnCancel = UIHelper.CrearBoton("Cancelar", Color.Gray, (_, _) => DialogResult = DialogResult.Cancel);
            btnCancel.Bounds = new Rectangle(400, y, 80, 38);
            this.Controls.AddRange(new Control[] { btnOk, btnCancel });

            ActualizarPanelTarjeta();
        }

        // ── Lógica dinámica ───────────────────────────────────────────────────

        private void ActualizarPanelTarjeta()
        {
            var promo = PromocionActual();
            if (promo == null) { pnlTarjeta.Visible = false; return; }

            pnlTarjeta.Visible   = promo.EsTarjeta;
            lblMarcaVal.Text     = promo.MarcaTarjeta;
            lblCuotasVal.Text    = promo.Cuotas == 1 ? "1 pago" : $"{promo.Cuotas} cuotas";
        }

        private void RecalcularTotales()
        {
            decimal montoBase = nudMonto.Value;
            var promo = PromocionActual();

            if (promo == null)
            {
                lblBase.Text   = $"Monto base:   ${montoBase:N2}";
                lblAjuste.Text = "Ajuste:        —";
                lblTotal.Text  = $"TOTAL:         ${montoBase:N2}";
                lblCuota.Text  = "";
                return;
            }

            decimal total  = _ctrl.CalcularTotal(montoBase, promo);
            decimal ajuste = total - montoBase;

            lblBase.Text = $"Monto base:   ${montoBase:N2}";

            if (promo.Descuento > 0)
                lblAjuste.Text = $"Descuento {promo.Descuento:N0}%:  -${Math.Abs(ajuste):N2}";
            else if (promo.TasaInteres > 0)
                lblAjuste.Text = $"Interés {promo.TasaInteres:N1}%:   +${ajuste:N2}";
            else
                lblAjuste.Text = "Ajuste:        Sin ajuste";

            lblTotal.Text = $"TOTAL:         ${total:N2}";

            if (promo.MedioPago == MedioPago.Credito && promo.Cuotas > 1)
            {
                decimal porCuota = _ctrl.MontoPorCuota(total, promo.Cuotas);
                lblCuota.Text = $"Por cuota ({promo.Cuotas}x):  ${porCuota:N2}";
                lblCuota.Visible = true;
            }
            else
            {
                lblCuota.Visible = false;
            }
        }

        private Promocion? PromocionActual() =>
            cboPromocion.SelectedItem is PromocionItem pi ? pi.Promo : null;

        // ── Confirmar ─────────────────────────────────────────────────────────
        private void BtnConfirmar_Click(object? sender, EventArgs e)
        {
            var promo = PromocionActual();
            if (promo == null) { UIHelper.MostrarError("Seleccione una forma de pago."); return; }

            if (promo.EsTarjeta)
            {
                if (txtUltimos4.Text.Trim().Length != 4 || !txtUltimos4.Text.Trim().All(char.IsDigit))
                { UIHelper.MostrarError("Ingrese los últimos 4 dígitos de la tarjeta (numérico)."); return; }
                if (string.IsNullOrWhiteSpace(txtTitular.Text))
                { UIHelper.MostrarError("Ingrese el nombre del titular de la tarjeta."); return; }
                if (!System.Text.RegularExpressions.Regex.IsMatch(txtVto.Text.Trim(), @"^\d{2}/\d{2}$"))
                { UIHelper.MostrarError("El vencimiento debe tener formato MM/AA."); return; }
            }

            PromocionSeleccionada = promo;
            MontoBase             = nudMonto.Value;
            MontoFinal            = _ctrl.CalcularTotal(MontoBase, promo);

            if (promo.EsTarjeta)
            {
                Tarjeta = new DetallePagoTarjeta
                {
                    Ultimos4           = txtUltimos4.Text.Trim(),
                    NombreTitular      = txtTitular.Text.Trim(),
                    VencimientoTarjeta = txtVto.Text.Trim(),
                    MarcaTarjeta       = promo.MarcaTarjeta,
                    Cuotas             = promo.Cuotas,
                };
            }

            DialogResult = DialogResult.OK;
        }

        // ── Helpers de UI ─────────────────────────────────────────────────────
        private void AgregarLabel(string texto, int x, int y, int w)
        {
            this.Controls.Add(new Label
            {
                Text      = texto,
                Bounds    = new Rectangle(x, y, w, 20),
                ForeColor = Color.FromArgb(55, 71, 79),
                Font      = new Font("Segoe UI", 9f, FontStyle.Bold),
            });
        }

        private static Label LabelPanel(string texto, int x, int y, int w)
        {
            return new Label
            {
                Text      = texto,
                Bounds    = new Rectangle(x, y, w, 20),
                ForeColor = Color.FromArgb(80, 80, 80),
                Font      = new Font("Segoe UI", 9f),
            };
        }

        private static Label ResumenLabel(string texto, int x, int y, int w,
            Color color, bool bold = false, float fontSize = 9.5f)
        {
            return new Label
            {
                Text      = texto,
                Bounds    = new Rectangle(x, y, 440, 22),
                ForeColor = color,
                Font      = new Font("Segoe UI", fontSize, bold ? FontStyle.Bold : FontStyle.Regular),
            };
        }

        // ── Wrapper para el ComboBox ──────────────────────────────────────────
        private sealed class PromocionItem
        {
            public Promocion Promo { get; }
            public PromocionItem(Promocion p) => Promo = p;
            public override string ToString() => Promo.Descripcion;
        }
    }
}
