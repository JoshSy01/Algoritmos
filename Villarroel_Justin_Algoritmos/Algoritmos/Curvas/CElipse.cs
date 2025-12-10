using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Algoritmos.Curvas
{
    internal class CElipse
    {

        public void AlgoritmoElipse(int a, int b, coordenada centro, PictureBox picElipse)
        {
            Graphics g = picElipse.CreateGraphics();
            Pen pen = new Pen(Color.Green);

            int xc = centro.x;
            int yc = centro.y;
            long a2 = (long)a * a; // a^2
            long b2 = (long)b * b; // b^2
            long dosA2 = 2 * a2;
            long dosB2 = 2 * b2;

            int x = 0;
            int y = b;
            long px = 0;
            long py = dosA2 * y; // 2 * a^2 * y

            // Región 1 (Pendiente |dy/dx| < 1)
            // Parámetro de decisión inicial para la Región 1
            long p1 = b2 - (a2 * b) + (a2 / 4);

            // Función para dibujar los 4 puntos simétricos de la elipse
            Action<int, int> drawPuntos = (curX, curY) =>
            {
                g.DrawRectangle(pen, xc + curX, yc + curY, 1, 1);
                g.DrawRectangle(pen, xc - curX, yc + curY, 1, 1);
                g.DrawRectangle(pen, xc + curX, yc - curY, 1, 1);
                g.DrawRectangle(pen, xc - curX, yc - curY, 1, 1);
            };

            while (px < py)
            {
                drawPuntos(x, y);

                x++;
                px += dosB2; // px = 2 * b^2 * x_k+1

                if (p1 < 0)
                {
                    p1 += px + b2; // p1 = p1 + 2 * b^2 * x_k+1 + b^2
                }
                else
                {
                    y--;
                    py -= dosA2; // py = 2 * a^2 * y_k+1
                    p1 += px + b2 - py; // p1 = p1 + 2 * b^2 * x_k+1 + b^2 - 2 * a^2 * y_k+1
                }
            }

            // Región 2 (Pendiente |dy/dx| >= 1)
            // Parámetro de decisión inicial para la Región 2
            long p2 = (long)(b2 * (x + 0.5) * (x + 0.5) + a2 * (y - 1) * (y - 1) - a2 * b2);
            // O una inicialización simplificada
            p2 = b2 * (x + 1) * (x + 1) + a2 * (y - 1) * (y - 1) - a2 * b2;


            while (y >= 0)
            {
                drawPuntos(x, y);
                y--;
                py -= dosA2; // py = 2 * a^2 * y_k+1

                if (p2 > 0)
                {
                    p2 += a2 - py; // p2 = p2 + a^2 - 2 * a^2 * y_k+1
                }
                else
                {
                    x++;
                    px += dosB2; // px = 2 * b^2 * x_k+1
                    p2 += a2 - py + px; // p2 = p2 + a^2 - 2 * a^2 * y_k+1 + 2 * b^2 * x_k+1
                }
            }
        }
    }
}
