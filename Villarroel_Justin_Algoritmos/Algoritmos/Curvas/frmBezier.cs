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
    public partial class frmBezier : Form
    {
        bool _firstPointSelected = false;
        bool _secondPointSelected = false;
        bool _thirdPointSelected = false;
        bool _fourthPointSelected = false;

        coordenada p1 = new coordenada();
        coordenada p2 = new coordenada();
        coordenada p3 = new coordenada();
        coordenada p4 = new coordenada();

        CBezier bezier = new CBezier();

        public frmBezier()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if(numPasos.Value < 1)
            {
                MessageBox.Show("El número de pasos debe ser al menos 1.");
                return;
            }
            if (!_firstPointSelected || !_secondPointSelected || !_thirdPointSelected)
            {
                MessageBox.Show("Por favor, selecciona los 3 puntos necesarios haciendo clic en el área de dibujo.");
                return;
            }
            bezier.AlgoritmoBezierCubico(p1, p2, p3, p4, (int)numPasos.Value, picCirculo);

        }

        private void picCirculo_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {


                if (!_firstPointSelected)
                {
                    p1.x = e.Location.X;
                    p1.y = e.Location.Y;
                    _firstPointSelected = true;
                }
                else if (!_secondPointSelected)
                {
                    p2.x = e.Location.X;
                    p2.y = e.Location.Y;
                    _secondPointSelected = true;

                    picCirculo.Invalidate();
                }
                else if (!_thirdPointSelected)
                {
                    p3.x = e.Location.X;
                    p3.y = e.Location.Y;
                    _thirdPointSelected = true;

                    picCirculo.Invalidate();

                }
                else if (!_fourthPointSelected)
                {
                    p4.x = e.Location.X;
                    p4.y = e.Location.Y;
                    _fourthPointSelected = true;
                    picCirculo.Invalidate();
                }
                else
                {
                    MessageBox.Show("Ya se han seleccionado los 4 puntos necesarios para la curva Bézier cúbica.");
                }
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            p1= new coordenada();
            p2= new coordenada();
            p3= new coordenada();
            p4= new coordenada();
            _firstPointSelected = false;
            _secondPointSelected = false;
            _thirdPointSelected = false;
            _fourthPointSelected = false;
            picCirculo.Invalidate();

        }
    }
}
