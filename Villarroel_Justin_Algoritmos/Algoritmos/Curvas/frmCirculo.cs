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
    public partial class frmCirculo : Form
    {
        // Tamaño de cada cuadrito en píxeles
        private const int cellSize = 20;

        coordenada centro = new coordenada(0,0);

        CCirculo circ = new CCirculo();
        List<coordenada> puntosLinea = new List<coordenada>();

        int indiceActual = 0;       // último punto dibujado
        bool lineaCalculada = false;

        public frmCirculo()
        {
            InitializeComponent();
            picCirculo.BackColor = Color.White;
        }

        private void btnGraficar_Click(object sender, EventArgs e)
        {
            // Validar entrada
            if (!int.TryParse(txtRadio.Text, out int radio) || radio <= 0 || !int.TryParse(txtXi.Text, out centro.x ) || centro.x <= 0 || !int.TryParse(txtYi.Text, out centro.y) || centro.y <= 0)
            {
                MessageBox.Show(
                    "Por favor, ingrese un valor válido para el radio (entero positivo).",
                    "Entrada inválida",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }
            // Calcular puntos del círculo
            circ.AlgoritmoCirculo(radio, centro, picCirculo);

            
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            picCirculo.Refresh();
        }
    }
}
