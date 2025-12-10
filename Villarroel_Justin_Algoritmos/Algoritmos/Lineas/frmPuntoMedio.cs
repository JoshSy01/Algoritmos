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
    public partial class frmPuntoMedio : Form
    {
        // Tamaño de cada cuadrito en píxeles
        private const int cellSize = 5;

        coordenada inicio = new coordenada();
        coordenada fin = new coordenada();

        CPuntoMedio puntoMedio = new CPuntoMedio();
        List<coordenada> puntosLinea = new List<coordenada>();

        int indiceActual = 0;       // índice del último punto dibujado
        bool lineaCalculada = false;

        public frmPuntoMedio()
        {
            InitializeComponent();
            picPuntoMedio.BackColor = Color.White;
            picPuntoMedio.Paint += picPuntoMedio_Paint;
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
            int maxXUnits = (picPuntoMedio.Width - 1) / cellSize;
            int maxYUnits = (picPuntoMedio.Height - 1) / cellSize;

            // VALIDACIÓN: dentro de la cuadrícula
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

            // Guardar en UNIDADES
            inicio.x = xi;
            inicio.y = yi;
            fin.x = xf;
            fin.y = yf;

            // Calcular puntos con el algoritmo del punto medio
            puntosLinea = puntoMedio.AlgoritmoLinea(inicio, fin);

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

            indiceActual = 0;
            lineaCalculada = true;

            // Limpiar último punto mostrado
            txtX.Text = "";
            txtY.Text = "";

            return true;
        }

        private void ActualizarUltimoPunto()
        {
            if (puntosLinea == null || puntosLinea.Count == 0 || indiceActual <= 0)
            {
                txtX.Text = "";
                txtY.Text = "";
                return;
            }

            var p = puntosLinea[indiceActual - 1]; // último graficado

            txtX.Text = p.x.ToString();  // unidades X
            txtY.Text = p.y.ToString();  // unidades Y
        }


        private void btnGraficar_Click(object sender, EventArgs e)
        {
            lineaCalculada = false;

            if (!CalcularLineaDesdeTextBoxes())
                return;

            // Mostrar TODOS los puntos
            indiceActual = puntosLinea.Count;

            picPuntoMedio.Invalidate();
            ActualizarUltimoPunto();
        }

        private void btnSiguiente_Click(object sender, EventArgs e)
        {
            if (!lineaCalculada)
            {
                if (!CalcularLineaDesdeTextBoxes())
                    return;
            }

            if (indiceActual < puntosLinea.Count)
            {
                indiceActual++;
                picPuntoMedio.Invalidate();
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

        private void btnReset_Click(object sender, EventArgs e)
        {
            lineaCalculada = false;
            puntosLinea.Clear();
            indiceActual = 0;

            txtX.Text = "";
            txtY.Text = "";

            picPuntoMedio.Invalidate();
        }

        private void picPuntoMedio_Paint(object sender, PaintEventArgs e)
        {
            e.Graphics.Clear(Color.White);

            // Cuadrícula gris
            puntoMedio.DrawGrid(e.Graphics, picPuntoMedio.ClientRectangle, cellSize);

            // Dibuja la línea (en unidades), escalada a píxeles, hasta "indiceActual"
            if (lineaCalculada && puntosLinea != null && puntosLinea.Count > 0)
            {
                puntoMedio.DrawLineEscalada(
                    e.Graphics,
                    puntosLinea,
                    indiceActual,
                    cellSize,
                    picPuntoMedio.Height
                );
            }
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
