using System;

namespace LabIntegration
{
    public static class NumericalIntegration
    {
        public static double RectangleRule(double a, double b, double h)
        {
            double sum = 0;
            int n = (int)Math.Round((b - a) / h);

            for (int i = 0; i < n; i++)
            {
                double x = a + i * h + h / 2.0;
                sum += FunctionEvaluator.F(x);
            }

            return sum * h;
        }

        public static double TrapezoidalRule(double a, double b, double h)
        {
            int n = (int)Math.Round((b - a) / h);
            double sum = (FunctionEvaluator.F(a) + FunctionEvaluator.F(b)) / 2.0;

            for (int i = 1; i < n; i++)
            {
                double x = a + i * h;
                sum += FunctionEvaluator.F(x);
            }

            return sum * h;
        }

        public static double SimpsonsRule(double a, double b, double h)
        {
            int n = (int)Math.Round((b - a) / h);
            if (n % 2 != 0)
            {
                n++;
                h = (b - a) / n;
            }

            double sum = FunctionEvaluator.F(a) + FunctionEvaluator.F(b);

            for (int i = 1; i < n; i++)
            {
                double x = a + i * h;
                if (i % 2 == 0)
                {
                    sum += 2 * FunctionEvaluator.F(x);
                }
                else
                {
                    sum += 4 * FunctionEvaluator.F(x);
                }
            }

            return sum * h / 3.0;
        }
    }
}