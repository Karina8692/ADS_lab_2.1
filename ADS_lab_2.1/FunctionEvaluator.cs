using System;

namespace LabIntegration
{
    public static class FunctionEvaluator
    {
        public static double F(double x)
        {
            return (1 + Math.Sqrt(x)) / (x * x);
        }

        public static double AnalyticalIntegral(double a, double b)
        {
            return Antiderivative(b) - Antiderivative(a);
        }

        private static double Antiderivative(double x)
        {
            return -1.0 / x - 2.0 / Math.Sqrt(x);
        }
    }
}