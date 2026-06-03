using ClubDeportivo.Models;
using PdfSharp.Drawing;
using PdfSharp.Pdf;

namespace ClubDeportivo.Helpers
{
    public static class CarnetPdfGenerator
    {
        // ID-1 card standard: 85.6 × 54 mm
        private static readonly XUnit CardW = XUnit.FromMillimeter(85.6);
        private static readonly XUnit CardH = XUnit.FromMillimeter(54);

        public static string Generar(Socio s)
        {
            System.Text.Encoding.RegisterProvider(System.Text.CodePagesEncodingProvider.Instance);

            using var doc = new PdfDocument();
            doc.Info.Title   = $"Carnet — {s.NombreCompleto}";
            doc.Info.Subject = "Carnet de Socio - Club Deportivo";

            var page = doc.AddPage();
            page.Width  = CardW;
            page.Height = CardH;

            using var gfx = XGraphics.FromPdfPage(page);
            DibujarCarnet(gfx, s, page.Width.Point, page.Height.Point);

            var ruta = Path.Combine(Path.GetTempPath(), $"Carnet_{s.NumeroCarnet}.pdf");
            doc.Save(ruta);
            return ruta;
        }

        private static void DibujarCarnet(XGraphics gfx, Socio s, double w, double h)
        {
            // ── Paleta de colores ──────────────────────────────────────────────
            var azulOscuro  = XColor.FromArgb(13,  71, 161);
            var azulMedio   = XColor.FromArgb(25, 118, 210);
            var verde       = XColor.FromArgb(46, 125,  50);
            var rojo        = XColor.FromArgb(198,  40,  40);
            var gris        = XColor.FromArgb(100, 100, 100);

            // ── Fondo blanco + borde ───────────────────────────────────────────
            gfx.DrawRectangle(XBrushes.White, 0, 0, w, h);
            gfx.DrawRectangle(new XPen(azulOscuro, 1.5), 0, 0, w, h);

            // ── Encabezado azul ────────────────────────────────────────────────
            double headerH = h * 0.30;
            gfx.DrawRectangle(new XSolidBrush(azulOscuro), 0, 0, w, headerH);

            var fntClub   = new XFont("Arial", 8.5, XFontStyleEx.Bold);
            var fntSubtit = new XFont("Arial", 5.5, XFontStyleEx.Regular);

            gfx.DrawString("CLUB DEPORTIVO",
                fntClub, XBrushes.White,
                new XRect(0, 3, w, headerH * 0.55),
                XStringFormats.TopCenter);

            gfx.DrawString("Carnet de Socio",
                fntSubtit, new XSolidBrush(XColor.FromArgb(180, 210, 255)),
                new XRect(0, headerH * 0.52, w, headerH * 0.45),
                XStringFormats.TopCenter);

            // ── Banda de acento inferior del encabezado ────────────────────────
            gfx.DrawRectangle(new XSolidBrush(azulMedio), 0, headerH, w, 2);

            // ── Cuerpo ─────────────────────────────────────────────────────────
            double bodyY = headerH + 6;
            double marginL = 7;

            // Número de carnet centrado y prominente
            var fntNumero = new XFont("Arial", 8, XFontStyleEx.Bold);
            gfx.DrawString(s.NumeroCarnet,
                fntNumero, new XSolidBrush(azulOscuro),
                new XRect(0, bodyY, w, 12),
                XStringFormats.TopCenter);
            bodyY += 14;

            // Campos
            var fntLabel = new XFont("Arial", 4.8, XFontStyleEx.Bold);
            var fntValor = new XFont("Arial", 5.8, XFontStyleEx.Regular);
            var bGris    = new XSolidBrush(gris);
            var bNegro   = XBrushes.Black;
            double lineH = 9.5;
            double colLabel = marginL;
            double colValor = marginL + 25;

            void Campo(string label, string valor, XBrush valorBrush)
            {
                gfx.DrawString(label, fntLabel, bGris, colLabel, bodyY + 4.5);
                gfx.DrawString(valor, fntValor, valorBrush, colValor, bodyY + 4.5);
                bodyY += lineH;
            }

            Campo("NOMBRE:",  TruncAt(s.NombreCompleto, 26), bNegro);
            Campo("DNI:",     s.DNI,                         bNegro);
            Campo("VENCE:",   s.FechaVencimientoCuota.ToString("dd/MM/yyyy"), bNegro);

            // Estado
            bool activo       = s.PuedeRealizarActividades;
            var  colorEstado  = activo ? verde : rojo;
            var  textoEstado  = activo ? "ACTIVO" : "INACTIVO";
            Campo("ESTADO:", textoEstado, new XSolidBrush(colorEstado));

            // ── Franja inferior ────────────────────────────────────────────────
            double footerH = h * 0.10;
            gfx.DrawRectangle(new XSolidBrush(azulOscuro), 0, h - footerH, w, footerH);
            var fntFecha = new XFont("Arial", 4.5, XFontStyleEx.Regular);
            gfx.DrawString($"Emitido: {DateTime.Today:dd/MM/yyyy}",
                fntFecha, XBrushes.White,
                new XRect(4, h - footerH, w / 2, footerH),
                XStringFormats.CenterLeft);
            gfx.DrawString("clubdeportivo.com.ar",
                fntFecha, new XSolidBrush(XColor.FromArgb(160, 200, 255)),
                new XRect(0, h - footerH, w - 4, footerH),
                XStringFormats.CenterRight);
        }

        private static string TruncAt(string text, int max) =>
            text.Length > max ? text[..max] + "…" : text;
    }
}
