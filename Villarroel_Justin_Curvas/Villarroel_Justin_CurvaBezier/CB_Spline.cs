using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Villarroel_Justin_CurvaBezier
{
    internal class CB_Spline
    {
        private readonly float[,] BasisMatrix = new float[4, 4]
        {
            { -1.0f/6.0f,  3.0f/6.0f, -3.0f/6.0f, 1.0f/6.0f },
            {  3.0f/6.0f, -6.0f/6.0f,  3.0f/6.0f, 0.0f/6.0f },
            { -3.0f/6.0f,  0.0f/6.0f,  3.0f/6.0f, 0.0f/6.0f },
            {  1.0f/6.0f,  4.0f/6.0f,  1.0f/6.0f, 0.0f/6.0f }
        };

        public CB_Spline() { }

        public PointF CalcularPuntoSegmento(PointF P0, PointF P1, PointF P2, PointF P3, float t)
        {

            float t3 = t * t * t;
            float t2 = t * t;
            float tVecW = 1.0f;


            float[] T_Vector = new float[] { t3, t2, t, tVecW };


            float[] B_Vector = new float[4];
            for (int i = 0; i < 4; i++)
            {

                B_Vector[i] = T_Vector[0] * BasisMatrix[0, i] +
                              T_Vector[1] * BasisMatrix[1, i] +
                              T_Vector[2] * BasisMatrix[2, i] +
                              T_Vector[3] * BasisMatrix[3, i];
            }


            float x = B_Vector[0] * P0.X + B_Vector[1] * P1.X + B_Vector[2] * P2.X + B_Vector[3] * P3.X;
            float y = B_Vector[0] * P0.Y + B_Vector[1] * P1.Y + B_Vector[2] * P2.Y + B_Vector[3] * P3.Y;

            return new PointF(x, y);
        }

        public void GenerarCurva(List<PointF> puntosControl, int numSegmentos, PictureBox picB_Spline)
        {

            if (puntosControl.Count < 4)
            {
                MessageBox.Show("Se requieren al menos 4 puntos de control para la B-Spline cúbica.");
                return;
            }


            int numSegmentosCurva = puntosControl.Count - 3;

            Pen pen = new Pen(Color.Green, 2);
            using (Graphics g = picB_Spline.CreateGraphics())
            {

                for (int i = 0; i < numSegmentosCurva; i++)
                {
                    PointF P0 = puntosControl[i];
                    PointF P1 = puntosControl[i + 1];
                    PointF P2 = puntosControl[i + 2];
                    PointF P3 = puntosControl[i + 3];


                    PointF puntoAnterior = P1;

                    PointF puntoInicial = CalcularPuntoSegmento(P0, P1, P2, P3, 0.0f);
                    puntoAnterior = puntoInicial;

                    for (int j = 1; j <= numSegmentos; j++)
                    {
                        float t = (float)j / numSegmentos;
                        PointF punto = CalcularPuntoSegmento(P0, P1, P2, P3, t);

                        g.DrawLine(pen, puntoAnterior, punto);
                        puntoAnterior = punto;
                    }
                }
            }
        }
    }
}
