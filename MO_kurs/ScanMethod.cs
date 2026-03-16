using System;

namespace MO_kurs
{
    /// <summary>
    /// Метод сканирования (полного перебора) по двум переменным T1 и T2.
    /// Последовательно перебирает значения в допустимой области с заданным шагом и ищет максимум.
    /// </summary>
    public static class ScanMethod
    {
        public static OptimizationResultData FindMaximumByScan(
            ObjectiveFunction objective,
            Constraint constraint,
            double t1Min, double t1Max,
            double t2Min, double t2Max,
            double sumLimit,
            double step)
        {
            if (step <= 0)
                throw new ArgumentException("Шаг сканирования должен быть положительным.", nameof(step));

            double bestValue = double.NegativeInfinity;
            double bestT1 = double.NaN;
            double bestT2 = double.NaN;
            int evaluatedPoints = 0;

            // Небольшой запас к правой границе, чтобы не пропустить её из‑за накопления ошибки double
            double t1MaxInclusive = t1Max + step * 0.5;
            double t2MaxInclusive = t2Max + step * 0.5;

            for (double t1 = t1Min; t1 <= t1MaxInclusive; t1 += step)
            {
                for (double t2 = t2Min; t2 <= t2MaxInclusive; t2 += step)
                {
                    double[] point = { t1, t2 };

                    if (!constraint(point, sumLimit))
                        continue;

                    double value = objective(point);
                    evaluatedPoints++;

                    if (value > bestValue)
                    {
                        bestValue = value;
                        bestT1 = t1;
                        bestT2 = t2;
                    }
                }
            }

            if (double.IsNegativeInfinity(bestValue) || double.IsNaN(bestT1) || double.IsNaN(bestT2))
            {
                throw new InvalidOperationException("Методу сканирования не удалось найти ни одной допустимой точки в заданной области.");
            }

            return new OptimizationResultData
            {
                OptimalT1 = Math.Round(bestT1, 5),
                OptimalT2 = Math.Round(bestT2, 5),
                OptimalValue = Math.Round(bestValue, 5),
                IterationsCount = evaluatedPoints,
                // В качестве характеристики достигнутой «точности» для метода сканирования
                // фиксируем использованный шаг сетки.
                FinalPrecision = step
            };
        }
    }
}

