using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Villarroel_Justin_CurvaBezier
{
    internal class CCurvaBezier
    {
        public CCurvaBezier() { }

        public PointF CalcularPunto(List<PointF> puntosControl, float t)
        {
            int n = puntosControl.Count - 1;
            float x = 0;
            float y = 0;
            for (int i = 0; i <= n; i++)
            {
                float coeficienteBinomial = Factorial(n) / (Factorial(i) * Factorial(n - i));
                float termino = coeficienteBinomial * (float)Math.Pow(t, i) * (float)Math.Pow(1 - t, n - i);
                x += termino * puntosControl[i].X;
                y += termino * puntosControl[i].Y;
            }
            return new PointF(x, y);
        }
        private long Factorial(int num)
        {
            if (num == 0 || num == 1)
                return 1;
            long resultado = 1;
            for (long i = 2; i <= num; i++)
            {
                resultado *= i;
            }
            return resultado;
        }

        public void GenerarCurva(List<PointF> puntosControl, int numPuntos, PictureBox picBezier)
        {
            Pen pen = new Pen(Color.Blue, 2);
            using (Graphics g = picBezier.CreateGraphics())
            {
                for (int i = 0; i <= numPuntos; i++)
                {
                    float t = (float)i / numPuntos;
                    PointF punto = CalcularPunto(puntosControl, t);
                    if (i > 0)
                    {
                        PointF puntoAnterior = CalcularPunto(puntosControl, (float)(i - 1) / numPuntos);
                        g.DrawLine(pen, puntoAnterior, punto);
                    }
                }
            }

        }

    }
}
