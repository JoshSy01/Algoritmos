using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Algoritmos.Curvas
{
    internal class CBezier
    {
        public void AlgoritmoBezierCubico(coordenada p0, coordenada p1, coordenada p2, coordenada p3, int pasos, PictureBox picBezier)
        {
            Graphics g = picBezier.CreateGraphics();
            Pen pen = new Pen(Color.Purple, 2);

            // El número de pasos determina la resolución de la curva
            if (pasos < 1) pasos = 100;

            coordenada puntoAnterior = p0;

            for (int i = 1; i <= pasos; i++)
            {
                // t es el parámetro que va de 0 a 1
                double t = (double)i / pasos;

                // Coeficientes de Bernstein para Bézier de grado 3
                double c0 = Math.Pow((1 - t), 3);
                double c1 = 3 * t * Math.Pow((1 - t), 2);
                double c2 = 3 * Math.Pow(t, 2) * (1 - t);
                double c3 = Math.Pow(t, 3);

                // Cálculo de las coordenadas del punto actual B(t)
                int x = (int)(c0 * p0.x + c1 * p1.x + c2 * p2.x + c3 * p3.x);
                int y = (int)(c0 * p0.y + c1 * p1.y + c2 * p2.y + c3 * p3.y);

                coordenada puntoActual = new coordenada(x, y);

                // Conectar el punto anterior con el punto actual para dibujar la curva
                g.DrawLine(pen, puntoAnterior.x, puntoAnterior.y, puntoActual.x, puntoActual.y);

                puntoAnterior = puntoActual;
            }
        }
    }
}
