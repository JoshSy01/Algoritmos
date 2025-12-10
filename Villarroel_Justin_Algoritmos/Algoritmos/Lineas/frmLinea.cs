using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Algoritmos
{
    public partial class frmLinea : Form
    {
        // Tamaño de cada cuadrito en pixeles
        private const int cellSize = 5;

        coordenada inicio = new coordenada();
        coordenada fin = new coordenada();

        CLinea linea = new CLinea();
        List<coordenada> puntosLinea = new List<coordenada>();
        int indiceActual = 0;
        bool lineaCalculada = false;

        public frmLinea()
        {
            InitializeComponent();
            picLinea.BackColor = Color.White;
            // Asociamos el evento Paint del PictureBox
            picLinea.Paint += picLinea_Paint;

        }

        private bool CalcularLineaDesdeTextBoxes()
        {
            int xi, yi, xf, yf;

            // VALIDACIÓN: solo enteros
            if (!int.TryParse(txtXi.Text, out xi) ||
                !int.TryParse(txtYi.Text, out yi) ||
                !int.TryParse(txtXf.Text, out xf) ||
                !int.TryParse(txtYf.Text, out yf))
            {
                MessageBox.Show(
                    "Ingresa solo números enteros (sin letras ni símbolos).",
                    "Error de entrada",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
                return false;
            }

            // VALIDACIÓN: no negativos
            if (xi < 0 || yi < 0 || xf < 0 || yf < 0)
            {
                MessageBox.Show(
                    "Los valores no pueden ser negativos.",
                    "Error de entrada",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
                return false;
            }

            // Máximas UNIDADES que caben en el PictureBox
            int maxXUnits = (picLinea.Width - 1) / cellSize;
            int maxYUnits = (picLinea.Height - 1) / cellSize;

            // VALIDACIÓN: que entren en la cuadrícula
            if (xi > maxXUnits || xf > maxXUnits ||
                yi > maxYUnits || yf > maxYUnits)
            {
                MessageBox.Show(
                    $"Los valores están en UNIDADES de cuadrícula.\n\n" +
                    $"Máximo X: 0 a {maxXUnits}\n" +
                    $"Máximo Y: 0 a {maxYUnits}",
                    "Fuera de rango",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return false;
            }

            // Guardamos en UNIDADES
            inicio.x = xi;
            inicio.y = yi;
            fin.x = xf;
            fin.y = yf;

            // Calculamos los puntos de la línea en UNIDADES
            puntosLinea = linea.AlgoritmoLinea(inicio, fin);

            if (puntosLinea == null || puntosLinea.Count == 0)
            {
                MessageBox.Show(
                    "No se pudieron calcular los puntos de la línea.",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
                return false;
            }

            // Reiniciamos el índice y marcamos como calculada
            indiceActual = 0;
            lineaCalculada = true;

            return true;
        }

        private void lbXf_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void lbFin_Click(object sender, EventArgs e)
        {

        }

        private void btnGraficar_Click(object sender, EventArgs e)
        {
            // Si no se ha calculado la línea o quieres recalcular al cambiar datos
            // puedes forzar siempre el cálculo:
            lineaCalculada = false;

            if (!CalcularLineaDesdeTextBoxes())
                return;

            // Mostrar TODOS los puntos de una vez
            indiceActual = puntosLinea.Count;

            // Forzar repintado
            picLinea.Invalidate();
        }

        private void picLinea_Paint(object sender, PaintEventArgs e)
        {
            e.Graphics.Clear(Color.White);

            // Cuadrícula gris con el mismo cellSize
            linea.DrawGrid(e.Graphics, picLinea.ClientRectangle, cellSize);

            // Dibuja la línea en unidades, pero escalada a pixeles
            if (lineaCalculada && puntosLinea != null && puntosLinea.Count > 0)
            {
                linea.DrawLineEscalada(e.Graphics, puntosLinea, indiceActual, cellSize, picLinea.Height);
            }
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            lineaCalculada = false;
            puntosLinea.Clear();
            indiceActual = 0;
            txtX.Text = "";
            txtY.Text = "";
            picLinea.Invalidate();

        }

        private void picLinea_Click(object sender, EventArgs e)
        {

        }

        private void btnSiguiente_Click(object sender, EventArgs e)
        {
            // Si aún no se ha calculado la línea, la calculamos
            if (!lineaCalculada)
            {
                if (!CalcularLineaDesdeTextBoxes())
                    return;
            }

            // Dibujar un punto más cada vez que se presiona
            if (indiceActual < puntosLinea.Count)
            {
                indiceActual++;
                picLinea.Invalidate();
                ActualizarUltimoPunto();
            }
            else
            {
                MessageBox.Show(
                    "Ya se han graficado todos los puntos de la línea.",
                    "Información",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
        }

        private void ActualizarUltimoPunto()
        {
            if (puntosLinea == null || puntosLinea.Count == 0 || indiceActual <= 0)
            {
                txtX.Text = "";
                txtY.Text = "";
                return;
            }

            // El último punto graficado es puntosLinea[indiceActual - 1]
            var p = puntosLinea[indiceActual - 1];

            txtX.Text = p.x.ToString();
            txtY.Text = p.y.ToString();
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
