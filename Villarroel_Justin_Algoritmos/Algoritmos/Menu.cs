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
    public partial class Menu : Form
    {
        public Menu()
        {
            InitializeComponent();
        }

        public void OpenWindow(Form frm)
        {
            if (this.ActiveMdiChild != null)
            {
                this.ActiveMdiChild.Close();
            }
            frm.MdiParent = this;
            frm.WindowState = FormWindowState.Maximized;
            frm.Show();
        }


        private void lineaRectaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenWindow(new frmLinea());
        }

        private void bresenhamToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenWindow(new frmBresenham());
        }

        private void puntoMedioToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenWindow(new frmPuntoMedio());
        }

        private void circuloToolStripMenuItem_Click(object sender, EventArgs e)
        {
            
        }

        private void circuloToolStripMenuItem_Click_1(object sender, EventArgs e)
        {

        }

        private void circuloNormalToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenWindow(new frmCirculo());
        }

        private void paintToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenWindow(new frmPaint());
        }

        private void elipseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenWindow(new Curvas.frmElipse());
        }

        private void brezierToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenWindow(new Curvas.frmBezier());
        }
    }
}
