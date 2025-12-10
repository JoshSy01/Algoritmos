using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Algoritmos.Curvas
{
    public partial class frmElipse : Form
    {
        CElipse circ = new CElipse();
        coordenada centro = new coordenada(0,0);

        public frmElipse()
        {
            InitializeComponent();
        }

        private void btnGraficar_Click(object sender, EventArgs e)
        {
            // Validar entrada 
            if (!int.TryParse(txtRadio.Text, out int radio) || radio <= 0 || !int.TryParse(txtXi.Text, out centro.x) || centro.x <= 0 || !int.TryParse(txtYi.Text, out centro.y) || centro.y <= 0 || !int.TryParse(txtRadio2.Text, out int radio2) || radio2 <= 0)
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
            circ.AlgoritmoElipse(radio, radio2, centro, picCirculo);
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            picCirculo.Refresh();
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
