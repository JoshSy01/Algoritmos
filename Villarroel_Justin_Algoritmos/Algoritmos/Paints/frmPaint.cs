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
    public partial class frmPaint : Form
    {
        private Paint _paint;
        private Rectangle _clipWindow = new Rectangle(167, 100, 300, 167);
        private bool _clippingEnabled = false;
        private enum Tool { Linea, RellenarFlood, RellenarBoundary, RellenarScanLine, Borrar, BorrarPintura, VentanaRecorte }
        private Tool _currentTool = Tool.Linea;
        private const int PINTADO_LENTO_MS = 0;

        private Point _startPoint;
        private bool _firstPointSelected = false;

        private bool _isDrawingContinuous = false;
        private bool _isBusy = false;

        private const int ERASER_SIZE = 20;


        public frmPaint()
        {
            InitializeComponent();
            // Crear el objeto Paint con el tamaño del PictureBox
            _paint = new Paint(picPaint.Width, picPaint.Height);

            // Configurar la velocidad del pintado (ms por “paso”)
            _paint.DelayMsPerStep = PINTADO_LENTO_MS;

            _paint.FrameReady += bmp =>
            {
                if (bmp == null || bmp.Width == 0 || bmp.Height == 0)
                    return;

                // Aseguramos que la actualización del control se haga en el hilo de UI
                if (picPaint.InvokeRequired)
                {
                    picPaint.BeginInvoke(new Action(() =>
                    {
                        picPaint.Image = bmp;      // usamos el mismo bitmap
                        picPaint.Refresh();
                    }));
                }
                else
                {
                    picPaint.Image = bmp;
                    picPaint.Refresh();
                }

                Application.DoEvents(); // para que se vea la animación fluida
            };

            // Imagen inicial
            picPaint.Image = _paint.DrawingBitmap;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            _currentTool = Tool.Linea;
            _firstPointSelected = false;
            MessageBox.Show("Modo Línea: Haz clic para el punto A, luego otro clic para el punto B.");
            picPaint.Cursor = Cursors.Cross;
        }

        private void btnPintar_Click(object sender, EventArgs e)
        {
            _currentTool = Tool.RellenarFlood;
            _firstPointSelected = false;
            MessageBox.Show("Modo Rellenar: Haz clic dentro de un perímetro cerrado para rellenar.");
            picPaint.Cursor = Cursors.UpArrow;
        }

        private void btnBorrar_Click(object sender, EventArgs e)
        {
            if (MostrarSiOcupado())
                return;

            _currentTool = Tool.Borrar;
            _firstPointSelected = false;
            MessageBox.Show("Modo Borrar: Mantén el clic y arrastra para borrar.");
            picPaint.Cursor = Cursors.No;
        }

        private void picPaint_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {

                if (MostrarSiOcupado())
                    return;

                if (_currentTool == Tool.Linea)
                {
                    if (!_firstPointSelected)
                    {
                        _startPoint = e.Location;
                        _firstPointSelected = true;
                    }
                    else
                    {
                        Point endPoint = e.Location;


                        _isBusy = true;
                        try
                        {
                            if (_clippingEnabled)
                            {
                                _paint.ClipAndDrawLine(_startPoint, endPoint, _clipWindow);
                            }
                            else
                            {
                                _paint.DrawLine(_startPoint, endPoint);
                            }
                        }
                        finally
                        {
                            _isBusy = false;
                        }

                        _firstPointSelected = false;
                        picPaint.Invalidate();
                    }
                }
                else if (_currentTool == Tool.RellenarFlood)
                {
                    _isBusy = true;
                    try
                    {
                        _paint.FloodFill(e.Location, Color.Red);
                        picPaint.Invalidate();
                    }
                    finally
                    {
                        _isBusy = false;
                    }
                }
                else if (_currentTool == Tool.RellenarBoundary)
                {
                    _isBusy = true;
                    try
                    {
                        _paint.BoundaryFillIterative(e.Location, Color.Blue, Color.Black);
                        picPaint.Invalidate();
                    }
                    finally
                    {
                        _isBusy = false;
                    }
                }
                else if (_currentTool == Tool.RellenarScanLine)
                {
                    _isBusy = true;
                    try
                    {
                        _paint.ScanLineFill(e.Location, Color.Green, Color.Black);
                        picPaint.Invalidate();
                    }
                    finally
                    {
                        _isBusy = false;
                    }
                }
                else if (_currentTool == Tool.Borrar)
                {

                    _isDrawingContinuous = true;
                    _paint.Erase(e.X, e.Y, ERASER_SIZE);
                    picPaint.Invalidate();
                }
                else if (_currentTool == Tool.BorrarPintura)
                {
                    _isBusy = true;
                    try
                    {
                        _paint.FloodFill(e.Location, Color.White);
                        picPaint.Invalidate();
                    }
                    finally
                    {
                        _isBusy = false;
                    }
                }
            }
        }

        private void picPaint_MouseMove(object sender, MouseEventArgs e)
        {
            if (_isDrawingContinuous && _currentTool == Tool.Borrar)
            {
                _paint.Erase(e.X, e.Y, ERASER_SIZE);
                picPaint.Invalidate();
            }
        }

        private void picPaint_MouseUp(object sender, MouseEventArgs e)
        {
            _isDrawingContinuous = false;
        }

        private void btnBoundaryFill_Click(object sender, EventArgs e)
        {
            if (MostrarSiOcupado())
                return;

            _currentTool = Tool.RellenarBoundary;
            _firstPointSelected = false;
            picPaint.Cursor = Cursors.Default;
            MessageBox.Show("Modo Relleno de Frontera: Haz clic en un punto, el área se rellena hasta el color del borde.");
        }

        private void btnScanLineFill_Click(object sender, EventArgs e)
        {
            if (MostrarSiOcupado())
                return;

            _currentTool = Tool.RellenarScanLine;
            _firstPointSelected = false;
            picPaint.Cursor = Cursors.Default;
            MessageBox.Show("Modo Relleno Scan Line: Haz clic en un punto para rellenar el área cerrada.");
        }

        private void picPaint_MouseEnter(object sender, EventArgs e)
        {
            
        }

        private void picPaint_DoubleClick(object sender, EventArgs e)
        {
            
        }

        private bool MostrarSiOcupado()
        {
            if (_isBusy)
            {
                MessageBox.Show(
                    "Actualmente se está ejecutando un algoritmo de dibujo o relleno.\n" +
                    "Espera a que termine antes de realizar otra acción.",
                    "Operación en curso",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
                return true;
            }
            return false;
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            if (MostrarSiOcupado())
                return;

            _currentTool = Tool.BorrarPintura;
            _firstPointSelected = false;
            MessageBox.Show("Modo Borrar: Clickea para borrar la pintura.");
            picPaint.Cursor = Cursors.No;
        }

        private void btnRecorte_Click(object sender, EventArgs e)
        {
            if (MostrarSiOcupado())
                return;

            _clippingEnabled = true;
            _firstPointSelected = false;

            _paint.Clear(Color.White);

            using (Pen clipPen = new Pen(Color.Black, 2))
            {
                Graphics g = Graphics.FromImage(_paint.DrawingBitmap);
                g.DrawRectangle(clipPen, _clipWindow);
            }

            picPaint.Invalidate();

            _currentTool = Tool.Linea;
            picPaint.Cursor = Cursors.Cross;
            MessageBox.Show("Ventana de recorte definida. Ahora dibuja líneas. Las líneas serán recortadas.");
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            if (MostrarSiOcupado())
                return;

            picPaint.Invalidate();
            picPaint.Refresh();
            _paint.Clear(Color.White);

        }
    }
}
