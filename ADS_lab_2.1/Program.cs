using System;

namespace LabIntegration
{
    class Program
    {
        static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            Console.Write("Введіть початок інтервалу (a): ");
            double a = Convert.ToDouble(Console.ReadLine());

            Console.Write("Введіть кінець інтервалу (b): ");
            double b = Convert.ToDouble(Console.ReadLine());

            Console.Write("Введіть крок інтегрування (h): ");
            double h = Convert.ToDouble(Console.ReadLine());

            double exactValue = FunctionEvaluator.AnalyticalIntegral(a, b);
            double rectValue = NumericalIntegration.RectangleRule(a, b, h);
            double trapValue = NumericalIntegration.TrapezoidalRule(a, b, h);
            double simpValue = NumericalIntegration.SimpsonsRule(a, b, h);

            Console.WriteLine("\n=== Результати обчислення інтегралу ===");
            Console.WriteLine($"Точне аналітичне значення: {exactValue}");
            Console.WriteLine($"Метод середніх прямокутників: {rectValue}");
            Console.WriteLine($"Метод трапецій: {trapValue}");
            Console.WriteLine($"Метод Сімпсона: {simpValue}");

            Console.WriteLine("\n=== Абсолютні похибки методів ===");
            Console.WriteLine($"Прямокутників: {Math.Abs(exactValue - rectValue):E4}");
            Console.WriteLine($"Трапецій:      {Math.Abs(exactValue - trapValue):E4}");
            Console.WriteLine($"Сімпсона:      {Math.Abs(exactValue - simpValue):E4}");

            Console.ReadLine();
        }
    }
}