using System;
using System.Collections.Generic;
using System.Drawing;

namespace Algoritmos
{
    internal class CPuntoMedio
    {
        // Algoritmo del punto medio para una línea (generalizado a todos los octantes)
        public List<coordenada> AlgoritmoLinea(coordenada inicio, coordenada fin)
        {
            List<coordenada> puntos = new List<coordenada>();

            int x0 = inicio.x;
            int y0 = inicio.y;
            int x1 = fin.x;
            int y1 = fin.y;

            int dx = x1 - x0;
            int dy = y1 - y0;

            int sx = (dx >= 0) ? 1 : -1;
            int sy = (dy >= 0) ? 1 : -1;

            dx = Math.Abs(dx);
            dy = Math.Abs(dy);

            // Caso 1: |dx| >= |dy| → avanzamos en X
            if (dx >= dy)
            {
                int d = 2 * dy - dx;   // parámetro de decisión inicial
                int x = x0;
                int y = y0;

                for (int i = 0; i <= dx; i++)
                {
                    puntos.Add(new coordenada { x = x, y = y });

                    if (d >= 0)
                    {
                        y += sy;
                        d -= 2 * dx;
                    }

                    x += sx;
                    d += 2 * dy;
                }
            }
            // Caso 2: |dy| > |dx| → avanzamos en Y
            else
            {
                int d = 2 * dx - dy;   // parámetro de decisión inicial
                int x = x0;
                int y = y0;

                for (int i = 0; i <= dy; i++)
                {
                    puntos.Add(new coordenada { x = x, y = y });

                    if (d >= 0)
                    {
                        x += sx;
                        d -= 2 * dy;
                    }

                    y += sy;
                    d += 2 * dx;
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
                    int py = alto - 1 - uy * cellSize; // invertimos el eje Y

                    pts[i] = new Point(px, py);

                    // punto como pequeño cuadrado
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
