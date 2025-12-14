using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Villarroel_Justin_CurvaBezier
{
    public partial class frmCurvas : Form
    {
        List<PointF> puntos = new List<PointF>();
        CCurvaBezier curva = new CCurvaBezier();
        CB_Spline curvaB_Spline = new CB_Spline();


        public frmCurvas()
        {
            InitializeComponent();
            MessageBox.Show("Haga clic en la imagen para agregar puntos de control. Luego presione 'Graficar Curva' para dibujar la curva de Bézier.");
        }

        private void btnDraw_Click(object sender, EventArgs e)
        {
            picBezier.Refresh();
            if (puntos.Count < 2)
            {
                MessageBox.Show("Debe ingresar al menos dos puntos");
                return;
            }
            
            using (Graphics g = picBezier.CreateGraphics())
            {
                foreach (PointF p in puntos)
                    g.FillEllipse(Brushes.Red, p.X - 3, p.Y - 3, 6, 6);
            }
            curva.GenerarCurva(puntos, 1000, picBezier);

        }

        private void picBezier_MouseDown(object sender, MouseEventArgs e)
        {
            puntos.Add(new PointF(e.X, e.Y));
            using (Graphics g = picBezier.CreateGraphics())
            {
                g.FillEllipse(Brushes.Red, e.X - 3, e.Y - 3, 6, 6);
            }
        }

        private void btnClean_Click(object sender, EventArgs e)
        {
            puntos.Clear();
            picBezier.Invalidate();
            
        }

        private void button1_Click(object sender, EventArgs e)
        {
            picBezier.Refresh();

            if (puntos.Count < 4)
            {
                MessageBox.Show("Debe ingresar al menos 4 puntos para dibujar la B-Spline cúbica.");
            }

            using (Graphics g = picBezier.CreateGraphics())
            {
                foreach (PointF p in puntos)
                    g.FillEllipse(Brushes.Red, p.X - 3, p.Y - 3, 6, 6);
            }


            if (puntos.Count >= 4)
            {
                curvaB_Spline.GenerarCurva(puntos, 1000, picBezier);
            }
        }
    }
}
