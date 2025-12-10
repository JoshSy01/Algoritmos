using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace Algoritmos
{
    internal class CBresenham
    {
        // Algoritmo de Bresenham general (todas las octantes)
        public List<coordenada> AlgoritmoLinea(coordenada inicio, coordenada fin)
        {
            List<coordenada> puntos = new List<coordenada>();

            int x0 = inicio.x;
            int y0 = inicio.y;
            int x1 = fin.x;
            int y1 = fin.y;

            int dx = Math.Abs(x1 - x0);
            int dy = Math.Abs(y1 - y0);

            int sx = (x0 < x1) ? 1 : -1;
            int sy = (y0 < y1) ? 1 : -1;

            int err = dx - dy;

            while (true)
            {
                puntos.Add(new coordenada { x = x0, y = y0 });

                if (x0 == x1 && y0 == y1)
                    break;

                int e2 = 2 * err;

                if (e2 > -dy)
                {
                    err -= dy;
                    x0 += sx;
                }

                if (e2 < dx)
                {
                    err += dx;
                    y0 += sy;
                }
            }

            return puntos;
        }

        // Dibuja la cuadrícula de fondo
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

        // Dibuja la línea en unidades, escalándola a píxeles
        public void DrawLineEscalada(Graphics g, List<coordenada> puntos, int cantidad, int cellSize, int alto)
        {
            if (puntos == null || puntos.Count == 0 || cantidad <= 0)
                return;

            cantidad = Math.Min(cantidad, puntos.Count);

            using (Pen pen = new Pen(Color.Black, 1))
            using (Brush brush = new SolidBrush(Color.Black))
            {
                Point[] pts = new Point[cantidad];

                for (int i = 0; i < cantidad; i++)
                {
                    int ux = puntos[i].x; // unidades X
                    int uy = puntos[i].y; // unidades Y (origen abajo)

                    // unidades → píxeles
                    int px = ux * cellSize;
                    int py = alto - 1 - uy * cellSize; // invertimos Y

                    pts[i] = new Point(px, py);

                    // punto como cuadradito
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
