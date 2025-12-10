using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Algoritmos
{
    internal class CCirculo
    {
        public void AlgoritmoCirculo(int radio, coordenada centro, PictureBox picCirculo)
        {
            Graphics g = picCirculo.CreateGraphics();
            Pen pen = new Pen(Color.BlueViolet);


            int x = 0;
            int y = radio;
            int p = 1 - radio;
            x = x + 1;

            g.DrawRectangle(pen, centro.x, centro.y, 1, 1);

            while(x < y)
            {
                
                if (p < 0)
                {
                    p = p + 2 * x + 3;
                }
                else
                {
                    y = y - 1;
                    p = p + 2 * (x - y) + 5;
                }
                g.DrawRectangle(pen, centro.x + x, centro.y + y, 1, 1);
                g.DrawRectangle(pen, centro.x - x, centro.y + y, 1, 1);
                g.DrawRectangle(pen, centro.x + x, centro.y - y, 1, 1);
                g.DrawRectangle(pen, centro.x - x, centro.y - y, 1, 1);
                g.DrawRectangle(pen, centro.x + y, centro.y + x, 1, 1);
                g.DrawRectangle(pen, centro.x - y, centro.y + x, 1, 1);
                g.DrawRectangle(pen, centro.x + y, centro.y - x, 1, 1);
                g.DrawRectangle(pen, centro.x - y, centro.y - x, 1, 1);
                x = x + 1;

            }

        }

    }
}
