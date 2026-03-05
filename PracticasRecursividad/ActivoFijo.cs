using System;

namespace PracticasRecursividad
{
    public class ActivoFijo
    {
        public double CalcularValorResidual(double v, double d, int t)
        {
            if (t == 0)
            {
                return v;
            }

            double valorAnterior = CalcularValorResidual(v, d, t - 1);
            double r = 1.0 - (d / 100.0);
            return valorAnterior * r;
        }
    }
}