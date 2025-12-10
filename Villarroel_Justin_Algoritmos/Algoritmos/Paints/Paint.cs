using System;
using System.Collections.Generic;
using System.Drawing;
using System.Threading;

namespace Algoritmos
{
    [Flags]
    public enum RegionCode
    {
        Inside = 0,
        Left = 1,
        Right = 2,
        Bottom = 4,
        Top = 8
    }

    internal class Paint
    {
        private Bitmap _drawingBitmap;
        private Graphics _graphics;
        private Color _lineColor = Color.Black;

        // ---- NUEVO: delay y evento para animación ----
        public int DelayMsPerStep { get; set; } = 0; // 0 = sin delay
        public event Action<Bitmap> FrameReady;      // Notifica que hay un frame nuevo

        public Bitmap DrawingBitmap => _drawingBitmap;

        public Paint(int width, int height)
        {
            _drawingBitmap = new Bitmap(width, height);
            _graphics = Graphics.FromImage(_drawingBitmap);
            Clear(Color.White);
        }

        // ---- NUEVO: método central para controlar el "paso" de animación ----
        private void Step()
        {
            // Avisar al exterior que el bitmap cambió
            FrameReady?.Invoke(_drawingBitmap);

            // Pausa para que se vea el dibujo
            if (DelayMsPerStep > 0)
                Thread.Sleep(DelayMsPerStep);
        }

        public void DrawLine(Point startPoint, Point endPoint)
        {
            int x1 = startPoint.X;
            int y1 = startPoint.Y;
            int x2 = endPoint.X;
            int y2 = endPoint.Y;

            int dx = Math.Abs(x2 - x1);
            int dy = Math.Abs(y2 - y1);
            int sx = x1 < x2 ? 1 : -1;
            int sy = y1 < y2 ? 1 : -1;
            int err = dx - dy;

            while (true)
            {
                if (x1 >= 0 && x1 < _drawingBitmap.Width && y1 >= 0 && y1 < _drawingBitmap.Height)
                {
                    _drawingBitmap.SetPixel(x1, y1, _lineColor);
                    Step(); // <-- ANIMACIÓN
                }

                if (x1 == x2 && y1 == y2) break;

                int e2 = 2 * err;

                if (e2 > -dy)
                {
                    err -= dy;
                    x1 += sx;
                }

                if (e2 < dx)
                {
                    err += dx;
                    y1 += sy;
                }
            }
        }

        public void Clear(Color backColor)
        {
            _graphics.Clear(backColor);
            FrameReady?.Invoke(_drawingBitmap); // Opcional: refrescar al limpiar
        }

        public void FloodFill(Point startPoint, Color newColor)
        {
            if (startPoint.X < 0 || startPoint.X >= _drawingBitmap.Width ||
                startPoint.Y < 0 || startPoint.Y >= _drawingBitmap.Height) return;

            Color targetColor = _drawingBitmap.GetPixel(startPoint.X, startPoint.Y);

            if (targetColor.ToArgb() == newColor.ToArgb()) return;

            Queue<Point> q = new Queue<Point>();
            q.Enqueue(startPoint);

            while (q.Count > 0)
            {
                Point p = q.Dequeue();

                if (p.X < 0 || p.X >= _drawingBitmap.Width ||
                    p.Y < 0 || p.Y >= _drawingBitmap.Height)
                {
                    continue;
                }

                if (_drawingBitmap.GetPixel(p.X, p.Y).ToArgb() == targetColor.ToArgb())
                {
                    _drawingBitmap.SetPixel(p.X, p.Y, newColor);
                    Step(); // <-- ANIMACIÓN

                    q.Enqueue(new Point(p.X + 1, p.Y));
                    q.Enqueue(new Point(p.X - 1, p.Y));
                    q.Enqueue(new Point(p.X, p.Y + 1));
                    q.Enqueue(new Point(p.X, p.Y - 1));
                }
            }
        }

        public void ScanLineFill(Point startPoint, Color fillColor, Color boundaryColor)
        {
            Color startingColor = _drawingBitmap.GetPixel(startPoint.X, startPoint.Y);
            if (startingColor.ToArgb() == fillColor.ToArgb() || startingColor.ToArgb() == boundaryColor.ToArgb())
            {
                return;
            }

            Stack<Point> pixels = new Stack<Point>();
            pixels.Push(startPoint);

            while (pixels.Count > 0)
            {
                Point p = pixels.Pop();
                int x = p.X;
                int y = p.Y;

                int x_izq = x;
                while (x_izq >= 0 && _drawingBitmap.GetPixel(x_izq, y).ToArgb() != boundaryColor.ToArgb())
                {
                    x_izq--;
                }
                x_izq++;

                int x_der = x;
                while (x_der < _drawingBitmap.Width && _drawingBitmap.GetPixel(x_der, y).ToArgb() != boundaryColor.ToArgb())
                {
                    _drawingBitmap.SetPixel(x_der, y, fillColor);
                    Step(); // <-- ANIMACIÓN
                    x_der++;
                }
                x_der--;

                BuscarYApilar(y + 1, x_izq, x_der, boundaryColor, fillColor, pixels);
                BuscarYApilar(y - 1, x_izq, x_der, boundaryColor, fillColor, pixels);
            }
        }

        private void BuscarYApilar(int y, int x_start, int x_end, Color boundaryColor, Color fillColor, Stack<Point> pixels)
        {
            if (y < 0 || y >= _drawingBitmap.Height) return;

            bool insideSegment = false;
            for (int x = x_start; x <= x_end; x++)
            {
                Color currentColor = _drawingBitmap.GetPixel(x, y);

                if (currentColor.ToArgb() != boundaryColor.ToArgb() && currentColor.ToArgb() != fillColor.ToArgb())
                {
                    if (!insideSegment)
                    {
                        pixels.Push(new Point(x, y));
                        insideSegment = true;
                    }
                }
                else
                {
                    insideSegment = false;
                }
            }
        }

        public void Erase(int x, int y, int size)
        {
            using (SolidBrush brush = new SolidBrush(Color.White))
            {
                _graphics.FillRectangle(brush, x - size / 2, y - size / 2, size, size);
            }
            FrameReady?.Invoke(_drawingBitmap);
        }

        public void BoundaryFillIterative(Point start, Color fillColor, Color boundaryColor)
        {
            if (start.X < 0 || start.X >= _drawingBitmap.Width ||
                start.Y < 0 || start.Y >= _drawingBitmap.Height) return;

            Color startColor = _drawingBitmap.GetPixel(start.X, start.Y);
            if (startColor.ToArgb() == fillColor.ToArgb() || startColor.ToArgb() == boundaryColor.ToArgb())
                return;

            var stack = new Stack<Point>();
            stack.Push(start);

            while (stack.Count > 0)
            {
                var p = stack.Pop();
                int x = p.X, y = p.Y;
                if (x < 0 || x >= _drawingBitmap.Width || y < 0 || y >= _drawingBitmap.Height) continue;

                Color cur = _drawingBitmap.GetPixel(x, y);
                if (cur.ToArgb() == boundaryColor.ToArgb() || cur.ToArgb() == fillColor.ToArgb()) continue;

                _drawingBitmap.SetPixel(x, y, fillColor);
                Step(); // <-- ANIMACIÓN

                stack.Push(new Point(x + 1, y));
                stack.Push(new Point(x - 1, y));
                stack.Push(new Point(x, y + 1));
                stack.Push(new Point(x, y - 1));
            }
        }

        public void ClipAndDrawLine(Point p1, Point p2, Rectangle window)
        {
            Point currentP1 = p1;
            Point currentP2 = p2;

            while (true)
            {
                RegionCode code1 = ComputeCode(currentP1, window);
                RegionCode code2 = ComputeCode(currentP2, window);

                if ((code1 | code2) == RegionCode.Inside)
                {
                    DrawLine(currentP1, currentP2);
                    return;
                }

                if ((code1 & code2) != RegionCode.Inside)
                {
                    return;
                }

                RegionCode codeOut = code1 != RegionCode.Inside ? code1 : code2;

                Point intersection = new Point();

                int Xmin = window.Left;
                int Ymin = window.Top;
                int Xmax = window.Right;
                int Ymax = window.Bottom;

                double dx = currentP2.X - currentP1.X;
                double dy = currentP2.Y - currentP1.Y;
                double m = dx != 0 ? dy / dx : double.NaN;

                if ((codeOut & RegionCode.Top) != 0)
                {
                    intersection.Y = Ymin;
                    if (!double.IsNaN(m))
                        intersection.X = (int)(currentP1.X + (Ymin - currentP1.Y) / m);
                    else
                        intersection.X = currentP1.X;
                }
                else if ((codeOut & RegionCode.Bottom) != 0)
                {
                    intersection.Y = Ymax;
                    if (!double.IsNaN(m))
                        intersection.X = (int)(currentP1.X + (Ymax - currentP1.Y) / m);
                    else
                        intersection.X = currentP1.X;
                }
                else if ((codeOut & RegionCode.Right) != 0)
                {
                    intersection.X = Xmax;
                    intersection.Y = (int)(currentP1.Y + (Xmax - currentP1.X) * m);
                }
                else if ((codeOut & RegionCode.Left) != 0)
                {
                    intersection.X = Xmin;
                    intersection.Y = (int)(currentP1.Y + (Xmin - currentP1.X) * m);
                }

                if (codeOut == code1)
                {
                    currentP1 = intersection;
                }
                else
                {
                    currentP2 = intersection;
                }
            }
        }

        private RegionCode ComputeCode(Point p, Rectangle window)
        {
            RegionCode code = RegionCode.Inside;

            int Xmin = window.Left;
            int Ymin = window.Top;
            int Xmax = window.Right;
            int Ymax = window.Bottom;

            if (p.X < Xmin)
                code |= RegionCode.Left;
            else if (p.X > Xmax)
                code |= RegionCode.Right;

            if (p.Y < Ymin)
                code |= RegionCode.Top;
            else if (p.Y > Ymax)
                code |= RegionCode.Bottom;

            return code;
        }
    }
}
