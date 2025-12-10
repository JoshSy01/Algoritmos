using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Algoritmos
{
    public class coordenada
    {
        public int x;
        public int y;

        public coordenada()
        {
            this.x = 0;
            this.y = 0;
        }
        public coordenada(int x, int y)
        {
            this.x = x;
            this.y = y;
        }
    }
    

    internal class CLinea
    {
        // Algoritmo DDA para obtener los puntos de la recta
        public List<coordenada> AlgoritmoLinea(coordenada inicio, coordenada fin)
        {
            List<coordenada> puntos = new List<coordenada>();

            int dx = fin.x - inicio.x;
            int dy = fin.y - inicio.y;

            int pasos = Math.Max(Math.Abs(dx), Math.Abs(dy));

            if (pasos == 0)
            {
                puntos.Add(new coordenada { x = inicio.x, y = inicio.y });
                return puntos;
            }

            float xInc = dx / (float)pasos;
            float yInc = dy / (float)pasos;

            float x = inicio.x;
            float y = inicio.y;

            for (int i = 0; i <= pasos; i++)
            {
                puntos.Add(new coordenada
                {
                    x = (int)Math.Round(x),
                    y = (int)Math.Round(y)
                });

                x += xInc;
                y += yInc;
            }

            return puntos;
        }


        public void DrawGrid(Graphics g, Rectangle bounds, int cellSize)
        {
            using (Pen pen = new Pen(Color.LightGray))
            {
                // Líneas verticales
                for (int x = 0; x < bounds.Width; x += cellSize)
                {
                    g.DrawLine(pen, x, 0, x, bounds.Height);
                }

                // Líneas horizontales
                for (int y = 0; y < bounds.Height; y += cellSize)
                {
                    g.DrawLine(pen, 0, y, bounds.Width, y);
                }
            }
        }


        public void DrawLineEscalada(Graphics g, List<coordenada> puntos, int cantidad, int cellSize, int alto)
        {
            if (puntos == null || puntos.Count == 0 || cantidad <= 0)
                return;

            cantidad = Math.Min(cantidad, puntos.Count);

            using (Pen pen = new Pen(Color.Black, 1))
            using (Brush brush = new SolidBrush(Color.Black))
            {
                // Dibujar puntos y línea en PIXELES, a partir de UNIDADES
                Point[] pts = new Point[cantidad];

                for (int i = 0; i < cantidad; i++)
                {
                    int ux = puntos[i].x; // unidades en X
                    int uy = puntos[i].y; // unidades en Y (origen abajo)

                    // Convertir unidades -> pixeles
                    int px = ux * cellSize;
                    int py = alto - 1 - uy * cellSize; // invertimos Y

                    // Guardamos para la línea
                    pts[i] = new Point(px, py);

                    // Dibujamos el punto (cuadradito)
                    g.FillRectangle(brush, px - 2, py - 2, 4, 4);
                }

                if (cantidad > 1)
                {
                    g.DrawLines(pen, pts);
                }
            }
        }
    }
}
