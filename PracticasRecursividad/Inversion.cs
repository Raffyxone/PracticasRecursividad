using System;

namespace PracticasRecursividad
{
    public class Inversion
    {
        public double CalcularMontoAcumulado(double m, double x, int n)
        {
            if (n == 0)
            {
                return m;
            }

            double montoAnterior = CalcularMontoAcumulado(m, x, n - 1);
            double i = x / 100.0;
            return montoAnterior * (1 + i);
        }
    }
}